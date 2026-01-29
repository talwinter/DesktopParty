using DesktopOrganizer.Core;
using DesktopOrganizer.Models;
using DesktopOrganizer.Services;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace DesktopOrganizer.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly FileService _fileService;
        private string _quickNote = string.Empty;
        private bool _isFocusMode;
        private readonly string _notesPath;

        public ObservableCollection<DesktopItem> Items { get; set; }

        public string QuickNote
        {
            get => _quickNote;
            set
            {
                if (SetProperty(ref _quickNote, value))
                {
                    SaveNotes();
                }
            }
        }

        public bool IsFocusMode
        {
            get => _isFocusMode;
            set => SetProperty(ref _isFocusMode, value);
        }

        public ICommand ToggleFocusCommand { get; }
        public ICommand QuitCommand { get; }

        public MainViewModel()
        {
            _fileService = new FileService();
            Items = new ObservableCollection<DesktopItem>();
            
            // Setup Notes Path
            var appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopOrganizer");
            Directory.CreateDirectory(appData);
            _notesPath = Path.Combine(appData, "notes.txt");
            LoadNotes();

            ToggleFocusCommand = new RelayCommand(_ => IsFocusMode = !IsFocusMode);
            QuitCommand = new RelayCommand(_ => System.Windows.Application.Current.Shutdown());

            _fileService.LibraryUpdated += (s, e) => LoadItems();
            
            LoadItems();
        }

        private void LoadNotes()
        {
            if (File.Exists(_notesPath))
            {
                QuickNote = File.ReadAllText(_notesPath);
            }
        }

        private void SaveNotes()
        {
            try { File.WriteAllText(_notesPath, QuickNote); } catch { }
        }

        private void LoadItems()
        {
            // Marshal to UI thread
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                Items.Clear();
                var files = _fileService.GetDesktopItems();
                foreach (var item in files)
                {
                    Items.Add(item);
                }
            });
        }
        
        // Helper for property setter
        protected bool SetProperty<T>(ref T field, T value, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            if (System.Collections.Generic.EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
