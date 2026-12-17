using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class USER_ROLEConfiguration : IEntityTypeConfiguration<USER_ROLE>
    {
        public void Configure(EntityTypeBuilder<USER_ROLE> builder)
        {
            // Table name
            builder.ToTable(nameof(USER_ROLE));

            // Primary key
            builder.HasKey(f => f.USER_ROLE_ID);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // user 1 คนผูกกับ role เดิมได้แค่แถวเดียว (ถอด/คืน role ใช้ IS_DELETE)
            builder.HasIndex(f => new { f.USER_ID, f.ROLE_ID })
                .IsUnique();

            // Relationships
            builder.HasOne(f => f.USER)
                .WithMany()
                .HasForeignKey(f => f.USER_ID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.ROLE)
                .WithMany(r => r.USER_ROLES)
                .HasForeignKey(f => f.ROLE_ID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
