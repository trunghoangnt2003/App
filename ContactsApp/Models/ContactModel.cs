using MongoDB.Bson;

namespace ContactsApp.Models;

public class ContactModel
{
    public ObjectId Id { get; set; } = new ObjectId();

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTimeOffset? Birthday { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;

    public DateTimeOffset UpdatedDate { get; set; } = DateTimeOffset.Now;

    public string GroupKey
    {
        get
        {
            var firstChar = string.IsNullOrWhiteSpace(FirstName) ? "#" : FirstName[0].ToString().ToUpper();
            return char.IsLetter(firstChar[0]) ? firstChar : "#";
        }
    }
}