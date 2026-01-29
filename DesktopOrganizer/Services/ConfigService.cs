using DesktopOrganizer.Models;
using System;
using System.IO;
using System.Text.Json;

namespace DesktopOrganizer.Services
{
    public class ConfigService
    {
        private readonly string _configPath;
        private AppConfig _config;

        public AppConfig Config => _config;

        public ConfigService()
        {
            var appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DesktopOrganizer"
            );
            Directory.CreateDirectory(appData);
            _configPath = Path.Combine(appData, "config.json");
            
            _config = Load();
        }

        private AppConfig Load()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
                }
            }
            catch
            {
                // Corrupted config, start fresh
            }
            return new AppConfig();
        }

        public void Save()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_config, options);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save config: {ex.Message}");
            }
        }

        public void MarkFirstRunComplete()
        {
            _config.IsFirstRun = false;
            Save();
        }
    }
}
