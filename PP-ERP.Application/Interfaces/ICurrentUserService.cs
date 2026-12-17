namespace PP_ERP.Application.Interfaces
{
    public interface ICurrentUserService
    {
        /// <summary>USER_ID of the signed-in user, or 0 when there is no authenticated user (system).</summary>
        int USER_ID { get; }
        string? USERNAME { get; }
        bool IS_AUTHENTICATED { get; }

        /// <summary>
        /// Company the user is working in: the <c>X-Company-Id</c> header sent by the WEB topbar selector,
        /// otherwise the <c>company_id</c> claim from login. Null when neither is set.
        /// Use it to scope documents and running numbers.
        /// </summary>
        int? COMPANY_ID { get; }

        /// <summary>Branch the user is working in: <c>X-Branch-Id</c> header, otherwise the <c>branch_id</c> claim.</summary>
        int? BRANCH_ID { get; }
    }
}
