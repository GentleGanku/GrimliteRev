using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;

namespace Grimoire.Utils
{
    public static class JsonFile
    {
        #region Methods

        /// <summary>
        /// Writes indented JSON through a temporary file that then replaces the target, so a crash mid-write never
        /// leaves a half-written file.
        /// </summary>
        public static void Write(string path, JToken content)
        {
            string temp = path + ".tmp";
            File.WriteAllText(temp, content.ToString(Formatting.Indented));
            if (File.Exists(path))
            {
                File.Replace(temp, path, null);
            }
            else
            {
                File.Move(temp, path);
            }
        }

        #endregion
    }
}
