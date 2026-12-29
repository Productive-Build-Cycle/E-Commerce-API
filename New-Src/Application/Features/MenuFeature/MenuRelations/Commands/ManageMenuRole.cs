using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuRelations.Commands;

public class ManageMenuRoleCommand : IBaseRequest
{
    [RequiredFa, DisplayName("منو")]
    public int MenuId { get; set; }
    public IEnumerable<int> Roles { get; set; }
}

internal class ManageMenuRoleHandler(IApplicationDbContext context) : IBaseHandler<ManageMenuRoleCommand>
{
    public async Task<ApiResult> Handle(ManageMenuRoleCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        try
        {
            await context.RoleMenus
                .Where(x => x.MenuId == request.MenuId)
                .ExecuteDeleteAsync(cancellationToken);

            var roleMenus = request.Roles.Select(x => new RoleMenu
            {
                MenuId = request.MenuId,
                RoleId = x
            });
            await context.RoleMenus.AddRangeAsync(roleMenus, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return ApiResult.Success();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);

            throw;
        }
    }
}