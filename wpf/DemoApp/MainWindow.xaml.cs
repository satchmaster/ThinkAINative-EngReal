using System.Windows;

namespace DemoApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void SignIn_Click(object sender, RoutedEventArgs e)
    {
        var user = UsernameBox.Text?.Trim() ?? string.Empty;
        var pass = PasswordBox.Password?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            MessageBox.Show(
                "Username and password cannot be empty.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show(
            $"Demo: would sign in as {user}.",
            "Think AI Native Demo",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
