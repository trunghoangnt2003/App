namespace ContactsApp.Models;

public class ReminderModel
{
    public string Id { get; set; } = string.Empty;
    public string ContactId { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset ReminderDate { get; set; }
    public bool IsNotified { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public DateTimeOffset UpdatedDate { get; set; }

    // Local time properties
    public DateTime LocalReminderDateTime => ReminderDate.LocalDateTime;
    public string LocalTimeFormatted => ReminderDate.LocalDateTime.ToString("HH:mm");
    public string LocalDateTimeFormatted => ReminderDate.LocalDateTime.ToString("dd/MM/yyyy HH:mm");

    public bool IsPast => ReminderDate < DateTimeOffset.Now;
    public string ReminderDateFormatted => LocalDateTimeFormatted;
    public string TimeRemaining
    {
        get
        {
            var timeSpan = ReminderDate - DateTimeOffset.Now;
            if (timeSpan.TotalMinutes < 0)
                return "Past due";
            if (timeSpan.TotalMinutes < 60)
                return $"In {(int)timeSpan.TotalMinutes} minutes";
            if (timeSpan.TotalHours < 24)
                return $"In {(int)timeSpan.TotalHours} hours";
            return $"In {(int)timeSpan.TotalDays} days";
        }
    }
}
