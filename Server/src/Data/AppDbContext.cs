using Microsoft.EntityFrameworkCore;
using Shared.DTOS;

namespace Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<RegistroDataDto> Registros { get; set; }
}