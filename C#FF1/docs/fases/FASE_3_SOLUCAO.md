# Fase 3 — Solução C# vazia

Objetivo da fase: criar `C#FF1/src/` com os 5 projetos e as referências da
`docs/02_ARQUITETURA.md`, compilando e com o teste de exemplo passando.
Os comandos abaixo foram testados exatamente assim (o `#` no caminho não atrapalha o `dotnet`).

---

## T3.1 — Criar os projetos

**Pré-requisitos:** T0.1.

**Passos:** copie e rode o bloco inteiro no PowerShell:
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1"
New-Item -ItemType Directory -Force "src" | Out-Null
Set-Location "src"
dotnet new sln -n FF1
dotnet new classlib -n FF1.Runtime -f net8.0
dotnet new classlib -n FF1.Psx -f net8.0
dotnet new classlib -n FF1.Game -f net8.0
dotnet new console -n FF1.App -f net8.0
dotnet new nunit -n FF1.Tests -f net8.0
Remove-Item "FF1.Runtime\Class1.cs", "FF1.Psx\Class1.cs", "FF1.Game\Class1.cs"
dotnet sln FF1.sln add FF1.Runtime FF1.Psx FF1.Game FF1.App FF1.Tests
dotnet add FF1.Psx reference FF1.Runtime
dotnet add FF1.Game reference FF1.Runtime FF1.Psx
dotnet add FF1.App reference FF1.Runtime FF1.Psx FF1.Game
dotnet add FF1.Tests reference FF1.Runtime FF1.Psx FF1.Game
dotnet add FF1.App package Raylib-cs --version 8.1.0
```

**Verificação:**
```powershell
Get-ChildItem -Name
dotnet sln FF1.sln list
```
Esperado: pastas `FF1.App`, `FF1.Game`, `FF1.Psx`, `FF1.Runtime`, `FF1.Tests` e arquivo `FF1.sln`;
a lista da solução mostra os 5 `.csproj`.

**Pronto quando:** as 5 pastas e os 5 projetos aparecem.

---

## T3.2 — Configurações comuns (`Directory.Build.props`)

**Objetivo:** mesmas opções de compilação em todos os projetos.

**Pré-requisitos:** T3.1.

**Passos:** crie `C#FF1/src/Directory.Build.props` com exatamente:
```xml
<Project>
  <PropertyGroup>
    <LangVersion>12.0</LangVersion>
    <Nullable>disable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    <!-- Avisos comuns em código traduzido do Ghidra: código inalcançável, rótulo não usado,
         variável declarada e não usada, variável atribuída e não usada, função local não usada,
         nome de tipo só com minúsculas (os apelidos undefined4, longlong... do GlobalUsings). -->
    <NoWarn>$(NoWarn);CS0162;CS0164;CS0168;CS0219;CS8321;CS8981</NoWarn>
  </PropertyGroup>
</Project>
```
Por que `Nullable` desligado: o código traduzido não usa referências; os avisos de nulo só
atrapalhariam.

Depois, abra cada `.csproj` (`FF1.Runtime`, `FF1.Psx`, `FF1.Game`, `FF1.App`, `FF1.Tests`) e
**apague** as linhas `<Nullable>enable</Nullable>` e `<ImplicitUsings>enable</ImplicitUsings>`
(elas agora vêm do `Directory.Build.props`). Não apague mais nada.

**Verificação:**
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1\src"
dotnet build
dotnet test
```
Esperado: `0 Erro(s)` e `Aprovado!  – Com falha: 0, Aprovado: 1`.

**Pronto quando:** build com 0 erros e 1 teste aprovado.

---

## T3.3 — Arquivo de esqueleto do App

**Objetivo:** o executável roda e diz o que é.

**Pré-requisitos:** T3.2.

**Passos:** substitua todo o conteúdo de `src/FF1.App/Program.cs` por:
```csharp
// Ponto de entrada do porte de Fighting Force 1 (PS1, SLUS-00433) para C#.
// O conteúdo real é escrito na fase 8 (Boot) — por enquanto só identifica o programa.
namespace FF1.App;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.WriteLine("Fighting Force 1 (SLUS-00433) - porte C#. Ainda sem boot (fase 8).");
        return 0;
    }
}
```

**Verificação:**
```powershell
dotnet run --project FF1.App
```
Esperado: imprime a frase acima.

**Pronto quando:** a frase aparece.
