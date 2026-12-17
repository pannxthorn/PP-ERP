using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class UOMConfiguration : IEntityTypeConfiguration<UOM>
    {
        public void Configure(EntityTypeBuilder<UOM> builder)
        {
            // Table name
            builder.ToTable(nameof(UOM));

            // Primary key
            builder.HasKey(f => f.UOM_ID);

            // Properties
            builder.Property(f => f.UOM_CODE)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(f => f.UOM_NAME)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(f => f.UOM_NAME_ENG)
                .HasMaxLength(100);

            builder.Property(f => f.COMMENTS)
                .HasMaxLength(4000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // Index
            // รหัสต้องไม่ซ้ำในแถวที่ยังไม่ถูกลบ (soft-deleted rows may reuse the code)
            builder.HasIndex(f => f.UOM_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0");
        }
    }
}
