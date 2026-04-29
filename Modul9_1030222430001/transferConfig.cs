using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.Json;

namespace Modul9_1030222430001
{
    public class transferConfig
    {
        public double threshold { get; set; }
        public double low_fee { get; set; }
        public double high_fee { get; set; }

        public const string path = "bank_tranfer_config.json";

        public transferConfig()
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
            string transferConfig = File.ReadAllText(path);
            transferConfig transfer = JsonSerializer.Deserialize<transferConfig>(transferConfig);
            this.threshold = transfer.threshold;
            this.low_fee = transfer.low_fee;
            this.high_fee = transfer.high_fee;
        }

        public void ubahBahasa()
        {
            if (BankTransferConfig.lang == "eng")
            {
                Console.Write("Transfer Fee = ");
                Console.Write("Amount = ");
                Console.Write("Select Transfer Method = ");
            }
            else
            {
                Console.Write("Biaya Transfer = ");
                Console.Write("Total Biaya = ");
                Console.Write("Pilih Metode Transfer = ");
            }

        }

        private void writeConfig()
        {
            string transferConfig = JsonSerializer.Serialize(this);
            File.WriteAllText(path, transferConfig);
        }

        public void setDefault()
        {
            threshold = 25000000;
            low_fee = 6500;
            high_fee = 15000;
        }
    }
}
