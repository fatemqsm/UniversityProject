namespace pharmacy_common.events.SmsEvents;

public interface IEvent
{
    DateTime Timestamp { get; }
    string CorrelationId { get; }
}

public class SmsEvent : IEvent
{
    public string Message { get; set; }
    public string[] PhoneNumbers { get; set; }
    public DateTime Timestamp { get; set; }
    public string CorrelationId { get; set; }

    public SmsEvent(string message, string[] phoneNumbers, DateTime timestamp, string correlationId)
    {
        Message = message;
        PhoneNumbers = phoneNumbers;
        Timestamp = timestamp;
        CorrelationId = correlationId;
    }
}
