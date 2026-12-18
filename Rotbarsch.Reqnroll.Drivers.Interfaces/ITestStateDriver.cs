namespace Rotbarsch.Reqnroll.Drivers.Interfaces;

/// <summary>
/// Provides functionality for TestState setting.
/// </summary>
public interface ITestStateDriver
{
    /// <summary>
    /// Passes the specified message.
    /// </summary>
    /// <param name="message">The message to associate with the test result.</param>
    void Pass(string message);

    /// <summary>
    /// Fails the specified message.
    /// </summary>
    /// <param name="message">The message to associate with the test result.</param>
    void Fail(string message);

    /// <summary>
    /// Marks the test as inconclusive.
    /// </summary>
    /// <param name="message">The reason the test is inconclusive.</param>
    void Inconclusive(string message);

    /// <summary>
    /// Ignores the test with the specified message.
    /// </summary>
    /// <param name="message">The reason the test is ignored.</param>
    void Ignore(string message);
}