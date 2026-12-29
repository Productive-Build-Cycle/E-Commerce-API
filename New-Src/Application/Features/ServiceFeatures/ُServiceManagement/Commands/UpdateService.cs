using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.ServiceFeatures.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ServiceFeatures.Commands;

public class UpdateServiceCommand : UpdateServiceIm, IBaseRequest;

internal class UpdateServiceHandler(IApplicationDbContext context) : IBaseHandler<UpdateServiceCommand>
{
    public async Task<ApiResult> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await context.Services.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (service is null)
            return ApiResult.NotFound("سرویس");

        service.ServiceName = request.ServiceName;
        service.ServiceIdentifier = request.ServiceIdentifier;
        service.Address = request.Address;
        service.Description = request.Description;

        var res = await context.SaveChangesAsync(cancellationToken);
        return (res > 0).ToApiResult();
    }
}