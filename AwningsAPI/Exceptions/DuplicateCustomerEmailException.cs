namespace AwningsAPI.Exceptions
{
    /// <summary>
    /// Thrown when a customer is created or updated with an email address that
    /// already belongs to another customer (or one of its contacts).
    /// Mapped to HTTP 409 Conflict by GlobalExceptionHandler.
    /// </summary>
    public class DuplicateCustomerEmailException : Exception
    {
        public string Email { get; }
        public int ExistingCustomerId { get; }

        public DuplicateCustomerEmailException(string email, int existingCustomerId, string existingCustomerName)
            : base($"A customer with the email '{email}' already exists ({existingCustomerName}).")
        {
            Email = email;
            ExistingCustomerId = existingCustomerId;
        }
    }
}
