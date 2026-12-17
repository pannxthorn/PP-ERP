using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class PRODUCTConfiguration : IEntityTypeConfiguration<PRODUCT>
    {
        public void Configure(EntityTypeBuilder<PRODUCT> builder)
        {
            // Table name
            builder.ToTable(nameof(PRODUCT));

            // Primary key
            builder.HasKey(f => f.PRODUCT_ID);

            // Properties
            builder.Property(f => f.PRODUCT_CODE)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(f => f.PRODUCT_NAME)
                .HasMaxLength(300)
                .IsRequired();

            builder.Property(f => f.PRODUCT_NAME_ENG)
                .HasMaxLength(300);

            builder.Property(f => f.BARCODE)
                .HasMaxLength(50);

            builder.Property(f => f.PURCHASE_PRICE)
                .HasPrecision(18, 4);

            builder.Property(f => f.SALE_PRICE)
                .HasPrecision(18, 4);

            builder.Property(f => f.COMMENTS)
                .HasMaxLength(4000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index
            // รหัสต้องไม่ซ้ำในแถวที่ยังไม่ถูกลบ (soft-deleted rows may reuse the code)
            builder.HasIndex(f => f.PRODUCT_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0");

            // Relationships
            builder.HasOne(f => f.UOM)
                .WithMany()
                .HasForeignKey(f => f.UOM_ID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
