using System;
using System.Collections.Generic;

namespace ConsoleApp11.Models;

public partial class City
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Schedule> ScheduleFromCities { get; set; } = new List<Schedule>();

    public virtual ICollection<Schedule> ScheduleToCities { get; set; } = new List<Schedule>();

    public virtual ICollection<Ticket> TicketFromCities { get; set; } = new List<Ticket>();

    public virtual ICollection<Ticket> TicketToCities { get; set; } = new List<Ticket>();
}
