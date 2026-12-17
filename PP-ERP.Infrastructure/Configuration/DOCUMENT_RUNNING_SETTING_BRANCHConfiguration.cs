using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class DOCUMENT_RUNNING_SETTING_BRANCHConfiguration : IEntityTypeConfiguration<DOCUMENT_RUNNING_SETTING_BRANCH>
    {
        public void Configure(EntityTypeBuilder<DOCUMENT_RUNNING_SETTING_BRANCH> builder)
        {
            builder.ToTable(nameof(DOCUMENT_RUNNING_SETTING_BRANCH));

            builder.HasKey(f => f.DOCUMENT_RUNNING_SETTING_BRANCH_ID);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // one link row per setting + branch (soft-deleted / reactivated on sync)
            builder.HasIndex(f => new { f.DOCUMENT_RUNNING_SETTING_ID, f.BRANCH_ID })
                .IsUnique();

            builder.HasOne(f => f.DOCUMENT_RUNNING_SETTING)
                .WithMany(f => f.BRANCHES)
                .HasForeignKey(f => f.DOCUMENT_RUNNING_SETTING_ID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.BRANCH)
                .WithMany()
                .HasForeignKey(f => f.BRANCH_ID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
