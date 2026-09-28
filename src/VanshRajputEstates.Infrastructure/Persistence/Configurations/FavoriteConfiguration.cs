using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VanshRajputEstates.Domain.Entities;

namespace VanshRajputEstates.Infrastructure.Persistence.Configurations;

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.UserId).IsRequired();
        builder.HasIndex(f => new { f.UserId, f.ProjectId }).IsUnique();
    }
}
