#region Purpose
// update-icons network lookups: upstream heroicons release, nuget.org versions, open sync PR
#endregion
#region Design
// An empty PR URL means no match. A null result means the lookup failed.
// GitHub lookup sends GITHUB_TOKEN / GH_TOKEN as a bearer token when set (anonymous calls
// hit the shared 60/h rate limit on hosted runners). Every failure is a clean error line plus
// a non-zero exit code; callers get null and stop.
#endregion

namespace DevCli.Commands;

internal sealed partial class UpdateIconsCommand
{
  internal sealed partial class Handler
  {
    private static HttpClient CreateHttpClient()
    {
      HttpClient httpClient = new() { Timeout = TimeSpan.FromSeconds(60) };
      httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("timewarp-heroicons-dev-cli");
      return httpClient;
    }

    private static string? GitHubToken()
    {
      string? token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
      if (string.IsNullOrWhiteSpace(token))
      {
        token = Environment.GetEnvironmentVariable("GH_TOKEN");
      }

      return string.IsNullOrWhiteSpace(token) ? null : token;
    }

    private async Task<string?> FetchLatestHeroiconsVersionAsync(CancellationToken cancellationToken)
    {
      string? token = GitHubToken();
      using HttpClient httpClient = CreateHttpClient();
      using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, LatestReleaseUrl);
      httpRequestMessage.Headers.Accept.ParseAdd("application/vnd.github+json");
      if (token is not null)
      {
        httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
      }

      try
      {
        using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, cancellationToken);
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
          string detail = $"{(int)httpResponseMessage.StatusCode} {httpResponseMessage.ReasonPhrase}";
          if (httpResponseMessage.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests
            && httpResponseMessage.Headers.TryGetValues("x-ratelimit-remaining", out IEnumerable<string>? remaining)
            && remaining.FirstOrDefault() == "0")
          {
            detail += " (GitHub API rate limit exceeded)";
          }

          string hint = token is null
            ? " Set GITHUB_TOKEN (or GH_TOKEN) to authenticate."
            : "";
          return FailLookup($"GitHub API returned {detail} for {LatestReleaseUrl}.{hint}");
        }

        await using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationToken);
        using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (!jsonDocument.RootElement.TryGetProperty("tag_name", out JsonElement tagElement)
          || tagElement.GetString() is not { Length: > 0 } tag)
        {
          return FailLookup("heroicons latest release response has no tag_name.");
        }

        return tag.StartsWith('v') ? tag[1..] : tag;
      }
      catch (HttpRequestException httpRequestException)
      {
        return FailLookup($"could not reach the GitHub API: {httpRequestException.Message}");
      }
      catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
      {
        return FailLookup("timed out calling the GitHub API.");
      }
      catch (JsonException jsonException)
      {
        return FailLookup($"GitHub API returned invalid JSON: {jsonException.Message}");
      }
    }

    private string? FailLookup(string message)
    {
      Terminal.WriteErrorLine($"Error: upstream heroicons release lookup failed: {message}".Red());
      Environment.ExitCode = 1;
      return null;
    }

    private async Task ReportPublishStateAsync(string currentVersion, bool aheadOfUpstream, CancellationToken cancellationToken)
    {
      string identity = NuGetIdentity(currentVersion);
      bool? published = await IsPublishedOnNuGetAsync(identity, cancellationToken);
      if (published is null) return;

      if (published.Value)
      {
        Terminal.WriteLine(aheadOfUpstream
          ? $"{PackageId} {identity} is on nuget.org; the props pin still leads upstream heroicons.".Yellow()
          : $"Icons are already up to date ({PackageId} {identity} is on nuget.org).".Green());
        return;
      }

      Terminal.WriteErrorLine(
        $"Release pending: props say {currentVersion} but {PackageId} {identity} is not on nuget.org.".Red());
      Terminal.WriteErrorLine(
        $"Publish it through the normal path: merge any open sync PR, then create a GitHub release with tag v{identity} on the base branch.");
      Environment.ExitCode = 1;
    }

    private async Task<bool?> IsPublishedOnNuGetAsync(string identity, CancellationToken cancellationToken)
    {
      using HttpClient httpClient = CreateHttpClient();
      try
      {
        using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(NuGetVersionsUrl, cancellationToken);
        if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound) return false;
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
          return FailNuGet($"{(int)httpResponseMessage.StatusCode} {httpResponseMessage.ReasonPhrase}");
        }

        await using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationToken);
        using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (!jsonDocument.RootElement.TryGetProperty("versions", out JsonElement versions)
          || versions.ValueKind != JsonValueKind.Array)
        {
          return FailNuGet("response has no versions array");
        }

        return versions.EnumerateArray()
          .Select(v => v.GetString())
          .Any(v => string.Equals(v, identity, StringComparison.OrdinalIgnoreCase));
      }
      catch (HttpRequestException httpRequestException)
      {
        return FailNuGet(httpRequestException.Message);
      }
      catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
      {
        return FailNuGet("timed out");
      }
      catch (JsonException jsonException)
      {
        return FailNuGet($"invalid JSON: {jsonException.Message}");
      }
    }

    private bool? FailNuGet(string message)
    {
      Terminal.WriteErrorLine($"Error: could not check nuget.org for published versions: {message}".Red());
      Environment.ExitCode = 1;
      return null;
    }

    private async Task<string?> FindOpenPullRequestAsync(string repoRoot, string branch, CancellationToken cancellationToken)
    {
      CommandOutput commandOutput = await Shell.Builder("gh")
        .WithArguments("pr", "list", "--head", branch, "--state", "open", "--json", "url", "--jq", ".[0].url // \"\"")
        .WithWorkingDirectory(repoRoot)
        .WithNoValidation()
        .CaptureAsync(cancellationToken);

      if (!commandOutput.Success)
      {
        Terminal.WriteErrorLine($"Error: gh pr list failed (is gh installed and GH_TOKEN set?): {commandOutput.Combined.Trim()}".Red());
        Environment.ExitCode = 1;
        return null;
      }

      return commandOutput.Stdout.Trim();
    }
  }
}
