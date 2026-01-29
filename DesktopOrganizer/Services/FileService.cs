using DesktopOrganizer.Models;
using DesktopOrganizer.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DesktopOrganizer.Services
{
    public class FileService
    {
        private string _desktopPath;
        private FileSystemWatcher? _watcher;

        public event EventHandler? LibraryUpdated;

        public FileService()
        {
            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            InitializeWatcher();
        }

        private void InitializeWatcher()
        {
            _watcher = new FileSystemWatcher(_desktopPath);
            _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.CreationTime;
            
            _watcher.Created += OnChanged;
            _watcher.Deleted += OnChanged;
            _watcher.Renamed += OnChanged;

            _watcher.EnableRaisingEvents = true;
        }

        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            // Debounce or invoke on UI thread might be needed by consumer
            LibraryUpdated?.Invoke(this, EventArgs.Empty);
        }

        public List<DesktopItem> GetDesktopItems()
        {
            var items = new List<DesktopItem>();
            var info = new DirectoryInfo(_desktopPath);

            foreach (var file in info.GetFiles())
            {
                // Skip hidden files or system files if needed, strictly skipping desktop.ini
                if (file.Name.ToLower() == "desktop.ini") continue;

                items.Add(new DesktopItem
                {
                    Name = file.Name,
                    FilePath = file.FullName,
                    Type = file.Extension.ToLower() == ".lnk" ? ItemType.Shortcut : ItemType.File,
                    DateCreated = file.CreationTime,
                    Size = file.Length,
                    Extension = file.Extension,
                    Category = SmartSorter.GetCategory(file.Extension)
                });
            }

            foreach (var dir in info.GetDirectories())
            {
               items.Add(new DesktopItem
                {
                    Name = dir.Name,
                    FilePath = dir.FullName,
                    Type = ItemType.Folder,
                    DateCreated = dir.CreationTime,
                    Size = 0, // Directories don't have size directly
                    Extension = "",
                    Category = "Folders"
                }); 
            }



            // Manually add Recycle Bin
            items.Add(new DesktopItem
            {
                Name = "Recycle Bin",
                FilePath = "::{645FF040-5081-101B-9F08-00AA002F954E}",
                Type = ItemType.Folder,
                DateCreated = DateTime.Now,
                Size = 0,
                Extension = "",
                Category = "Folders"
            });

            return items;
        }
    }
}
