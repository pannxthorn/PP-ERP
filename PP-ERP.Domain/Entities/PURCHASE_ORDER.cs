using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP_ERP.Domain.Entities
{
    public class PURCHASE_ORDER : IDOCUMENT_STATUS_ENTITY
    {
        public int PURCHASE_ORDER_ID { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public required string PURCHASE_ORDER_NO { get; set; }
        public DateTime PURCHASE_ORDER_DATE { get; set; }
        public int VENDOR_ID { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? VENDOR_FULLNAME { get; set; }
        /// <summary>ใบขอซื้อที่ดึงมา (null = สั่งซื้อโดยไม่มี PR)</summary>
        public int? PURCHASE_REQUEST_ID { get; set; }
        public string? PURCHASE_REQUEST_NO { get; set; }
        public DateTime? DELIVERY_DATE { get; set; }
        public int? PAYMENT_TERM_ID { get; set; }
        public int CREDIT_DAYS { get; set; }
        public string? REFERENCE_NO { get; set; }
        /// <summary>EXCLUDE = แยก VAT, INCLUDE = รวม VAT, NONE = ไม่มี VAT</summary>
        public string VAT_TYPE { get; set; } = "EXCLUDE";
        public decimal VAT_RATE { get; set; }
        public decimal SUB_TOTAL { get; set; }
        public decimal SUB_TOTAL_FC { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal DISCOUNT_FC { get; set; }
        public decimal PRICE_AFTER_DISCOUNT { get; set; }
        public decimal PRICE_AFTER_DISCOUNT_FC { get; set; }
        public decimal PRICE_BEFORE_VAT { get; set; }
        public decimal PRICE_BEFORE_VAT_FC { get; set; }
        public decimal PRICE_BEFORE_VAT_BASE { get; set; }
        public decimal VAT { get; set; }
        public decimal PRICE_AFTER_VAT { get; set; }
        public decimal PRICE_AFTER_VAT_FC { get; set; }
        public decimal GRAND_TOTAL { get; set; }
        public decimal GRAND_TOTAL_FC { get; set; }
        public string? REMARK { get; set; }
        public int? DOCUMENT_STATUS_ID { get; set; }
        public string? DOCUMENT_STATUS_CODE { get; set; }
        public string? DOCUMENT_STATUS_NAME { get; set; }
        public string? DOCUMENT_STATUS_REASON { get; set; }
        public string? COMMENTS { get; set; }
        /// <summary>true = ผู้ใช้กดปิดเอง ระบบจะไม่เปิดกลับอัตโนมัติเมื่อ GR ถูกยกเลิก</summary>
        public bool IS_CLOSED_MANUALLY { get; set; }
        public int? APPROVED_BY_ID { get; set; }
        public DateTime? APPROVED_DATE { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual COMPANY COMPANY { get; set; }
        public virtual BRANCH BRANCH { get; set; }
        public virtual VENDOR VENDOR { get; set; }
        public virtual FLEX_ITEM DOCUMENT_STATUS { get; set; }
        public virtual PURCHASE_REQUEST? PURCHASE_REQUEST { get; set; }
        public virtual PAYMENT_TERM? PAYMENT_TERM { get; set; }
        public virtual ICollection<PURCHASE_ORDER_LINE> LINES { get; set; } = new List<PURCHASE_ORDER_LINE>();
    }
}
