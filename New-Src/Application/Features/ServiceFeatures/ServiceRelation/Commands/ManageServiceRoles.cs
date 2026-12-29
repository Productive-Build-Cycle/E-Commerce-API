using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Aurora.Cache.Services;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ServiceFeatures.ServiceRelation.Commands;

public class ManageServiceRolesCommand : IBaseRequest
{
    public int ServiceId { get; set; }

    public IEnumerable<int> RoleIds { get; set; }
}

internal class ManageServiceRolesHandler(IApplicationDbContext context, ICacheService cache) : IBaseHandler<ManageServiceRolesCommand>
{
    public async Task<ApiResult> Handle(ManageServiceRolesCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        try
        {
            var oldRoleIds = await context.RoleServices
                .AsNoTracking()
                .Where(rs => rs.ServiceId == request.ServiceId)
                .Select(rs => rs.RoleId)
                .ToListAsync(cancellationToken);

            await context.RoleServices
                .Where(rs => rs.ServiceId == request.ServiceId)
                .ExecuteDeleteAsync(cancellationToken);

            var newLinks = request.RoleIds.Select(rid => new RoleService { RoleId = rid, ServiceId = request.ServiceId });
            await context.RoleServices.AddRangeAsync(newLinks, cancellationToken);

            var res = await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            foreach (var roleId in oldRoleIds.Union(request.RoleIds))
            {
                await cache.RemoveAsync($"auth:role:{roleId}:perms", cancellationToken);
            }

            return (res > 0).ToApiResult();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}