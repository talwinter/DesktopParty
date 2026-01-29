using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DesktopOrganizer.Models;

namespace DesktopOrganizer.Services
{
    public class SmartSortService
    {
        private readonly ConfigService _configService;
        private string _desktopPath;

        public SmartSortService(ConfigService configService)
        {
            _configService = configService;
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        public void SortFiles()
        {
            // Only process Smart Hubs (Portal Fences with Rules)
            var smartHubs = _configService.Config.Fences
                .Where(f => f.IsPortal && f.IsSmartHub && f.FileRules.Count > 0 && !string.IsNullOrEmpty(f.PortalPath))
                .ToList();

            if (smartHubs.Count == 0) return;

            // Get all files on Desktop
            var files = Directory.GetFiles(_desktopPath);

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);
                var extension = Path.GetExtension(file).ToLower();

                // Find a matching hub
                // Priority: First hub that matches wins
                foreach (var hub in smartHubs)
                {
                    if (MatchesRule(fileName, extension, hub.FileRules))
                    {
                        MoveFile(file, hub.PortalPath);
                        break; // Moved, stop checking other hubs
                    }
                }
            }
        }

        private bool MatchesRule(string fileName, string extension, IEnumerable<string> rules)
        {
            foreach (var rule in rules)
            {
                var cleanRule = rule.Trim().ToLower();
                
                // Extension match: *.jpg or .jpg
                if (cleanRule.StartsWith("*") && cleanRule.EndsWith(extension))
                    return true;
                
                if (cleanRule == extension) 
                    return true;
                
                // Keyword match (if not an extension)
                // e.g. "invoice" matches "My_Invoice_2023.pdf"
                if (!cleanRule.StartsWith(".") && !cleanRule.Contains("*") && fileName.ToLower().Contains(cleanRule))
                    return true;
                    
                // TODO: Regex support if needed
            }
            return false;
        }

        private void MoveFile(string sourcePath, string targetFolder)
        {
            try
            {
                var fileName = Path.GetFileName(sourcePath);
                var targetPath = Path.Combine(targetFolder, fileName);

                // Handle duplicates: Rename if exists
                if (File.Exists(targetPath))
                {
                    var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    var ext = Path.GetExtension(fileName);
                    targetPath = Path.Combine(targetFolder, $"{nameWithoutExt}_{DateTime.Now.Ticks}{ext}");
                }

                File.Move(sourcePath, targetPath);
            }
            catch (Exception ex)
            {
                // Log or ignore file lock errors
                System.Diagnostics.Debug.WriteLine($"Failed to move {sourcePath}: {ex.Message}");
            }
        }
    }
}
