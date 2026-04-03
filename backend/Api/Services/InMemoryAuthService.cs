using ThinkAINative.Api.Models;

namespace ThinkAINative.Api.Services;

/// <summary>
/// Demo-only auth: no hashing, no persistence, no real security.
/// Any non-empty username and password yields a fake token.
/// </summary>
public class InMemoryAuthService
{
    public bool TryLogin(string username, string password, out LoginResponse? response)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            response = null;
            return false;
        }

        var name = username.Trim();
        response = new LoginResponse
        {
            Token = $"demo-{Guid.NewGuid():N}",
            User = new UserInfo
            {
                Username = name,
                DisplayName = $"User {name}"
            }
        };
        return true;
    }
}
