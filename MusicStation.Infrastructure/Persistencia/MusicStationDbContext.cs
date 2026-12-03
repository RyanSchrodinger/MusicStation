using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MusicStation.Domain.Usuarios;
using MusicStation.Infrastructure.Identidade;

namespace MusicStation.Infrastructure.Persistencia;

public class MusicStationDbContext(DbContextOptions<MusicStationDbContext> options)
    : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(MusicStationDbContext).Assembly);
    }
}
