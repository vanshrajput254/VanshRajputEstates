using VanshRajputEstates.Domain.Entities;

namespace VanshRajputEstates.Domain.Interfaces;

public interface IEnquiryRepository
{
    Task<List<Enquiry>> GetAllAsync(CancellationToken ct = default);
    Task<List<Enquiry>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<Enquiry?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Enquiry enquiry, CancellationToken ct = default);
    void Update(Enquiry enquiry);
    void Remove(Enquiry enquiry);
}
