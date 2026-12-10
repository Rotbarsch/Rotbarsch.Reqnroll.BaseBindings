using Rotbarsch.Reqnroll.Core.Contracts.Settings;

namespace Rotbarsch.Reqnroll.Services.Interfaces;

public interface IGenericRotbarschReqnrollSettingsService
{
    /// <summary>
    /// Returns configured global variables.
    /// </summary>
    /// <returns>All variables as defined in settings.</returns>
    IEnumerable<SettingsVariable> GetVariables();

    /// <summary>
    /// Returns configured file redirects.
    /// </summary>
    /// <returns>All file redirects as defined in settings.</returns>
    IEnumerable<FileRedirect> GetFileRedirects();

    /// <summary>
    /// Returns paths of all actually loaded settings files.
    /// </summary>
    /// <returns>List of file paths.</returns>
    IEnumerable<string> GetLoadedSettingsFiles();

    /// <summary>
    /// Returns logging configuration.
    /// </summary>
    /// <returns>The logging configuration.</returns>
    RotbarschReqnrollLoggingSettings GetLoggingSettings();
}