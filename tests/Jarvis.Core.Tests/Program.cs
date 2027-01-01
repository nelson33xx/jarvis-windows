using Jarvis.Core;

var cases = new (string? Input, JarvisCommand Expected)[]
{
    ("help", JarvisCommand.Help),
    ("WHAT CAN YOU DO", JarvisCommand.Help),
    (" git status ", JarvisCommand.GitStatus),
    ("what changed in my project", JarvisCommand.GitStatus),
    ("delete all files", JarvisCommand.Unknown),
    (null, JarvisCommand.Unknown)
};

foreach (var (input, expected) in cases)
{
    var actual = CommandParser.Parse(input);
    if (actual != expected)
    {
        Console.Error.WriteLine($"FAIL: '{input}' expected {expected}, got {actual}");
        return 1;
    }
}

Console.WriteLine($"PASS: {cases.Length} command parsing cases");

string temporaryRepository = Path.Combine(Path.GetTempPath(), $"jarvis-test-{Guid.NewGuid():N}");
Directory.CreateDirectory(temporaryRepository);
try
{
    await RunGitAsync(temporaryRepository, "init");
    await File.WriteAllTextAsync(Path.Combine(temporaryRepository, "note.txt"), "hello");
    string status = await new GitStatusTool(temporaryRepository).ReadAsync();
    if (!status.Contains("?? note.txt", StringComparison.Ordinal))
        throw new Exception($"Git status did not report the untracked test file: {status}");

    Console.WriteLine("PASS: Git status reads an untracked file from an isolated repository");
}
finally
{
    Directory.Delete(temporaryRepository, recursive: true);
}

return 0;

static async Task RunGitAsync(string directory, string argument)
{
    var start = new System.Diagnostics.ProcessStartInfo("git")
    {
        WorkingDirectory = directory,
        RedirectStandardError = true,
        UseShellExecute = false
    };
    start.ArgumentList.Add(argument);

    using var process = System.Diagnostics.Process.Start(start)
        ?? throw new Exception("Could not start Git for integration test.");
    string error = await process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync();
    if (process.ExitCode != 0)
        throw new Exception($"Could not initialize test repository: {error}");
}
