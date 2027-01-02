using System.Diagnostics;

namespace Zunaira.Core;

public sealed class GitStatusTool
{
    private readonly string _repositoryPath;

    public GitStatusTool(string repositoryPath)
    {
        _repositoryPath = Path.GetFullPath(repositoryPath);
    }

    public async Task<string> ReadAsync(CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(_repositoryPath))
            throw new DirectoryNotFoundException($"Repository directory does not exist: {_repositoryPath}");

        // git rev-parse checks repositories with either a .git directory or a worktree .git file.
        string root = await RunGitAsync("rev-parse", "--show-toplevel", cancellationToken);
        if (string.IsNullOrWhiteSpace(root))
            throw new InvalidOperationException("The selected directory is not a Git repository.");

        return await RunGitAsync("status", "--short", "--branch", cancellationToken);
    }

    private async Task<string> RunGitAsync(string verb, string argument, CancellationToken cancellationToken) =>
        await RunGitAsync(new[] { verb, argument }, cancellationToken);

    private async Task<string> RunGitAsync(string verb, string first, string second, CancellationToken cancellationToken) =>
        await RunGitAsync(new[] { verb, first, second }, cancellationToken);

    private async Task<string> RunGitAsync(string[] arguments, CancellationToken cancellationToken)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = _repositoryPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);

        using var process = new Process { StartInfo = start };
        process.Start();

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));

        try
        {
            Task<string> output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            Task<string> error = process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            string stdout = await output;
            string stderr = await error;

            if (process.ExitCode != 0)
                throw new InvalidOperationException($"Git failed: {stderr.Trim()}");

            return stdout.TrimEnd();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("Git did not finish within 10 seconds.");
        }
    }
}
