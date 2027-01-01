using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Aurora.Cache.Services;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleRelations.Commands;

public class ManageRoleServiceCommand : IBaseRequest
{

    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }

    public IEnumerable<int> ServiceIds { get; set; }
}

internal class ManageRoleServiceHandler(IApplicationDbContext context, ICacheService cache) : IBaseHandler<ManageRoleServiceCommand>
{
    public async Task<ApiResult> Handle(ManageRoleServiceCommand request, CancellationToken cancellationToken)
    {
        var roleExist = await context.Roles.AnyAsync(x => x.Id == request.Id, cancellationToken);
        if (!roleExist)
            return ApiResult.NotFound("نقش");

        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        try
        {
            await context.RoleServices
                .AsNoTracking()
                .Where(rs => rs.RoleId == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            var newLinks = request.ServiceIds.Select(sid => new RoleService { RoleId = request.Id, ServiceId = sid });
            await context.RoleServices.AddRangeAsync(newLinks, cancellationToken);

            var res = await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await cache.RemoveAsync($"auth:role:{request.Id}:perms", cancellationToken);

            return (res > 0).ToApiResult();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}