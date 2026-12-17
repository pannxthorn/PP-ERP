namespace PP_ERP.Domain.Entities
{
    /// <summary>
    /// รูปแบบเลขรัน 1 แถวต่อ 1 รูปแบบ (ประเภทเดียวมีได้หลายรูปแบบ แต่ละรูปแบบเลือกสาขาที่ใช้)
    /// สาขาที่อยู่ในรูปแบบที่ IS_ACTIVE: ระบบสร้างรหัสให้และหน้าจอปิดช่อง Code
    /// สาขาที่ไม่อยู่ในรูปแบบไหนเลย: พิมพ์รหัสเอง
    /// </summary>
    public class DOCUMENT_RUNNING_SETTING
    {
        public int DOCUMENT_RUNNING_SETTING_ID { get; set; }

        /// <summary>เช่น VENDOR, CUSTOMER, PO, IV</summary>
        public required string DOCUMENT_TYPE { get; set; }

        /// <summary>
        /// true = ใช้กับทุกสาขาที่ไม่ได้อยู่ในรูปแบบอื่น (รวมสาขาที่เพิ่มทีหลัง) มีได้ 1 รูปแบบต่อประเภท
        /// false = เฉพาะสาขาใน BRANCHES
        /// </summary>
        public bool ALL_BRANCHES { get; set; } = true;

        /// <summary>ลำดับที่แสดงในหน้าตั้งค่า</summary>
        public int SORT_ORDER { get; set; }
        public string? PREFIX { get; set; }
        public required string FORMAT { get; set; }
        public int RUNNING_LENGTH { get; set; }

        /// <summary>MONTHLY, YEARLY หรือ NEVER</summary>
        public required string RESET_TYPE { get; set; }

        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual ICollection<DOCUMENT_RUNNING_SETTING_BRANCH> BRANCHES { get; set; } = new List<DOCUMENT_RUNNING_SETTING_BRANCH>();
    }
}
