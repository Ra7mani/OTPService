using System.ComponentModel.DataAnnotations;

namespace OTPService.Application.DTOs;


public sealed record SendOtpRequest
{
    
    [Required(ErrorMessage = "Identifier is required.")]
    [StringLength(256, MinimumLength = 3, ErrorMessage = "Identifier must be between 3 and 256 characters.")]
    public string Identifier { get; init; } = default!;
}
