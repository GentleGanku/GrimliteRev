using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Grimoire.Utils
{
    /// <summary>
    /// Maps the key names the code and older .cfg files use to their place in config.json. BotClientConfig's keys
    /// were the client's settings, options and fast travels; Config's were the command list's colours and the fonts.
    /// A key with no entry goes to the store's fallback section under its own name, so plugins that keep their own
    /// keys still work.
    /// </summary>
    public static class ConfigKeyMap
    {
        #region Fields

        public const string TravelsKey = "customTravels";

        private static readonly Dictionary<string, (string Section, string Key)> ClientKeys = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
        {
            { "clientHeaderToggle", ("settings", "camouflage") },
            { "pingMonitor", ("settings", "pingMonitor") },
            { "serverIndex", ("settings", "quickLoginServer") },
            { "quickLoginOnStartup", ("settings", "quickLoginOnStartup") },
            { "fpsLimiter", ("settings", "fpsLimiter") },
            { "fpsLimit", ("settings", "fpsLimit") },
            { "antiAFK", ("settings", "antiAfk") },
            { "optInfiniteRange", ("options", "infiniteRange") },
            { "optProvokeMonsters", ("options", "provokeMonsters") },
            { "optEnemyMagnet", ("options", "enemyMagnet") },
            { "optLagKiller", ("options", "lagKiller") },
            { "optSkipCutscenes", ("options", "skipCutscenes") },
            { "optFastWalk", ("options", "fastWalk") },
            { "customTravelHotkeys", ("fastTravels", "hotkeys") },
            { "customTravelTrigger", ("fastTravels", "chatTrigger") },
            { TravelsKey, ("fastTravels", "travels") },
            { "exitCombatUponStop", ("botManager", "exitCombatUponStop") },
            { "anonymousRoom", ("botManager", "anonymousRoom") },
            { "anonymousUser", ("botManager", "anonymousUser") },
            { "areaName", ("botManager", "areaName") },
            { "customCommandToggle", ("commandList", "customColours") }
        };

        // The colour window read the row height as lstCommandsFontSize but saved it as CommandsSize; both are one value now.
        private static readonly Dictionary<string, (string Section, string Key)> DisplayKeys = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
        {
            { "botsDirectory", ("botManager", "botsDirectory") },
            { "font", ("appearance", "font") },
            { "fontSize", ("appearance", "fontSize") },
            { "CommandsSize", ("commandList", "rowHeight") },
            { "lstCommandsFontSize", ("commandList", "rowHeight") }
        };

        private static readonly string[] TravelFields = { "name", "map", "cell", "pad" };

        #endregion

        #region Methods

        /// <summary>
        /// Where a BotClientConfig key lives in config.json.
        /// </summary>
        public static (string Section, string Key) Client(string key)
        {
            return ClientKeys.TryGetValue(key, out var place) ? place : ("settings", key);
        }

        /// <summary>
        /// Where a Config key lives: command colours ("VariableColor") and centring ("LabelCentered") go in
        /// commandList's colours and centred objects, named by command.
        /// </summary>
        public static (string Section, string Key) Display(string key)
        {
            if (DisplayKeys.TryGetValue(key, out var place))
            {
                return place;
            }
            if (key.Length > "Color".Length && key.EndsWith("Color", StringComparison.Ordinal))
            {
                return ("commandList.colours", key.Substring(0, key.Length - "Color".Length));
            }
            if (key.Length > "Centered".Length && key.EndsWith("Centered", StringComparison.Ordinal))
            {
                return ("commandList.centred", key.Substring(0, key.Length - "Centered".Length));
            }
            return ("commandList", key);
        }

        /// <summary>
        /// Turns the stored travels list into the old "name`map`cell`pad|..." text that Fast Travels and the bridge's
        /// LoadTravelTriggers read.
        /// </summary>
        public static string TravelsToText(JToken token)
        {
            if (token is JArray travels)
            {
                return string.Join("|", travels.OfType<JObject>().Select(travel => string.Join("`", TravelFields.Select(field => (string)travel[field] ?? ""))));
            }
            return token?.Type == JTokenType.String ? (string)token : null;
        }

        public static JArray TravelsFromText(string text)
        {
            JArray travels = new JArray();
            if (string.IsNullOrEmpty(text))
            {
                return travels;
            }
            foreach (string entry in text.Split('|'))
            {
                string[] parts = entry.Split('`');
                JObject travel = new JObject();
                for (int i = 0; i < TravelFields.Length; i++)
                {
                    travel[TravelFields[i]] = i < parts.Length ? parts[i] : "";
                }
                travels.Add(travel);
            }
            return travels;
        }

        #endregion
    }
}
