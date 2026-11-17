using Grimoire.Tools;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;

namespace Grimoire.Utils
{
    /// <summary>
    /// Copies the values of the files config.json replaced: BotClientConfig.cfg (settings, options, fast travels),
    /// config.cfg (command colours, fonts, bots folder) and hotkeys.json (keyboard shortcuts). It runs once, when
    /// config.json is first created. The old files are only read, never changed or deleted, so an older build
    /// beside this one keeps working.
    /// </summary>
    public static class LegacyConfigImport
    {
        #region Fields

        public const string ClientFile = "BotClientConfig.cfg";
        public const string DisplayFile = "config.cfg";
        public const string HotkeysFile = "hotkeys.json";
        public const string ShortcutsEntry = "keyboardShortcuts";

        #endregion

        #region Methods

        public static void Run()
        {
            Run(AppConfig.Folder);
        }

        /// <summary>
        /// Imports from the given folder. Each file is imported on its own, so one unreadable file doesn't stop the
        /// others; its values keep their defaults and the error goes to the Log window's Debug tab.
        /// </summary>
        public static void Run(string folder)
        {
            Import(Path.Combine(folder, ClientFile), path =>
            {
                foreach (KeyValuePair<string, string> pair in ReadPairs(path))
                {
                    var place = ConfigKeyMap.Client(pair.Key);
                    AppConfig.Put(place.Section, place.Key, pair.Key == ConfigKeyMap.TravelsKey ? ConfigKeyMap.TravelsFromText(pair.Value) : (object)pair.Value);
                }
            });
            Import(Path.Combine(folder, DisplayFile), path =>
            {
                foreach (KeyValuePair<string, string> pair in ReadPairs(path))
                {
                    var place = ConfigKeyMap.Display(pair.Key);
                    AppConfig.Put(place.Section, place.Key, pair.Value);
                }
            });
            Import(Path.Combine(folder, HotkeysFile), path =>
            {
                JToken shortcuts = JToken.Parse(File.ReadAllText(path));
                if (shortcuts is JArray array)
                {
                    Hotkey[] hotkeys = array.ToObject<Hotkey[]>(AppConfig.Serializer);
                    AppConfig.PutEntry(ShortcutsEntry, JArray.FromObject(hotkeys, AppConfig.Serializer));
                }
            });
        }

        private static void Import(string path, Action<string> import)
        {
            if (!File.Exists(path))
            {
                return;
            }
            try
            {
                import(path);
            }
            catch (Exception ex)
            {
                ErrorReporter.Log($"importing {Path.GetFileName(path)} into config.json", ex);
            }
        }

        private static Dictionary<string, string> ReadPairs(string path)
        {
            return AppConfig.ParseLegacy(File.ReadLines(path));
        }

        #endregion
    }
}
