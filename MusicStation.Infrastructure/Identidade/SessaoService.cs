using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicStation.Application.Autenticacao;
using MusicStation.Infrastructure.Persistencia;

namespace MusicStation.Infrastructure.Identidade;

public sealed class SessaoService(MusicStationDbContext db, UserManager<Usuario> usuarios,
    IAutenticacaoService autenticacao) : ISessaoService
{
    private static string Gerar() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public async Task<SessaoEmitida?> CriarAsync(Guid usuarioId)
    {
        var conta = await autenticacao.ObterAsync(usuarioId);
        var usuario = await usuarios.FindByIdAsync(usuarioId.ToString());
        if (conta is null || usuario?.SecurityStamp is null) return null;
        var token = Gerar();
        var sessao = new Sessao { Id = Guid.NewGuid(), UsuarioId = usuarioId,
            TokenHash = Hash(token), ExpiraEmUtc = DateTime.UtcNow.AddDays(7),
            SeloSeguranca = usuario.SecurityStamp };
        db.Set<Sessao>().Add(sessao);
        await db.SaveChangesAsync();
        return new(sessao.Id, token, sessao.ExpiraEmUtc, conta);
    }

    public async Task<SessaoEmitida?> RenovarAsync(string token)
    {
        var hash = Hash(token);
        var agora = DateTime.UtcNow;
        var sessao = await db.Set<Sessao>().AsNoTracking().SingleOrDefaultAsync(s => s.TokenHash == hash);
        if (sessao is null || sessao.RevogadaEmUtc != null || sessao.ExpiraEmUtc <= agora) return null;
        var conta = await autenticacao.ObterAsync(sessao.UsuarioId);
        var usuario = await usuarios.FindByIdAsync(sessao.UsuarioId.ToString());
        if (conta is null || usuario?.SecurityStamp != sessao.SeloSeguranca) return null;
        var novo = Gerar();
        var novoHash = Hash(novo);
        // Atualizacao condicional atomica: somente uma renovacao pode consumir o token.
        var alteradas = await db.Set<Sessao>().Where(s => s.Id == sessao.Id && s.TokenHash == hash &&
            s.RevogadaEmUtc == null && s.ExpiraEmUtc > agora)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.TokenHash, novoHash));
        return alteradas == 1 ? new(sessao.Id, novo, sessao.ExpiraEmUtc, conta) : null;
    }

    public async Task RevogarAsync(Guid usuarioId, Guid sessaoId)
    {
        var agora = DateTime.UtcNow;
        await db.Set<Sessao>().Where(s => s.Id == sessaoId && s.UsuarioId == usuarioId && s.RevogadaEmUtc == null)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevogadaEmUtc, (DateTime?)agora));
    }

    public async Task<bool> ValidaAsync(Guid usuarioId, Guid sessaoId)
    {
        if (await autenticacao.ObterAsync(usuarioId) is null) return false;
        var usuario = await usuarios.FindByIdAsync(usuarioId.ToString());
        if (usuario?.SecurityStamp is null) return false;
        var agora = DateTime.UtcNow;
        return await db.Set<Sessao>().AnyAsync(s => s.Id == sessaoId && s.UsuarioId == usuarioId &&
            s.RevogadaEmUtc == null && s.ExpiraEmUtc > agora && s.SeloSeguranca == usuario.SecurityStamp);
    }
}
