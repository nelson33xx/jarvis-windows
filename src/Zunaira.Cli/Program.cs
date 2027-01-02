using Zunaira.Core;

if (args.Length != 2 || args[0] != "--repo")
{
    Console.Error.WriteLine("Usage: dotnet run --project src/Zunaira.Cli -- --repo <path-to-git-repository>");
    return 2;
}

var git = new GitStatusTool(args[1]);
Console.WriteLine("Zunu v0.1. Type 'help', 'git status', or 'quit'.");

while (true)
{
    Console.Write("You > ");
    string? input = Console.ReadLine();
    if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
        return 0;

    switch (CommandParser.Parse(input))
    {
        case ZunairaCommand.Help:
            Console.WriteLine("Zunu > I can check Git status for the repository you selected.");
            break;
        case ZunairaCommand.GitStatus:
            try
            {
                Console.WriteLine("Zunu > " + await git.ReadAsync());
            }
            catch (Exception ex) when (ex is InvalidOperationException or DirectoryNotFoundException or TimeoutException or System.ComponentModel.Win32Exception)
            {
                Console.Error.WriteLine("Zunu > " + ex.Message);
            }
            break;
        default:
            Console.WriteLine("Zunu > I don't understand that yet. Type 'help'.");
            break;
    }
}
