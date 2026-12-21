using Microsoft.Extensions.Logging;
using System;

namespace Soenneker.GitHub.Repositories.Rulesets;

internal static class GitHubRepositoriesRulesetsLog
{
    internal static readonly Action<ILogger, string?, string?, Exception?> Add =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Adding ruleset to repo ({owner}/{repo}) branch ('main') ...");

    internal static readonly Action<ILogger, string?, string?, Exception?> GetAll =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Getting rulesets for repo ({owner}/{repo}) ...");

    internal static readonly Action<ILogger, string?, string?, Exception?> DeleteAll =
        LoggerMessage.Define<string?, string?>(LogLevel.Information, default, "Deleting all rulesets for repo ({owner}/{repo}) ...");

    internal static readonly Action<ILogger, int, string?, string?, Exception?> Delete =
        LoggerMessage.Define<int, string?, string?>(LogLevel.Information, default, "Deleting ruleset ({rulesetId}) to repo ({owner}/{repo}) ...");
}
