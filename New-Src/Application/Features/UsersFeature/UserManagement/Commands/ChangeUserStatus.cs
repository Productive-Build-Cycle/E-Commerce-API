using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Utils.CustomAttributes;

namespace Application.Features.UsersFeature.UserManagement.Commands;

public class ChangeUserStatusCommand : IBaseRequest
{
    [RequiredFa, DisplayName("کاربر")]
    public long UserId { get; set; }
    [RequiredFa, DisplayName("وضعیت")]
    public EUserStatus Status { get; set; }
}

internal class ChangeUserStatusHandler(IApplicationDbContext context)
    : IBaseHandler<ChangeUserStatusCommand>
{
    public async Task<ApiResult> Handle(ChangeUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

        if (user is null)
            return ApiResult.NotFound("کاربر");

        user.Status = request.Status;
        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}