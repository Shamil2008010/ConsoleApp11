using System;
using System.Collections.Generic;

namespace ConsoleApp11.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public string? PassengerName { get; set; }

    public int FromCityId { get; set; }

    public int ToCityId { get; set; }

    public int AirplaneId { get; set; }

    public int PilotInfoId { get; set; }

    public int ScheduleId { get; set; }

    public int FlightTypeId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public virtual Airplane Airplane { get; set; } = null!;

    public virtual FlightType FlightType { get; set; } = null!;

    public virtual City FromCity { get; set; } = null!;

    public virtual PilotInfo PilotInfo { get; set; } = null!;

    public virtual Schedule Schedule { get; set; } = null!;

    public virtual City ToCity { get; set; } = null!;
}
