using Core.Entities.Auth;
using Core.Entities.Organ;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class OrganizationMemberConfiguration : IEntityTypeConfiguration<OrganizationMember>
{
    public void Configure(EntityTypeBuilder<OrganizationMember> builder)
    {
        builder.ToTable("OrganizationMembers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnType("bigint");

        builder.Property(x => x.OrganizationId)
            .IsRequired()
            .HasColumnType("bigint");

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasColumnType("bigint");

        builder.Property(x => x.Role)
            .IsRequired()
            .HasColumnType("int");

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasColumnType("bit");

        builder.Property(x => x.CreatedDate)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.LastUpdateDate)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Enforce one membership record per user per organization
        builder.HasIndex(x => new { x.OrganizationId, x.UserId })
            .IsUnique()
            .HasDatabaseName("IX_OrganizationMembers_OrganizationId_UserId");
    }
}
