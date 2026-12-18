using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class PURCHASE_ORDER_LINEConfiguration : IEntityTypeConfiguration<PURCHASE_ORDER_LINE>
    {
        public void Configure(EntityTypeBuilder<PURCHASE_ORDER_LINE> builder)
        {
            builder.ToTable(nameof(PURCHASE_ORDER_LINE));
            builder.HasKey(f => f.PURCHASE_ORDER_LINE_ID);

            builder.Property(f => f.PRODUCT_CODE).HasMaxLength(50);
            builder.Property(f => f.PRODUCT_NAME).HasMaxLength(300);
            builder.Property(f => f.UOM_NAME).HasMaxLength(300);
            builder.Property(f => f.QTY).Money();
            builder.Property(f => f.UNIT_PRICE).Money();
            builder.Property(f => f.DISCOUNT).Money();
            builder.Property(f => f.AMOUNT).Money();
            builder.Property(f => f.RECEIVED_QTY).Money();
            builder.Property(f => f.REMARK).HasMaxLength(1000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasOne(f => f.PURCHASE_ORDER).WithMany(h => h.LINES).HasForeignKey(f => f.PURCHASE_ORDER_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.PURCHASE_REQUEST_LINE).WithMany().HasForeignKey(f => f.PURCHASE_REQUEST_LINE_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.PRODUCT).WithMany().HasForeignKey(f => f.PRODUCT_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.UOM).WithMany().HasForeignKey(f => f.UOM_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
