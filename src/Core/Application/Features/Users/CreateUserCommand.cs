using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users;

public sealed record CreateUserCommand(string FullName, string Email) : ICommand<UserDto>;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _db;

    public CreateUserCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email?.Trim() ?? string.Empty;

        if (email.Length > 0 && await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new ValidationException($"A user with email '{email}' already exists.");
        }

        var user = User.Create(request.FullName, email);
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}
