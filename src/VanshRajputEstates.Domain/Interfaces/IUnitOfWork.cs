namespace VanshRajputEstates.Domain.Interfaces;

public interface IUnitOfWork
{
    IProjectRepository Projects { get; }
    IEnquiryRepository Enquiries { get; }
    IFavoriteRepository Favorites { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
