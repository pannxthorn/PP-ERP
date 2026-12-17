namespace PP_ERP.DTO.Uom
{
    public class RESULT_UOM_DTO
    {
        public int UOM_ID { get; set; }
        public required string UOM_CODE { get; set; }
        public required string UOM_NAME { get; set; }
        public string? UOM_NAME_ENG { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }
    }
}
