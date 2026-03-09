using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

public partial class ContactReminder : IRealmObject
{
    [PrimaryKey, MapTo("_id")]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
    
    [MapTo("contact_id")]
    public ObjectId ContactId { get; set; }
    
    [MapTo("contact_name")]
    public string ContactName { get; set; } = string.Empty;
    
    [MapTo("contact_phone")]
    public string ContactPhone { get; set; } = string.Empty;
    
    [MapTo("title")]
    public string Title { get; set; } = string.Empty;
    
    [MapTo("description")]
    public string Description { get; set; } = string.Empty;
    
    [MapTo("reminder_date")]
    public DateTimeOffset ReminderDate { get; set; }
    
    [MapTo("is_notified")]
    public bool IsNotified { get; set; }
    
    [MapTo("created_date")]
    public DateTimeOffset CreatedDate { get; set; }
    
    [MapTo("updated_date")]
    public DateTimeOffset UpdatedDate { get; set; }
}
