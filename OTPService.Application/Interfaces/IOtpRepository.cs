using OTPService.Domain.Entities;

namespace OTPService.Application.Interfaces;

public interface IOtpRepository
{
   
    Task<OtpEntry?> GetAsync(string identifier, CancellationToken cancellationToken = default);

    
    Task SaveAsync(string identifier, OtpEntry entry, CancellationToken cancellationToken = default);

       Task RemoveAsync(string identifier, CancellationToken cancellationToken = default);
}
