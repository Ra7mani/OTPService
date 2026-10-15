using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OTPService.Application.DTOs;
using OTPService.Application.Interfaces;
using OTPService.Application.Settings;
using OTPService.Domain.Entities;

namespace OTPService.Infrastructure.Services;


internal sealed class OtpService : IOtpService
{
    private readonly IOtpRepository     _repository;
    private readonly IOtpHashingService _hasher;
    private readonly ISmsService        _smsService;
    private readonly OtpSettings        _settings;
    private readonly ILogger<OtpService> _logger;

    public OtpService(
        IOtpRepository       repository,
        IOtpHashingService   hasher,
        ISmsService          smsService,
        IOptions<OtpSettings> options,
        ILogger<OtpService>  logger)
    {
        _repository = repository;
        _hasher     = hasher;
        _smsService = smsService;
        _settings   = options.Value;
        _logger     = logger;
    }


    public async Task<SendOtpResult> GenerateAndStoreAsync(
        string identifier,
        CancellationToken cancellationToken = default)
    {
        var normalizedId = identifier.Trim().ToLowerInvariant();

        // Resend cooldown: reject if an active entry was created recently.
        var existing = await _repository.GetAsync(normalizedId, cancellationToken);
        if (existing is not null && existing.IsActive())
        {
            var elapsed    = (DateTime.UtcNow - existing.CreatedAt).TotalSeconds;
            var retryAfter = (int)Math.Ceiling(_settings.ResendCooldownSeconds - elapsed);

            if (retryAfter > 0)
            {
                _logger.LogWarning(
                    "OTP resend blocked for {Identifier}. Retry after {Seconds}s.",
                    normalizedId, retryAfter);

                return SendOtpResult.CooldownActive(retryAfter);
            }
        }

        // Generate a CSPRNG numeric OTP and hash it before storage.
        var plainOtp  = GenerateNumericOtp(_settings.OtpLength);
        var hashedOtp = _hasher.Hash(plainOtp);
        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes);
        var entry     = OtpEntry.Create(normalizedId, hashedOtp, expiresAt);

        await _repository.SaveAsync(normalizedId, entry, cancellationToken);

        // Send the plain OTP via SMS. The plain value is never persisted.
        try
        {
            var smsBody = $"Your verification code is: {plainOtp}. " +
                          $"Valid for {_settings.ExpirationMinutes} minute(s). Do not share it.";

            await _smsService.SendAsync(identifier.Trim(), smsBody, cancellationToken);

            _logger.LogInformation(
                "OTP generated and SMS sent for {Identifier}. Expires at {ExpiresAt} UTC.",
                normalizedId, expiresAt);
        }
        catch (Exception ex)
        {
            // SMS delivery failed — remove the stored entry so the user can retry cleanly.
            await _repository.RemoveAsync(normalizedId, cancellationToken);

            _logger.LogError(ex,
                "SMS delivery failed for {Identifier}. OTP entry rolled back.", normalizedId);

            return SendOtpResult.Fail("Failed to send the OTP via SMS. Please try again.");
        }

        return SendOtpResult.Ok();
    }

    

    public async Task<VerifyOtpResult> VerifyAsync(
        string identifier,
        string otp,
        CancellationToken cancellationToken = default)
    {
        var normalizedId = identifier.Trim().ToLowerInvariant();

        var entry = await _repository.GetAsync(normalizedId, cancellationToken);

        if (entry is null)
        {
            _logger.LogWarning("Verification failed for {Identifier}: no OTP found.", normalizedId);
            return VerifyOtpResult.Fail("No OTP was found for this identifier.");
        }

        if (entry.IsExpired())
        {
            await _repository.RemoveAsync(normalizedId, cancellationToken);
            _logger.LogWarning("Verification failed for {Identifier}: OTP expired.", normalizedId);
            return VerifyOtpResult.Fail("The OTP has expired. Please request a new one.");
        }

        if (entry.IsUsed)
        {
            await _repository.RemoveAsync(normalizedId, cancellationToken);
            _logger.LogWarning("Verification failed for {Identifier}: OTP already used.", normalizedId);
            return VerifyOtpResult.Fail("This OTP has already been used.");
        }

        if (entry.AttemptCount >= _settings.MaxAttempts)
        {
            await _repository.RemoveAsync(normalizedId, cancellationToken);
            _logger.LogWarning(
                "OTP locked for {Identifier} after {Attempts} failed attempts.",
                normalizedId, entry.AttemptCount);
            return VerifyOtpResult.Fail("Too many failed attempts. Please request a new OTP.");
        }

        if (!_hasher.Verify(otp, entry.HashedOtp))
        {
            entry.IncrementAttempts();
            await _repository.SaveAsync(normalizedId, entry, cancellationToken);

            var remaining = _settings.MaxAttempts - entry.AttemptCount;

            _logger.LogWarning(
                "Verification failed for {Identifier}. Attempts: {Count}/{Max}.",
                normalizedId, entry.AttemptCount, _settings.MaxAttempts);

            return VerifyOtpResult.Fail("Invalid OTP code.", remaining);
        }

        // Success — consume and clean up.
        entry.MarkAsUsed();
        await _repository.RemoveAsync(normalizedId, cancellationToken);

        _logger.LogInformation("OTP verified successfully for {Identifier}.", normalizedId);
        return VerifyOtpResult.Ok();
    }

    

    private static string GenerateNumericOtp(int length)
    {
        var upperBound = (int)Math.Pow(10, length);
        var value      = RandomNumberGenerator.GetInt32(0, upperBound);
        return value.ToString($"D{length}");
    }
}
