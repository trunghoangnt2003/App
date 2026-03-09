namespace ContactsApp.DTO;

public class ContactRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTimeOffset? Birthday { get; set; }

    public string ImageUrl { get; set; } = string.Empty;


    public bool IsValid => 
        !string.IsNullOrWhiteSpace(FirstName) && 
        !string.IsNullOrWhiteSpace(PhoneNumber) &&
        PhoneNumber.Length >= 9; // Minimum phone number length


    public List<string> GetValidationErrors()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(FirstName))
            errors.Add("First name cannot be empty.");

        if (string.IsNullOrWhiteSpace(PhoneNumber))
            errors.Add("Phone number cannot be empty.");
        else if (PhoneNumber.Length < 9)
            errors.Add("Phone number must contain at least 9 digits.");

        return errors;
    }
}

