namespace OTPService.Application.DTOs;


public sealed record SendOtpResult
{
    public bool Success { get; init; }

    
    public int? RetryAfterSeconds { get; init; }

    public string? ErrorMessage { get; init; }

    public static SendOtpResult Ok() =>
        new() { Success = true };

    public static SendOtpResult CooldownActive(int retryAfterSeconds) =>
        new() { Success = false, RetryAfterSeconds = retryAfterSeconds,
                ErrorMessage = $"Please wait {retryAfterSeconds}s before requesting a new OTP." };

    public static SendOtpResult Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}


public sealed record VerifyOtpResult
{
    public bool Success { get; init; }

    
    public int? RemainingAttempts { get; init; }

    public string? ErrorMessage { get; init; }

    public static VerifyOtpResult Ok() =>
        new() { Success = true };

    public static VerifyOtpResult Fail(string errorMessage, int? remainingAttempts = null) =>
        new() { Success = false, ErrorMessage = errorMessage, RemainingAttempts = remainingAttempts };
}
