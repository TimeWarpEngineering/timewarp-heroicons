#region Purpose
// Dev CLI command for timewarp-heroicons CI/CD pipeline
#endregion
#region Design
// NuGet omits build metadata from the packed file name.
// PR/merge: clean -> build -> test
// The Release build packs the library into artifacts/packages
// (GeneratePackageOnBuild + PackageOutputPath in source/Directory.Build.props).
// The master push upload publishes that nupkg as Packages-N.
// Release: verify tag == props Version -> clean -> build -> pack -> push (no test gate)
// Auto-detects mode from GITHUB_EVENT_NAME or --mode. Only the `release` event maps to
// Release; workflow_dispatch is a normal Merge run (publishing needs a GitHub release).
// Release tag comes from --release-tag, else GITHUB_REF_NAME; "v" prefix is optional.
// It must equal props <Version> or its NuGet identity (without +metadata), so a
// mistyped tag cannot silently ship (or --skip-duplicate silently no-op) another version.
// Before any non-release step, the shared PullRequestBuildClassifier (TimeWarp.Nuru.DevCli)
// decides whether the run builds. On a pull request that changes only non-build paths
// (kanban, documentation, ...) it prints its message and the run exits 0. Every other
// event builds. workflow.yml has no paths filter on pull_request, so every pull request
// reports CI. Packed files the default rule would skip (readme.md, assets/logo.png) are
// declared in .tools/timewarp/dev-cli/dev.jsonc under pullRequestBuild.buildPaths.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Run full CI/CD pipeline")]
internal sealed class WorkflowCommand : ICommand<Unit>
{
  [Option("mode", "m", Description = "CI mode: pr, merge, or release (auto-detected from GITHUB_EVENT_NAME if not specified)")]
  public string? Mode { get; set; }

  [Option("api-key", Description = "NuGet API key for publishing (from OIDC Trusted Publishing)")]
  public string? ApiKey { get; set; }

  [Option("release-tag", Description = "Release tag to verify against props <Version> (default: GITHUB_REF_NAME)")]
  public string? ReleaseTag { get; set; }

