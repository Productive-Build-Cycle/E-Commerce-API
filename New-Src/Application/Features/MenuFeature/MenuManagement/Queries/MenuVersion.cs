using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;

namespace Application.Features.MenuFeature.MenuManagement.Queries;

public class MenuVersionQuery : IBaseRequest<int>;

internal class MenuVersionHandler(IApplicationDbContext context) : IBaseHandler<MenuVersionQuery, int>
{
    public async Task<ApiResult<int>> Handle(MenuVersionQuery request, CancellationToken cancellationToken)
    {
        var version = await context.Settings.GetValueOrDefaultAsync<int>("MenuVersion", "General", 0, cancellationToken);

        return ApiResult<int>.Success(version);
    }
}