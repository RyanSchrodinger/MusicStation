using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicStation.Application.Autenticacao;
using MusicStation.Domain.Usuarios;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.Infrastructure.Identidade;

public sealed class AutenticacaoService(UserManager<Usuario> usuarios,
    SignInManager<Usuario> login, MusicStationDbContext db) : IAutenticacaoService
{
    public async Task<bool> CadastrarAsync(string nome, string nomeUsuario, string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(nome)) return false;
        var usuario = new Usuario { NomeCompleto = nome.Trim(), UserName = nomeUsuario.Trim(),
            Email = email.Trim(), Ativo = true, EmailConfirmed = false, LockoutEnabled = true };
        var cliente = new Cliente { UsuarioId = usuario.Id };
        // O store EF do Identity salva as duas entidades no mesmo SaveChanges.
        db.Clientes.Add(cliente);
        try
        {
            return (await usuarios.CreateAsync(usuario, senha)).Succeeded;
        }
        catch (DbUpdateException)
        {
            // Uma restricao unica tambem protege contra cadastros concorrentes.
            throw;
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }

    public async Task<ContaAutenticada?> EntrarAsync(string identificador, string senha)
    {
        var usuario = identificador.Contains('@')
            ? await usuarios.FindByEmailAsync(identificador.Trim())
            : await usuarios.FindByNameAsync(identificador.Trim());
        if (usuario is null || !usuario.Ativo) return null;
        var resultado = await login.CheckPasswordSignInAsync(usuario, senha, lockoutOnFailure: true);
        if (!resultado.Succeeded) return null;
        return await ObterAsync(usuario.Id);
    }

    public async Task<ContaAutenticada?> ObterAsync(Guid id)
    {
        var usuario = await usuarios.FindByIdAsync(id.ToString());
        if (usuario is null || !usuario.Ativo || !usuario.EmailConfirmed ||
            await usuarios.IsLockedOutAsync(usuario)) return null;
        return new(usuario.Id, usuario.NomeCompleto, usuario.UserName!, usuario.Email!,
            (await usuarios.GetRolesAsync(usuario)).ToArray());
    }
}
