using Application.Common.Interfaces;
using Application.Common.Interfaces.ExternalServices;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Core.Entities.Auth;
using Core.Entities.Auth.Relation;
using Core.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Security.Cryptography;
using Utils.CustomAttributes;

namespace Application.Features.AuthFeature.AuthManagement.Commands;

public class RegisterWithOtpCommand : IBaseRequest
{
    [RequiredFa, DisplayName("شماره همراه"), StringLengthFa(13)]
    public string PhoneNumber { get; set; }

    [RequiredFa, DisplayName("نام"), StringLengthFa(100)]
    public string FName { get; set; }

    [DisplayName("نام خانوادگی"), StringLengthFa(100)]
    public string LName { get; set; }
}

internal class RegisterWithOtpHandler(
    //ISmsService smsService,
    IApplicationDbContext context) : IBaseHandler<RegisterWithOtpCommand>
{
    public async Task<ApiResult> Handle(RegisterWithOtpCommand request, CancellationToken cancellationToken)
    {
        var exist = await context.Users.AnyAsync(x => x.PhoneNumber == request.PhoneNumber, cancellationToken);

        if (exist)
            return ApiResult.Fail("شماره همراه تکراری است");

        // 2. شروع تراکنش
        await using var transaction = await context.BeginTransactionAsync(cancellationToken);

        try
        {
            var otp = RandomNumberGenerator.GetInt32(10000, 99999);
            // 3. ایجاد موجودیت User و PasswordLogin
            var newUser = new User
            {
                Status = EUserStatus.Active,
                LastLoginDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                PhoneNumber = request.PhoneNumber,
                LastUpdateDate = DateTime.UtcNow,
                OtpCode = otp.ToString(),
                TryCount = 0,
                OtpExpireDate = DateTime.UtcNow.AddMinutes(2),
                FName = request.FName,
                LName = request.LName
            };

            await context.Users.AddAsync(newUser, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var userRoleSetting = await context.Settings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == "UserRoleId" && x.Group == "Security", cancellationToken);
            var userRoleId = int.TryParse(userRoleSetting?.Value, out var parsedRoleId) ? parsedRoleId : 0;

            // 4. انتساب نقش پیش‌فرض
            if (!await context.UserRoles.AnyAsync(ur => ur.UserId == newUser.Id && ur.RoleId == userRoleId, cancellationToken))
            {
                await context.UserRoles.AddAsync(new UserRole { UserId = newUser.Id, RoleId = userRoleId }, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            //await smsService.SendOtp(request.PhoneNumber, otp.ToString());

            // 6. پایان تراکنش
            await transaction.CommitAsync(cancellationToken);

            return ApiResult.Success(otp.ToString());
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return ApiResult.Fail(code: 500);
        }
    }
}
