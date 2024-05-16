using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace inventory.services
{
    public class AppSettings
    {
        public DatabaseConfiguration DatabaseConfiguration { get; set; } = new DatabaseConfiguration();



        public bool Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("D:\\inventory_mgt\\inventory_services\\AppSettings.json", json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static AppSettings Settings()
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText("D:\\inventory_mgt\\inventory_services\\AppSettings.json"))??new AppSettings();
        }
    }
}
