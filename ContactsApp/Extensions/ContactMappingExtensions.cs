

using ContactsApp.Models;

namespace ContactsApp.Extensions;

public static class ContactMappingExtensions
{
    public static ContactModel ToResponse(this Models.Contact c)
    {
        return new ContactModel
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            Address = c.Address,
            Birthday = c.Birthday,
            ImageUrl = c.ImageUrl,
            CreatedDate = c.CreatedDate,
            UpdatedDate = c.UpdatedDate,
            FullName = c.FirstName + " " + c.LastName
        };
    }
}