namespace Website.Authentication;

using System.Security.Cryptography;
using System.Text;

public sealed class FixedAccountCredentialValidator
{
    public const string InvalidCredentialsError = "Invalid username or password.";

    public static SingleUserOptions ValidateConfiguration(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var options = new SingleUserOptions
        {
            Username = configuration[SingleUserOptions.UsernameEnvironmentVariable]?.Trim(),
            Password = configuration[SingleUserOptions.PasswordEnvironmentVariable],
        };

        if (string.IsNullOrWhiteSpace(options.Username)
            || string.IsNullOrWhiteSpace(options.Password))
        {
            throw new InvalidOperationException(
                "Fixed-account authentication configuration is invalid.");
        }

        return options;
    }

    public static bool TryValidate(
        SingleUserOptions options,
        string? username,
        string? password,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.Username)
            || string.IsNullOrWhiteSpace(options.Password))
        {
            error = InvalidCredentialsError;
            return false;
        }

        var usernameMatches = FixedTimeEquals(options.Username, username);
        var passwordMatches = FixedTimeEquals(options.Password, password);
        var credentialsMatch = usernameMatches & passwordMatches;

        error = credentialsMatch ? null : InvalidCredentialsError;
        return credentialsMatch;
    }

    public static string GetValidatedLocalUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            return "/";
        }

        if (!returnUrl.StartsWith("/", StringComparison.Ordinal)
            || returnUrl.StartsWith("//", StringComparison.Ordinal)
            || returnUrl.Contains("\\", StringComparison.Ordinal)
            || returnUrl.Contains("\r", StringComparison.Ordinal)
            || returnUrl.Contains("\n", StringComparison.Ordinal))
        {
            return "/";
        }

        return returnUrl;
    }

    private static bool FixedTimeEquals(string? configuredValue, string? suppliedValue)
    {
        var configuredHash = SHA256.HashData(
            Encoding.UTF8.GetBytes(configuredValue ?? string.Empty));
        var suppliedHash = SHA256.HashData(
            Encoding.UTF8.GetBytes(suppliedValue ?? string.Empty));

        return CryptographicOperations.FixedTimeEquals(
            configuredHash,
            suppliedHash);
    }
}
