using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Identity.DTOs;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Ports.Outbound.Persistence;
using BookManager.Ports.Outbound.Services;

namespace BookManager.Application.Identity.UseCases.Login;

public sealed class LoginHandler 
    : ICommandHandler<LoginCommand, Result<AuthResultDto>>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginHandler(
        IMemberRepository memberRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _memberRepository = memberRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResultDto>> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        Email email;
        try
        {
            email = Email.Create(command.Email);
        }
        catch (ArgumentException)
        {
            return Result.Failure<AuthResultDto>(
                "Email ou senha inválidos",
                "INVALID_CREDENTIALS");
        }

        var member = await _memberRepository.GetByEmailAsync(email, cancellationToken);

        if (member is null)
        {
            return Result.Failure<AuthResultDto>(
                "Email ou senha inválidos",
                "INVALID_CREDENTIALS");
        }

        if (!member.IsActive)
        {
            return Result.Failure<AuthResultDto>(
                "Este usuário está inativo",
                "MEMBER_INACTIVE");
        }

        if (!_passwordHasher.VerifyPassword(command.Password, member.PasswordHash))
        {
            return Result.Failure<AuthResultDto>(
                "Email ou senha inválidos",
                "INVALID_CREDENTIALS");
        }

        var accessToken = _tokenService.GenerateAccessToken(member);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var result = new AuthResultDto
        {
            MemberId = member.Id.Value,
            Email = member.Email.Value,
            Name = member.Name.Value,
            Role = member.Role.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        return Result.Success(result);
    }
}
