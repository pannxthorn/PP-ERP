using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Configuration
{
    public class DOCUMENT_RUNNING_SETTINGConfiguration : IEntityTypeConfiguration<DOCUMENT_RUNNING_SETTING>
    {
        public void Configure(EntityTypeBuilder<DOCUMENT_RUNNING_SETTING> builder)
        {
            builder.ToTable(nameof(DOCUMENT_RUNNING_SETTING));

            builder.HasKey(f => f.DOCUMENT_RUNNING_SETTING_ID);

            builder.Property(f => f.DOCUMENT_TYPE)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(f => f.PREFIX)
                .HasMaxLength(20);

            builder.Property(f => f.FORMAT)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(f => f.RESET_TYPE)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(f => f.ROW_UN)
                .HasDefaultValueSql("NEWID()");

            // one setting per document type
            builder.HasIndex(f => f.DOCUMENT_TYPE)
                .IsUnique()
                .HasFilter("[IS_DELETE] = 0");
        }
    }
}
