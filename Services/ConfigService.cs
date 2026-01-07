using System.IO;
using System.Text.Json;
using LiteFences.Models;

namespace LiteFences.Services
{
    public static class ConfigService
    {
        private static string ConfigPath
        {
            get
            {
                // Store config in AppData so it works from any location
                string appDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Neatarea"
                );
                
                // Create folder if it doesn't exist
                if (!Directory.Exists(appDataFolder))
                {
                    Directory.CreateDirectory(appDataFolder);
                }
                
                return Path.Combine(appDataFolder, "fences.json");
            }
        }

        public static List<FenceConfig> LoadConfig()
        {
            if (File.Exists(ConfigPath))
            {
                try
                {
                    string json = File.ReadAllText(ConfigPath);
                    // Handle migration: if it's a single object, wrap it in a list, otherwise deserialize list
                    try 
                    {
                        var single = JsonSerializer.Deserialize<FenceConfig>(json);
                        if(single != null && !string.IsNullOrEmpty(single.DirectoryPath))
                            return new List<FenceConfig> { single };
                    }
                    catch {} // Not a single object, try list

                    return JsonSerializer.Deserialize<List<FenceConfig>>(json) ?? new List<FenceConfig>();
                }
                catch { }
            }
            return new List<FenceConfig>(); // Default empty
        }

        public static void SaveConfig(List<FenceConfig> configs)
        {
            try
            {
                string json = JsonSerializer.Serialize(configs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch { }
        }
    }
}
