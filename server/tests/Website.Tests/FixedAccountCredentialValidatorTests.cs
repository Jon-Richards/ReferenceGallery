namespace Website.Tests;

using Microsoft.Extensions.Configuration;
using Website.Authentication;

public class FixedAccountCredentialValidatorTests
{
    [Theory]
    [InlineData(null, "password")]
    [InlineData("username", null)]
    [InlineData("", "password")]
    [InlineData("username", "")]
    [InlineData("   ", "password")]
    [InlineData("username", "   ")]
    public void MissingConfigurationThrows(string? username, string? password)
    {
        var values = new Dictionary<string, string?>
        {
            [SingleUserOptions.UsernameEnvironmentVariable] = username,
            [SingleUserOptions.PasswordEnvironmentVariable] = password,
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        Assert.Throws<InvalidOperationException>(
            () => FixedAccountCredentialValidator.ValidateConfiguration(configuration));
    }

    [Fact]
    public void CorrectCredentialsSucceed()
    {
        var options = new SingleUserOptions
        {
            Username = "username",
            Password = "password ",
        };

        Assert.True(FixedAccountCredentialValidator.TryValidate(
            options,
            "username",
            "password ",
            out var error));
        Assert.Null(error);
    }

    [Theory]
    [InlineData("wrong", "password")]
    [InlineData("username", "wrong")]
    [InlineData(null, null)]
    [InlineData("", "")]
    public void InvalidCredentialsFailGenerically(string? username, string? password)
    {
        var options = new SingleUserOptions
        {
            Username = "username",
            Password = "password",
        };

        Assert.False(FixedAccountCredentialValidator.TryValidate(
            options,
            username,
            password,
            out var error));
        Assert.Equal(FixedAccountCredentialValidator.InvalidCredentialsError, error);
    }

    [Theory]
    [InlineData("password")]
    [InlineData("passwora")]
    [InlineData("password!")]
    [InlineData("passwor")]
    [InlineData(" password")]
    public void NearPasswordMatchesFailWithoutPasswordSpecificErrors(string suppliedPassword)
    {
        var options = new SingleUserOptions
        {
            Username = "username",
            Password = "password ",
        };

        Assert.False(FixedAccountCredentialValidator.TryValidate(
            options,
            "username",
            suppliedPassword,
            out var error));
        Assert.Equal(FixedAccountCredentialValidator.InvalidCredentialsError, error);
    }

    [Theory]
    [InlineData("/counter", "/counter")]
    [InlineData(null, "/")]
    [InlineData("", "/")]
    [InlineData("https://evil.example/", "/")]
    [InlineData("http://evil.example/", "/")]
    [InlineData("//evil.example/", "/")]
    [InlineData(@"\evil.example", "/")]
    [InlineData("/safe\r\nLocation: evil", "/")]
    public void ReturnUrlMustBeLocal(string? returnUrl, string expected)
    {
        Assert.Equal(
            expected,
            FixedAccountCredentialValidator.GetValidatedLocalUrl(returnUrl));
    }
}
