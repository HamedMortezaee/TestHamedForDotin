namespace SecurityManagementDotnet9.Models;

public sealed record LoginResult(LoginStatus status, string? jwtToken = null);
