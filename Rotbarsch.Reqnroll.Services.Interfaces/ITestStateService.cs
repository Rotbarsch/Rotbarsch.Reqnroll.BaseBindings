namespace Rotbarsch.Reqnroll.Services.Interfaces;

/// <summary>
/// Provides methods to set test execution state.
/// </summary>
public interface ITestStateService
{
    /// <summary>
    /// Passes the test.
    /// </summary>
    /// <param name="message">Message to associate with the test result.</param>
    void Pass(string message);

    /// <summary>
    /// Fails the test.
    /// </summary>
    /// <param name="message">Message to associate with the test result.</param>
    void Fail(string message);

    /// <summary>
    /// Marks the test as inconclusive.
    /// </summary>
    /// <param name="message">Message to associate with the test result.</param>
    void Inconclusive(string message);

    /// <summary>
    /// Ignores the test.
    /// </summary>
    /// <param name="message">Message to associate with the test result.</param>
    void Ignore(string message);
}