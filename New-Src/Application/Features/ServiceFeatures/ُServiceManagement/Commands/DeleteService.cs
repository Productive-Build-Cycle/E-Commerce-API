using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Utils.CustomAttributes;

namespace Application.Features.ServiceFeatures.Commands;

public class DeleteServiceCommand : IBaseRequest
{
    [RequiredFa,DisplayName("آیدی")]
    public int Id { get; set; }
}

internal class DeleteServiceHandler(IApplicationDbContext context) : IBaseHandler<DeleteServiceCommand>
{
    public async Task<ApiResult> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await context.Services.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (service is null)
            return ApiResult.NotFound("سرویس");

        context.Services.Remove(service);

        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}