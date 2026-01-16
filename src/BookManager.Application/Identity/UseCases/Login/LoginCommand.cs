using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Identity.DTOs;

namespace BookManager.Application.Identity.UseCases.Login;

public sealed record LoginCommand : ICommand<Result<AuthResultDto>>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
