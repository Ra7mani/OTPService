using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OTPService.Application.Interfaces;
using OTPService.Application.Settings;
using Vonage;
using Vonage.Messaging;
using Vonage.Request;

namespace OTPService.Infrastructure.Services;


internal sealed class VonageSmsService : ISmsService
{
    private readonly VonageClient _client;
    private readonly SmsSettings  _settings;
    private readonly ILogger<VonageSmsService> _logger;

    public VonageSmsService(IOptions<SmsSettings> options, ILogger<VonageSmsService> logger)
    {
        _settings = options.Value;
        _logger   = logger;

        var credentials = Credentials.FromApiKeyAndSecret(_settings.ApiKey, _settings.ApiSecret);
        _client = new VonageClient(credentials);
    }

    /// <inheritdoc />
    public async Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        var request = new SendSmsRequest
        {
            To   = phoneNumber,
            From = _settings.FromName,
            Text = message
        };

        var response = await _client.SmsClient.SendAnSmsAsync(request);

        // Vonage returns a list of message parts (one per SMS segment).
        var part = response.Messages[0];

        if (part.Status != "0")
        {
            _logger.LogError(
                "Vonage SMS failed for {PhoneNumber}. Status: {Status}, Error: {Error}.",
                phoneNumber, part.Status, part.ErrorText);

            throw new InvalidOperationException(
                $"Vonage SMS delivery failed (status {part.Status}): {part.ErrorText}");
        }

        _logger.LogInformation(
            "SMS sent to {PhoneNumber} via Vonage. MessageId: {MessageId}.",
            phoneNumber, part.MessageId);
    }
}
