using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ProHub.Domain.Models;

public class ProHubDbContext : DbContext
{
    public ProHubDbContext(DbContextOptions<ProHubDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Professional> Professionals { get; set; }
    public DbSet<ProfessionalSkill> ProfessionalSkills { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Define la cadena de conexión.
        // Data Source=prohub.db crea un archivo llamado prohub.db en la raíz del proyecto.
        optionsBuilder.UseSqlite("Data Source=prohub.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}