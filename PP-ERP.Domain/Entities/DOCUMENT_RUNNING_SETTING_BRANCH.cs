namespace PP_ERP.Domain.Entities
{
    /// <summary>
    /// สาขาที่ใช้เลขที่อัตโนมัติของ setting นั้น (ใช้เมื่อ ALL_BRANCHES = false)
    /// แถวถูก soft delete / เปิดกลับเมื่อแก้รายการสาขา ไม่ insert ซ้ำ
    /// </summary>
    public class DOCUMENT_RUNNING_SETTING_BRANCH
    {
        public int DOCUMENT_RUNNING_SETTING_BRANCH_ID { get; set; }
        public int DOCUMENT_RUNNING_SETTING_ID { get; set; }
        public int BRANCH_ID { get; set; }

        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual DOCUMENT_RUNNING_SETTING DOCUMENT_RUNNING_SETTING { get; set; } = null!;
        public virtual BRANCH BRANCH { get; set; } = null!;
    }
}
