using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MusicStation.Infrastructure.Identidade;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.Infrastructure;

public static class Dependencias
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection services, string conexao)
    {
        services.AddDbContext<MusicStationDbContext>(options =>
            options.UseSqlServer(conexao, sql => sql.EnableRetryOnFailure()));

        services.AddIdentityCore<Usuario>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._";
            options.SignIn.RequireConfirmedEmail = true;
            options.Password.RequiredLength = 12;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<MusicStationDbContext>()
        .AddUserValidator<ValidadorNomeUsuario>()
        .AddDefaultTokenProviders();

        return services;
    }
}
