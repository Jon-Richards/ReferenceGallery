namespace Website.Authentication;

public sealed class SingleUserOptions
{
    public const string UsernameEnvironmentVariable = "REFERENCEGALLERY_AUTH_USERNAME";

    public const string PasswordEnvironmentVariable = "REFERENCEGALLERY_AUTH_PASSWORD";

    public string? Username { get; set; }

    public string? Password { get; set; }
}
