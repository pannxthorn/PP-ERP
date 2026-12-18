using System.Globalization;

namespace PP_ERP.WEB.Services.Ui
{
    /// <summary>วันที่สำหรับแสดงผล (พ.ศ.) เช่น 18 ธ.ค. 2569 ช่องกรอกวันที่ยังใช้ปฏิทินปกติของแอป</summary>
    public static class ThaiDate
    {
        private static readonly CultureInfo Thai = new("th-TH");

        public static string Short(DateTime? date) => date?.ToString("d MMM yyyy", Thai) ?? "-";

        public static string WithTime(DateTime? date) => date?.ToString("d MMM yyyy HH:mm", Thai) ?? "-";
    }
}
