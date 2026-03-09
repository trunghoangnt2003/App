using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

public partial class Contact : IRealmObject
{
    [PrimaryKey]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTimeOffset? Birthday { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;

    public DateTimeOffset UpdatedDate { get; set; } = DateTimeOffset.Now;

    public string FullName => $"{FirstName} {LastName}".Trim();

    //public bool IsValid => !string.IsNullOrWhiteSpace(FirstName) && !string.IsNullOrWhiteSpace(PhoneNumber);

    public override string ToString() => FullName;
}
