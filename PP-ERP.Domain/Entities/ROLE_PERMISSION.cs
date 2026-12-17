namespace PP_ERP.Domain.Entities
{
    public class ROLE_PERMISSION
    {
        public int ROLE_PERMISSION_ID { get; set; }
        public int ROLE_ID { get; set; }

        /// <summary>
        /// รหัสสิทธิ์ในรูปแบบ {MODULE}.{ACTION} เช่น "PO.APPROVE"
        /// </summary>
        public required string PERMISSION_CODE { get; set; }

        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public System.Guid ROW_UN { get; set; }

        public virtual ROLE ROLE { get; set; }
    }
}
