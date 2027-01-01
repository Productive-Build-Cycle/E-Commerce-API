using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuManagement.Commands;

public class UpdateMenuCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
    [RequiredFa, DisplayName("تیتر"), MaxLengthFa(50)]
    public string Title { get; set; }
    [RequiredFa, DisplayName("آدرس"), MaxLengthFa(150)]
    public string Route { get; set; }
    [DisplayName("آیکون"), MaxLengthFa(30)]
    public string Icon { get; set; }
    public int? ParentId { get; set; }

    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
}

internal class UpdateMenuHandler(IApplicationDbContext context) : IBaseHandler<UpdateMenuCommand>
{
    public async Task<ApiResult> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await context.Menus.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (menu is null)
            return ApiResult.NotFound("منو");

        menu.Title = request.Title;
        menu.Route = request.Route;
        menu.ParentId = request.ParentId;
        menu.Priority = request.Priority;
        menu.Icon = request.Icon;
        menu.IsActive = request.IsActive;

        var res = await context.SaveChangesAsync(cancellationToken);
        return (res > 0).ToApiResult();
    }
}