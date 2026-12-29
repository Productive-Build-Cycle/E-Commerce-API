using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleRelations.Commands;

public class ManageRoleMenusCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int RoleId { get; set; }

    [RequiredFa, DisplayName("سرویس")]
    public IEnumerable<int> Menues { get; set; }
}

internal class ManageRoleMenusHandler(IApplicationDbContext context)
    : IBaseHandler<ManageRoleMenusCommand>
{
    public async Task<ApiResult> Handle(ManageRoleMenusCommand request, CancellationToken ct)
    {
        var roleExist = await context.Roles.AnyAsync(x => x.Id == request.RoleId, ct);
        if (!roleExist)
            return ApiResult.NotFound("نقش");

        await using var transaction = await context.BeginTransactionAsync(ct);

        try
        {
            await context.RoleMenus
                .Where(x => x.RoleId == request.RoleId)
                .ExecuteDeleteAsync(ct);

            var menues = request.Menues.Select(x => new RoleMenu
            {
                RoleId = request.RoleId,
                MenuId = x
            });
            await context.RoleMenus.AddRangeAsync(menues, ct);

            var res = await context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return (res > 0).ToApiResult();
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}