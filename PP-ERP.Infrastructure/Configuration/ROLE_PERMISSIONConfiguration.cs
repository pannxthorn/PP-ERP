using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class ROLE_PERMISSIONConfiguration : IEntityTypeConfiguration<ROLE_PERMISSION>
    {
        public void Configure(EntityTypeBuilder<ROLE_PERMISSION> builder)
        {
            // Table name
            builder.ToTable(nameof(ROLE_PERMISSION));

            // Primary key
            builder.HasKey(f => f.ROLE_PERMISSION_ID);

            // Properties
            builder.Property(f => f.PERMISSION_CODE)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // 1 role มี permission code ซ้ำได้แค่แถวเดียว (ลบ/คืนสิทธิ์ใช้ IS_DELETE)
            builder.HasIndex(f => new { f.ROLE_ID, f.PERMISSION_CODE })
                .IsUnique();

            // Relationships
            builder.HasOne(f => f.ROLE)
                .WithMany(r => r.ROLE_PERMISSIONS)
                .HasForeignKey(f => f.ROLE_ID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
