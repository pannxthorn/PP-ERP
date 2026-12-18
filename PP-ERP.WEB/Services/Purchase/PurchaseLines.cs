using PP_ERP.DTO.Purchase;
using PP_ERP.WEB.Services.Ui;

namespace PP_ERP.WEB.Services.Purchase
{
    /// <summary>งานรายการสินค้าที่ใช้ร่วมกันในหน้า PR / PO / GR</summary>
    public static class PurchaseLines
    {
        public static PARAM_PURCHASE_LINE_DTO ToParam(RESULT_PURCHASE_LINE_DTO line) => new()
        {
            LINE_ID = line.LINE_ID,
            REF_LINE_ID = line.REF_LINE_ID,
            PRODUCT_ID = line.PRODUCT_ID,
            PRODUCT_CODE = line.PRODUCT_CODE,
            PRODUCT_NAME = line.PRODUCT_NAME,
            UOM_NAME = line.UOM_NAME,
            QTY = line.QTY,
            UNIT_PRICE = line.UNIT_PRICE,
            DISCOUNT = line.DISCOUNT,
            REMARK = line.REMARK
        };

        /// <summary>รายการจากเอกสารต้นทางที่ยังเหลือให้ดึง (จำนวนเริ่มต้น = คงเหลือ)</summary>
        public static List<PARAM_PURCHASE_LINE_DTO> FromSource(IEnumerable<RESULT_PURCHASE_LINE_DTO> sourceLines, bool keepDiscount)
            => sourceLines
                .Where(l => l.REMAINING_QTY > 0)
                .Select(l => new PARAM_PURCHASE_LINE_DTO
                {
                    REF_LINE_ID = l.LINE_ID,
                    PRODUCT_ID = l.PRODUCT_ID,
                    PRODUCT_CODE = l.PRODUCT_CODE,
                    PRODUCT_NAME = l.PRODUCT_NAME,
                    UOM_NAME = l.UOM_NAME,
                    QTY = l.REMAINING_QTY,
                    UNIT_PRICE = l.UNIT_PRICE,
                    // ส่วนลดต่อรายการคิดตามสัดส่วนจำนวนที่ดึง
                    DISCOUNT = keepDiscount && l.QTY > 0 ? Math.Round(l.DISCOUNT * l.REMAINING_QTY / l.QTY, 2) : 0,
                    REF_REMAINING_QTY = l.REMAINING_QTY,
                    REMARK = l.REMARK
                })
                .ToList();

        /// <summary>ตอนแก้ไขเอกสารที่ดึงมา: คงเหลือที่ดึงได้ = คงเหลือต้นทาง + จำนวนที่เอกสารนี้ใช้อยู่</summary>
        public static void FillRemaining(List<PARAM_PURCHASE_LINE_DTO> lines, IEnumerable<RESULT_PURCHASE_LINE_DTO> sourceLines)
        {
            var source = sourceLines.ToDictionary(l => l.LINE_ID);
            var ownQty = lines.Where(l => l.REF_LINE_ID != null).GroupBy(l => l.REF_LINE_ID!.Value).ToDictionary(g => g.Key, g => g.Sum(l => l.QTY));
            foreach (var line in lines.Where(l => l.REF_LINE_ID != null))
            {
                if (source.TryGetValue(line.REF_LINE_ID!.Value, out var src))
                    line.REF_REMAINING_QTY = src.REMAINING_QTY + ownQty[line.REF_LINE_ID.Value];
            }
        }

        /// <summary>ตรวจรายการก่อนบันทึก คืน index ของแถวที่ไม่ถูกต้อง และตั้งข้อความที่ key "LINES"</summary>
        public static HashSet<int> Validate(List<PARAM_PURCHASE_LINE_DTO> lines, FormErrors errors)
        {
            var invalid = new HashSet<int>();
            if (lines.Count == 0)
            {
                errors.Set("LINES", "กรุณาเพิ่มรายการสินค้าอย่างน้อย 1 รายการ");
                return invalid;
            }

            for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                if (line.PRODUCT_ID <= 0 || line.QTY <= 0
                    || (line.REF_REMAINING_QTY != null && line.QTY > line.REF_REMAINING_QTY)
                    || line.DISCOUNT > line.QTY * line.UNIT_PRICE)
                    invalid.Add(i);
            }

            if (invalid.Count > 0)
                errors.Set("LINES", $"ตรวจรายการที่ {string.Join(", ", invalid.Select(i => i + 1))}: เลือกสินค้า จำนวนต้องมากกว่า 0 ไม่เกินคงเหลือ และส่วนลดไม่เกินมูลค่า");

            return invalid;
        }
    }
}
