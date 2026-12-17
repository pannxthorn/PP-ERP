namespace PP_ERP.Application.Exceptions
{
    /// <summary>Thrown when command input is invalid (mapped to HTTP 400).</summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
