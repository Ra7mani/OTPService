namespace OTPService.Application.Interfaces;


public interface IOtpHashingService
{
    string Hash(string otp);

    bool Verify(string otp, string storedHash);
}
