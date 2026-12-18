using Rotbarsch.Reqnroll.Services.Interfaces;

namespace Rotbarsch.Reqnroll.Services;

/// <summary>
/// Test state service.
/// </summary>
public class TestStateService : ITestStateService
{
    /// <inheritdoc />
    public void Pass(string message)
    {
        NUnit.Framework.Assert.Pass(message);
    }

    /// <inheritdoc />
    public void Fail(string message)
    {
        NUnit.Framework.Assert.Fail(message);
    }

    /// <inheritdoc />
    public void Inconclusive(string message)
    {
        NUnit.Framework.Assert.Inconclusive(message);
    }

    /// <inheritdoc />
    public void Ignore(string message)
    {
        NUnit.Framework.Assert.Ignore(message);
    }
}