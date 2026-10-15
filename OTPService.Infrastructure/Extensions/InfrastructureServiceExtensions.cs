using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OTPService.Application.Interfaces;
using OTPService.Application.Settings;
using OTPService.Infrastructure.Repositories;
using OTPService.Infrastructure.Services;

namespace OTPService.Infrastructure.Extensions;


public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddOtpInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── OTP settings ──────────────────────────────────────────────────────
        services.AddOptions<OtpSettings>()
                .Bind(configuration.GetSection(OtpSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

        // ── SMS settings (Vonage) ─────────────────────────────────────────────
        services.AddOptions<SmsSettings>()
                .Bind(configuration.GetSection(SmsSettings.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

        // ── IMemoryCache ──────────────────────────────────────────────────────
        services.AddMemoryCache();

        // ── Storage adapter — swap this line to use Redis, SQL, etc. ─────────
        services.AddSingleton<IOtpRepository, MemoryCacheOtpRepository>();

        // ── Hashing service ───────────────────────────────────────────────────
        services.AddSingleton<IOtpHashingService, OtpHashingService>();

        // ── SMS service — swap this line for another provider if needed ─────
        services.AddSingleton<ISmsService, VonageSmsService>();

        // ── Main use-case service ─────────────────────────────────────────────
        services.AddScoped<IOtpService, OtpService>();

        return services;
    }
}
