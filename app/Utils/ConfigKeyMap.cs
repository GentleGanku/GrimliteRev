using System;
using System.Collections.Generic;

namespace Grimoire.Utils
{
    /// <summary>
    /// Maps the keys of the older .cfg files to their place in config.json, for the one-time import.
    /// BotClientConfig.cfg held the client's settings, options and fast travels; config.cfg held the command list's
    /// colours, the fonts and the bots folder. A key with no entry goes to the file's fallback section under its own
    /// name, so values plugins kept there survive.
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
            { "customTravelHotkeys", (null, null) },
            { "customTravelTrigger", ("fastTravels", "chatTrigger") },
            { TravelsKey, (FastTravelList.Section, FastTravelList.Key) },
            { "exitCombatUponStop", ("botManager", "exitCombatUponStop") },
            { "anonymousRoom", (null, null) },
            { "anonymousUser", (null, null) },
            { "areaName", (null, null) },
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

        #endregion

        #region Methods

        /// <summary>
        /// Where a BotClientConfig.cfg key goes in config.json. Keys with no place here (a null section) are skipped:
        /// removed options, and Fast Travels' hotkeys switch, which <see cref="ShortcutStore"/> imports.
        /// </summary>
        public static (string Section, string Key) Client(string key)
        {
            return ClientKeys.TryGetValue(key, out var place) ? place : ("settings", key);
        }

        /// <summary>
        /// Where a config.cfg key goes: command colours ("VariableColor") and centring ("LabelCentered") go in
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

        #endregion
    }
}
