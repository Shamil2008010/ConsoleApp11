using System;
using System.Collections.Generic;

namespace ConsoleApp11.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public int FromCityId { get; set; }

    public int ToCityId { get; set; }

    public int AirplaneId { get; set; }

    public int PilotInfoId { get; set; }

    public DateTime FlightDate { get; set; }

    public virtual Airplane Airplane { get; set; } = null!;

    public virtual City FromCity { get; set; } = null!;

    public virtual PilotInfo PilotInfo { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual City ToCity { get; set; } = null!;
}
