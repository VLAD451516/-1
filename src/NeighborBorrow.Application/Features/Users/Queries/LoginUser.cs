using MediatR;
using Microsoft.EntityFrameworkCore;
using NeighborBorrow.Application.Interfaces;
using BC = BCrypt.Net.BCrypt;

namespace NeighborBorrow.Application.Features.Users.Queries;

public record LoginUserQuery(string Email, string Password) : IRequest<Guid?>;
public class LoginUserHandler(IApplicationDbContext context) : IRequestHandler<LoginUserQuery, Guid?>
{
    public async Task<Guid?> Handle(LoginUserQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user == null || !BC.Verify(request.Password, user.PasswordHash))
        {
            return null; 
        }

        return user.Id; 
    }
}