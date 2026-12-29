using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuRelations.Queries;

public class MenuServiceDropDownQuery : IBaseRequest<IEnumerable<BaseDropDown<int>>>
{
    [RequiredFa, DisplayName("منو")]
    public int MenuId { get; set; }
    public string ServiceName { get; set; }
}

internal class MenuServiceDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<MenuServiceDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(MenuServiceDropDownQuery request, CancellationToken cancellationToken)
    {
        var serviceQuery = context.Services.AsNoTracking();

        if (!string.IsNullOrEmpty(request.ServiceName))
            serviceQuery = serviceQuery.Where(x => x.ServiceName.Contains(request.ServiceName));

        var data = await (
            from s in serviceQuery
            join ms in context.MenuServices.Where(x => x.MenuId == request.MenuId)
                on s.Id equals ms.ServiceId into joinedMenuServices
            from subMs in joinedMenuServices.DefaultIfEmpty()
            orderby s.Id
            select new BaseDropDown<int>
            {
                Id = s.Id,
                Value = s.ServiceName,
                IsSelected = subMs != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(data);
    }
}