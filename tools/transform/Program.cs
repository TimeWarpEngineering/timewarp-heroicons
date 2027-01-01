#region Purpose
// Convert optimized Heroicons SVGs into Blazor components.
#endregion

#region Design
// update-icons runs from the repository root, so look for the template beside the binary first.
// The 16 and 20 pixel directories map to Micro and Mini. The 24 pixel icons use the default namespace.
// Insert attribute splatting at the end of the opening SVG tag because upstream attributes vary.
#endregion

using Scriban;
using System.Globalization;

string heroIconPath = args[0];
string outputPath = args[1];

Console.WriteLine($"input:{heroIconPath} output:{outputPath}");

if (!Directory.Exists(heroIconPath)) throw new Exception($"{heroIconPath} does not exist");

string templatePath = ResolveTemplatePath();
string templateContent = File.ReadAllText(templatePath);
Template template = Template.Parse(templateContent);

TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

foreach (string fullFileName in Directory.EnumerateFiles(heroIconPath, "*.*", SearchOption.AllDirectories))
{
  if (!string.Equals(Path.GetExtension(fullFileName), ".svg", StringComparison.OrdinalIgnoreCase))
  {
    continue;
  }

  string relativeDir = Path.GetDirectoryName(Path.GetRelativePath(heroIconPath, fullFileName)) ?? string.Empty;
  string normalizedDir = relativeDir.Replace('\\', '/');
  string fullOutputPath = Path.Combine(outputPath, relativeDir);

  string iconName = Path.GetFileNameWithoutExtension(fullFileName);
  string componentName = textInfo.ToTitleCase(iconName).Replace("-", string.Empty, StringComparison.Ordinal) + "Icon";
  string componentFullFileName = Path.Combine(fullOutputPath, $"{componentName}.razor");

  int size = ResolveSize(normalizedDir);
  string kind = normalizedDir.Contains("solid", StringComparison.OrdinalIgnoreCase) ? "Solid" : "Outline";
  string theNameSpace = ResolveNamespace(size, kind);

  string fileContent = File.ReadAllText(fullFileName);
  string content = Transform(fileContent, theNameSpace, template);

  Directory.CreateDirectory(fullOutputPath);
  File.WriteAllText(componentFullFileName, content);
}

static int ResolveSize(string normalizedRelativeDir)
{
  if (normalizedRelativeDir.StartsWith("16/", StringComparison.Ordinal) ||
      normalizedRelativeDir.Equals("16", StringComparison.Ordinal))
  {
    return 16;
  }

  if (normalizedRelativeDir.StartsWith("20/", StringComparison.Ordinal) ||
      normalizedRelativeDir.Equals("20", StringComparison.Ordinal))
  {
    return 20;
  }

  return 24;
}

static string ResolveNamespace(int size, string kind) => size switch
{
  16 => $"TimeWarp.HeroIcons.Micro.{kind}",
  20 => $"TimeWarp.HeroIcons.Mini.{kind}",
  _ => $"TimeWarp.HeroIcons.{kind}",
};

static string ResolveTemplatePath()
{
  string[] candidates =
  [
    Path.Combine(AppContext.BaseDirectory, "template.scriban"),
    Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "template.scriban")),
    Path.Combine(Environment.CurrentDirectory, "template.scriban"),
    Path.Combine(Environment.CurrentDirectory, "tools", "transform", "template.scriban"),
  ];

  foreach (string candidate in candidates)
  {
    if (File.Exists(candidate)) return candidate;
  }

  throw new FileNotFoundException(
    "Could not find template.scriban. Expected it next to the transform binary (CopyToOutputDirectory) or under tools/transform/.",
    "template.scriban");
}

static string Transform(string fileContent, string theNamespace, Template template)
{
  string svg = InjectAttributes(fileContent);
  return template.Render(new { svg, theNamespace });
}

static string InjectAttributes(string svgMarkup)
{
  if (svgMarkup.Contains("@attributes", StringComparison.Ordinal))
  {
    return svgMarkup;
  }

  int svgOpen = svgMarkup.IndexOf("<svg", StringComparison.OrdinalIgnoreCase);
  if (svgOpen < 0)
  {
    return svgMarkup;
  }

  int tagEnd = svgMarkup.IndexOf('>', svgOpen);
  if (tagEnd < 0)
  {
    return svgMarkup;
  }

  return svgMarkup.Insert(tagEnd, " @attributes=Attributes");
}
