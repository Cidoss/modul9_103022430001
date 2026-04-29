using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;


namespace Modul9_1030222430001
{
    public class confirmConfig
    {
        public string en { get; set; }
        public string id { get; set; }

        public const string path = "bank_tranfer_config.json";

        public confirmConfig()
        {
            try
            {
                readConfig();
            }
            catch
            {
                setDefault();
                writeConfig();
            }
        }
        private void readConfig()
        {
            string jsonString = File.ReadAllText(path);
            transferConfig temp = JsonSerializer.Deserialize<transferConfig>(jsonString);
            this.en = temp.en;
            this.id = temp.id;
            
        }
    }
}
