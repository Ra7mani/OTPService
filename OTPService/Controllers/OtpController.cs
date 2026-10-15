using Microsoft.AspNetCore.Mvc;
using OTPService.Application.DTOs;
using OTPService.Application.Interfaces;

namespace OTPService.Controllers;


[ApiController]
[Route("api/otp")]
[Produces("application/json")]
public sealed class OtpController : ControllerBase
{
    private readonly IOtpService _otpService;

    public OtpController(IOtpService otpService)
    {
        _otpService = otpService;
    }

   
    [HttpPost("send")]
    [ProducesResponseType(typeof(OtpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Send(
        [FromBody] SendOtpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _otpService.GenerateAndStoreAsync(request.Identifier, cancellationToken);

        if (!result.Success)
        {
            if (result.RetryAfterSeconds.HasValue)
            {
                Response.Headers.RetryAfter = result.RetryAfterSeconds.Value.ToString();
                return Problem(
                    title:      "Too Many Requests",
                    detail:     result.ErrorMessage,
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            return BadRequest(new ProblemDetails
            {
                Title  = "OTP Generation Failed",
                Detail = result.ErrorMessage,
                Status = StatusCodes.Status400BadRequest
            });
        }

        return Ok(new OtpMessageResponse("OTP sent via SMS. Please check your messages."));
    }

    
    [HttpPost("verify")]
    [ProducesResponseType(typeof(OtpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Verify(
        [FromBody] VerifyOtpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _otpService.VerifyAsync(request.Identifier, request.Otp, cancellationToken);

        if (!result.Success)
        {
            if (result.RemainingAttempts is 0)
            {
                return Problem(
                    title:      "Too Many Requests",
                    detail:     result.ErrorMessage,
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            return BadRequest(new ProblemDetails
            {
                Title     = "OTP Verification Failed",
                Detail    = result.ErrorMessage,
                Status    = StatusCodes.Status400BadRequest,
                Extensions = { ["remainingAttempts"] = result.RemainingAttempts }
            });
        }

        return Ok(new OtpMessageResponse("OTP verified successfully. You are authenticated."));
    }
}

public sealed record OtpMessageResponse(string Message);
