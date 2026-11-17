using Grimoire.Game.Data;
using Grimoire.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Grimoire.Tools
{
    /// <summary>
    /// The online server list, loaded once when the app opens, before anyone logs in. It fetches the game's public
    /// list (api/data/servers), measures each online server's latency at the same time (<see cref="Ping"/>), and keeps the result in
    /// cached-metadata.json beside the app. Quick Login, Bot Manager's server list, Auto Relogin and the Server
    /// Selection screen's Ping Indicator read it.
    /// </summary>
    public static class ServerDirectory
    {
        #region Fields

        public const string FileName = "cached-metadata.json";
        public const string ListUrl = "https://game.aq.com/game/api/data/servers";

        private const int PingTimeout = 2000;

        // SmartFox's version check as the game sends it (SmartFoxClient.handleSocketConnection), ending in a zero byte.
        private static readonly byte[] VersionCheck = System.Text.Encoding.UTF8.GetBytes("<msg t='sys'><body action='verChk' r='0'><ver v='157' /></body></msg>\0");

        private static Task _loading;

        #endregion

        #region Events

        /// <summary>
        /// Raised once, on the thread that started <see cref="Load"/>, when the list and its pings are in.
        /// </summary>
        public static event Action<Server[]> Loaded;

        #endregion

        #region Properties

        public static Server[] Servers
        {
            get;
            private set;
        } = new Server[0];

        #endregion

        #region Methods

        /// <summary>
        /// Starts the one-time load. Calling it again returns the same task. A failure (no internet, the game's site
        /// down) is logged and leaves the list empty, so the login response fills it as before.
        /// </summary>
        public static Task Load()
        {
            return _loading ?? (_loading = LoadOnce());
        }

        /// <summary>
        /// Measures the round trip to a server's game port. The game's servers sit behind a proxy that accepts the
        /// connection close to the player and only reaches the server itself on the first message, so the first answer
        /// also pays for that second connection. The first SmartFox version check (the line the game sends before
        /// anything else, no login and no game data) is therefore sent untimed, and the second one, on the same
        /// connection, is timed. Returns -1 when the server doesn't answer within the timeout.
        /// </summary>
        public static async Task<int> Ping(string ip, int port, int timeout = PingTimeout)
        {
            if (string.IsNullOrEmpty(ip) || port <= 0)
            {
                return -1;
            }
            using (TcpClient client = new TcpClient { NoDelay = true })
            {
                try
                {
                    Task connect = client.ConnectAsync(ip, port);
                    if (await Task.WhenAny(connect, Task.Delay(timeout)).ConfigureAwait(false) != connect || connect.IsFaulted)
                    {
                        return -1;
                    }
                    NetworkStream stream = client.GetStream();
                    if (await VersionCheckExchange(stream, timeout).ConfigureAwait(false) < 0)
                    {
                        return -1;
                    }
                    return await VersionCheckExchange(stream, timeout).ConfigureAwait(false);
                }
                catch (Exception ex) when (ex is SocketException || ex is System.IO.IOException || ex is ObjectDisposedException)
                {
                    return -1;
                }
            }
        }

        /// <summary>
        /// Returns <c>{ "enabled": true, "pings": { "server name": ping, ... } }</c> for the bridge's Ping Indicator, with -1
        /// for a server that didn't answer. <paramref name="enabled"/> false (Camouflage) turns the indicator off.
        /// </summary>
        public static string PingsJson(bool enabled)
        {
            JObject pings = new JObject();
            foreach (Server server in Servers.Where(s => s.Name != null))
            {
                pings[server.Name] = server.Ping;
            }
            JObject answer = new JObject
            {
                ["enabled"] = enabled,
                ["pings"] = pings
            };
            return answer.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <summary>
        /// Gives freshly listed servers (from a login response) the pings measured at startup.
        /// </summary>
        public static void CopyPings(IEnumerable<Server> servers)
        {
            Dictionary<string, int> pings = Servers.Where(s => s.Name != null).GroupBy(s => s.Name).ToDictionary(g => g.Key, g => g.First().Ping);
            foreach (Server server in servers.Where(s => s.Name != null))
            {
                if (pings.TryGetValue(server.Name, out int ping))
                {
                    server.Ping = ping;
                }
            }
        }

        private static async Task LoadOnce()
        {
            try
            {
                Server[] servers = await Fetch();
                await Task.WhenAll(servers.Where(s => s.IsOnline).Select(async s => s.Ping = await Ping(s.Ip, s.Port)));
                Servers = servers;
                WriteCache(servers);
                Loaded?.Invoke(servers);
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("loading the server list at startup", ex);
            }
        }

        // Sends the version check and returns the milliseconds until the answer's closing zero byte, or -1.
        private static async Task<int> VersionCheckExchange(NetworkStream stream, int timeout)
        {
            byte[] buffer = new byte[1024];
            Stopwatch watch = Stopwatch.StartNew();
            await stream.WriteAsync(VersionCheck, 0, VersionCheck.Length).ConfigureAwait(false);
            while (true)
            {
                int left = timeout - (int)watch.ElapsedMilliseconds;
                if (left <= 0)
                {
                    return -1;
                }
                Task<int> read = stream.ReadAsync(buffer, 0, buffer.Length);
                if (await Task.WhenAny(read, Task.Delay(left)).ConfigureAwait(false) != read || read.IsFaulted || read.Result == 0)
                {
                    return -1;
                }
                if (Array.IndexOf(buffer, (byte)0, 0, read.Result) >= 0)
                {
                    return (int)watch.ElapsedMilliseconds;
                }
            }
        }

        // The game's site refuses requests that carry no User-Agent (403). The list is fetched with the Launcher User
        // Agent, the same one the game's own requests carry.
        private static async Task<Server[]> Fetch()
        {
            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(LauncherIdentity.UserAgent);
                string json = await client.GetStringAsync(ListUrl + "?v=" + DateTime.UtcNow.Ticks);
                return JArray.Parse(json).OfType<JObject>().Select(Server.FromJson).Where(s => s.Name != null).ToArray();
            }
        }

        private static void WriteCache(Server[] servers)
        {
            JObject cache = new JObject
            {
                ["loadedAt"] = DateTime.UtcNow.ToString("o"),
                ["source"] = ListUrl,
                ["servers"] = new JArray(servers.Select(s => new JObject
                {
                    ["name"] = s.Name,
                    ["ip"] = s.Ip,
                    ["port"] = s.Port,
                    ["online"] = s.IsOnline,
                    ["players"] = s.PlayerCount,
                    ["maxPlayers"] = s.MaxCount,
                    ["memberOnly"] = s.IsMemberOnly,
                    ["chatRestricted"] = s.IsChatRestricted,
                    ["language"] = s.Language,
                    ["pingMs"] = s.Ping
                }))
            };
            JsonFile.Write(System.IO.Path.Combine(AppConfig.Folder, FileName), cache);
        }

        #endregion
    }
}
