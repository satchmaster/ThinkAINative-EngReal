using System.Net.Http;
using System.Windows;

namespace DemoApp;

public partial class MainWindow : Window
{
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("http://localhost:5000/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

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

    private async void HealthCheck_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var response = await Http.GetAsync("api/health");
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadAsStringAsync();
            MessageBox.Show(
                body,
                "API health",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not reach the API at {Http.BaseAddress}api/health.\n\n{ex.Message}",
                "Health check failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
