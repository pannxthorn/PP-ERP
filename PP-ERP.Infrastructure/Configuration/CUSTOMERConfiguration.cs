using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class CUSTOMERConfiguration : IEntityTypeConfiguration<CUSTOMER>
    {
        public void Configure(EntityTypeBuilder<CUSTOMER> builder)
        {
            // Table name
            builder.ToTable(nameof(CUSTOMER));

            // Primary key
            builder.HasKey(f => f.CUSTOMER_ID);

            // Properties
            builder.Property(f => f.CUSTOMER_CODE)
                .HasMaxLength(50);

            builder.Property(f => f.CUSTOMER_NAME)
                .HasMaxLength(300);

            builder.Property(f => f.CUSTOMER_NAME_ENG)
                .HasMaxLength(300);

            builder.Property(f => f.CUSTOMER_FULLNAME)
                .HasMaxLength(300);

            builder.Property(f => f.CUSTOMER_FULLNAME_ENG)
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

            builder.Property(f => f.CREDIT_LIMIT)
                .HasPrecision(18, 2);

            builder.Property(f => f.COMMENTS)
                .HasMaxLength(4000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index
            // รหัสต้องไม่ซ้ำในแถวที่ยังไม่ถูกลบ (soft-deleted rows may reuse the code)
            builder.HasIndex(f => f.CUSTOMER_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0 AND [CUSTOMER_CODE] IS NOT NULL");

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
