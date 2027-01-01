using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Aurora.Cache.Services;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.SettingFeatures.Commands;

public class UpdateSettingCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
    [RequiredFa, DisplayName("مقدار")]
    public string Value { get; set; }
}

internal class UpdateSettingHandler(IApplicationDbContext context, ICacheService cache) : IBaseHandler<UpdateSettingCommand>
{
    public async Task<ApiResult> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Settings.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (entity is null)
            return ApiResult.NotFound("رکورد");

        entity.Value = request.Value;

        var res = await context.SaveChangesAsync(cancellationToken);

        await cache.RemoveByPatternAsync("settings:*", cancellationToken);

        return (res > 0).ToApiResult();
    }
}