#region Purpose
// Build all projects in the repository
#endregion
#region Design
// The dev CLI is a standalone runfile outside the solution. Build it separately so its diagnostics are visible.
// Discovers the repository root dynamically using Git.FindRoot()
// Streams MSBuild output via Amuru RunAsync by default; --quiet uses CaptureAsync
#endregion

namespace DevCli.Commands;

[NuruRoute("build", Description = "Build all projects in the repository")]
internal sealed class BuildCommand : ICommand<Unit>
{
  [Option("clean", "c", Description = "Clean before building")]
  public bool Clean { get; set; }

  [Option("quiet", "q", Description = "Hide build output unless the command fails")]
  public bool Quiet { get; set; }

  internal sealed class Handler : IRequestHandler<BuildCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private BuildCommand BuildCommand = null!;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(BuildCommand command, CancellationToken ct)
    {
      BuildCommand = command;
      CancellationToken = ct;

      if (!FindRepoRoot()) return Unit.Value;
      if (!await CleanAsync()) return Unit.Value;
      if (!await BuildAsync("timewarp-heroicons.slnx")) return Unit.Value;
      if (!await BuildAsync(Path.Combine("tools", "dev-cli", "dev.cs"))) return Unit.Value;

      Terminal.WriteLine("\nBuild completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }
      RepoRoot = root;
      Terminal.WriteLine($"Building repository at {RepoRoot}...");
      return true;
    }

    private async Task<bool> CleanAsync()
    {
      if (!BuildCommand.Clean) return true;

      Terminal.WriteLine("\nCleaning before build...");
      CommandResult commandResult = DotNet.Clean()
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .Build();

      return await ExecuteAsync(commandResult, "Clean failed!");
    }

    private async Task<bool> BuildAsync(string target)
    {
      Terminal.WriteLine($"\nBuilding {target}...");
      CommandResult commandResult = DotNet.Build(Path.Combine(RepoRoot, target))
        .WithConfiguration("Release")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .Build();

      return await ExecuteAsync(commandResult, "Build failed!");
    }

    private async Task<bool> ExecuteAsync(CommandResult commandResult, string failureMessage)
    {
      if (BuildCommand.Quiet)
      {
        CommandOutput commandOutput = await commandResult.CaptureAsync(CancellationToken);
        if (!commandOutput.Success)
        {
          Terminal.WriteErrorLine(commandOutput.Combined);
          Terminal.WriteErrorLine(failureMessage.Red());
          Environment.ExitCode = 1;
          return false;
        }

        return true;
      }

      int exitCode = await commandResult.RunAsync(CancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine(failureMessage.Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}