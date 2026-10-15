namespace OTPService.Application.Settings;


public sealed class OtpSettings
{
    public const string SectionName = "Otp";

    
    public int ExpirationMinutes { get; set; } = 2;

    
    public int OtpLength { get; set; } = 6;

    
    public int MaxAttempts { get; set; } = 5;

    
    public int ResendCooldownSeconds { get; set; } = 60;

    
    public string HashSecret { get; set; } = string.Empty;
}
