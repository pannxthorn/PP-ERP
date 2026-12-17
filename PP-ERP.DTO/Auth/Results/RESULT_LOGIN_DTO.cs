namespace PP_ERP.DTO.Auth
{
    public class RESULT_LOGIN_DTO
    {
        public string ACCESS_TOKEN { get; set; } = string.Empty;
        public DateTime EXPIRES_AT { get; set; }
        public int USER_ID { get; set; }
        public string USERNAME { get; set; } = string.Empty;
        public int? COMPANY_ID { get; set; }
        public int? BRANCH_ID { get; set; }
    }
}
