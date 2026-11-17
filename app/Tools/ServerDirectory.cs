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
    /// list (api/data/servers), measures each online server's latency at the same time, and keeps the result in
    /// cached-metadata.json beside the app. Quick Login, Bot Manager's server list, Auto Relogin and the Server
    /// Selection screen's Ping Indicator read it.
    /// </summary>
    public static class ServerDirectory
    {
        #region Fields

        public const string FileName = "cached-metadata.json";
        public const string ListUrl = "https://game.aq.com/game/api/data/servers";

        private const int PingTimeout = 2000;

        private static readonly string UserAgent = "GrimliteRev/" + typeof(ServerDirectory).Assembly.GetName().Version.ToString(3);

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
        /// Times a TCP connection to the server's game port, which is the route the game itself uses and answers where
        /// ICMP pings are dropped. Returns -1 when it doesn't connect within the timeout.
        /// </summary>
        public static async Task<int> Ping(string ip, int port, int timeout = PingTimeout)
        {
            if (string.IsNullOrEmpty(ip) || port <= 0)
            {
                return -1;
            }
            using (TcpClient client = new TcpClient())
            {
                Stopwatch watch = Stopwatch.StartNew();
                try
                {
                    Task connect = client.ConnectAsync(ip, port);
                    if (await Task.WhenAny(connect, Task.Delay(timeout)).ConfigureAwait(false) != connect || connect.IsFaulted)
                    {
                        return -1;
                    }
                    return (int)watch.ElapsedMilliseconds;
                }
                catch (SocketException)
                {
                    return -1;
                }
            }
        }

        /// <summary>
        /// Returns <c>{ "server name": ping, ... }</c> for the bridge's Ping Indicator, with -1 for a server that didn't
        /// answer.
        /// </summary>
        public static string PingsJson()
        {
            JObject pings = new JObject();
            foreach (Server server in Servers.Where(s => s.Name != null))
            {
                pings[server.Name] = server.Ping;
            }
            return pings.ToString(Newtonsoft.Json.Formatting.None);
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

        // The game's site refuses requests that carry no User-Agent (403), so the list is fetched as the app, by name
        // and version.
        private static async Task<Server[]> Fetch()
        {
            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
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
