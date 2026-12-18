using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class PURCHASE_REQUESTConfiguration : IEntityTypeConfiguration<PURCHASE_REQUEST>
    {
        public void Configure(EntityTypeBuilder<PURCHASE_REQUEST> builder)
        {
            builder.ToTable(nameof(PURCHASE_REQUEST));
            builder.HasKey(f => f.PURCHASE_REQUEST_ID);

            builder.Property(f => f.PURCHASE_REQUEST_NO).HasMaxLength(50).IsRequired();
            builder.Property(f => f.REQUESTER_NAME).HasMaxLength(300);
            builder.Property(f => f.DEPARTMENT).HasMaxLength(300);
            builder.Property(f => f.TOTAL_AMOUNT).Money();
            builder.Property(f => f.REMARK).HasMaxLength(4000);
            builder.Property(f => f.DOCUMENT_STATUS_CODE).HasMaxLength(50);
            builder.Property(f => f.DOCUMENT_STATUS_NAME).HasMaxLength(300);
            builder.Property(f => f.DOCUMENT_STATUS_REASON).HasMaxLength(4000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            // เลขที่เอกสารไม่ซ้ำในบริษัท/สาขาเดียวกัน (ตรงกับขอบเขตของเลขรัน)
            builder.HasIndex(f => new { f.COMPANY_ID, f.BRANCH_ID, f.PURCHASE_REQUEST_NO }).IsUnique();

            builder.HasOne(f => f.COMPANY).WithMany().HasForeignKey(f => f.COMPANY_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.BRANCH).WithMany().HasForeignKey(f => f.BRANCH_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.DOCUMENT_STATUS).WithMany().HasForeignKey(f => f.DOCUMENT_STATUS_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(f => f.LINES).WithOne(l => l.PURCHASE_REQUEST).HasForeignKey(l => l.PURCHASE_REQUEST_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class PURCHASE_REQUEST_LINEConfiguration : IEntityTypeConfiguration<PURCHASE_REQUEST_LINE>
    {
        public void Configure(EntityTypeBuilder<PURCHASE_REQUEST_LINE> builder)
        {
            builder.ToTable(nameof(PURCHASE_REQUEST_LINE));
            builder.HasKey(f => f.PURCHASE_REQUEST_LINE_ID);

            builder.Property(f => f.PRODUCT_CODE).HasMaxLength(50);
            builder.Property(f => f.PRODUCT_NAME).HasMaxLength(300);
            builder.Property(f => f.UOM_NAME).HasMaxLength(300);
            builder.Property(f => f.QTY).Money();
            builder.Property(f => f.UNIT_PRICE).Money();
            builder.Property(f => f.AMOUNT).Money();
            builder.Property(f => f.ORDERED_QTY).Money();
            builder.Property(f => f.REMARK).HasMaxLength(1000);
            builder.Property(f => f.ROW_UN).HasDefaultValueSql("NEWID()");

            builder.HasOne(f => f.PRODUCT).WithMany().HasForeignKey(f => f.PRODUCT_ID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(f => f.UOM).WithMany().HasForeignKey(f => f.UOM_ID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
