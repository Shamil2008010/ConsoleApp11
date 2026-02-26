using ConsoleApp11.Models;
using Microsoft.EntityFrameworkCore;
using Orm2.Models;
using System;
using System.Linq;

namespace Orm2
{
    public class Program
    {
        static void Main(string[] args)
        {
            OrmDbContext context = new OrmDbContext();

            //var tickets = context.Tickets.ToList();

            //foreach (var ticket in tickets)
            //{
            //    Console.WriteLine($"{ticket.PassengerName}");
            //}

            //var tickets = from t in context.Tickets
            //              select t;

            //foreach (var ticket in tickets)
            //{
            //    Console.WriteLine(ticket.PassengerName);
            //}

            //var ticket = context.Tickets.SingleOrDefault(t => t.Id == 1);

            //if(ticket != null)
            //{
            //    Console.WriteLine(ticket.Id);
            //    Console.WriteLine(ticket.PassengerName);
            //    Console.WriteLine("\t Schedule");
            //    var schedule = ticket.Schedule;
            //    if(schedule != null)
            //        Console.WriteLine("\t "+ schedule.FlightDate);
            //}

            //var ticket = context
            //    .Tickets
            //    .Include(nameof(Ticket.Schedule))
            //    .SingleOrDefault(t => t.Id == 1);

            //if (ticket != null)
            //{
            //    Console.WriteLine(ticket.Id);
            //    Console.WriteLine(ticket.PassengerName);
            //    Console.WriteLine("\t Schedule");
            //    var schedule = ticket.Schedule;
            //    if(schedule != null)
            //        Console.WriteLine("\t " + schedule.FlightDate);
            //}

            var ticketsWithInclude = context.Tickets
                .Include(nameof(Ticket.FromCity))
                .Include(nameof(Ticket.ToCity))
                .Include(nameof(Ticket.Airplane))
                .Include(nameof(Ticket.PilotInfo))
                .Include(nameof(Ticket.Schedule))
                .Include(nameof(Ticket.FlightType))
                .Where(t => t.PassengerName.StartsWith("S")); 

            foreach (var ticket in ticketsWithInclude)
            {
                Console.WriteLine(ticket.PassengerName);
                Console.WriteLine($"\tFrom: {ticket?.FromCity?.Name}");
                Console.WriteLine($"\tTo: {ticket?.ToCity?.Name}");
                Console.WriteLine($"\tAirplane: {ticket?.Airplane?.Model}");
                Console.WriteLine($"\tPilot: {ticket?.PilotInfo?.FirstName} {ticket?.PilotInfo?.LastName}");
                Console.WriteLine($"\tFlight Date: {ticket?.Schedule?.FlightDate}");
                Console.WriteLine($"\tFlight Type: {ticket?.FlightType?.Name}");
            }

            //var ticketToAdd = new Ticket
            //{
            //    PassengerName="New Passenger",
            //    FromCityId=1,
            //    ToCityId=2,
            //    AirplaneId=1,
            //    PilotInfoId=1,
            //    ScheduleId=1,
            //    FlightTypeId=1
            //};

            //var returnObject = context.Tickets.Add(ticketToAdd);
            //var rowAffected = context.SaveChanges();
            //Console.WriteLine(rowAffected);
            //Console.WriteLine(returnObject!=null ? returnObject.Entity.Id : "not added");

            //var ticketToUpdate = context.Tickets.SingleOrDefault(t => t.Id == 1);
            //if(ticketToUpdate != null)
            //{
            //    ticketToUpdate.PassengerName="Updated Name";
            //}
            //var rowAffected2 = context.SaveChanges();
            //Console.WriteLine(rowAffected2);

            //context.Entry(ticketToUpdate).State = EntityState.Deleted;
            ////context.Tickets.Remove(ticketToUpdate);
            //var rowAffected3 = context.SaveChanges();
            //if(rowAffected3 > 0)
            //{
            //    Console.WriteLine("Deleted successfully");
            //}
            //else
            //{
            //    Console.WriteLine("Not Deleted");
            //}
        }
    }
}