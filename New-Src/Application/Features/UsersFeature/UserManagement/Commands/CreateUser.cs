using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.UsersFeature.UserManagement.Commands;

public class CreateUserCommand : IBaseRequest
{
    private string _phoneNumber;
    [RequiredFa, DisplayName("شماره همراه"), MaxLengthFa(13)]
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => _phoneNumber = value.Replace("+98", "0");
    }
    public int RoleId { get; set; }

    [RequiredFa, DisplayName("نام"), MaxLengthFa(50)]
    public string FirstName { get; set; }

    [DisplayName("نام خانوادگی"), MaxLengthFa(50)]
    public string LastName { get; set; }
}
internal class CreateUserCommandHandler(IApplicationDbContext context)
    : IBaseHandler<CreateUserCommand>
{
    public async Task<ApiResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var exist = await context.Users.AnyAsync(x => x.PhoneNumber == request.PhoneNumber, cancellationToken);

        if (exist)
            return ApiResult.Fail("شماره همراه از قبل موجود است");

        var user = new User
        {
            FName = request.FirstName,
            PhoneNumber = request.PhoneNumber,
            LName = request.LastName,
            UserRoles = [new UserRole { RoleId = request.RoleId }]
        };

        await context.Users.AddAsync(user, cancellationToken);
        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}