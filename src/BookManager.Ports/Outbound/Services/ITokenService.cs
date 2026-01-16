using BookManager.Domain.Identity.Entities;

namespace BookManager.Ports.Outbound.Services;

public interface ITokenService
{

    string GenerateAccessToken(Member member);

    string GenerateRefreshToken();

    TokenValidationResult? ValidateToken(string token);
}

public record TokenValidationResult(
    Guid MemberId,
    string Email,
    string Role,
    DateTime ExpiresAt
);
