using BookManager.Application.Common;
using BookManager.Application.Common.Interfaces;
using BookManager.Application.Identity.DTOs;
using BookManager.Domain.Identity.Entities;
using BookManager.Domain.Identity.ValueObjects;
using BookManager.Ports.Outbound.Persistence;
using BookManager.Ports.Outbound.Services;

namespace BookManager.Application.Identity.UseCases.RegisterMember;

/// <summary>
/// Handler para o comando de registro de membro
/// </summary>
public sealed class RegisterMemberHandler 
    : ICommandHandler<RegisterMemberCommand, Result<MemberDto>>
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterMemberHandler(
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<MemberDto>> HandleAsync(
        RegisterMemberCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Validar e criar Value Objects
        Email email;
        FullName name;

        try
        {
            email = Email.Create(command.Email);
            name = FullName.Create(command.Name);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<MemberDto>(ex.Message, "VALIDATION_ERROR");
        }

        // 2. Verificar se email já existe
        if (await _memberRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Result.Failure<MemberDto>(
                $"Já existe um membro cadastrado com o email '{email}'",
                "EMAIL_ALREADY_EXISTS");
        }

        // 3. Validar senha
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 6)
        {
            return Result.Failure<MemberDto>(
                "A senha deve ter pelo menos 6 caracteres",
                "INVALID_PASSWORD");
        }

        // 4. Criar hash da senha
        var passwordHash = _passwordHasher.HashPassword(command.Password);

        // 5. Criar o membro
        var member = command.IsLibrarian
            ? Member.RegisterLibrarian(email, name, passwordHash)
            : Member.RegisterMember(email, name, passwordHash);

        // 6. Persistir
        await _memberRepository.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 7. Retornar DTO
        var dto = new MemberDto
        {
            Id = member.Id.Value,
            Email = member.Email.Value,
            Name = member.Name.Value,
            Role = member.Role.ToString(),
            IsActive = member.IsActive,
            CreatedAt = member.CreatedAt
        };

        return Result.Success(dto);
    }
}
