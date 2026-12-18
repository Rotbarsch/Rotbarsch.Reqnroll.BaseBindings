using Reqnroll;
using Rotbarsch.Reqnroll.Drivers.Interfaces;

namespace Rotbarsch.Reqnroll.Bindings.Assertions;

/// <summary>
/// Stepbindings providing ways to instantly set the state of the running test and terminate execution.
/// </summary>
/// <param name="testStateDriver">Driver component to access test state functionality.</param>
[Binding]
public class TestStateAssertions(ITestStateDriver testStateDriver)
{
    /// <summary>
    /// Stops test execution and marks the test as passed.
    /// </summary>
    /// <param name="message">Message to associate with test result.</param>
    [Then("mark the test instantly as passed with the following message:")]
    public void Pass(string message)
    {
        testStateDriver.Pass(message);
    }

    /// <summary>
    /// Stops test execution and marks the test as failed.
    /// </summary>
    /// <param name="message">Message to associate with test result.</param>
    [Then("mark the test instantly as failed with the following message:")]
    public void Fail(string message)
    {
        testStateDriver.Fail(message);
    }

    /// <summary>
    /// Stops test execution and marks the test as inconclusive.
    /// </summary>
    /// <param name="message">Message to associate with test result.</param>
    [Then("mark the test instantly as inconclusive with the following message:")]
    public void Inconclusive(string message)
    {
        testStateDriver.Inconclusive(message);
    }

    /// <summary>
    /// Stops test execution and marks the test as ignored.
    /// </summary>
    /// <param name="message">Message to associate with test result.</param>
    [Then("mark the test instantly as ignored with the following message:")]
    public void Ignore(string message)
    {
        testStateDriver.Ignore(message);
    }
}