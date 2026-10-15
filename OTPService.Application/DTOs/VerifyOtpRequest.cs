using System.ComponentModel.DataAnnotations;

namespace OTPService.Application.DTOs;


public sealed record VerifyOtpRequest
{
    
    [Required(ErrorMessage = "Identifier is required.")]
    [StringLength(256, MinimumLength = 3, ErrorMessage = "Identifier must be between 3 and 256 characters.")]
    public string Identifier { get; init; } = default!;

    
    [Required(ErrorMessage = "OTP code is required.")]
    [StringLength(10, MinimumLength = 4, ErrorMessage = "OTP must be between 4 and 10 characters.")]
    public string Otp { get; init; } = default!;
}
