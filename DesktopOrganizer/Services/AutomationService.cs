using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Threading;
using DesktopOrganizer.Models;

namespace DesktopOrganizer.Services
{
    public class AutomationService
    {
        private List<AutomationRule> _rules;
        private DispatcherTimer _timer;
        private Action<string> _onProfileSwitchRequested;
        private string _lastDetectedProfileId;
        
        // Native Methods for Wallpaper
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SystemParametersInfo(uint action, uint uParam, string vParam, uint winIni);
        
        private const uint SPI_SETDESKWALLPAPER = 0x0014;
        private const uint SPIF_UPDATEINIFILE = 0x01;
        private const uint SPIF_SENDWININICHANGE = 0x02;

        public AutomationService(Action<string> onProfileSwitchRequested)
        {
            _onProfileSwitchRequested = onProfileSwitchRequested;
            _rules = new List<AutomationRule>();
            
            // Hardcoded Rules (Mock) - User would edit this in UI later
            // _rules.Add(new AutomationRule { ProcessName = "steam", TargetProfileId = "gaming" });
            // _rules.Add(new AutomationRule { ProcessName = "code", TargetProfileId = "work" });
            
            // Start Polling
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        public void AddRule(AutomationRule rule)
        {
            _rules.Add(rule);
        }
        
        public List<AutomationRule> GetRules()
        {
            return _rules;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_rules.Count == 0) return;

            // Simple check: Is any monitored process running?
            // "Priority" logic: First matching rule wins.
            foreach (var rule in _rules)
            {
                if (!rule.IsEnabled) continue;
                if (string.IsNullOrEmpty(rule.ProcessName)) continue;

                var targetProcess = rule.ProcessName.ToLower().Replace(".exe", "").Trim();
                
                // Check if any running process matches the rule
                var processes = Process.GetProcesses();
                bool found = processes.Any(p => p.ProcessName.ToLower() == targetProcess);
                
                if (found)
                {
                    // Found a match!
                    if (_lastDetectedProfileId != rule.TargetProfileId)
                    {
                        _lastDetectedProfileId = rule.TargetProfileId;
                        _onProfileSwitchRequested?.Invoke(rule.TargetProfileId);
                    }
                    return; // Stop checking lower priority rules
                }
            }
        }

        public void SetWallpaper(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, path, SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
        }
    }
}
