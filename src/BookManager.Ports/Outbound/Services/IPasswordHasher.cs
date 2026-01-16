namespace BookManager.Ports.Outbound.Services;

public interface IPasswordHasher
{

    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
