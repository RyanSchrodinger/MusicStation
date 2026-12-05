# Solução de problemas — autenticação e compilação

## 1. InvalidOperationException durante o login

A API iniciou normalmente, mas o MVC rejeitou os metadados de validação de LoginRequisicao antes de executar o Controller. Em records posicionais, os atributos de validação devem estar nos parâmetros do construtor.

Antes:
```csharp
public sealed record LoginRequisicao(
    [property: Required, StringLength(256)] string Identificador,
    [property: Required, StringLength(128)] string Senha);
```
Depois:
```csharp
public sealed record LoginRequisicao(
    [Required, StringLength(256)] string Identificador,
    [Required, StringLength(128)] string Senha);
```
Arquivo: MusicStation.Contracts/Autenticacao/Requisicoes.cs. Revisar também CadastroRequisicao e RenovarRequisicao. Não remover alvos de atributos que não sejam de validação indiscriminadamente.

Diagnóstico no PowerShell:
```powershell
Get-ChildItem .\MusicStation.Contracts -Recurse -Filter *.cs | Select-String -Pattern 'property:'
Get-Content .\MusicStation.Contracts\Autenticacao\Requisicoes.cs
```
A ausência de resultados na busca indica que o padrão não foi encontrado. O erro persistiu inicialmente; uma DLL antiga foi uma hipótese, não uma causa comprovada.

## 2. IOException durante a compilação

O SDK StaticWebAssets não conseguiu gravar MusicStation.Web/obj/Debug/net10.0/rpswa.dswa.cache.json porque outro processo mantinha o arquivo aberto. API, Desktop e Contracts compilaram. O processo responsável não foi identificado.

Encerrar aplicações e Visual Studio. Na raiz da solução, executar no PowerShell:
```powershell
dotnet clean
dotnet build-server shutdown
Get-ChildItem -Directory -Filter 'MusicStation.*' | ForEach-Object {
    Remove-Item "$($_.FullName)\bin" -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item "$($_.FullName)\obj" -Recurse -Force -ErrorAction SilentlyContinue
}
dotnet build -m:1
dotnet run --project MusicStation.API --launch-profile https
```
Em outro terminal:
```powershell
dotnet run --project MusicStation.Desktop
```
O parâmetro -m:1 limita o paralelismo do MSBuild. As pastas bin e obj são regeneradas na compilação. Nenhuma migration foi necessária. O usuário confirmou que funcionou após o procedimento; não foi isolado qual comando resolveu o bloqueio.
