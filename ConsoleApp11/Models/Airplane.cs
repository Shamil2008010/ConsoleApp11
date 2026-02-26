using System;
using System.Collections.Generic;

namespace ConsoleApp11.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string Model { get; set; } = null!;

    public int Capacity { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
