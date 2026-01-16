using BookManager.Domain.Common;

namespace BookManager.Domain.Identity.Exceptions;

public class MemberDomainException : DomainException
{
    public MemberDomainException(string code, string message) 
        : base(code, message)
    {
    }

    public static MemberDomainException EmailAlreadyExists(string email) 
        => new("MEMBER_EMAIL_EXISTS", $"Já existe um membro cadastrado com o email '{email}'");

    public static MemberDomainException MemberInactive() 
        => new("MEMBER_INACTIVE", "Este membro está inativo e não pode realizar operações");

    public static MemberDomainException InvalidCredentials() 
        => new("MEMBER_INVALID_CREDENTIALS", "Email ou senha inválidos");

    public static MemberDomainException MemberNotFound() 
        => new("MEMBER_NOT_FOUND", "Membro não encontrado");
}
