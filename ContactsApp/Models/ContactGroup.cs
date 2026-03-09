using System.Collections.ObjectModel;

namespace ContactsApp.Models;

public class ContactGroup : ObservableCollection<ContactModel>
{
    public string Key { get; set; } = string.Empty;

    public ContactGroup(string key, IEnumerable<ContactModel> items) : base(items)
    {
        Key = key;
    }
}
