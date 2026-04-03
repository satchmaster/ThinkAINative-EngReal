namespace DemoApp.Validation;

/// <summary>
/// TAIND-15 — Advanced WPF data validation (WIP). Sign-in field rules; code-behind friendly.
/// </summary>
/// <remarks>
/// TODO: Centralized validation rules — move thresholds and messages to a shared module or
/// configuration when more forms need the same policies.
/// TODO: Refactor to MVVM — bind errors per field with INotifyDataErrorInfo / validation attributes
/// instead of imperative checks in click handlers.
/// TODO: Reuse across forms — extract IValidationRule or small validators per field type.
/// </remarks>
public static class SignInValidation
{
    public const int MinUsernameLength = 3;
    public const int MinPasswordLength = 6;

    /// <summary>
    /// Validates username and password for the demo sign-in flow. Returns a single user-facing error message.
    /// </summary>
    public static bool TryValidate(string usernameTrimmed, string passwordRaw, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (string.IsNullOrEmpty(usernameTrimmed))
        {
            errorMessage = "Username cannot be empty.";
            return false;
        }

        if (usernameTrimmed.Length < MinUsernameLength)
        {
            errorMessage =
                $"Username must be at least {MinUsernameLength} characters (after trimming spaces).";
            return false;
        }

        if (!IsSimpleUsernameFormat(usernameTrimmed))
        {
            errorMessage =
                "Username may only contain letters, numbers, and underscores (A–Z, a–z, 0–9, _).";
            return false;
        }

        if (string.IsNullOrWhiteSpace(passwordRaw))
        {
            errorMessage = "Password cannot be empty.";
            return false;
        }

        if (passwordRaw.Length < MinPasswordLength)
        {
            errorMessage = $"Password must be at least {MinPasswordLength} characters.";
            return false;
        }

        // Basic format: at least one letter or digit (avoids passwords that are only symbols in this demo)
        if (!ContainsLetterOrDigit(passwordRaw))
        {
            errorMessage = "Password must include at least one letter or digit.";
            return false;
        }

        return true;
    }

    private static bool IsSimpleUsernameFormat(string value)
    {
        foreach (var c in value)
        {
            if (char.IsLetterOrDigit(c) || c == '_')
                continue;
            return false;
        }

        return true;
    }

    private static bool ContainsLetterOrDigit(string value)
    {
        foreach (var c in value)
        {
            if (char.IsLetterOrDigit(c))
                return true;
        }

        return false;
    }
}
