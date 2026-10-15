using OTPService.Application.DTOs;

namespace OTPService.Application.Interfaces;

public interface IOtpService
{
    
    Task<SendOtpResult> GenerateAndStoreAsync(string identifier, CancellationToken cancellationToken = default);

    
    Task<VerifyOtpResult> VerifyAsync(string identifier, string otp, CancellationToken cancellationToken = default);
}
