using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
        }

        public DbSet<Class> Classes { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<LogEntry> Logs { get; set; }
        public DbSet<AcademicTerm> AcademicTerms { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }


    }
}
