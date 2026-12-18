using System.Globalization;
using System.Resources;
using Syncfusion.Blazor;

namespace PP_ERP.WEB.Services.Ui
{
    /// <summary>
    /// Thai text for the Syncfusion components we use (grid, pager, dropdowns), so the whole UI is in one language.
    /// Keys that are not listed fall back to Syncfusion's English default. Add keys here when a new component shows English text.
    /// We do not switch the app culture to th-TH because that also changes number/date formats (Buddhist year) everywhere.
    /// </summary>
    public class SyncfusionThaiLocalizer : ISyncfusionStringLocalizer
    {
        private static readonly Dictionary<string, string> Texts = new()
        {
            // Pager
            ["Pager_PagerDropDown"] = "รายการต่อหน้า",
            ["Pager_CurrentPageInfo"] = "หน้า {0} จาก {1}",
            ["Pager_TotalItemsInfo"] = "({0} รายการ)",
            ["Pager_Page"] = "หน้า",
            ["Pager_Of"] = "จาก",
            ["Pager_Pages"] = "หน้า",
            ["Pager_All"] = "ทั้งหมด",
            ["Pager_FirstPageTooltip"] = "หน้าแรก",
            ["Pager_PreviousPageTooltip"] = "หน้าก่อนหน้า",
            ["Pager_NextPageTooltip"] = "หน้าถัดไป",
            ["Pager_LastPageTooltip"] = "หน้าสุดท้าย",
            ["Pager_PreviousPagerTooltip"] = "ชุดหน้าก่อนหน้า",
            ["Pager_NextPagerTooltip"] = "ชุดหน้าถัดไป",
            ["Pager_PagerDropDownPlaceHolder"] = "รายการต่อหน้า",

            // DatePicker
            ["DatePicker_Today"] = "วันนี้",
            ["DatePicker_Placeholder"] = "เลือกวันที่",

            // Grid
            ["Grid_EmptyRecord"] = "ไม่มีข้อมูล",
            ["Grid_Item"] = "รายการ",
            ["Grid_Items"] = "รายการ",
            ["Grid_FilterButton"] = "กรอง",
            ["Grid_ClearButton"] = "ล้าง",
            ["Grid_OKButton"] = "ตกลง",
            ["Grid_CancelButton"] = "ยกเลิก",
            ["Grid_Cancel"] = "ยกเลิก",
            ["Grid_Close"] = "ปิด",
            ["Grid_Search"] = "ค้นหา",
            ["Grid_ClearFilter"] = "ล้างตัวกรอง",
            ["Grid_SelectAll"] = "เลือกทั้งหมด",
            ["Grid_Blanks"] = "ค่าว่าง",
            ["Grid_True"] = "ใช่",
            ["Grid_False"] = "ไม่ใช่",
            ["Grid_Ascending"] = "น้อยไปมาก",
            ["Grid_Descending"] = "มากไปน้อย",
            ["Grid_SortAscending"] = "เรียงน้อยไปมาก",
            ["Grid_SortDescending"] = "เรียงมากไปน้อย",
            ["Grid_None"] = "ไม่มี",
            ["Grid_StartsWith"] = "ขึ้นต้นด้วย",
            ["Grid_EndsWith"] = "ลงท้ายด้วย",
            ["Grid_Contains"] = "มีคำว่า",
            ["Grid_Equal"] = "เท่ากับ",
            ["Grid_NotEqual"] = "ไม่เท่ากับ",
            ["Grid_LessThan"] = "น้อยกว่า",
            ["Grid_LessThanOrEqual"] = "น้อยกว่าหรือเท่ากับ",
            ["Grid_GreaterThan"] = "มากกว่า",
            ["Grid_GreaterThanOrEqual"] = "มากกว่าหรือเท่ากับ",
            ["Grid_ChooseDate"] = "เลือกวันที่",
            ["Grid_EnterValue"] = "กรอกค่า",
            ["Grid_FilterMenu"] = "ตัวกรอง",
            ["Grid_NoResult"] = "ไม่พบข้อมูล",

            // Dropdowns
            ["DropDownList_NoRecordsTemplate"] = "ไม่พบข้อมูล",
            ["DropDownList_ActionFailureTemplate"] = "โหลดข้อมูลไม่สำเร็จ",
            ["ComboBox_NoRecordsTemplate"] = "ไม่พบข้อมูล",
            ["ComboBox_ActionFailureTemplate"] = "โหลดข้อมูลไม่สำเร็จ",
            ["MultiSelect_NoRecordsTemplate"] = "ไม่พบข้อมูล",
            ["MultiSelect_ActionFailureTemplate"] = "โหลดข้อมูลไม่สำเร็จ",
            ["MultiSelect_SelectAllText"] = "เลือกทั้งหมด",
            ["MultiSelect_UnSelectAllText"] = "ยกเลิกเลือกทั้งหมด",
            ["MultiSelect_OverflowCountTemplate"] = "+${count} รายการ",
            ["MultiSelect_TotalCountTemplate"] = "เลือก ${count} รายการ",

            // Uploader
            ["Uploader_Browse"] = "เลือกไฟล์",
            ["Uploader_DropFilesHint"] = "หรือลากไฟล์มาวางที่นี่",
        };

        public ResourceManager ResourceManager { get; } = new DictionaryResourceManager();

        public string GetText(string key) => Texts.TryGetValue(key, out var text) ? text : null!;

        private sealed class DictionaryResourceManager : ResourceManager
        {
            public override string? GetString(string name) => Texts.TryGetValue(name, out var text) ? text : null;
            public override string? GetString(string name, CultureInfo? culture) => GetString(name);
        }
    }
}