  internal sealed class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private string RepoRoot = null!;
    private string SolutionPath = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken ct)
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      RepoRoot = root;
      SolutionPath = Path.Combine(RepoRoot, "timewarp-heroicons.slnx");
      CiMode ciMode = DetermineMode(command.Mode);

      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine($"  CI/CD Pipeline - Mode: {ciMode}");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine("");

      if (ciMode == CiMode.Release)
      {
        if (!VerifyReleaseTag(command.ReleaseTag)) return Unit.Value;
        await RunReleaseWorkflowAsync(command.ApiKey, ct);
      }
      else
      {
        PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(RepoRoot, ct);
        Terminal.WriteLine(pullRequestBuildDecision.Message);
        if (!pullRequestBuildDecision.RequiresBuild) return Unit.Value;

        await RunPrWorkflowAsync(ct);
      }

      return Unit.Value;
    }

    private CiMode DetermineMode(string? explicitMode)
    {
      if (!string.IsNullOrEmpty(explicitMode))
      {
        return explicitMode.ToLowerInvariant() switch
        {
          "pr" => CiMode.Pr,
          "merge" => CiMode.Merge,
          "release" => CiMode.Release,
          _ => CiMode.Pr
        };
      }

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      CiMode ciMode = eventName switch
      {
        "pull_request" => CiMode.Pr,
        "push" => CiMode.Merge,
        "release" => CiMode.Release,
        "workflow_dispatch" => CiMode.Merge,
        _ => CiMode.Pr
      };

      Terminal.WriteLine($"Detected GITHUB_EVENT_NAME: {eventName ?? "(not set)"} -> Mode: {ciMode}");
      return ciMode;
    }

    private bool VerifyReleaseTag(string? explicitTag)
    {
      string? tag = string.IsNullOrWhiteSpace(explicitTag)
        ? Environment.GetEnvironmentVariable("GITHUB_REF_NAME")
        : explicitTag;

      if (string.IsNullOrWhiteSpace(tag))
      {
        Terminal.WriteErrorLine("Pipeline FAILED - release mode needs a release tag (--release-tag or GITHUB_REF_NAME).".Red());
        Environment.ExitCode = 1;
        return false;
      }

      string tagVersion = tag.StartsWith('v') ? tag[1..] : tag;
      string version = ReadPackageVersion();
      string identity = NuGetIdentity(version);

      if (!string.Equals(tagVersion, version, StringComparison.OrdinalIgnoreCase)
        && !string.Equals(tagVersion, identity, StringComparison.OrdinalIgnoreCase))
      {
        Terminal.WriteErrorLine(
          $"Pipeline FAILED - release tag {tag} does not match source/Directory.Build.props <Version> {version}.".Red());
        Terminal.WriteErrorLine($"Tag the release v{identity}, or bump <Version> in a PR first.");
        Environment.ExitCode = 1;
        return false;
      }

      Terminal.WriteLine($"Release tag {tag} matches props version {version}.");
      return true;
    }

    private static string NuGetIdentity(string version) => version.Split('+')[0];

    private async Task RunPrWorkflowAsync(CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Pipeline: clean -> build -> test");
      Terminal.WriteLine("");

      if (!await CleanAsync(cancellationToken)) return;
      if (!await BuildAsync(cancellationToken)) return;
      if (!await TestAsync(cancellationToken)) return;

      Terminal.WriteLine("");
      Terminal.WriteLine("Pipeline SUCCEEDED".Green());
    }

    private async Task RunReleaseWorkflowAsync(string? apiKey, CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Pipeline: clean -> build -> pack -> push");
      Terminal.WriteLine("");

      if (!await CleanAsync(cancellationToken)) return;
      if (!await BuildAsync(cancellationToken)) return;
      if (!await PackAsync(cancellationToken)) return;
      if (!await PushAsync(apiKey, cancellationToken)) return;

      Terminal.WriteLine("");
      Terminal.WriteLine("Pipeline SUCCEEDED - package published to NuGet.org".Green());
    }

    private async Task<bool> CleanAsync(CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Step: Clean");
      int exitCode = await DotNet.Clean(SolutionPath)
        .WithVerbosity(Verbosity.Quiet)
        .WithWorkingDirectory(RepoRoot)
        .RunAsync(cancellationToken);
      return ReportFailure(exitCode, "Clean");
    }

    private async Task<bool> BuildAsync(CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Step: Build");
      int exitCode = await DotNet.Build(SolutionPath)
        .WithConfiguration("Release")
        .WithWorkingDirectory(RepoRoot)
        .RunAsync(cancellationToken);
      return ReportFailure(exitCode, "Build");
    }

    private async Task<bool> TestAsync(CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Step: Test");
      int exitCode = await DotNet.Test()
        .WithProject(SolutionPath)
        .WithConfiguration("Release")
        .WithWorkingDirectory(RepoRoot)
        .RunAsync(cancellationToken);
      if (!ReportFailure(exitCode, "Test")) return false;

      Terminal.WriteLine("Step: Runfile tests");
      exitCode = await RunfileTests.RunAsync(RepoRoot, Terminal, cancellationToken);
      return ReportFailure(exitCode, "Runfile tests");
    }

    private async Task<bool> PackAsync(CancellationToken cancellationToken)
    {
      Terminal.WriteLine("Step: Pack");
      string artifactsDir = Path.Combine(RepoRoot, "artifacts", "packages");
      Directory.CreateDirectory(artifactsDir);

      int exitCode = await DotNet.Pack(Path.Combine(RepoRoot, "source", "timewarp-heroicons", "timewarp-heroicons.csproj"))
        .WithConfiguration("Release")
        .WithOutput(artifactsDir)
        .WithWorkingDirectory(RepoRoot)
        .RunAsync(cancellationToken);
      return ReportFailure(exitCode, "Pack");
    }

    private async Task<bool> PushAsync(string? apiKey, CancellationToken cancellationToken)
    {
      string version = NuGetIdentity(ReadPackageVersion());
      string packagePath = Path.Combine(RepoRoot, "artifacts", "packages", $"timewarp-heroicons.{version}.nupkg");

      if (!File.Exists(packagePath))
      {
        Terminal.WriteErrorLine($"Package not found: {packagePath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      if (string.IsNullOrEmpty(apiKey))
      {
        Terminal.WriteLine("Skipping NuGet push (no API key provided).");
        return true;
      }

      Terminal.WriteLine($"Step: Push timewarp-heroicons.{version}.nupkg");
      int exitCode = await DotNet.NuGet()
        .Push(packagePath)
        .WithSource("https://api.nuget.org/v3/index.json")
        .WithApiKey(apiKey)
        .WithSkipDuplicate()
        .RunAsync(cancellationToken);
      return ReportFailure(exitCode, "Push");
    }

    private bool ReportFailure(int exitCode, string stepName)
    {
      if (exitCode == 0) return true;

      Terminal.WriteErrorLine($"Pipeline FAILED - {stepName} failed".Red());
      Environment.ExitCode = exitCode;
      return false;
    }

    private string ReadPackageVersion()
    {
      string propsPath = Path.Combine(RepoRoot, "source", "Directory.Build.props");
      XDocument xDocument = XDocument.Load(propsPath);
      return xDocument.Descendants("Version").FirstOrDefault()?.Value
        ?? throw new InvalidOperationException("Could not determine package version.");
    }
  }
}

internal enum CiMode
{
  Pr,
  Merge,
  Release
}