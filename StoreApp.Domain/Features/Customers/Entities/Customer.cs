using System.Text.RegularExpressions;
using System.Net.Mail;
using StoreApp.Domain.Common;
using StoreApp.Domain.Orders.Entities;

namespace StoreApp.Domain.Customers.Entities;

public class Customer : BaseEntity
{
    private static readonly Regex FullNameRegex =
        new(@"^[a-zA-Z\u0600-\u06FF\s]+$", RegexOptions.Compiled);

    public string FullName { get; private set; } = null!;
    public string? PhoneNumber { get; private set; }
    public string Email { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    public ICollection<Order> Orders { get; private set; } = new List<Order>();


    private Customer() { }


    public Customer(string fullName, string? phoneNumber, string email)
    {
        SetFullName(fullName);
        SetEmail(email);
        SetPhoneNumber(phoneNumber);

        CreatedAt = DateTime.UtcNow;
    }


    public void SetFullName(string fullName)
    {
        fullName = fullName?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required");

        if (fullName.Length < 2)
            throw new ArgumentException("Full name is too short");

        if (fullName.Length > 150)
            throw new ArgumentException("Full name cannot exceed 150 characters");

        if (!FullNameRegex.IsMatch(fullName))
            throw new ArgumentException("Full name can only contain letters and spaces");

        FullName = fullName;
    }


    public void SetEmail(string email)
    {
        email = email?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required");

        if (!IsValidEmail(email))
            throw new ArgumentException("Invalid email format");

        Email = NormalizeEmail(email);
    }


    public void SetPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            PhoneNumber = null;
            return;
        }

        phoneNumber = phoneNumber.Trim();

        if (!phoneNumber.All(char.IsDigit))
            throw new ArgumentException("Phone must contain digits only");

        if (phoneNumber.Length != 11 || !phoneNumber.StartsWith("09"))
            throw new ArgumentException("Phone number must be 11 digits and start with 09");

        PhoneNumber = phoneNumber;
    }


    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }


    private static string NormalizeEmail(string email)
    {
        email = email.ToLowerInvariant();

        var parts = email.Split('@');

        if (parts.Length != 2)
            return email;

        var local = parts[0];
        var domain = parts[1];

        if (domain == "gmail.com")
        {
            local = local.Replace(".", "");
        }

        return $"{local}@{domain}";
    }
}
