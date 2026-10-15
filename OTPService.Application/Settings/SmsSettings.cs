using System.ComponentModel.DataAnnotations;

namespace OTPService.Application.Settings;


public sealed class SmsSettings
{
    public const string SectionName = "Sms";

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Required]
    public string ApiSecret { get; set; } = string.Empty;

    
    [Required]
    public string FromName { get; set; } = string.Empty;
}
