using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleRelations.Queries;

public class RoleServiceDropDownQuery :IBaseRequest<IEnumerable<BaseDropDown<int>>> 
{
    [RequiredFa,DisplayName("نقش")]
    public int RoleId { get; set; }
    public string Search { get; set; }
}

internal class RoleServiceDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<RoleServiceDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(RoleServiceDropDownQuery request, CancellationToken cancellationToken)
    {
        var serviceQuery = context.Services.AsNoTracking();

        if (!string.IsNullOrEmpty(request.Search))
            serviceQuery = serviceQuery.Where(x => x.ServiceName.Contains(request.Search));

        var services = await (
            from s in serviceQuery
            join rs in context.RoleServices.Where(x => x.RoleId == request.RoleId)
                on s.Id equals rs.ServiceId into joinedRoleService
            from subRs in joinedRoleService.DefaultIfEmpty()
            orderby s.Id
            select new BaseDropDown<int>
            {
                Id = s.Id,
                Value = s.ServiceName,
                IsSelected = subRs != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(services);
    }
}