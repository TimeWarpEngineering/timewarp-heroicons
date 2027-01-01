#region Purpose
// Run the test suite
#endregion
#region Design
// Executes dotnet test for the solution, then the Jaribu runfiles in tests/dev-cli
// Streams test output via Amuru RunAsync by default; --quiet uses CaptureAsync
#endregion

namespace DevCli.Commands;

[NuruRoute("test", Description = "Run the test suite")]
internal sealed class TestCommand : ICommand<Unit>
{
  [Option("quiet", "q", Description = "Hide test output unless the command fails")]
  public bool Quiet { get; set; }

  internal sealed class Handler : IRequestHandler<TestCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private TestCommand TestCommand = null!;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(TestCommand command, CancellationToken ct)
    {
      TestCommand = command;
      CancellationToken = ct;

      if (!FindRepoRoot()) return Unit.Value;
      if (!await TestAsync()) return Unit.Value;

      Terminal.WriteLine("\nTests completed successfully!".Green());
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
      Terminal.WriteLine("Running test suite...");
      return true;
    }

    private async Task<bool> TestAsync()
    {
      CommandResult commandResult = DotNet.Test()
        .WithProject(Path.Combine(RepoRoot, "timewarp-heroicons.slnx"))
        .WithConfiguration("Release")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .Build();

      if (TestCommand.Quiet)
      {
        CommandOutput commandOutput = await commandResult.CaptureAsync(CancellationToken);
        if (!commandOutput.Success)
        {
          Terminal.WriteErrorLine(commandOutput.Combined);
          Terminal.WriteErrorLine("Tests failed!".Red());
          Environment.ExitCode = 1;
          return false;
        }

        return await RunfileTestsAsync();
      }

      int exitCode = await commandResult.RunAsync(CancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Tests failed!".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return await RunfileTestsAsync();
    }

    private async Task<bool> RunfileTestsAsync()
    {
      int exitCode = await RunfileTests.RunAsync(RepoRoot, Terminal, CancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Runfile tests failed!".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}