namespace Jarvis.Core;

public enum JarvisCommand
{
    Help,
    GitStatus,
    Unknown
}

public static class CommandParser
{
    public static JarvisCommand Parse(string? input)
    {
        string normalized = input?.Trim().ToLowerInvariant() ?? string.Empty;

        return normalized switch
        {
            "help" or "what can you do" => JarvisCommand.Help,
            "git status" or "check git status" or "what changed in my project" => JarvisCommand.GitStatus,
            _ => JarvisCommand.Unknown
        };
    }
}
