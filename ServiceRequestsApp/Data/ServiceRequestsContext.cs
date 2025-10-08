using Microsoft.EntityFrameworkCore;
using ServiceRequestsApp.Models;

namespace ServiceRequestsApp.Data
{
    public class ServiceRequestsContext : DbContext
    {
        public ServiceRequestsContext(DbContextOptions<ServiceRequestsContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<RequestTicket> RequestTickets { get; set; }
        public DbSet<RequestTicketType> RequestTicketTypes { get; set; }
        public DbSet<RequestTicketStatus> RequestTicketStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure primary key for RequestTicket
            modelBuilder.Entity<RequestTicket>()
                .HasKey(rt => rt.TicketID);

            // Configure primary key for RequestTicketType
            modelBuilder.Entity<RequestTicketType>()
                .HasKey(rtt => rtt.TypeID);

            // Configure primary key for RequestTicketStatus
            modelBuilder.Entity<RequestTicketStatus>()
                .HasKey(rts => rts.StatusID);

            // Configure relationships and constraints if needed
            modelBuilder.Entity<RequestTicket>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RequestTickets)
                .HasForeignKey(rt => rt.UserID);

            modelBuilder.Entity<RequestTicket>()
                .HasOne(rt => rt.RequestTicketType)
                .WithMany(rtt => rtt.RequestTickets)
                .HasForeignKey(rt => rt.TypeID);

            modelBuilder.Entity<RequestTicket>()
                .HasOne(rt => rt.RequestTicketStatus)
                .WithMany(rts => rts.RequestTickets)
                .HasForeignKey(rt => rt.StatusID);
        }
    }
}
