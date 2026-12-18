using Rotbarsch.Reqnroll.Drivers.Interfaces;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace Rotbarsch.Reqnroll.Drivers;

/// <summary>
/// Provides operations to set test execution state.
/// </summary>
public class TestStateDriver(ITestStateService testStateService) : ITestStateDriver
{
    /// <inheritdoc />
    public void Pass(string message)
    {
        testStateService.Pass(message);
    }

    /// <inheritdoc />
    public void Fail(string message)
    {
        testStateService.Fail(message);
    }

    /// <inheritdoc />
    public void Inconclusive(string message)
    {
        testStateService.Inconclusive(message);
    }

    /// <inheritdoc />
    public void Ignore(string message)
    {
        testStateService.Ignore(message);
    }
}