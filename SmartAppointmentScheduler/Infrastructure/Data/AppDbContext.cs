using SmartAppointmentScheduler.Domain.Entities;
using System.Collections.Generic;
//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;


namespace SmartAppointmentScheduler.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
