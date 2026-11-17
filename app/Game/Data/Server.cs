using Grimoire.Tools;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Grimoire.Game.Data
{
    public class Server
    {
        #region Properties

        public static List<Server> List
        {
            get;
            set;
        }

        [JsonConverter(typeof(BoolConverter))]
        [JsonProperty("bOnline")]
        public bool IsOnline
        {
            get;
            set;
        }

        [JsonProperty("bCount")]
        public int PlayerCount
        {
            get;
            set;
        }

        [JsonProperty("iMax")]
        public int MaxCount
        {
            get;
            set;
        }

        [JsonProperty("sName")]
        public string Name
        {
            get;
            set;
        }

        [JsonProperty("sLang")]
        public string Language
        {
            get;
            set;
        }

        [JsonConverter(typeof(BoolConverter))]
        [JsonProperty("bUpg")]
        public bool IsMemberOnly
        {
            get;
            set;
        }

        [JsonConverter(typeof(BoolConverter))]
        [JsonProperty("iChat")]
        public bool IsChatRestricted
        {
            get;
            set;
        }

        [JsonProperty("iPort")]
        public int Port
        {
            get;
            set;
        }

        [JsonProperty("sIP")]
        public string Ip
        {
            get;
            set;
        }

        /// <summary>
        /// The latency to the server in milliseconds from the startup scan (<see cref="ServerDirectory"/>), or -1 when it
        /// wasn't measured or didn't answer. It is never saved in bot files.
        /// </summary>
        [JsonIgnore]
        public int Ping
        {
            get;
            set;
        } = -1;

        #endregion

        #region Methods

        /// <summary>
        /// Reads one server from the game's server list (the login response or api/data/servers). A missing or
        /// non-numeric number reads as 0 instead of breaking the list.
        /// </summary>
        public static Server FromJson(JObject server)
        {
            return new Server
            {
                IsChatRestricted = server.GetValue("iChat")?.ToString() == "0",
                PlayerCount = ParseInt(server.GetValue("iCount")),
                MaxCount = ParseInt(server.GetValue("iMax")),
                IsMemberOnly = server.GetValue("bUpg")?.ToString() == "1",
                IsOnline = server.GetValue("bOnline")?.ToString() == "1",
                Name = server.GetValue("sName")?.ToString(),
                Language = server.GetValue("sLang")?.ToString(),
                Port = ParseInt(server.GetValue("iPort")),
                Ip = server.GetValue("sIP")?.ToString()
            };
        }

        private static int ParseInt(JToken value)
        {
            return int.TryParse(value?.ToString(), out int result) ? result : 0;
        }

        public override string ToString()
        {
            return this.Name;
        }

        public bool ShouldSerializeIsOnline()
        {
            return false;
        }

        public bool ShouldSerializePlayerCount()
        {
            return false;
        }

        public bool ShouldSerializeIsMemberOnly()
        {
            return false;
        }

        public bool ShouldSerializeIsChatRestricted()
        {
            return false;
        }

        #endregion
    }
}