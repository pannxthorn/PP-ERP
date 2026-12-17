using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class DOCUMENT_RUNNINGConfiguration : IEntityTypeConfiguration<DOCUMENT_RUNNING>
    {
        public void Configure(EntityTypeBuilder<DOCUMENT_RUNNING> builder)
        {
            // Table name
            builder.ToTable(nameof(DOCUMENT_RUNNING));

            // Primary key
            builder.HasKey(f => f.DOCUMENT_RUNNING_ID);

            // Properties
            builder.Property(f => f.DOCUMENT_TYPE)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(f => f.PERIOD)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(f => f.RESET_TYPE)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(f => f.PREFIX)
                .HasMaxLength(20);

            builder.Property(f => f.FORMAT)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index: one counter per company / branch / document type / period
            // (SQL Server unique index treats NULLs as equal, so GLOBAL counters are unique too)
            builder.HasIndex(f => new { f.COMPANY_ID, f.BRANCH_ID, f.DOCUMENT_TYPE, f.PERIOD, f.DOCUMENT_RUNNING_SETTING_ID })
                .IsUnique()
                .HasFilter(null);

            // Relationships
            builder.HasOne<DOCUMENT_RUNNING_SETTING>()
                .WithMany()
                .HasForeignKey(f => f.DOCUMENT_RUNNING_SETTING_ID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // COMPANY_ID / BRANCH_ID เป็น null สำหรับรหัส master data (scope GLOBAL)
            builder.HasOne(f => f.COMPANY)
                .WithMany()
                .HasForeignKey(f => f.COMPANY_ID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.BRANCH)
                .WithMany()
                .HasForeignKey(f => f.BRANCH_ID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
