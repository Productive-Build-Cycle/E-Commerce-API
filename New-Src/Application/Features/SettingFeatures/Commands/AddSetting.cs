using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.SettingFeatures.Models;
using Core.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.SettingFeatures.Commands;

public class AddSettingCommand : AddSettingIm, IBaseRequest;

internal class AddSettingHandler(IApplicationDbContext context)
    : IBaseHandler<AddSettingCommand>
{
    public async Task<ApiResult> Handle(AddSettingCommand request, CancellationToken cancellationToken)
    {
        var seting = request.Adapt<Setting>();

        if (await context.Settings
            .AnyAsync(x => x.Group == seting.Group && x.Key == seting.Key,cancellationToken))
        {
            return ApiResult.Fail("تنظیمات با این گروه و کلید قبلاً ثبت شده است.");
        }

        context.Settings.Add(seting);
        var res = await context.SaveChangesAsync(cancellationToken);

        return res.ToApiResult();
    }
}
