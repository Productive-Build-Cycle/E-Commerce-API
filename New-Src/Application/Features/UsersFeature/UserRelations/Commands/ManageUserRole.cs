using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.UsersFeature.UserRelations.Commands;

public class ManageUserRoleCommand : IBaseRequest
{
    public long UserId { get; set; }
    public IEnumerable<int> Roles { get; set; }
}

internal class ManageUserRoleHandler(IApplicationDbContext context)
    : IBaseHandler<ManageUserRoleCommand>
{
    public async Task<ApiResult> Handle(ManageUserRoleCommand request, CancellationToken cancellationToken)
    {
        var existing = await context.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .ToListAsync(cancellationToken);
        context.UserRoles.RemoveRange(existing);

        var newLinks = request.Roles.Select(rid => new UserRole { UserId = request.UserId, RoleId = rid });
        await context.UserRoles.AddRangeAsync(newLinks, cancellationToken);

        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}