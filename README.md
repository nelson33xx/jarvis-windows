# Zunaira Windows (Zunu)

A personal voice assistant built in small, testable steps. The first milestone is a text interface that safely reads Git status. Voice input, speaker matching, desktop control and speech output follow in later milestones.

## Run milestone 1 on Windows

Install the .NET 10 SDK and Git. In PowerShell, from this repository's root:

```powershell
dotnet run --project .\tests\Zunaira.Core.Tests\Zunaira.Core.Tests.csproj
dotnet run --project .\src\Zunaira.Cli\Zunaira.Cli.csproj -- --repo 'C:\Users\NelsonSudani\AppData\Local\AntiAgentX\backend-clean'
```

At the `You >` prompt, enter `git status`, `help`, or `quit`. The sample path is a local repository you may already have; select a different Git repository if needed.

## How milestone 1 works

1. `CommandParser` maps a short list of text phrases to typed commands. Unknown input cannot turn into an arbitrary system command.
2. `GitStatusTool` runs only `git rev-parse --show-toplevel` and `git status --short --branch` with explicit argument arrays, a selected repository directory, and a ten-second timeout.
3. The CLI prints the result and handles missing Git or invalid repositories without crashing.
4. The test executable checks allowed phrases, whitespace/case normalization, rejection of unknown requests, and Git status in an isolated temporary repository.

## Planned steps

- Milestone 2: local microphone capture and a configurable wake phrase.
- Milestone 3: local enrolled-speaker check, with recordings and other speakers as negative tests.
- Milestone 4: speech recognition, AI planning and speech output.
- Milestone 5: narrowly scoped Windows desktop tools and explicit approval for sensitive actions.

Voice recognition helps choose whom to respond to; it is not sufficient authentication for sensitive actions. Never commit voice profiles, API keys or personal transcripts.

## Contribution workflow

Implement one useful change, explain it, run its relevant checks, review the diff, then commit and push. Keep Git author email associated with your GitHub account. Use the repository default branch or merge reviewed feature branches into it for contributions to show on your profile. Public open source contributions should address real issues and follow each project's contribution guide.
