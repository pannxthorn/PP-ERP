using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class GOODS_RECEIPTConfiguration : IEntityTypeConfiguration<GOODS_RECEIPT>
    {
        public void Configure(EntityTypeBuilder<GOODS_RECEIPT> builder)
        {
            builder.ToTable(nameof(GOODS_RECEIPT));
            builder.HasKey(f => f.GOODS_RECEIPT_ID);

            builder.Property(f => f.GOODS_RECEIPT_NO).HasMaxLength(50).IsRequired();
            builder.Property(f => f.VENDOR_CODE).HasMaxLength(50);
            builder.Property(f => f.VENDOR_FULLNAME).HasMaxLength(300);
            builder.Property(f => f.PURCHASE_ORDER_NO).HasMaxLength(50);
            builder.Property(f => f.VENDOR_INVOICE_NO).HasMaxLength(100);
            builder.Property(f => f.VAT_TYPE).HasMaxLength(20).IsRequired().HasDefaultValue("EXCLUDE");
            builder.Property(f => f.VAT_RATE).Money();
            builder.Property(f => f.SUB_TOTAL).Money();
            builder.Property(f => f.DISCOUNT).Money();
            builder.Property(f => f.PRICE_AFTER_DISCOUNT).Money();
            builder.Property(f => f.PRICE_BEFORE_VAT).Money();
            builder.Property(f => f.VAT).Money();
            builder.Property(f => f.PRICE_AFTER_VAT).Money();
            builder.Property(f => f.GRAND_TOTAL).Money();
            builder.Property(f => f.REMARK).HasMaxLength(4000);
            builder.Property(f => f.DOCUMENT_STATUS_CODE).HasMaxLength(50);
            builder.Property(f => f.DOCUMENT_STATUS_NAME).HasMaxLength(300);
            builder.Property(f => f.DOCUMENT_STATUS_REASON).HasMaxLength(4000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasIndex(f => new { f.COMPANY_ID, f.BRANCH_ID, f.GOODS_RECEIPT_NO }).IsUnique();

            builder.HasOne(f => f.COMPANY).WithMany().HasForeignKey(f => f.COMPANY_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.BRANCH).WithMany().HasForeignKey(f => f.BRANCH_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.VENDOR).WithMany().HasForeignKey(f => f.VENDOR_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.PURCHASE_ORDER).WithMany().HasForeignKey(f => f.PURCHASE_ORDER_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.DOCUMENT_STATUS).WithMany().HasForeignKey(f => f.DOCUMENT_STATUS_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(f => f.LINES).WithOne(l => l.GOODS_RECEIPT).HasForeignKey(l => l.GOODS_RECEIPT_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class GOODS_RECEIPT_LINEConfiguration : IEntityTypeConfiguration<GOODS_RECEIPT_LINE>
    {
        public void Configure(EntityTypeBuilder<GOODS_RECEIPT_LINE> builder)
        {
            builder.ToTable(nameof(GOODS_RECEIPT_LINE));
            builder.HasKey(f => f.GOODS_RECEIPT_LINE_ID);

            builder.Property(f => f.PRODUCT_CODE).HasMaxLength(50);
            builder.Property(f => f.PRODUCT_NAME).HasMaxLength(300);
            builder.Property(f => f.UOM_NAME).HasMaxLength(300);
            builder.Property(f => f.QTY).Money();
            builder.Property(f => f.UNIT_PRICE).Money();
            builder.Property(f => f.DISCOUNT).Money();
            builder.Property(f => f.AMOUNT).Money();
            builder.Property(f => f.REMARK).HasMaxLength(1000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasOne(f => f.PURCHASE_ORDER_LINE).WithMany().HasForeignKey(f => f.PURCHASE_ORDER_LINE_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.PRODUCT).WithMany().HasForeignKey(f => f.PRODUCT_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.UOM).WithMany().HasForeignKey(f => f.UOM_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
