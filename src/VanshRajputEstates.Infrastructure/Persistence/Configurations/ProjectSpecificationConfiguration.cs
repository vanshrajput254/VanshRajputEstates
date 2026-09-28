using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VanshRajputEstates.Domain.Entities;

namespace VanshRajputEstates.Infrastructure.Persistence.Configurations;

public class ProjectSpecificationConfiguration : IEntityTypeConfiguration<ProjectSpecification>
{
    public void Configure(EntityTypeBuilder<ProjectSpecification> builder)
    {
        builder.ToTable("ProjectSpecifications");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Label).HasMaxLength(150);
        builder.Property(s => s.Value).HasMaxLength(500);
    }
}
