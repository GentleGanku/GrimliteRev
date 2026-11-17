using Grimoire.Tools;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;

namespace Grimoire.Utils
{
    /// <summary>
    /// The keyboard shortcuts, kept in shortcuts.json beside config.json. When shortcuts.json doesn't exist yet, the
    /// older hotkeys.json is imported once and left in place. Keys are written by name ("F2, Control").
    /// </summary>
    public static class ShortcutStore
    {
        #region Fields

        public const string FileName = "shortcuts.json";
        public const string LegacyFileName = "hotkeys.json";

        #endregion

        #region Properties

        public static string FilePath
        {
            get
            {
                return Path.Combine(AppConfig.Folder, FileName);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns the saved shortcuts. One that can't be read is skipped, and an unreadable file is kept as
        /// shortcuts.json.broken, so the rest still load.
        /// </summary>
        public static Hotkey[] Load()
        {
            string path = File.Exists(FilePath) ? FilePath : Path.Combine(AppConfig.Folder, LegacyFileName);
            if (!File.Exists(path))
            {
                return new Hotkey[0];
            }
            JArray stored;
            try
            {
                stored = JToken.Parse(File.ReadAllText(path)) as JArray;
            }
            catch (Exception ex)
            {
                ErrorReporter.Log($"reading {Path.GetFileName(path)}", ex);
                if (path == FilePath)
                {
                    File.Copy(FilePath, FilePath + ".broken", true);
                }
                return new Hotkey[0];
            }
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
            if (path != FilePath)
            {
                Save(shortcuts);
            }
            return shortcuts.ToArray();
        }

        public static void Save(IEnumerable<Hotkey> shortcuts)
        {
            JsonFile.Write(FilePath, JArray.FromObject(shortcuts, AppConfig.Serializer));
        }

        #endregion
    }
}
