namespace StudentApp.Domain.Interfaces;

public interface IAuthService
{
    Task<object?> ValidateAndGenerateToken(string username, string password);
}