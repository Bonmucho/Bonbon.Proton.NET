# Bonbon.Proton.NET

Idiomatic, cross platform .NET wrappers around the Proton command line interfaces.

The repository currently contains the wrapper for the **Proton Drive CLI** (`auth` and `filesystem` commands).
A wrapper for the Proton Pass CLI is planned.

## Projects

| Project | Purpose |
| --- | --- |
| `Bonbon.Proton` | CLI discovery, process execution, error and exception model |
| `Bonbon.Proton.Drive` | Typed wrapper around the `proton-drive` executable |
| `Bonbon.Proton.Drive.Tests` | Unit and integration tests |

## Requirements

- .NET 11 or later
- Proton Drive CLI 0.9 or later, installed and available through one of the discovery mechanisms below
- A Proton account. Sign in once with `proton-drive auth login` or `ProtonDriveClient.Auth.LoginAsync`

## Usage

```csharp
using Bonbon.Proton.Drive;
using Bonbon.Proton.Drive.FileSystem;
using Bonbon.Proton.Drive.Models;

var client = new ProtonDriveClient();

foreach (var section in await client.FileSystem.ListSectionsAsync())
{
    Console.WriteLine(section.Path);
}

var path = ProtonRemotePath.MyFiles.Combine("2026", "report.txt");
var node = await client.FileSystem.GetNodeAsync(path);
Console.WriteLine($"{node.NameValue} ({node.Type}), modified {node.ModificationTime}");

var createdFolder = await client.FileSystem.CreateFolderAsync(ProtonRemotePath.MyFiles, "Reports");

await client.FileSystem.UploadAsync(
    ["/home/user/report.pdf"],
    createdFolder,
    new DriveUploadOptions { FileConflictStrategy = DriveUploadFileConflictStrategy.Skip });

var size = await client.FileSystem.CalculateSizeAsync(createdFolder);
Console.WriteLine($"{size.Size} bytes in {size.NumberOfDescendants} nodes");
```

### Authentication

```csharp
await client.Auth.LoginAsync();              // opens the default browser and waits for the sign in
var signedIn = await client.Auth.IsSignedInAsync();
await client.Auth.LogoutAsync();             // clears credentials and caches
```

Credentials are stored and managed by the Proton Drive CLI. The wrapper never handles passwords or tokens.

## CLI discovery

The executable is resolved once per client, in this order:

1. `ProtonDriveOptions.ExecutablePath`
2. The environment variable configured by `ProtonDriveOptions.ExecutablePathVariable`
   (default: `PROTON_DRIVE_CLI_PATH`)
3. `ProtonDriveOptions.SearchDirectories`
4. `ProtonDriveOptions.PathDirectories`
   (default: the directories of the `PATH` environment variable)
5. The application directory (`AppContext.BaseDirectory`)

Search directories support `~` and environment variable expansion, so platform specific locations can be
configured by the consumer without hard coding paths:

```csharp
var options = new ProtonDriveOptions
{
    SearchDirectories = ["~/.local/bin", "%LOCALAPPDATA%/Programs/ProtonDrive"],
};

var client = new ProtonDriveClient(options);
```

On Windows the `.exe` extension is probed automatically. On Linux and macOS the executable bit is verified.
A configured path that does not exist raises `ProtonCliNotFoundException` instead of silently falling back to a
different executable. `ProtonDriveClient.CliLocation` exposes the resolved path and the discovery source.

## Behaviour guarantees

- **No hard coded machine state.** No paths, credentials or tokens are part of the library.
- **No interactive prompts.** Upload and download always pass explicit conflict strategies. Names that start with a
  dash are protected by passing all positional arguments after `--`.
- **No blocked processes.** The standard input of non interactive commands is closed immediately; cancellation and
  timeouts terminate the whole process tree.
- **Typed failures.** `ProtonCliNotAuthenticatedException`, `ProtonCliUsageException`, `ProtonCliTimeoutException`,
  `ProtonOutputParseException` and `ProtonCliExecutionException` carry the command line, exit code, standard output
  and standard error.
- **Trimming and AOT friendly.** JSON payloads are parsed through a source generated `JsonSerializerContext`.
- **Portable remote paths.** `ProtonRemotePath` always produces POSIX paths and escapes forward slashes in node names.

Local paths are normalized to absolute paths, relative paths are resolved against
`ProtonDriveOptions.WorkingDirectory`.

## Tests

```bash
dotnet test Bonbon.Proton.slnx
```

The integration tests run against a real executable when `PROTON_DRIVE_CLI_PATH` is set and are skipped otherwise.

## License

See [LICENSE](LICENSE).
