using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Identity.DTOs;

namespace BookManager.Application.Identity.UseCases.RegisterMember;

/// <summary>
/// Comando para registrar um novo membro
/// </summary>
public sealed record RegisterMemberCommand : ICommand<Result<MemberDto>>
{
    /// <summary>
    /// Email do novo membro
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Nome completo do novo membro
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Senha (será convertida em hash)
    /// </summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Se true, registra como Librarian. Se false, registra como Member.
    /// </summary>
    public bool IsLibrarian { get; init; } = false;
}
