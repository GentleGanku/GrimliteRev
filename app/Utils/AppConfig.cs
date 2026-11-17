using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Grimoire.Utils
{
    /// <summary>
    /// The app's one configuration file, config.json beside Grimoire.exe. It holds named sections (settings, options,
    /// fastTravels, botManager, commandList, appearance, keyboardShortcuts). The defaults are built into the exe
    /// (Defaults\config.json); a file without some keys gets them from there, so new versions can add keys. When
    /// config.json doesn't exist yet, the values of the older BotClientConfig.cfg, config.cfg and hotkeys.json are
    /// imported once; those files are left in place.
    /// </summary>
    public static class AppConfig
    {
        #region Fields

        public const string FileName = "config.json";

        private static readonly object _sync = new object();
        private static JObject _defaults;
        private static JObject _root;

        #endregion

        #region Properties

        /// <summary>
        /// The folder config.json and the older files are in. Set before the first read to use another one.
        /// </summary>
        public static string Folder
        {
            get;
            set;
        } = Application.StartupPath;

        public static string FilePath
        {
            get
            {
                return Path.Combine(Folder, FileName);
            }
        }

        /// <summary>
        /// Writes camelCase names and enums by name (a keyboard shortcut's key reads as "F2, Control"). Reading ignores
        /// case and still takes the numbers older files hold.
        /// </summary>
        public static JsonSerializer Serializer
        {
            get;
        } = JsonSerializer.Create(new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Converters = { new StringEnumConverter() }
        });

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
        /// Returns a section's object, creating it when the file has none. A dotted name ("commandList.colours")
        /// reaches an object inside a section.
        /// </summary>
        public static JObject Section(string name)
        {
            lock (_sync)
            {
                JObject current = Root;
                foreach (string part in name.Split('.'))
                {
                    current = Child(current, part);
                }
                return current;
            }
        }

        public static JToken Get(string section, string key)
        {
            lock (_sync)
            {
                return Section(section)[key];
            }
        }

        /// <summary>
        /// Stores a value and saves the file. A string is converted to the type the default for that key has (a
        /// checkbox's "True" becomes true, "60" becomes 60), so the file keeps readable JSON types. A key with no
        /// default only turns "True" and "False" into booleans; other text stays text, so a colour such as "12345678"
        /// is never read as a number.
        /// </summary>
        public static void Set(string section, string key, object value)
        {
            lock (_sync)
            {
                Put(section, key, value);
                Save();
            }
        }

        /// <summary>
        /// Stores a value like <see cref="Set"/> without saving, for writing many values at once.
        /// </summary>
        public static void Put(string section, string key, object value)
        {
            lock (_sync)
            {
                Section(section)[key] = value is JToken token ? token : ToToken(value, DefaultOf(section, key));
            }
        }

        /// <summary>
        /// Reads a top-level entry that isn't a section object, such as the keyboardShortcuts list.
        /// </summary>
        public static JToken GetEntry(string name)
        {
            lock (_sync)
            {
                return Root[name]?.DeepClone();
            }
        }

        /// <summary>
        /// Replaces a top-level entry and saves the file.
        /// </summary>
        public static void SetEntry(string name, JToken value)
        {
            lock (_sync)
            {
                PutEntry(name, value);
                Save();
            }
        }

        public static void PutEntry(string name, JToken value)
        {
            lock (_sync)
            {
                Root[name] = value;
            }
        }

        /// <summary>
        /// Writes the file through a temporary one that then replaces it, so a crash mid-write never leaves a broken
        /// config.json.
        /// </summary>
        public static void Save()
        {
            lock (_sync)
            {
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, Root.ToString(Formatting.Indented));
                if (File.Exists(FilePath))
                {
                    File.Replace(temp, FilePath, null);
                }
                else
                {
                    File.Move(temp, FilePath);
                }
            }
        }

        /// <summary>
        /// Reads <c>key=value</c> lines. Only the first <c>=</c> separates, so values may contain <c>=</c> (Base64, URLs);
        /// lines without a key are skipped, and a repeated key keeps its last value.
        /// </summary>
        public static Dictionary<string, string> ParseLegacy(IEnumerable<string> lines)
        {
            var contents = new Dictionary<string, string>();
            foreach (string line in lines)
            {
                int separator = line.IndexOf('=');
                if (separator > 0)
                {
                    contents[line.Substring(0, separator)] = line.Substring(separator + 1);
                }
            }
            return contents;
        }

        /// <summary>
        /// Loads config.json, or builds it from the defaults and the older files. A file that can't be read is kept
        /// as config.json.broken and the defaults are used, so a bad edit never stops the app from starting. The error
        /// is logged only once the values are in place, because the Log window reads its font from here.
        /// </summary>
        private static void Load()
        {
            lock (_sync)
            {
                _defaults = ReadDefaults();
                JObject root = null;
                Exception readError = null;
                bool exists = File.Exists(FilePath);
                if (exists)
                {
                    try
                    {
                        root = JObject.Parse(File.ReadAllText(FilePath));
                    }
                    catch (Exception ex)
                    {
                        readError = ex;
                        File.Copy(FilePath, FilePath + ".broken", true);
                    }
                }
                _root = root ?? new JObject();
                FillMissing(_root, _defaults);
                if (!exists)
                {
                    LegacyConfigImport.Run();
                }
                Save();
                if (readError != null)
                {
                    ErrorReporter.Log("reading config.json; it was kept as config.json.broken and the defaults are used", readError);
                }
            }
        }

        private static JObject ReadDefaults()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Grimoire.Defaults.config.json"))
            using (StreamReader reader = new StreamReader(stream))
            {
                return JObject.Parse(reader.ReadToEnd());
            }
        }

        private static void FillMissing(JObject target, JObject defaults)
        {
            foreach (JProperty property in defaults.Properties())
            {
                JToken existing = target[property.Name];
                if (existing == null || existing.Type == JTokenType.Null)
                {
                    target[property.Name] = property.Value.DeepClone();
                }
                else if (existing is JObject existingObject && property.Value is JObject defaultObject)
                {
                    FillMissing(existingObject, defaultObject);
                }
            }
        }

        private static JObject Child(JObject parent, string name)
        {
            if (!(parent[name] is JObject child))
            {
                child = new JObject();
                parent[name] = child;
            }
            return child;
        }

        private static JToken DefaultOf(string section, string key)
        {
            JToken current = _defaults;
            foreach (string part in section.Split('.').Concat(new[] { key }))
            {
                current = (current as JObject)?[part];
            }
            return current;
        }

        private static JToken ToToken(object value, JToken defaultValue)
        {
            if (value == null)
            {
                return JValue.CreateNull();
            }
            if (!(value is string text))
            {
                return JToken.FromObject(value, Serializer);
            }
            switch (defaultValue?.Type)
            {
                case JTokenType.Boolean:
                    return bool.TryParse(text, out bool flag) ? new JValue(flag) : new JValue(text);
                case JTokenType.Integer:
                    return long.TryParse(text, out long number) ? new JValue(number) : new JValue(text);
                case JTokenType.Float:
                    return double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double real) ? new JValue(real) : new JValue(text);
                case null:
                    return bool.TryParse(text, out bool unknownFlag) ? new JValue(unknownFlag) : new JValue(text);
                default:
                    return new JValue(text);
            }
        }

        #endregion
    }
}
