using HelpDesk.API.Domain.Enums;
using HelpDesk.API.Domain.Value_Objects;

namespace HelpDesk.API.Domain.Entities
{
    public class User 
    {
        public static readonly string ForbiddenChars = "'#$%^<>";
        public Guid Id { get; private set; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public Email EmailAddress {  get; private set; } = null!;
        public string PasswordHash {  get; private set; } = null!;
        public UserRole Role { get; private set; }

        private User() { }
        public User(Guid id, string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            Id = id;
            FirstName = ValidateName(firstName) ?? throw new NullReferenceException("FirstName can`t be null");
            LastName = ValidateName(lastName) ?? throw new NullReferenceException("LastName can`t be null");
            EmailAddress = Email.Create(email) ?? throw new NullReferenceException("Email can`t be null");
            PasswordHash = passwordHash ?? throw new NullReferenceException("PasswordHash can`t be null");
            Role = role;
        }

        public void ChangeRole(UserRole role)
        {
            if(role == Role)
            {
                throw new ArgumentException("Can`t assign same role", nameof(role));
            }
            Role = role;
        }

        public void ChangeName(string? firtName = null, string? lastName = null)
        {
            string? checkedName = null;
            if(firtName == null && lastName == null)
            {
                throw new NullReferenceException("First or Last name can`t be null");
            }
            if (firtName != null)
            {
                checkedName = ValidateName(firtName) ?? throw new ArgumentException("Inccorect name", nameof(firtName));
                firtName = checkedName;
            }
            if (lastName != null)
            {
                checkedName = ValidateName(lastName) ?? throw new ArgumentException("Inccorect name", nameof(lastName));
                lastName = checkedName;
            }         
        }

        public void ChangeEmail(string value)
        {
            var checkedEmail = Email.Create(value);
            if (checkedEmail == null)
            {
                throw new NullReferenceException("Email can`t be null");
            }
            if(checkedEmail == EmailAddress)
            {
                throw new ArgumentException("Can`t change the same email adress", nameof(value));
            }
            EmailAddress = checkedEmail;
        }
        private string ValidateName(string value)
        {

            if(string.IsNullOrWhiteSpace(value))
            {
                throw new NullReferenceException("Name can` be empty");
            }
            if (value.Any(ch => ForbiddenChars.Contains(ch)))
            {
                throw new ArgumentException("Name can`t contains forbbiden symbols", nameof(value));
            }
            var trimmed = value.Trim();
            if( trimmed.Length < 2 || trimmed.Length > 50 )
            {
                throw new ArgumentException("Name can` be shorter than 2 or longer than 50 symbols", nameof(value));
            }
            return trimmed;
        }
    }
}
