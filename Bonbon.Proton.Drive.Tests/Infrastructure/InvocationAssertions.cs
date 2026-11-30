using Bonbon.Proton.Execution;

namespace Bonbon.Proton.Drive.Tests.Infrastructure;

internal static class InvocationAssertions
{
    public static void HasArguments(this ProtonProcessInvocation invocation, params string[] expected)
    {
        Assert.Equal(expected, invocation.Arguments);
    }
}
