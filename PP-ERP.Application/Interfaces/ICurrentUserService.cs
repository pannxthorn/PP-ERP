namespace PP_ERP.Application.Interfaces
{
    public interface ICurrentUserService
    {
        /// <summary>USER_ID of the signed-in user, or 0 when there is no authenticated user (system).</summary>
        int USER_ID { get; }
        string? USERNAME { get; }
        bool IS_AUTHENTICATED { get; }
    }
}
