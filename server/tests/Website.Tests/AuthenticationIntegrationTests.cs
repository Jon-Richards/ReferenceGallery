namespace Website.Tests;

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

public class AuthenticationIntegrationTests
{
    [Fact]
    public async Task UnauthenticatedRootRedirectsToLogin()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
            });

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task AuthenticatedRootSucceeds()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
            });

        using var loginResponse = await LoginAsync(
            client,
            "phase7-user",
            "phase7-password");
        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);
        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/Account/Register")]
    [InlineData("/Account/ResetPassword")]
    [InlineData("/Account/LoginWith2fa")]
    [InlineData("/Account/Manage/Passkeys")]
    public async Task RemovedAccountRouteIsNotExposed(string path)
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task InvalidLoginShowsGenericError()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
            });

        var login = await client.GetAsync("/Account/Login");
        var html = await login.Content.ReadAsStringAsync();
        var token = GetAntiforgeryToken(html);
        using var content = CreateLoginContent(
            token,
            "wrong",
            "wrong",
            null);

        using var response = await client.PostAsync("/Account/Login", content);
        var responseHtml = await response.Content.ReadAsStringAsync();

        Assert.Contains("Invalid username or password.", responseHtml);
    }

    [Fact]
    public async Task LogoutClearsCookieAndRedirectsToLogin()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true,
            });

        var login = await client.GetAsync("/Account/Login");
        var html = await login.Content.ReadAsStringAsync();
        var token = GetAntiforgeryToken(html);

        using var loginResponse = await LoginAsync(
            client,
            "phase7-user",
            "phase7-password",
            token);
        Assert.Equal(HttpStatusCode.Redirect, loginResponse.StatusCode);

        using var logoutContent = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
            });
        using var logoutResponse = await client.PostAsync(
            "/Account/Logout",
            logoutContent);

        Assert.Equal(HttpStatusCode.Redirect, logoutResponse.StatusCode);
        Assert.Equal("/Account/Login", logoutResponse.Headers.Location?.OriginalString);

        using var rootResponse = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, rootResponse.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateFactory()
    {
        Environment.SetEnvironmentVariable(
            "REFERENCEGALLERY_AUTH_USERNAME",
            "phase7-user");
        Environment.SetEnvironmentVariable(
            "REFERENCEGALLERY_AUTH_PASSWORD",
            "phase7-password");

        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
            });
    }

    private static async Task<HttpResponseMessage> LoginAsync(
        HttpClient client,
        string username,
        string password,
        string? existingToken = null)
    {
        var token = existingToken;
        if (token is null)
        {
            using var login = await client.GetAsync("/Account/Login");
            var html = await login.Content.ReadAsStringAsync();
            token = GetAntiforgeryToken(html);
        }

        using var content = CreateLoginContent(
            token,
            username,
            password,
            "/");
        return await client.PostAsync("/Account/Login", content);
    }

    private static FormUrlEncodedContent CreateLoginContent(
        string token,
        string username,
        string password,
        string? returnUrl)
    {
        var values = new Dictionary<string, string>
        {
            ["_handler"] = "login",
            ["__RequestVerificationToken"] = token,
            ["Input.Username"] = username,
            ["Input.Password"] = password,
        };

        if (returnUrl is not null)
        {
            values["ReturnUrl"] = returnUrl;
        }

        return new FormUrlEncodedContent(values);
    }

    private static string GetAntiforgeryToken(string html)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\" value=\"([^\"]+)\"");
        Assert.True(match.Success, "Antiforgery token was not found.");
        return match.Groups[1].Value;
    }
}
