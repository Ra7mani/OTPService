using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using OTPService.Application.Interfaces;
using OTPService.Application.Settings;

namespace OTPService.Infrastructure.Services;


internal sealed class OtpHashingService : IOtpHashingService
{
    private readonly byte[] _keyBytes;

    public OtpHashingService(IOptions<OtpSettings> options)
    {
        var secret = options.Value.HashSecret;

        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException(
                "Otp:HashSecret is not configured. " +
                "Set a cryptographically random value in appsettings or a secret manager.");

        _keyBytes = Encoding.UTF8.GetBytes(secret);
    }

    /// <inheritdoc />
    public string Hash(string otp)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(otp, nameof(otp));

        var otpBytes = Encoding.UTF8.GetBytes(otp);

        using var hmac = new HMACSHA256(_keyBytes);
        var hashBytes = hmac.ComputeHash(otpBytes);

        // Base64-URL encode (no padding) for a safe, compact representation.
        return Convert.ToBase64String(hashBytes)
                      .TrimEnd('=')
                      .Replace('+', '-')
                      .Replace('/', '_');
    }

    /// <inheritdoc />
    public bool Verify(string otp, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        var computedHash = Hash(otp);

        // CryptographicOperations.FixedTimeEquals prevents timing side-channel attacks
        // by ensuring the comparison always takes the same amount of time.
        var computedBytes = Encoding.UTF8.GetBytes(computedHash);
        var storedBytes   = Encoding.UTF8.GetBytes(storedHash);

        return CryptographicOperations.FixedTimeEquals(computedBytes, storedBytes);
    }
}
