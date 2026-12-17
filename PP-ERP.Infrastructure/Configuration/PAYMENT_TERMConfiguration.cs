using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class PAYMENT_TERMConfiguration : IEntityTypeConfiguration<PAYMENT_TERM>
    {
        public void Configure(EntityTypeBuilder<PAYMENT_TERM> builder)
        {
            // Table name
            builder.ToTable(nameof(PAYMENT_TERM));

            // Primary key
            builder.HasKey(f => f.PAYMENT_TERM_ID);

            // Properties
            builder.Property(f => f.PAYMENT_TERM_CODE)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(f => f.PAYMENT_TERM_NAME)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(f => f.COMMENTS)
                .HasMaxLength(4000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index
            // รหัสต้องไม่ซ้ำในแถวที่ยังไม่ถูกลบ (soft-deleted rows may reuse the code)
            builder.HasIndex(f => f.PAYMENT_TERM_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0");
        }
    }
}
