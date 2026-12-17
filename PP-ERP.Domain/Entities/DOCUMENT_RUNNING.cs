namespace PP_ERP.Domain.Entities
{
    /// <summary>
    /// ตัวนับเลขที่เอกสาร 1 แถวต่อ (บริษัท, สาขา, ประเภทเอกสาร, งวด)
    /// </summary>
    public class DOCUMENT_RUNNING
    {
        public int DOCUMENT_RUNNING_ID { get; set; }
        /// <summary>null = รหัส master data ที่ใช้ร่วมทั้งระบบ (scope GLOBAL)</summary>
        public int? COMPANY_ID { get; set; }
        public int? BRANCH_ID { get; set; }

        /// <summary>
        /// รูปแบบที่ใช้ออกเลขนี้ (เฉพาะรหัส master data ที่ใช้ร่วมทั้งระบบ เพื่อให้แต่ละรูปแบบนับเลขแยกกัน)
        /// เอกสารที่แยกบริษัท/สาขาเก็บเป็น null เพราะสาขาแยกตัวนับอยู่แล้ว
        /// </summary>
        public int? DOCUMENT_RUNNING_SETTING_ID { get; set; }

        /// <summary>รหัสประเภทเอกสาร เช่น PR, PO, GR, QT, IV, RC</summary>
        public required string DOCUMENT_TYPE { get; set; }

        /// <summary>งวดของเลขรัน เช่น 202612 (รายเดือน), 2026 (รายปี), ALL (ไม่รีเซ็ต)</summary>
        public required string PERIOD { get; set; }

        /// <summary>MONTHLY, YEARLY หรือ NEVER</summary>
        public required string RESET_TYPE { get; set; }

        public string? PREFIX { get; set; }

        /// <summary>รูปแบบเลขที่ เช่น {PREFIX}{YY}{MM}-{RUNNING}</summary>
        public required string FORMAT { get; set; }

        /// <summary>จำนวนหลักของเลขรัน (เติม 0 ด้านหน้า)</summary>
        public int RUNNING_LENGTH { get; set; }

        /// <summary>เลขรันล่าสุดที่ออกไปแล้ว</summary>
        public int LAST_RUNNING_NO { get; set; }

        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual COMPANY? COMPANY { get; set; }
        public virtual BRANCH? BRANCH { get; set; }
    }
}
