using System.Windows;

namespace DesktopOrganizer.Views
{
    public partial class InputDialog : Window
    {
        public string ResultText { get; private set; } = "";

        public InputDialog(string title, string prompt, string defaultText = "")
        {
            InitializeComponent();
            TitleBlock.Text = title;
            InputBox.Text = defaultText;
            InputBox.SelectAll();
            InputBox.Focus();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            ResultText = InputBox.Text;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
