namespace PP_ERP.Application.Interfaces
{
    public interface ICurrentUserService
    {
        /// <summary>USER_ID of the signed-in user, or 0 when there is no authenticated user (system).</summary>
        int USER_ID { get; }
        string? USERNAME { get; }
        bool IS_AUTHENTICATED { get; }

        /// <summary>บริษัทที่กำลังทำงาน: header X-Company-Id หรือ claim company_id (null = ไม่ระบุ)</summary>
        int? COMPANY_ID { get; }

        /// <summary>สาขาที่กำลังทำงาน: header X-Branch-Id หรือ claim branch_id (null = ไม่ระบุ)</summary>
        int? BRANCH_ID { get; }
    }
}
