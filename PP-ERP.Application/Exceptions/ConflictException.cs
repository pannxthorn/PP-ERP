namespace PP_ERP.Application.Exceptions
{
    /// <summary>Thrown when a command would violate a uniqueness rule (mapped to HTTP 409).</summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }
}
