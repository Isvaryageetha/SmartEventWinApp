using System;

public class EventModel
{
    public int EventId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime EventDate { get; set; }
    public string VenueName { get; set; }
    public int VenueCapacity { get; set; }
    public byte Status { get; set; }
    public decimal Budget { get; set; }
    public int MaxParticipants { get; set; }
    public int? OrganizerId { get; set; }
}
