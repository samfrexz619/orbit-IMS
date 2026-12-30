using Microsoft.EntityFrameworkCore;
using OrbitIMS.API.Modules.Patients.Models;

namespace OrbitIMS.API.Infrastructure
{
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(
      DbContextOptions<ApplicationDbContext> options)
      : base(options)
    {
    }
    public DbSet<Patient> Patients => Set<Patient>();
  }
}