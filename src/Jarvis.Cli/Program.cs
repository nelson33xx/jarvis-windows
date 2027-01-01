using Jarvis.Core;

if (args.Length != 2 || args[0] != "--repo")
{
    Console.Error.WriteLine("Usage: dotnet run --project src/Jarvis.Cli -- --repo <path-to-git-repository>");
    return 2;
}

var git = new GitStatusTool(args[1]);
Console.WriteLine("Jarvis v0.1. Type 'help', 'git status', or 'quit'.");

while (true)
{
    Console.Write("You > ");
    string? input = Console.ReadLine();
    if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
        return 0;

    switch (CommandParser.Parse(input))
    {
        case JarvisCommand.Help:
            Console.WriteLine("Jarvis > I can check Git status for the repository you selected.");
            break;
        case JarvisCommand.GitStatus:
            try
            {
                Console.WriteLine("Jarvis > " + await git.ReadAsync());
            }
            catch (Exception ex) when (ex is InvalidOperationException or DirectoryNotFoundException or TimeoutException or System.ComponentModel.Win32Exception)
            {
                Console.Error.WriteLine("Jarvis > " + ex.Message);
            }
            break;
        default:
            Console.WriteLine("Jarvis > I don't understand that yet. Type 'help'.");
            break;
    }
}
