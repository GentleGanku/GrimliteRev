using Grimoire.Utils;

namespace Grimoire.Botting
{
    /// <summary>
    /// The command list's colours and row height, the fonts and the bots folder, read and written under their
    /// old key names (see <see cref="ConfigKeyMap.Display"/>). The values live in config.json.
    /// </summary>
    public class Config
    {
        #region Properties

        public static Config Instance
        {
            get;
            set;
        } = new Config();

        #endregion

        #region Methods

        public string Get(string key)
        {
            var place = ConfigKeyMap.Display(key);
            return ConfigValue.ToText(key, AppConfig.Get(place.Section, place.Key));
        }

        public void Set(string key, string value)
        {
            var place = ConfigKeyMap.Display(key);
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
