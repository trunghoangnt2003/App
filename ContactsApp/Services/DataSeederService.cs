using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class DataSeederService
{
    private readonly IContactRepository _contactRepository;
    private readonly ILogger<DataSeederService>? _logger;

    public DataSeederService(IContactRepository contactRepository, ILogger<DataSeederService>? logger = null)
    {
        _contactRepository = contactRepository;
        _logger = logger;
    }

    public async Task SeedContactsAsync(bool forceReseed = false)
    {
        await Task.Run(() =>
        {
            var currentCount = _contactRepository.Count();
            _logger?.LogInformation("Current contact count: {Count}", currentCount);

            if (currentCount >= 1000 && !forceReseed)
            {
                _logger?.LogInformation("Contacts already seeded. Skipping...");
                return;
            }

            if (forceReseed && currentCount > 0)
            {
                _logger?.LogInformation("Force reseeding. Deleting existing contacts...");
                _contactRepository.DeleteAll();
            }

            _logger?.LogInformation("Seeding {Count} contacts...", 100);
            var contacts = GenerateContacts();
            foreach (var contact in contacts)
            {
                _contactRepository.Create(contact);
            }
            _logger?.LogInformation("Contacts seeded successfully!");
        });
    }

    private List<DTO.ContactRequest> GenerateContacts()
    {
        var firstNames = new[]
        {
            "Adam", "Alice", "Ava", "Ben", "Bella", "Brian", "Charlie", "Chloe", "Daniel", "Diana",
            "David", "Emma", "Ethan", "Evelyn", "Frank", "Fiona", "George", "Grace", "Henry", "Hannah",
            "Ian", "Ivy", "Jack", "Jessica", "James", "Julia", "Kevin", "Kate", "Leo", "Luna",
            "Liam", "Lily", "Michael", "Mia", "Nathan", "Nina", "Oliver", "Olivia", "Peter", "Penny",
            "Paul", "Rachel", "Ryan", "Rose", "Sam", "Sophia", "Tom", "Tina", "Victor", "Violet",
            "William", "Wendy", "Xavier", "Xena", "Yusuf", "Yara", "Zack", "Zoe", "Aaron", "Abby",
            "Brandon", "Bella", "Chris", "Clara", "Dylan", "Daisy", "Eric", "Ella", "Felix", "Faith",
            "Gary", "Gina", "Harry", "Helen", "Isaac", "Isabel", "Jake", "Jane", "Kyle", "Kelly",
            "Luke", "Laura", "Mason", "Mary", "Noah", "Nancy", "Oscar", "Olive", "Quinn", "Queenie",
            "Robert", "Ruby", "Steven", "Sarah", "Tyler", "Tara", "Umar", "Uma", "Vincent", "Vera"
        };

        var lastNames = new[]
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Martinez", "Rodriguez",
            "Wilson", "Anderson", "Taylor", "Thomas", "Moore", "Jackson", "Martin", "Lee", "Thompson", "White",
            "Harris", "Clark", "Lewis", "Walker", "Hall", "Allen", "Young", "King", "Wright", "Scott",
            "Green", "Baker", "Adams", "Nelson", "Carter", "Mitchell", "Roberts", "Turner", "Phillips", "Campbell",
            "Parker", "Evans", "Edwards", "Collins", "Stewart", "Morris", "Rogers", "Reed", "Cook", "Bell"
        };

        var domains = new[] { "gmail.com", "yahoo.com", "outlook.com", "hotmail.com" };

        var contacts = new List<DTO.ContactRequest>();
        var random = new Random();

        for (int i = 0; i < 800; i++)
        {
            var firstName = firstNames[i % firstNames.Length];
            var lastName = lastNames[i % lastNames.Length];
            var domain = domains[random.Next(domains.Length)];

            var contact = new DTO.ContactRequest
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = $"+84 {random.Next(70000, 99999)} {random.Next(10000, 99999)}",
                Email = $"{firstName.ToLower()}.{lastName.ToLower()}@{domain}",
                Address = $"{random.Next(1, 999)} Main Street, City {random.Next(1, 50)}",
                Birthday = DateTimeOffset.Now.AddYears(-random.Next(20, 60)).AddDays(-random.Next(0, 365)),
                ImageUrl = string.Empty
            };

            contacts.Add(contact);
        }

        return contacts;
    }
}
