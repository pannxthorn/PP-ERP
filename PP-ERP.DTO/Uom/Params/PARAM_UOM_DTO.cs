using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Uom
{
    public class PARAM_UOM_DTO
    {
        public int UOM_ID { get; set; }
        public required string UOM_CODE { get; set; } = string.Empty;
        public required string UOM_NAME { get; set; } = string.Empty;
        public string? UOM_NAME_ENG { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; } = true;

        [SetsRequiredMembers]
        public PARAM_UOM_DTO() { }
    }
}
