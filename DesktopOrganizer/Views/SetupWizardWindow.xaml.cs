using System.Windows;

namespace DesktopOrganizer.Views
{
    public partial class SetupWizardWindow : Window
    {
        public bool AutoOrganize { get; private set; }
        public bool StartWithWindows { get; private set; }

        public SetupWizardWindow()
        {
            InitializeComponent();
        }

        private void AutoOrganize_Click(object sender, RoutedEventArgs e)
        {
            AutoOrganize = true;
            StartWithWindows = StartWithWindowsCheck.IsChecked ?? false;
            DialogResult = true;
            Close();
        }

        private void Manual_Click(object sender, RoutedEventArgs e)
        {
            AutoOrganize = false;
            StartWithWindows = StartWithWindowsCheck.IsChecked ?? false;
            DialogResult = true;
            Close();
        }
    }
}
