using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuManagement.Commands;

public class DeleteMenuCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
}

internal class DeleteMenuHandler(IApplicationDbContext context) : IBaseHandler<DeleteMenuCommand>
{
    public async Task<ApiResult> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await context.Menus.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (menu is null)
            return ApiResult.NotFound("منو");
        await context.RoleMenus.Where(x => x.MenuId == request.Id).ExecuteDeleteAsync(cancellationToken);
        await context.MenuServices.Where(x => x.MenuId == request.Id).ExecuteDeleteAsync(cancellationToken);
        context.Menus.Remove(menu);
        var res = await context.SaveChangesAsync(cancellationToken);
        return (res > 0).ToApiResult();
    }
}
