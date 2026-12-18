using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PP_ERP.Infrastructure.Configuration
{
    /// <summary>ค่าคอนฟิกที่ใช้ซ้ำในเอกสารฝั่งซื้อ (PR / PO / GR)</summary>
    internal static class PurchaseConfigurationExtensions
    {
        public static PropertyBuilder<decimal> Money(this PropertyBuilder<decimal> property) => property.HasColumnType("decimal(18,4)");
    }
}
