using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Tests.Infrastructure;

internal sealed class FakeProtonProcessRunner : IProtonProcessRunner
{
    public IReadOnlyList<ProtonProcessInvocation> Invocations => _invocations;

    private readonly Queue<Func<ProtonProcessInvocation, ProtonProcessResult>> _responses = new();
    private readonly List<ProtonProcessInvocation> _invocations = [];

    public FakeProtonProcessRunner Respond(int exitCode = 0, string standardOutput = "", string standardError = "")
    {
        return RespondWith(invocation => new ProtonProcessResult
        {
            Invocation = invocation,
            ExitCode = exitCode,
            StandardOutput = standardOutput,
            StandardError = standardError,
        });
    }

    public FakeProtonProcessRunner RespondWith(Func<ProtonProcessInvocation, ProtonProcessResult> response)
    {
        _responses.Enqueue(response);

        return this;
    }

    public ProtonProcessInvocation SingleInvocation()
    {
        return Assert.Single(_invocations);
    }

    public Task<ProtonProcessResult> RunAsync(ProtonProcessInvocation invocation, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _invocations.Add(invocation);

        var response = _responses.Count > 0
            ? _responses.Dequeue()
            : DefaultResponse;

        return Task.FromResult(response(invocation));
    }

    private static ProtonProcessResult DefaultResponse(ProtonProcessInvocation invocation)
    {
        return new ProtonProcessResult
        {
            Invocation = invocation,
            ExitCode = 0,
            StandardOutput = string.Empty,
            StandardError = string.Empty,
        };
    }
}
