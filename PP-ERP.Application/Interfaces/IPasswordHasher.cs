namespace PP_ERP.Application.Interfaces
{
    public interface IPasswordHasher
    {
        /// <summary>Hash a plain-text password (PBKDF2).</summary>
        string Hash(string password);

        /// <summary>
        /// Verify a plain-text password against a stored value.
        /// <paramref name="needsRehash"/> is true when the stored value is a legacy plain-text password
        /// or uses outdated hash parameters, so the caller should store a fresh hash.
        /// </summary>
        bool Verify(string storedPassword, string password, out bool needsRehash);
    }
}
