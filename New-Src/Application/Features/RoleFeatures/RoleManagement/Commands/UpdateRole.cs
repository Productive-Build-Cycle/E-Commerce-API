using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleManagement.Commands;

public class UpdateRoleCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
    [RequiredFa, DisplayName("نام نقش"), MaxLengthFa(20)]
    public string Name { get; set; }
    [DisplayName("تیتر"), MaxLengthFa(50)]
    public string Title { get; set; }
}

internal class UpdateRoleHandler(IApplicationDbContext context) : IBaseHandler<UpdateRoleCommand>
{
    public async Task<ApiResult> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await context.Roles.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (role is null)
            return ApiResult.NotFound("نقش");

        role.Name = request.Name;
        role.Title = request.Title;

        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}