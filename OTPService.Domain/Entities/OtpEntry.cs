namespace OTPService.Domain.Entities;


public sealed class OtpEntry
{
    
    public string Identifier { get; private set; } = default!;

   
    public string HashedOtp { get; private set; } = default!;

    public DateTime ExpiresAt { get; private set; }

    
    public int AttemptCount { get; private set; }

    
    public bool IsUsed { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private OtpEntry() { }

    
    public static OtpEntry Create(string identifier, string hashedOtp, DateTime expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier, nameof(identifier));
        ArgumentException.ThrowIfNullOrWhiteSpace(hashedOtp, nameof(hashedOtp));

        if (expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Expiration must be in the future.", nameof(expiresAt));

        return new OtpEntry
        {
            Identifier  = identifier.Trim().ToLowerInvariant(),
            HashedOtp   = hashedOtp,
            ExpiresAt   = expiresAt,
            AttemptCount = 0,
            IsUsed      = false,
            CreatedAt   = DateTime.UtcNow
        };
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

    
    public bool IsActive() => !IsExpired() && !IsUsed;

  
    public void IncrementAttempts() => AttemptCount++;

   
    public void MarkAsUsed() => IsUsed = true;
}
