using Microsoft.EntityFrameworkCore;

namespace CRUD
{
    public class AppContext : DbContext
    {
        public AppContext() 
        { 
            Database.EnsureCreated();
        }

        public DbSet<Person> Persons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=NewDataBase1;trusted_connection=True;TrustServerCertificate=True;");
        }
    }
}
