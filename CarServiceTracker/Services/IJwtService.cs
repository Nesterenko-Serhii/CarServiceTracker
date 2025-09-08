namespace CarServiceTracker.Services;

public interface IJwtService
{
    string GenerateJwtToken(Guid userId, string? username);
}