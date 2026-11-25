using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.IO;

namespace Grimoire.Utils
{
    /// <summary>
    /// Data the app keeps between runs, one file per kind in the Cache folder beside the app: Cache\servers.json for
    /// the server list (<see cref="Tools.ServerDirectory"/>), and later others such as quests. Every file has the same
    /// shape, <c>{ "savedAt": UTC time, "source": where the data came from, "data": the data }</c>, and is written
    /// through a temporary file, so a crash never leaves half a file.
    /// </summary>
    public static class Cache
    {
        #region Fields

        public const string FolderName = "Cache";

        #endregion

        #region Properties

        public static string Folder
        {
            get
            {
                return Path.Combine(AppConfig.Folder, FolderName);
            }
        }

        #endregion

        #region Methods

        public static string PathOf(string name)
        {
            return Path.Combine(Folder, name + ".json");
        }

        /// <summary>
        /// Saves <paramref name="data"/> as Cache\<paramref name="name"/>.json.
        /// </summary>
        public static void Write(string name, string source, JToken data)
        {
            Directory.CreateDirectory(Folder);
            JObject file = new JObject
            {
                ["savedAt"] = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                ["source"] = source,
                ["data"] = data
            };
            JsonFile.Write(PathOf(name), file);
        }

        /// <summary>
        /// Reads Cache\<paramref name="name"/>.json. Returns false when there's no such file; a file that can't be read
        /// is logged and also gives false, so a broken cache only means starting without it.
        /// </summary>
        public static bool TryRead(string name, out JToken data, out DateTime savedAt)
        {
            data = null;
            savedAt = DateTime.MinValue;
            string path = PathOf(name);
            if (!File.Exists(path))
            {
                return false;
            }
            try
            {
                JObject file = JObject.Parse(File.ReadAllText(path));
                data = file["data"];
                savedAt = file.Value<DateTime?>("savedAt")?.ToUniversalTime() ?? DateTime.MinValue;
                return data != null && data.Type != JTokenType.Null;
            }
            catch (Exception ex)
            {
                ErrorReporter.Log($"reading the {name} cache", ex);
                return false;
            }
        }

        #endregion
    }
}
