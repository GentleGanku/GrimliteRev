using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Globalization;

namespace Grimoire.Utils
{
    /// <summary>
    /// Converts between config.json's typed values and the text the older key=value API passes around.
    /// </summary>
    public static class ConfigValue
    {
        #region Methods

        /// <summary>
        /// Returns a stored value as text: booleans as "True"/"False" (what bool.Parse and the old files used), numbers
        /// in the invariant culture, and the travels list in its old "name`map`cell`pad|..." form.
        /// </summary>
        public static string ToText(string key, JToken token)
        {
            if (key == ConfigKeyMap.TravelsKey)
            {
                return ConfigKeyMap.TravelsToText(token);
            }
            switch (token?.Type)
            {
                case null:
                case JTokenType.Null:
                case JTokenType.Undefined:
                    return null;
                case JTokenType.Object:
                case JTokenType.Array:
                    return token.ToString(Formatting.None);
                default:
                    return System.Convert.ToString(((JValue)token).Value, CultureInfo.InvariantCulture);
            }
        }

        public static object FromText(string key, string value)
        {
            return key == ConfigKeyMap.TravelsKey ? ConfigKeyMap.TravelsFromText(value) : (object)value;
        }

        /// <summary>
        /// The old GetValue rules: a missing int is -1, a missing or unreadable bool is false, a missing string is null.
        /// </summary>
        public static T Convert<T>(string text)
        {
            object value = text;
            if (typeof(T) == typeof(int))
            {
                value = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : -1;
            }
            else if (typeof(T) == typeof(bool))
            {
                value = bool.TryParse(text, out bool flag) && flag;
            }
            return (T)value;
        }

        #endregion
    }
}
