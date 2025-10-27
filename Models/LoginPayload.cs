using System;

namespace Blazor.AuthTesting.Models;

public class LoginPayload
{
    public string Usuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
