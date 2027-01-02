namespace Zunaira.Core;

public enum ZunairaCommand
{
    Help,
    GitStatus,
    Unknown
}

public static class CommandParser
{
    public static ZunairaCommand Parse(string? input)
    {
        string normalized = input?.Trim().ToLowerInvariant() ?? string.Empty;

        return normalized switch
        {
            "help" or "what can you do" => ZunairaCommand.Help,
            "git status" or "check git status" or "what changed in my project" => ZunairaCommand.GitStatus,
            _ => ZunairaCommand.Unknown
        };
    }
}
