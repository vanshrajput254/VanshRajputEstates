using Microsoft.EntityFrameworkCore;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Infrastructure.Persistence.Repositories;

public class EnquiryRepository : IEnquiryRepository
{
    private readonly AppDbContext _context;

    public EnquiryRepository(AppDbContext context) => _context = context;

    public async Task<List<Enquiry>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Enquiries.OrderByDescending(e => e.CreatedAt).ToListAsync(ct);

    public async Task<List<Enquiry>> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        await _context.Enquiries
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

    public async Task<Enquiry?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Enquiries.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task AddAsync(Enquiry enquiry, CancellationToken ct = default) =>
        await _context.Enquiries.AddAsync(enquiry, ct);

    public void Update(Enquiry enquiry) => _context.Enquiries.Update(enquiry);

    public void Remove(Enquiry enquiry) => _context.Enquiries.Remove(enquiry);
}
