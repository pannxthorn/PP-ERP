namespace PP_ERP.DTO.Permission
{
    public class PERMISSION_MODULE_DTO
    {
        public string MODULE_CODE { get; set; } = string.Empty;
        public string MODULE_NAME { get; set; } = string.Empty;
        public string GROUP_NAME { get; set; } = string.Empty;
        public List<string> ACTIONS { get; set; } = new();

        public PERMISSION_MODULE_DTO() { }

        public PERMISSION_MODULE_DTO(string moduleCode, string moduleName, string groupName, IEnumerable<string> actions)
        {
            MODULE_CODE = moduleCode;
            MODULE_NAME = moduleName;
            GROUP_NAME = groupName;
            ACTIONS = actions.ToList();
        }
    }
}
