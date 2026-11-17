using Grimoire.Utils;

namespace Grimoire.Botting
{
    /// <summary>
    /// The client's settings, Manipulation Options and fast travels, read and written under their old key names
    /// (see <see cref="ConfigKeyMap.Client"/>). The values live in config.json.
    /// </summary>
    public class BotClientConfig
    {
        #region Properties

        public static BotClientConfig Instance
        {
            get;
            set;
        } = new BotClientConfig();

        #endregion

        #region Methods

        public string Get(string key)
        {
            var place = ConfigKeyMap.Client(key);
            return ConfigValue.ToText(key, AppConfig.Get(place.Section, place.Key));
        }

        public void Set(string key, string value)
        {
            var place = ConfigKeyMap.Client(key);
            AppConfig.Put(place.Section, place.Key, ConfigValue.FromText(key, value));
        }

        public void Save()
        {
            AppConfig.Save();
        }

        public T GetValue<T>(string key)
        {
            return ConfigValue.Convert<T>(Get(key));
        }

        public void SetValue(string key, string value)
        {
            Set(key, value);
            Save();
        }

        #endregion
    }
}
