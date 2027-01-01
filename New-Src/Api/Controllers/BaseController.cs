using Application.Common.Models; // ✅ جدید
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("[controller]/[action]")]
[ApiController]
public class BaseController(IMediator Mediator) : ControllerBase
{
    protected async Task<IActionResult> Sender<T>(IRequest<ApiResult<T>> request)
    {
        var res = await Mediator.Send(request);
        return ToActionResult(res);
    }

    protected async Task<IActionResult> Sender(IRequest<ApiResult> request)
    {
        var res = await Mediator.Send(request);
        return ToActionResult(res);
    }

    private IActionResult ToActionResult(ApiResult res)
    {
        if (res.Code is >= 100 and <= 599)
            return StatusCode(res.Code, res);

        return res.IsSuccess ? Ok(res) : BadRequest(res);
    }
}
