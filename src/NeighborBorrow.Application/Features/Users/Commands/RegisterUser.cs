using MediatR;
using NeighborBorrow.Application.Interfaces;
using NeighborBorrow.Domain.Entities;
using BC = BCrypt.Net.BCrypt;

namespace NeighborBorrow.Application.Features.Users.Commands;

public record RegisterUserCommand(string Email, string Password, string FullName) : IRequest<Guid>;

public class RegisterUserHandler(IApplicationDbContext context) : IRequestHandler<RegisterUserCommand, Guid>
{
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var passwordHash = BC.HashPassword(request.Password);

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            FullName = request.FullName
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}