using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Models;

namespace ServiceShop.Data
{
    public class ServiceShopContext : DbContext
    {
        public ServiceShopContext(DbContextOptions<ServiceShopContext> options)
            : base(options)
        {
        }

        public DbSet<ServiceShop.Models.Device> Device { get; set; } = default!;
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TicketData>()
                .HasKey(td => new { td.ServiceID, td.TicketID });

            modelBuilder.Entity<TicketData>()
                .HasOne(td => td.Service)
                .WithMany(s => s.TicketDatas)
                .HasForeignKey(td => td.ServiceID);

            modelBuilder.Entity<TicketData>()
                .HasOne(td => td.Ticket)
                .WithMany(t => t.TicketDatas)
                .HasForeignKey(td => td.TicketID);

        }
        public DbSet<ServiceShop.Models.Category> Category { get; set; } = default!;
        public DbSet<ServiceShop.Models.Customer> Customer { get; set; } = default!;
        public DbSet<ServiceShop.Models.Service> Service { get; set; } = default!;
        public DbSet<ServiceShop.Models.Ticket> Ticket { get; set; } = default!;
        public DbSet<Member> Member { get; set; }
        public DbSet<ServiceShop.Models.TicketData> TicketData { get; set; } = default!;
    }
}
