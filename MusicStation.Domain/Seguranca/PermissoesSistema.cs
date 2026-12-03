namespace MusicStation.Domain.Seguranca;

public static class PermissoesSistema
{
    public const string TipoClaim = "permissao";
    public const string AcessarAdministracao = "administracao.acessar";
    public const string AtenderSuporte = "suporte.atender";
    public const string ConsultarFinanceiro = "financeiro.consultar";
    public const string ModerarConteudo = "conteudo.moderar";
    public const string VerificarProfissionais = "profissionais.verificar";
    public const string VerificarEmpresas = "empresas.verificar";
    public const string GerenciarUsuarios = "usuarios.gerenciar";
    public const string GerenciarAdministradores = "administradores.gerenciar";
    public const string ConcederPermissoes = "permissoes.conceder";
    public const string ConsultarAuditoria = "auditoria.consultar";

    public static IReadOnlyList<string> Todas { get; } = Array.AsReadOnly(new[]
    {
        AcessarAdministracao, AtenderSuporte, ConsultarFinanceiro, ModerarConteudo,
        VerificarProfissionais, VerificarEmpresas, GerenciarUsuarios,
        GerenciarAdministradores, ConcederPermissoes, ConsultarAuditoria
    });

    public static IReadOnlyList<string> DoCargo(string cargo) => cargo switch
    {
        CargosSistema.SuperAdministrador => Todas,
        CargosSistema.Suporte => new[] { AcessarAdministracao, AtenderSuporte },
        CargosSistema.Financeiro => new[] { AcessarAdministracao, ConsultarFinanceiro },
        CargosSistema.Moderacao => new[] { AcessarAdministracao, ModerarConteudo },
        CargosSistema.Verificacao => new[] { AcessarAdministracao, VerificarProfissionais, VerificarEmpresas },
        CargosSistema.GestaoPessoas => new[] { AcessarAdministracao, GerenciarUsuarios },
        _ => Array.Empty<string>()
    };

    public static bool ExclusivaSuperAdministrador(string permissao) =>
        permissao is GerenciarAdministradores or ConcederPermissoes or ConsultarAuditoria;
}
