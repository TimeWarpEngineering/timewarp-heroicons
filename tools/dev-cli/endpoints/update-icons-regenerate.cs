#region Purpose
// update-icons regeneration: clone upstream, transform SVGs to Razor, bump version, build + test
#endregion
#region Design
// Remove old size trees to avoid stale icons after upstream deletions or layout changes.
// The sync must test its own changes because PRs opened with GITHUB_TOKEN do not trigger CI.
// Regenerates in the current working tree. Version and releases.md edits are idempotent so a
// re-run after a failed PR push does not stack duplicate release sections.
#endregion

namespace DevCli.Commands;

internal sealed partial class UpdateIconsCommand
{
  internal sealed partial class Handler
  {
    private async Task<bool> CloneHeroiconsAsync(string version, string cloneDir, CancellationToken cancellationToken)
    {
      Terminal.WriteLine($"\nCloning heroicons v{version}...");
      int exitCode = await Shell.Builder("git")
        .WithArguments("clone", "--depth", "1", "--branch", $"v{version}", HeroiconsRepo, cloneDir)
        .WithNoValidation()
        .RunAsync(cancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Failed to clone heroicons repository.".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private async Task<bool> TransformIconsAsync(string repoRoot, string cloneDir, CancellationToken cancellationToken)
    {
      string inputPath = Path.Combine(cloneDir, "optimized");
      string outputPath = Path.Combine(repoRoot, "source", "timewarp-heroicons");
      string transformProject = Path.Combine(repoRoot, "tools", "transform", "transform.csproj");

      if (!Directory.Exists(inputPath))
      {
        Terminal.WriteErrorLine($"heroicons optimized directory not found: {inputPath}".Red());
        Environment.ExitCode = 1;
        return false;
      }

      foreach (string sizeDir in new[] { "16", "20", "24" })
      {
        string path = Path.Combine(outputPath, sizeDir);
        if (Directory.Exists(path))
        {
          Directory.Delete(path, recursive: true);
        }
      }

      Terminal.WriteLine("\nRegenerating Blazor icon components...");
      int exitCode = await DotNet.Run()
        .WithTarget(RunTarget.Project(transformProject))
        .WithArguments(inputPath, outputPath)
        .WithWorkingDirectory(repoRoot)
        .WithNoValidation()
        .RunAsync(cancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Icon transform failed.".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private static void UpdateVersion(string propsPath, string newVersion)
    {
      XDocument xDocument = XDocument.Load(propsPath);
      XElement? versionXElement = xDocument.Descendants("Version").FirstOrDefault()
        ?? throw new InvalidOperationException($"Could not find <Version> in {propsPath}");
      versionXElement.Value = newVersion;
      xDocument.Save(propsPath);
    }

    private static void UpdateReleases(string repoRoot, string newVersion, string upstreamVersion)
    {
      string releasesPath = Path.Combine(repoRoot, "releases.md");
      string newSection = $"## {newVersion}\n\n* Update to heroicons version {upstreamVersion}\n\n";

      if (!File.Exists(releasesPath))
      {
        File.WriteAllText(releasesPath, $"# Releases\n\n{newSection}");
        return;
      }

      string existing = File.ReadAllText(releasesPath).Replace("\r\n", "\n", StringComparison.Ordinal);

      if (existing.Contains($"\n## {newVersion}\n", StringComparison.Ordinal)) return;

      const string heading = "# Releases\n";
      if (existing.StartsWith(heading, StringComparison.Ordinal))
      {
        string rest = existing[heading.Length..].TrimStart('\n');
        File.WriteAllText(releasesPath, $"{heading}\n{newSection}{rest}");
        return;
      }

      File.WriteAllText(releasesPath, $"# Releases\n\n{newSection}{existing}");
    }

    private async Task<bool> BuildAsync(string repoRoot, CancellationToken cancellationToken)
    {
      Terminal.WriteLine("\nVerifying build after icon update...");
      int exitCode = await DotNet.Build(Path.Combine(repoRoot, "timewarp-heroicons.slnx"))
        .WithConfiguration("Release")
        .WithWorkingDirectory(repoRoot)
        .RunAsync(cancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Build failed after icon update.".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private async Task<bool> TestAsync(string repoRoot, CancellationToken cancellationToken)
    {
      Terminal.WriteLine("\nRunning tests after icon update...");
      int exitCode = await DotNet.Test()
        .WithProject(Path.Combine(repoRoot, "timewarp-heroicons.slnx"))
        .WithConfiguration("Release")
        .WithWorkingDirectory(repoRoot)
        .RunAsync(cancellationToken);
      if (exitCode == 0) exitCode = await RunfileTests.RunAsync(repoRoot, Terminal, cancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Tests failed after icon update.".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}
