using System.Diagnostics;
using System.Net.Http;
using System.Windows;
using DemoApp.Validation;

namespace DemoApp;

// TAIND-17 (BLOCKED): Planned centralized error strategy — shared helpers for HTTP vs validation vs unexpected exceptions,
// aligned with backend ErrorResponse once defined. STATUS: blocked by same architectural dependencies as API/web; no behavior change in this file yet.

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

    // TAIND-15 WIP: validation stays in code-behind; see SignInValidation.cs for rules and TODOs (MVVM / centralization).
    private void SignIn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var user = UsernameBox.Text?.Trim() ?? string.Empty;
            var pass = PasswordBox.Password ?? string.Empty;

            if (!SignInValidation.TryValidate(user, pass, out var error))
            {
                MessageBox.Show(
                    error,
                    "Validation — TAIND-15 (WIP)",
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
        catch (Exception ex)
        {
            // TAIND-17 (BLOCKED): Align unexpected-error UX with centralized desktop error policy when defined.
            Debug.WriteLine($"[TAIND-15] Sign-in validation unexpected error: {ex}");
            Console.WriteLine($"[TAIND-15] Sign-in validation unexpected error: {ex}");

            MessageBox.Show(
                "An unexpected error occurred while validating input. Details were written to the Debug/console output.",
                "TAIND-15 — validation error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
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
            // TAIND-17 (BLOCKED): Route through shared error presenter / parse API error body when standardized.
            MessageBox.Show(
                $"Could not reach the API at {Http.BaseAddress}api/health.\n\n{ex.Message}",
                "Health check failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
