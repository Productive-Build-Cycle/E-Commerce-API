using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuRelations.Commands;

public class ManageMenuServiceCommand : IBaseRequest
{
    [RequiredFa, DisplayName("منو")]
    public int MenuId { get; set; }
    public IEnumerable<int> ServiceIds { get; set; }
}

internal class ManageMenuServiceHandler(IApplicationDbContext context)
    : IBaseHandler<ManageMenuServiceCommand>
{
    public async Task<ApiResult> Handle(ManageMenuServiceCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        try
        {
            await context.MenuServices
                .Where(x => x.MenuId == request.MenuId)
                .ExecuteDeleteAsync(cancellationToken);

            var menuServices = request.ServiceIds.Select(serviceId => new MenuService
            {
                MenuId = request.MenuId,
                ServiceId = serviceId
            });
            await context.MenuServices.AddRangeAsync(menuServices, cancellationToken);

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