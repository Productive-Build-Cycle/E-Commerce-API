using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Utils.CustomAttributes;

namespace Application.Features.ServiceFeatures.ServiceRelation.Queries;

public class ServiceRoleDropDownQuery : IBaseRequest<IEnumerable<BaseDropDown<int>>>
{
    [RequiredFa, DisplayName("سرویس")]
    public int ServiceId { get; set; }
    public string Search { get; set; }
}

internal class ServiceRoleDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<ServiceRoleDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(ServiceRoleDropDownQuery request, CancellationToken cancellationToken)
    {
        var roleQuery = context.Roles.AsNoTracking();

        if (!string.IsNullOrEmpty(request.Search))
            roleQuery = roleQuery.Where(x => x.Title.Contains(request.Search) || x.Name.Contains(request.Search));

        var roles = await (
            from r in roleQuery
            join rs in context.RoleServices.Where(x => x.ServiceId == request.ServiceId)
                on r.Id equals rs.RoleId into joinedRoleService
            from subRs in joinedRoleService.DefaultIfEmpty()
            select new BaseDropDown<int>
            {
                Id = r.Id,
                Value = r.Name,
                IsSelected = subRs != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(roles);
    }
}