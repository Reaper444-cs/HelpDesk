using System.Globalization;
using System.Text.RegularExpressions;

namespace HelpDesk.API.Domain.Value_Objects
{
    public record Email
    {
        private static readonly Regex LocalPartRegex = new(
        @"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));
        private static readonly Regex DomainRegex = new(
        @"^(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

        public string Value { get; private set; }

        private Email(string value) => Value = value;

        public static Email Create(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Email cannot be empty.", nameof(input));

            var normalized = input.Trim().ToLowerInvariant();

            if (normalized.Length > 254)
                throw new ArgumentException("Email cannot exceed 254 characters.", nameof(input));

            var parts = normalized.Split('@');
            if (parts.Length != 2)
                throw new ArgumentException("Email must contain exactly one '@' symbol.", nameof(input));

            var localPart = parts[0];
            var domainPart = parts[1];

            if (localPart.Length > 64)
                throw new ArgumentException("Local part cannot exceed 64 characters.", nameof(input));

            if (!LocalPartRegex.IsMatch(localPart))
                throw new ArgumentException("Invalid email local part.", nameof(input));

            try
            {
                var idn = new IdnMapping();
                domainPart = idn.GetAscii(domainPart);
            }
            catch (ArgumentException)
            {
                throw new ArgumentException("Invalid domain in email.", nameof(input));
            }

            if (!DomainRegex.IsMatch(domainPart))
                throw new ArgumentException("Invalid email domain format.", nameof(input));

            return new Email($"{localPart}@{domainPart}");
        }
    }
}
