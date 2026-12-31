using Api.Attributes;
using Application.Common.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Commands;
using Application.Features.OrganizationFeatures.OrganizationManagement.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Queries;
using Core.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Controllers.Organizations;

/// <summary>
/// مدیریت ثبت و دریافت سازمان‌های کاربر
/// </summary>
[AutoPermission]
public class OrganizationsController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>
    /// ثبت سازمان جدید و اختصاص نقش مالک (Owner) به کاربر جاری
    /// </summary>
    [HttpPost]
    [SwaggerOperation(Summary = "ثبت سازمان جدید / Register Organization", Description = "Creates an organization and assigns the authenticated user as Owner.")]
    [ProducesResponseType(typeof(ApiResult<long>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
    public Task<IActionResult> Register([FromBody] RegisterOrganizationCommand command)
        => Sender(command);

    /// <summary>
    /// دریافت لیست سازمان‌های فعال که کاربر جاری در آن‌ها عضو است
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "دریافت سازمان‌های من / Get My Organizations", Description = "Returns all active organizations for the authenticated user.")]
    [ProducesResponseType(typeof(ApiResult<List<OrganizationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
    public Task<IActionResult> GetMyOrganizations()
        => Sender(new GetMyOrganizationsQuery());

    /// <summary>
    /// دریافت اطلاعات سازمان جاری بر اساس هدر X-Organization-Id
    /// </summary>
    [HttpGet("current")]
    [AutoPermission(OrganizationType.Supplier, OrganizationType.Retailer)]
    [SwaggerOperation(Summary = "دریافت سازمان جاری / Get Current Organization", Description = "Returns the current organization details from X-Organization-Id context.")]
    [ProducesResponseType(typeof(ApiResult<CurrentOrganizationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetCurrentOrganization()
        => Sender(new GetCurrentOrganizationQuery());

    /// <summary>
    /// ویرایش اطلاعات سازمان جاری (فقط مالک یا ادمین)
    /// </summary>
    [HttpPut("current")]
    [AutoPermission(OrganizationType.Supplier, OrganizationType.Retailer)]
    [SwaggerOperation(Summary = "ویرایش سازمان جاری / Update Current Organization", Description = "Updates the current organization details (Owner or Admin only).")]
    [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    public Task<IActionResult> UpdateCurrentOrganization([FromBody] UpdateCurrentOrganizationCommand command)
        => Sender(command);
}
