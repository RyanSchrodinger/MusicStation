namespace MusicStation.Domain.Seguranca;

public static class CargosSistema
{
    public const string SuperAdministrador = "SuperAdministrador";
    public const string Suporte = "Suporte";
    public const string Financeiro = "Financeiro";
    public const string Moderacao = "Moderacao";
    public const string Verificacao = "Verificacao";
    public const string GestaoPessoas = "GestaoPessoas";

    public static IReadOnlyList<string> Todos { get; } = Array.AsReadOnly(new[]
    {
        SuperAdministrador, Suporte, Financeiro, Moderacao, Verificacao, GestaoPessoas
    });
}
