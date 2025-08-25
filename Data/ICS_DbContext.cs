using ICS_Thailand.Models;
using Microsoft.EntityFrameworkCore;

namespace ICS_Thailand.Data
{
    public class ICS_DbContext : DbContext
    {
        public ICS_DbContext(DbContextOptions<ICS_DbContext> options) : base(options) { }
        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<Client_Master> Client_Master { get; set; }
        public DbSet<LocationMaster> LocationMaster { get; set; }
        public DbSet<UserLocation> UserLocation { get; set; }
        public DbSet<Batch> Batch { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }
}
