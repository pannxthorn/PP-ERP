using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class STOCK_TRANSACTIONConfiguration : IEntityTypeConfiguration<STOCK_TRANSACTION>
    {
        public void Configure(EntityTypeBuilder<STOCK_TRANSACTION> builder)
        {
            builder.ToTable(nameof(STOCK_TRANSACTION));
            builder.HasKey(f => f.STOCK_TRANSACTION_ID);

            builder.Property(f => f.TRANSACTION_DATE).HasColumnType("date");
            builder.Property(f => f.DOCUMENT_TYPE).HasMaxLength(20).IsRequired();
            builder.Property(f => f.DOCUMENT_NO).HasMaxLength(50);
            builder.Property(f => f.QTY_IN).Money();
            builder.Property(f => f.QTY_OUT).Money();
            builder.Property(f => f.QTY_REMAINING).Money();
            builder.Property(f => f.UNIT_COST).Money();
            builder.Property(f => f.COST_AMOUNT).Money();
            builder.Property(f => f.REMARK).HasMaxLength(1000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            // FIFO / บัตรสต็อก อ่านตาม บริษัท + สาขา + สินค้า + วันที่
            builder.HasIndex(f => new { f.COMPANY_ID, f.BRANCH_ID, f.PRODUCT_ID, f.TRANSACTION_DATE, f.STOCK_TRANSACTION_ID });
            builder.HasIndex(f => new { f.DOCUMENT_TYPE, f.DOCUMENT_ID });

            builder.HasOne(f => f.COMPANY).WithMany().HasForeignKey(f => f.COMPANY_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.BRANCH).WithMany().HasForeignKey(f => f.BRANCH_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.PRODUCT).WithMany().HasForeignKey(f => f.PRODUCT_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class STOCK_COST_ALLOCATIONConfiguration : IEntityTypeConfiguration<STOCK_COST_ALLOCATION>
    {
        public void Configure(EntityTypeBuilder<STOCK_COST_ALLOCATION> builder)
        {
            builder.ToTable(nameof(STOCK_COST_ALLOCATION));
            builder.HasKey(f => f.STOCK_COST_ALLOCATION_ID);

            builder.Property(f => f.QTY).Money();
            builder.Property(f => f.UNIT_COST).Money();
            builder.Property(f => f.COST_AMOUNT).Money();

            builder.HasIndex(f => f.OUT_TRANSACTION_ID);
            builder.HasIndex(f => f.IN_TRANSACTION_ID);

            builder.HasOne(f => f.OUT_TRANSACTION).WithMany().HasForeignKey(f => f.OUT_TRANSACTION_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.IN_TRANSACTION).WithMany().HasForeignKey(f => f.IN_TRANSACTION_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class STOCK_ADJUSTMENTConfiguration : IEntityTypeConfiguration<STOCK_ADJUSTMENT>
    {
        public void Configure(EntityTypeBuilder<STOCK_ADJUSTMENT> builder)
        {
            builder.ToTable(nameof(STOCK_ADJUSTMENT));
            builder.HasKey(f => f.STOCK_ADJUSTMENT_ID);

            builder.Property(f => f.STOCK_ADJUSTMENT_NO).HasMaxLength(50).IsRequired();
            builder.Property(f => f.REMARK).HasMaxLength(4000);
            builder.Property(f => f.DOCUMENT_STATUS_CODE).HasMaxLength(50);
            builder.Property(f => f.DOCUMENT_STATUS_NAME).HasMaxLength(300);
            builder.Property(f => f.DOCUMENT_STATUS_REASON).HasMaxLength(4000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasIndex(f => new { f.COMPANY_ID, f.BRANCH_ID, f.STOCK_ADJUSTMENT_NO }).IsUnique();

            builder.HasOne(f => f.COMPANY).WithMany().HasForeignKey(f => f.COMPANY_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.BRANCH).WithMany().HasForeignKey(f => f.BRANCH_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.DOCUMENT_STATUS).WithMany().HasForeignKey(f => f.DOCUMENT_STATUS_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(f => f.LINES).WithOne(l => l.STOCK_ADJUSTMENT).HasForeignKey(l => l.STOCK_ADJUSTMENT_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class STOCK_ADJUSTMENT_LINEConfiguration : IEntityTypeConfiguration<STOCK_ADJUSTMENT_LINE>
    {
        public void Configure(EntityTypeBuilder<STOCK_ADJUSTMENT_LINE> builder)
        {
            builder.ToTable(nameof(STOCK_ADJUSTMENT_LINE));
            builder.HasKey(f => f.STOCK_ADJUSTMENT_LINE_ID);

            builder.Property(f => f.ADJUST_TYPE).HasMaxLength(10).IsRequired();
            builder.Property(f => f.PRODUCT_CODE).HasMaxLength(50);
            builder.Property(f => f.PRODUCT_NAME).HasMaxLength(300);
            builder.Property(f => f.UOM_NAME).HasMaxLength(300);
            builder.Property(f => f.QTY).Money();
            builder.Property(f => f.UNIT_COST).Money();
            builder.Property(f => f.AMOUNT).Money();
            builder.Property(f => f.REMARK).HasMaxLength(1000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasOne(f => f.PRODUCT).WithMany().HasForeignKey(f => f.PRODUCT_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.UOM).WithMany().HasForeignKey(f => f.UOM_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
