using Microsoft.EntityFrameworkCore;
using BusBooking.API.Models;

namespace BusBooking.API.Data{
    public class AppDbContext : DbContext{
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

        public DbSet<User> Users {get;set;}
        public DbSet<Bus> Buses { get; set; }

    }
}