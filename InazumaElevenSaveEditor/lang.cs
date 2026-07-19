using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace InazumaElevenSaveEditor
{
    public static class Lang
    {
        public static string Current = "en";

        public static Dictionary<string, string> UI = new Dictionary<string, string>();

        public static void Load()
        {
            UI.Clear();

            string path = $@"..\..\Languages\es\UI.json";

            if (!File.Exists(path))
            {
                System.Windows.Forms.MessageBox.Show("No se encontró el archivo: " + System.IO.Path.GetFullPath(path));
                return;
            }

            string json = File.ReadAllText(path);
            UI = JsonConvert.DeserializeObject<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();

            System.Windows.Forms.MessageBox.Show("Cargadas " + UI.Count + " traducciones para: " + Current);
        }

        public static string Get(string key, string englishText)
        {
            if (Current == "en")
                return englishText;

            if (UI.TryGetValue(key, out string value))
            {
                return value;
            }

            return englishText;
        }
    }
}