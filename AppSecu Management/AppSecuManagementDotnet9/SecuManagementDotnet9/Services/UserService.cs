using SecurityManagementDotnet9.Extentions;
using SecurityManagementDotnet9.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace SecurityManagementDotnet9.Services;

public class UserService
{
    private readonly ILogger<UserService> _logger;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher<User> _passwordHasher;
    private const int LockoutThreshold = 3;
    private readonly object _syncLock = new();

    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    public UserService(IConfiguration configuration, ILogger<UserService> logger, IPasswordHasher<User> passwordHasher)
    {
        _configuration = configuration;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }

    private readonly List<User> _users =
    [
        new User(        
            id : 1,
            username : "admin",
            passwordHash : "AQAAAAIAAzRQAAAAENBfwulfRccXDdXI2SozEzcRSrYUm933sbMKZBh7o4iaTt+knd4u7b9NzR6H7ii3RA==",
            role : "Admin",
            email : "admin@example.com",
            nationalCode : "1234567890",
            phoneNumber : "09120000000"
        ),
        new User(        
            id : 2,
            username : "user",
            passwordHash : "AQAAAAIAAzRQAAAAEMG64jsB6lzy/wLbC/WNNJX/U19VO+IH3LRf8fAlqoofmHT53ADJMOAdAnApDd5VEg==",
            role : "User",
            email : "user@example.com",
            nationalCode : "9876543210",
            phoneNumber : "09121111111"
        )
    ];

    public LoginResult Login(string username,
                             string password)
    {
        lock (_syncLock)
        {
            var user = _users.FirstOrDefault(x => x.Username == username);

            if (user is null)
            {
                _logger.LogWarning("Login failed. Reason: UnknownUser");

                return new LoginResult(
                    LoginStatus.NotFoundUser);
            }

            var now = DateTimeOffset.UtcNow;

            user.ResetLockoutIfExpired(now);

            if (user.IsLockedOut(now))
            {
                _logger.LogWarning("Login rejected. Reason: AccountLocked. UserId: {UserId}",
                                   user.Id);

                return new LoginResult( LoginStatus.AccountLock);
            }

            var verificationResult =_passwordHasher.VerifyHashedPassword(user,
                                                                         user.PasswordHash,
                                                                         password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                user.RegisterFailedLogin(LockoutThreshold,
                                         LockoutDuration,
                                         DateTimeOffset.UtcNow);

                _logger.LogWarning("Login failed. UserId: {UserId}",
                                   user.Id);

                return new LoginResult( LoginStatus.InvalidPassword);
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                var newPasswordHash = _passwordHasher.HashPassword(user,
                                                                   password);

                user.UpdatePasswordHash(newPasswordHash);
            }

            user.ResetFailedLoginAttempts();

            var jwtToken = Utility.GenerateJWTToken(user,
                                                    _configuration);

            return new LoginResult(LoginStatus.Success, jwtToken);
        }
    }

    public IEnumerable<UserListDto> GetUsers()
    {
        lock(_syncLock)
        {
            return _users.Select(user => new UserListDto(user.Id, user.Username)).ToList();
        }
    }

    public UserDto? GetUser(int id)
    {
        lock (_syncLock)
        {
            var user = _users.FirstOrDefault(x => x.Id == id);
            if (user is null)
                return null;

            var userDto = new UserDto(user.Id, user.Username, user.Email, user.PhoneNumber);

            return userDto;
        }
    }

    public bool DeleteUser(int id)
    {
        lock (_syncLock)
        {
            var user = _users.FirstOrDefault(x => x.Id == id);

            if (user is null)
                return false;

            return _users.Remove(user);
        }
    }
}