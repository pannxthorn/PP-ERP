using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class VENDORConfiguration : IEntityTypeConfiguration<VENDOR>
    {
        public void Configure(EntityTypeBuilder<VENDOR> builder)
        {
            // Table name
            builder.ToTable(nameof(VENDOR));

            // Primary key
            builder.HasKey(f => f.VENDOR_ID);

            // Properties
            builder.Property(f => f.VENDOR_CODE)
                .HasMaxLength(50);

            builder.Property(f => f.VENDOR_NAME)
                .HasMaxLength(300);

            builder.Property(f => f.VENDOR_NAME_ENG)
                .HasMaxLength(300);

            builder.Property(f => f.VENDOR_FULLNAME)
                .HasMaxLength(300);

            builder.Property(f => f.VENDOR_FULLNAME_ENG)
                .HasMaxLength(300);

            builder.Property(f => f.TAX_NO)
                .HasMaxLength(20);

            builder.Property(f => f.TAX_BRANCH_NO)
                .HasMaxLength(10);

            builder.Property(f => f.CONTACT_NAME)
                .HasMaxLength(200);

            builder.Property(f => f.PHONE)
                .HasMaxLength(100);

            builder.Property(f => f.EMAIL)
                .HasMaxLength(100);

            builder.Property(f => f.ADDRESS)
                .HasMaxLength(1000);

            builder.Property(f => f.COMMENTS)
                .HasMaxLength(4000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index
            // รหัสต้องไม่ซ้ำในแถวที่ยังไม่ถูกลบ (soft-deleted rows may reuse the code)
            builder.HasIndex(f => f.VENDOR_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0 AND [VENDOR_CODE] IS NOT NULL");

            // Relationships
            builder.HasOne(f => f.TITLE)
                .WithMany()
                .HasForeignKey(f => f.TITLE_ID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.PAYMENT_TERM)
                .WithMany()
                .HasForeignKey(f => f.PAYMENT_TERM_ID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
