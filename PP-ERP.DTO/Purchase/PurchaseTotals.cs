namespace PP_ERP.DTO.Purchase
{
    /// <summary>
    /// คำนวณยอดเงินของเอกสารซื้อ ใช้ร่วมกันทั้ง API (ยอดที่บันทึก) และ WEB (แสดงผลระหว่างกรอก)
    /// </summary>
    public static class PurchaseTotals
    {
        /// <summary>มูลค่าของรายการ = จำนวน x ราคา - ส่วนลด (ปัด 2 ตำแหน่ง)</summary>
        public static decimal LineAmount(decimal qty, decimal unitPrice, decimal discount)
            => Math.Round(qty * unitPrice - discount, 2, MidpointRounding.AwayFromZero);

        public static PURCHASE_TOTALS_DTO Calculate(IEnumerable<decimal> lineAmounts, decimal headerDiscount, string? vatType, decimal vatRate)
        {
            var subTotal = lineAmounts.Sum();
            var afterDiscount = subTotal - headerDiscount;
            var rate = vatType == PurchaseVatTypes.None ? 0m : vatRate;

            decimal beforeVat, vat, afterVat;
            if (vatType == PurchaseVatTypes.Include)
            {
                afterVat = afterDiscount;
                beforeVat = Math.Round(afterVat * 100m / (100m + rate), 2, MidpointRounding.AwayFromZero);
                vat = afterVat - beforeVat;
            }
            else
            {
                beforeVat = afterDiscount;
                vat = Math.Round(beforeVat * rate / 100m, 2, MidpointRounding.AwayFromZero);
                afterVat = beforeVat + vat;
            }

            return new PURCHASE_TOTALS_DTO
            {
                SUB_TOTAL = subTotal,
                DISCOUNT = headerDiscount,
                PRICE_AFTER_DISCOUNT = afterDiscount,
                PRICE_BEFORE_VAT = beforeVat,
                VAT_RATE = rate,
                VAT = vat,
                PRICE_AFTER_VAT = afterVat,
                GRAND_TOTAL = afterVat
            };
        }
    }

    public class PURCHASE_TOTALS_DTO
    {
        public decimal SUB_TOTAL { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal PRICE_AFTER_DISCOUNT { get; set; }
        public decimal PRICE_BEFORE_VAT { get; set; }
        public decimal VAT_RATE { get; set; }
        public decimal VAT { get; set; }
        public decimal PRICE_AFTER_VAT { get; set; }
        public decimal GRAND_TOTAL { get; set; }
    }
}
