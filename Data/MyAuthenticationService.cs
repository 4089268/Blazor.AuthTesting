using System;
using System.Data;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using BitzArt.Blazor.Auth;
using BitzArt.Blazor.Auth.Server;
using Blazor.AuthTesting.Models;
using JWT.Algorithms;
using JWT.Builder;
using Microsoft.IdentityModel.Tokens;

namespace Blazor.AuthTesting.Data;

public class MyAuthenticationService : AuthenticationService<LoginPayload>
{
    private readonly string _secret = "__my_secret-256-bits-long__";
    public override Task<AuthenticationResult> SignInAsync(LoginPayload signInPayload, CancellationToken cancellationToken = default)
    {
        // TODO: Validate credentials and retrive the user data
        var jwtToken = MakeToken(signInPayload);

        // TODO: Make the refresh token
        string refreshToken = "0000-000000-00000000-0000-0000";

        var jwtPair = BuildJwtPair(jwtToken, refreshToken);
        var authResult = Success(jwtPair);

        return Task.FromResult(authResult);
    }

    public override Task<AuthenticationResult> RefreshJwtPairAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        // Validate the refresh token
        if (string.IsNullOrEmpty(refreshToken) || !IsValidRefreshToken(refreshToken))
        {
            throw new SecurityTokenException("Invalid refresh token.");
        }

        // TODO: retrive user data from the refresh token
        var userData = new LoginPayload
        {
            Usuario = "Juan Salvador"
        };

        // make new token
        var token = MakeToken(userData);

        // Generate a new JWT pair
        var jwtPair = BuildJwtPair(token, refreshToken);
        var authResult = Success(jwtPair);
        return Task.FromResult(authResult);
    }

    private JwtPair BuildJwtPair(string token, string refreshToken)
    {
        return new JwtPair(
            token,
            DateTimeOffset.UtcNow.AddDays(1),
            refreshToken,
            DateTimeOffset.UtcNow.AddMonths(3)
        );
    }

    private string MakeToken(LoginPayload loginPayload)
    {
        var payload = new Dictionary<string, object>
        {
            {ClaimTypes.NameIdentifier, 1},
            {ClaimTypes.Name, loginPayload.Usuario},
            {ClaimTypes.Email, "chava_r17@hotmail.com"},
            {ClaimTypes.Role, "Administrador"},
        };

        var token = JwtBuilder.Create()
            .WithAlgorithm(new HMACSHA256Algorithm())
            .WithSecret(this._secret)
            .AddClaim("exp", DateTimeOffset.UtcNow.AddDays(1).ToUnixTimeSeconds())
            .AddClaims(payload)
            .Encode();

        return token;
    }

    private bool IsValidRefreshToken(string refreshToken)
    {
        // Implement your logic to validate the refresh token
        return true; // Placeholder for actual validation logic
    }
}
