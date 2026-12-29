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

public class ChangeStatusMenuCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }

    [RequiredFa, DisplayName("وضعیت")]
    public bool IsActive { get; set; }
}

internal class ChangeStatusMenuHandler(IApplicationDbContext context)
    : IBaseHandler<ChangeStatusMenuCommand>
{
    public async Task<ApiResult> Handle(ChangeStatusMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await context.Menus.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (menu is null)
            return ApiResult.NotFound("منو");
        menu.IsActive = request.IsActive;
        var res = await context.SaveChangesAsync(cancellationToken);
        return (res > 0).ToApiResult();
    }
}
