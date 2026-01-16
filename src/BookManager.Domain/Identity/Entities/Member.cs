using BookManager.Domain.Common;
using BookManager.Domain.Enums;
using BookManager.Domain.Identity.Events;
using BookManager.Domain.Identity.Exceptions;
using BookManager.Domain.Identity.ValueObjects;

namespace BookManager.Domain.Identity.Entities;

public sealed class Member : AggregateRoot<MemberId>
{
    public Email Email { get; private set; } = null!;

    public FullName Name { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public MemberRole Role { get; private set; }

    public bool IsActive { get; private set; }
    
    private Member() { }

    private Member(
        MemberId id,
        Email email,
        FullName name,
        string passwordHash,
        MemberRole role) : base(id)
    {
        Email = email;
        Name = name;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
    }

    public static Member RegisterMember(
        Email email,
        FullName name,
        string passwordHash)
    {
        return CreateMember(email, name, passwordHash, MemberRole.Member);
    }

    public static Member RegisterLibrarian(
        Email email,
        FullName name,
        string passwordHash)
    {
        return CreateMember(email, name, passwordHash, MemberRole.Librarian);
    }

    private static Member CreateMember(
        Email email,
        FullName name,
        string passwordHash,
        MemberRole role)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash não pode ser vazio", nameof(passwordHash));

        var member = new Member(
            MemberId.CreateNew(),
            email,
            name,
            passwordHash,
            role);

        member.AddDomainEvent(MemberRegisteredEvent.Create(
            member.Id,
            member.Email.Value,
            member.Name.Value,
            member.Role));

        return member;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash não pode ser vazio", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        SetUpdatedAt();
    }

    public void UpdateName(FullName newName)
    {
        Name = newName ?? throw new ArgumentNullException(nameof(newName));
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        SetUpdatedAt();
    }


    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        SetUpdatedAt();
    }

    public void EnsureCanPerformOperations()
    {
        if (!IsActive)
            throw MemberDomainException.MemberInactive();
    }
    
    public bool IsLibrarian() => Role == MemberRole.Librarian;
    
    public void PromoteToLibrarian()
    {
        if (Role == MemberRole.Librarian)
            return;

        Role = MemberRole.Librarian;
        SetUpdatedAt();
    }
}
