namespace W10;

public class Event
{
    public int stepNumber { get; set; }
    public string description { get; set; }
    public string eventType { get; set; }

    public Event(int stepNumber, string description, string eventType)
    {
        this.stepNumber = stepNumber;
        this.description = description;
        this.eventType = eventType;
    }
}
