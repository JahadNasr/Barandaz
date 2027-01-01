using Barandaz.Application.Auth.Commands.RequestOtp;
using Barandaz.Application.Auth.Commands.DevLogin;
using Barandaz.Application.Auth.Commands.VerifyOtp;
using Barandaz.Application.DTOs.Auth;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barandaz.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OtpController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OtpController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestOtp([FromBody] RequestOtpCommand command)
        {
            Result result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpCommand command)
        {
            Result<AuthResponseDto> result = await _mediator.Send(command);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        // ورود سریع با شماره موبایل + رمز (توسعه/تست) — بدون کد پیامکی
        [HttpPost("dev-login")]
        public async Task<IActionResult> DevLogin([FromBody] DevLoginCommand command)
        {
            Result<AuthResponseDto> result = await _mediator.Send(command);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }
    }
}
