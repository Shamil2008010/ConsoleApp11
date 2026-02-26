using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp11.Models;

public partial class OrmDb2Context : DbContext
{
    public OrmDb2Context()
    {
    }

    public OrmDb2Context(DbContextOptions<OrmDb2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<FlightType> FlightTypes { get; set; }

    public virtual DbSet<PilotInfo> PilotInfos { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-M7HSLU3\\SQLEXPRESS;Initial Catalog=OrmDb2;Integrated Security=True;TrustServerCertificate=True;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC07D642869E");

            entity.Property(e => e.Model).HasMaxLength(100);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC0704943F78");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<FlightType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FlightTy__3214EC079D245D67");

            entity.ToTable("FlightType");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<PilotInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PilotInf__3214EC0752E6E4C9");

            entity.ToTable("PilotInfo");

            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Schedule__3214EC0704D21545");

            entity.Property(e => e.FlightDate).HasColumnType("datetime");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.AirplaneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedules__Airpl__52593CB8");

            entity.HasOne(d => d.FromCity).WithMany(p => p.ScheduleFromCities)
                .HasForeignKey(d => d.FromCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedules__FromC__5070F446");

            entity.HasOne(d => d.PilotInfo).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.PilotInfoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedules__Pilot__534D60F1");

            entity.HasOne(d => d.ToCity).WithMany(p => p.ScheduleToCities)
                .HasForeignKey(d => d.ToCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Schedules__ToCit__5165187F");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC07AD7C23A8");

            entity.Property(e => e.PassengerName).HasMaxLength(100);
            entity.Property(e => e.PurchaseDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.AirplaneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__Airplan__5AEE82B9");

            entity.HasOne(d => d.FlightType).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.FlightTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__FlightT__5DCAEF64");

            entity.HasOne(d => d.FromCity).WithMany(p => p.TicketFromCities)
                .HasForeignKey(d => d.FromCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__FromCit__59063A47");

            entity.HasOne(d => d.PilotInfo).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.PilotInfoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__PilotIn__5BE2A6F2");

            entity.HasOne(d => d.Schedule).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__Schedul__5CD6CB2B");

            entity.HasOne(d => d.ToCity).WithMany(p => p.TicketToCities)
                .HasForeignKey(d => d.ToCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__ToCityI__59FA5E80");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
