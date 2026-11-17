using Grimoire.Tools;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;

namespace Grimoire.Utils
{
    /// <summary>
    /// The keyboard shortcuts and Fast Travels' hotkeys switch, kept in shortcuts.json beside config.json:
    /// <c>{ "fastTravelHotkeys": false, "keyboardShortcuts": [ ... ] }</c>, with each shortcut's key written by name
    /// ("F2, Control"). When shortcuts.json doesn't exist yet, the older hotkeys.json (the shortcuts) and
    /// BotClientConfig.cfg's customTravelHotkeys (the switch) are imported once and left in place.
    /// </summary>
    public static class ShortcutStore
    {
        #region Fields

        public const string FileName = "shortcuts.json";
        public const string LegacyFileName = "hotkeys.json";

        private const string FastTravelKey = "fastTravelHotkeys";
        private const string ShortcutsKey = "keyboardShortcuts";
        private const string LegacyFastTravelKey = "customTravelHotkeys";

        private static readonly object _sync = new object();
        private static JObject _root;

        #endregion

        #region Properties

        public static string FilePath
        {
            get
            {
                return Path.Combine(AppConfig.Folder, FileName);
            }
        }

        /// <summary>
        /// Whether Fast Travels' Shift + arrow hotkeys are on. Setting it saves the file.
        /// </summary>
        public static bool FastTravelHotkeys
        {
            get
            {
                lock (_sync)
                {
                    return Root[FastTravelKey]?.Type == JTokenType.Boolean && (bool)Root[FastTravelKey];
                }
            }
            set
            {
                lock (_sync)
                {
                    Root[FastTravelKey] = value;
                    Save();
                }
            }
        }

        private static JObject Root
        {
            get
            {
                if (_root == null)
                {
                    Load();
                }
                return _root;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns the saved keyboard shortcuts. One that can't be read is skipped, so the rest still load.
        /// </summary>
        public static Hotkey[] LoadShortcuts()
        {
            JArray stored;
            lock (_sync)
            {
                stored = (Root[ShortcutsKey] as JArray)?.DeepClone() as JArray;
            }
            return Parse(stored).ToArray();
        }

        public static void SaveShortcuts(IEnumerable<Hotkey> shortcuts)
        {
            lock (_sync)
            {
                Root[ShortcutsKey] = JArray.FromObject(shortcuts, AppConfig.Serializer);
                Save();
            }
        }

        private static List<Hotkey> Parse(JArray stored)
        {
            List<Hotkey> shortcuts = new List<Hotkey>();
            foreach (JToken item in stored ?? new JArray())
            {
                try
                {
                    shortcuts.Add(item.ToObject<Hotkey>(AppConfig.Serializer));
                }
                catch (Exception ex)
                {
                    ErrorReporter.Log("reading a keyboard shortcut", ex);
                }
            }
            return shortcuts;
        }

        private static void Save()
        {
            JsonFile.Write(FilePath, Root);
        }

        /// <summary>
        /// Reads shortcuts.json, or builds it from the older files. A file holding only the list (as the first
        /// shortcuts.json did) is wrapped into the current form. A file that can't be read is kept as
        /// shortcuts.json.broken and starts empty; the error is logged once the store is in place.
        /// </summary>
        private static void Load()
        {
            lock (_sync)
            {
                Exception readError = null;
                JToken stored = null;
                if (File.Exists(FilePath))
                {
                    try
                    {
                        stored = JToken.Parse(File.ReadAllText(FilePath));
                    }
                    catch (Exception ex)
                    {
                        readError = ex;
                        File.Copy(FilePath, FilePath + ".broken", true);
                    }
                    _root = stored as JObject ?? new JObject { [ShortcutsKey] = stored as JArray ?? new JArray() };
                }
                else
                {
                    _root = ImportLegacy();
                }
                JObject ordered = new JObject
                {
                    [FastTravelKey] = _root[FastTravelKey]?.Type == JTokenType.Boolean ? _root[FastTravelKey] : false,
                    [ShortcutsKey] = _root[ShortcutsKey] as JArray ?? new JArray()
                };
                foreach (JProperty other in _root.Properties())
                {
                    if (ordered[other.Name] == null)
                    {
                        ordered[other.Name] = other.Value;
                    }
                }
                _root = ordered;
                Save();
                if (readError != null)
                {
                    ErrorReporter.Log("reading shortcuts.json; it was kept as shortcuts.json.broken", readError);
                }
            }
        }

        private static JObject ImportLegacy()
        {
            JObject root = new JObject();
            string legacyShortcuts = Path.Combine(AppConfig.Folder, LegacyFileName);
            if (File.Exists(legacyShortcuts))
            {
                try
                {
                    List<Hotkey> shortcuts = Parse(JToken.Parse(File.ReadAllText(legacyShortcuts)) as JArray);
                    root[ShortcutsKey] = JArray.FromObject(shortcuts, AppConfig.Serializer);
                }
                catch (Exception ex)
                {
                    ErrorReporter.Log($"importing {LegacyFileName} into {FileName}", ex);
                }
            }
            string legacyClient = Path.Combine(AppConfig.Folder, LegacyConfigImport.ClientFile);
            if (File.Exists(legacyClient))
            {
                try
                {
                    AppConfig.ParseLegacy(File.ReadLines(legacyClient)).TryGetValue(LegacyFastTravelKey, out string value);
                    root[FastTravelKey] = bool.TryParse(value, out bool on) && on;
                }
                catch (Exception ex)
                {
                    ErrorReporter.Log($"importing {LegacyConfigImport.ClientFile}'s {LegacyFastTravelKey} into {FileName}", ex);
                }
            }
            return root;
        }

        #endregion
    }
}
