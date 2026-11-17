using Newtonsoft.Json.Linq;
using System.Linq;

namespace Grimoire.Utils
{
    /// <summary>
    /// Fast Travels' saved travels, stored in config.json as a list of { name, map, cell, pad }. Fast Travels and the
    /// bridge's LoadTravelTriggers still take them as "name`map`cell`pad|..." text, so this converts both ways.
    /// </summary>
    public static class FastTravelList
    {
        #region Fields

        public const string Section = "fastTravels";
        public const string Key = "travels";

        private static readonly string[] Fields = { "name", "map", "cell", "pad" };

        #endregion

        #region Methods

        public static string Read()
        {
            return ToText(AppConfig.Get(Section, Key));
        }

        public static void Write(string text)
        {
            AppConfig.Set(Section, Key, FromText(text));
        }

        public static string ToText(JToken token)
        {
            if (token is JArray travels)
            {
                return string.Join("|", travels.OfType<JObject>().Select(travel => string.Join("`", Fields.Select(field => (string)travel[field] ?? ""))));
            }
            return token?.Type == JTokenType.String ? (string)token : null;
        }

        public static JArray FromText(string text)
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
                for (int i = 0; i < Fields.Length; i++)
                {
                    travel[Fields[i]] = i < parts.Length ? parts[i] : "";
                }
                travels.Add(travel);
            }
            return travels;
        }

        #endregion
    }
}
