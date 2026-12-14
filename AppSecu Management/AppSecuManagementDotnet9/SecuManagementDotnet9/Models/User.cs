namespace SecurityManagementDotnet9.Models;

public class User
{
    public int Id { get; private set; }

    public string Username { get; private set; } = "";

    public string PasswordHash { get; private set; } = "";

    public string Role { get; private set; } = "";

    public string Email { get; private set; } = "";

    public string NationalCode { get; private set; } = "";

    public string PhoneNumber { get; private set; } = "";

    public int FailedLoginAttempts { get; private set; } = 0;

    public DateTimeOffset? LockoutEnd { get; private set; }

    public User(int id, string username, string passwordHash, string role, string email, string nationalCode, string phoneNumber)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        Email = email;
        NationalCode = nationalCode;
        PhoneNumber = phoneNumber;
    }

    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
        LockoutEnd = null;
    }

    public void RegisterFailedLogin(int threshold,
                                    TimeSpan lockoutDuration,
                                    DateTimeOffset now)
    {
        if (IsLockedOut(now))
            return;

        FailedLoginAttempts++;

        if (FailedLoginAttempts >= threshold)
        {
            LockoutEnd = now.Add(lockoutDuration);
        }
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        PasswordHash = passwordHash;
    }

    public bool IsLockedOut(DateTimeOffset now)
    {
        return LockoutEnd.HasValue &&
               LockoutEnd.Value > now;
    }

    public void ResetLockoutIfExpired(DateTimeOffset now)
    {
        if (LockoutEnd.HasValue &&
            LockoutEnd.Value <= now)
        {
            ResetFailedLoginAttempts();
        }
    }
}


