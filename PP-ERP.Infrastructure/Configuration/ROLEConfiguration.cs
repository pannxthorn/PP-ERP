using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class ROLEConfiguration : IEntityTypeConfiguration<ROLE>
    {
        public void Configure(EntityTypeBuilder<ROLE> builder)
        {
            // Table name
            builder.ToTable(nameof(ROLE));

            // Primary key
            builder.HasKey(f => f.ROLE_ID);

            // Properties
            builder.Property(f => f.ROLE_CODE)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(f => f.ROLE_NAME)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(f => f.DESCRIPTION)
                .HasMaxLength(1000);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // ROLE_CODE ห้ามซ้ำ (เฉพาะรายการที่ยังไม่ถูกลบ)
            builder.HasIndex(f => f.ROLE_CODE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0");

            // Seed: Role ผู้ดูแลระบบ (มีสิทธิ์ทุกอย่าง)
            var seedDate = new DateTime(2026, 1, 1);
            builder.HasData(new ROLE
            {
                ROLE_ID = 1,
                ROLE_CODE = "ADMIN",
                ROLE_NAME = "Administrator",
                DESCRIPTION = "ผู้ดูแลระบบ มีสิทธิ์ทุกเมนู",
                IS_SYSTEM_ADMIN = true,
                IS_ACTIVE = true,
                IS_DELETE = false,
                CREATED_BY_ID = 1,
                CREATED_DATE = seedDate,
                LAST_UPDATE_ID = 1,
                LAST_UPDATE_DATE = seedDate,
                ROW_UN = new Guid("6f1c2b3a-0d4e-4c55-9a1b-2c3d4e5f6a7b")
            });
        }
    }
}
