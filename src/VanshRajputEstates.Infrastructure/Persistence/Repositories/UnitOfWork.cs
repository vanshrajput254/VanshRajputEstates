using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IProjectRepository Projects { get; }
    public IEnquiryRepository Enquiries { get; }
    public IFavoriteRepository Favorites { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Projects = new ProjectRepository(context);
        Enquiries = new EnquiryRepository(context);
        Favorites = new FavoriteRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
