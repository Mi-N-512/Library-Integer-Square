# Library Integer Square

Provides an integer-square method and a companion xUnit test asserting that five squared is twenty-five.

## Implemented behavior and limitations

Provides an integer-square method and a companion xUnit test asserting that five squared is twenty-five.

Console entry point only greets; arithmetic follows integer overflow behavior.

## Technology and architecture

- Language: C#.
- Framework: .NET.
- Application type: Console application.
- Target framework(s): net8.0, net8.0.
- Build system: .NET SDK / MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `SquareNumber/Program.cs`.

## Important structure

- `SquareNumber/SquareNumber.csproj`
- `SquareNumber/SquareNumber.sln`
- `SquareNumbersTest/SquareNumbersTest.csproj`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "SquareNumber/SquareNumber.csproj"
```

Declared dependencies:

- `coverlet.collector` 6.0.0
- `Microsoft.NET.Test.Sdk` 17.8.0
- `xunit` 2.5.3
- `xunit.runner.visualstudio` 2.5.3

### Build

```powershell
dotnet build "SquareNumber/SquareNumber.csproj"
```

### Tests

```powershell
dotnet test "SquareNumbersTest/SquareNumbersTest.csproj"
```

### Run

```powershell
dotnet run --project "SquareNumber/SquareNumber.csproj" --no-launch-profile
```

## Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

## Verification

Build and tests passed. Verified on Windows on 2026-09-10 using the declared project files. Existing tests passed: 1 xUnit square-value case.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
