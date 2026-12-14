using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SecurityManagementDotnet9.DTOs;
using SecurityManagementDotnet9.Models;
using SecurityManagementDotnet9.Services;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddSingleton<UserService>();

builder.Services.AddAuthentication(cfg =>
{
    cfg.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

    cfg.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

    cfg.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(x =>
{
    x.SaveToken = false;
    x.IncludeErrorDetails = false;

    x.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidIssuer = configuration["ApplicationSettings:JWT_Issuer"],

            ValidateAudience = true,

            ValidAudience = configuration["ApplicationSettings:JWT_Audience"],

            RequireSignedTokens = true,

            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    configuration["ApplicationSettings:JWT_Secret"]
                    ?? throw new InvalidOperationException(
                        "JWT Secret is not configured.")
                )
            ),

            ValidateLifetime = true,

            RequireExpirationTime = true,

            ValidAlgorithms =
            [
                SecurityAlgorithms.HmacSha256
            ],

            NameClaimType = ClaimTypes.Name,

            RoleClaimType = ClaimTypes.Role,

            ClockSkew = TimeSpan.Zero
        };
});

builder.Services.AddAuthorization(options => {
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("User", policy => policy.RequireRole("User"));
    options.AddPolicy("AdminOrUser", policy => policy.RequireRole("Admin","User"));
});

builder.Services.AddControllers();

builder.Services.AddSingleton<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

builder.Services.Configure<PasswordHasherOptions>(
    options =>
    {
        options.CompatibilityMode =
            PasswordHasherCompatibilityMode.IdentityV3;

        options.IterationCount = 210_000;
    });

builder.Services.AddProblemDetails();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("LoginPolicy", context =>
    {
        var clientIp =
            context.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: clientIp,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,

                Window = TimeSpan.FromMinutes(1),

                QueueLimit = 0,

                QueueProcessingOrder =
                    QueueProcessingOrder.OldestFirst,

                AutoReplenishment = true
            });
    });
});

var app = builder.Build();

//var hasher = app.Services.GetRequiredService<IPasswordHasher<User>>();
//var testUser = new User(id: 1,
//                        username: "user",
//                        passwordHash: "",
//                        role: "User",
//                        email: "user@example.com",
//                        nationalCode: "9876543210",
//                        phoneNumber: "09121111111");

//var hash = hasher.HashPassword(
//    testUser,
//    "user123");

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers().RequireAuthorization();

app.MapPost("/auth/login",
    (LoginRequest request, UserService service) =>
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrEmpty(request.Password) ||
            request.Username.Length > 100 ||
            request.Password.Length > 1024)
        {
            return Results.Problem(statusCode: 400, title: "Invalid login request.");
        }

        var loginResult = service.Login(request.Username,
                                        request.Password);

        return loginResult.status switch
        {
            LoginStatus.Success =>
                Results.Json(loginResult.jwtToken, statusCode: 200),
            LoginStatus.NotFoundUser or
            LoginStatus.InvalidPassword or
            LoginStatus.AccountLock =>
                Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Invalid username or password."),

            _ => Results.Problem(statusCode:500)
        };

    }).AllowAnonymous().RequireRateLimiting("LoginPolicy");

app.MapGet("/users", (UserService service) =>
{
    return Results.Ok(service.GetUsers());
}).RequireAuthorization("Admin");

app.MapGet("/users/{id}",
    (int id, UserService service, ClaimsPrincipal userClaims) =>
    {
        var currentUserId = userClaims.FindFirstValue(ClaimTypes.NameIdentifier);

        var isAdmin = userClaims.IsInRole("Admin");

        var isOwner = int.TryParse(currentUserId, out var userId) && userId == id;

        if (!isAdmin && !isOwner)
            return Results.Forbid();

        var userDto = service.GetUser(id);

        return userDto is null
            ? Results.NotFound()
            : Results.Ok(userDto);
    }).RequireAuthorization("AdminOrUser");

app.MapDelete("/users/{id}",
    (int id, UserService service) =>
    {
        return service.DeleteUser(id)
            ? Results.NoContent()
            : Results.NotFound();
    }).RequireAuthorization("Admin");

app.Run();

