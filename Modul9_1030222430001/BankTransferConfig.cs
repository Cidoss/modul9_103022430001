using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Modul9_1030222430001
{
    public class BankTransferConfig
    {
        public string lang { get; set; }
        
        public double transfer {  get; set; }
        public string methods { get; set; }
        public string confirmation {  get; set; }

        private const string path = "bank_transfer_config.json";


    }

    





}
