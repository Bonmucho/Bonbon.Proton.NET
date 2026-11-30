using Bonbon.Proton.Cli;
using Bonbon.Proton.Drive.Json;
using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Internal;

internal sealed class ProtonDriveCommandRunner
{
    private readonly ProtonDriveOptions _options;
    private readonly IProtonProcessRunner _processRunner;
    private readonly Lazy<ProtonCliLocation> _location;

    public ProtonCliLocation Location => _location.Value;

    public string? WorkingDirectory => _options.WorkingDirectory;

    public ProtonDriveCommandRunner(ProtonDriveOptions options, IProtonProcessRunner processRunner)
    {
        _options = options;
        _processRunner = processRunner;
        _location = new Lazy<ProtonCliLocation>(() => ProtonCliLocator.Locate(CreateDiscoveryRequest(options)));
    }

    public async Task<ProtonProcessResult> ExecuteAsync(
        IReadOnlyList<string> arguments,
        IReadOnlyList<string> positionalArguments,
        bool useJson,
        CancellationToken cancellationToken,
        bool inheritStandardInput = false)
    {
        var invocation = CreateInvocation(arguments, positionalArguments, useJson, inheritStandardInput);
        var result = await _processRunner.RunAsync(invocation, cancellationToken).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            throw ProtonDriveErrorMapper.Map(result);
        }

        return result;
    }

    public async Task<T> ExecuteJsonAsync<T>(
        IReadOnlyList<string> arguments,
        IReadOnlyList<string> positionalArguments,
        CancellationToken cancellationToken)
        where T : class
    {
        var result = await ExecuteAsync(arguments, positionalArguments, useJson: true, cancellationToken).ConfigureAwait(false);

        return ProtonDriveJsonSerializer.Deserialize<T>(result);
    }

    public async Task<IReadOnlyList<T>> ExecuteJsonListAsync<T>(
        IReadOnlyList<string> arguments,
        IReadOnlyList<string> positionalArguments,
        CancellationToken cancellationToken)
        where T : class
    {
        var result = await ExecuteAsync(arguments, positionalArguments, useJson: true, cancellationToken).ConfigureAwait(false);

        return ProtonDriveJsonSerializer.DeserializeList<T>(result);
    }

    private ProtonProcessInvocation CreateInvocation(
        IReadOnlyList<string> arguments,
        IReadOnlyList<string> positionalArguments,
        bool useJson,
        bool inheritStandardInput)
    {
        var completeArguments = new List<string>(arguments.Count + positionalArguments.Count + 3);
        completeArguments.AddRange(arguments);

        if (!useJson && _options.Verbose)
        {
            completeArguments.Add("--verbose");
        }

        if (useJson)
        {
            completeArguments.Add("--json");
        }

        if (positionalArguments.Count > 0)
        {
            completeArguments.Add("--");
            completeArguments.AddRange(positionalArguments);
        }

        return new ProtonProcessInvocation
        {
            ExecutablePath = Location.FilePath,
            Arguments = completeArguments,
            WorkingDirectory = _options.WorkingDirectory,
            EnvironmentVariables = _options.EnvironmentVariables,
            InheritStandardInput = inheritStandardInput,
            Timeout = _options.CommandTimeout,
            StandardOutputLineHandler = _options.StandardOutputLineHandler,
            StandardErrorLineHandler = _options.StandardErrorLineHandler,
        };
    }

    private static ProtonCliDiscoveryRequest CreateDiscoveryRequest(ProtonDriveOptions options)
    {
        return new ProtonCliDiscoveryRequest
        {
            ExecutableName = string.IsNullOrWhiteSpace(options.ExecutableName) ? ProtonDriveOptions.DefaultExecutableName : options.ExecutableName,
            ExplicitPath = options.ExecutablePath,
            EnvironmentPathVariable = ResolveEnvironmentPath(options),
            EnvironmentVariableName = options.ExecutablePathVariable,
            SearchDirectories = options.SearchDirectories,
            PathDirectories = ResolvePathDirectories(options),
            IncludeApplicationDirectory = options.IncludeApplicationDirectory,
        };
    }

    private static string? ResolveEnvironmentPath(ProtonDriveOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ExecutablePathVariable))
        {
            return null;
        }

        var value = Environment.GetEnvironmentVariable(options.ExecutablePathVariable);

        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static IReadOnlyList<string> ResolvePathDirectories(ProtonDriveOptions options)
    {
        if (options.PathDirectories is { } configuredDirectories)
        {
            return configuredDirectories;
        }

        if (string.IsNullOrWhiteSpace(options.PathVariableName))
        {
            return [];
        }

        var pathVariable = Environment.GetEnvironmentVariable(options.PathVariableName);

        if (string.IsNullOrWhiteSpace(pathVariable))
        {
            return [];
        }

        return pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
