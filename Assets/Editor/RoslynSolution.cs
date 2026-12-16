#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

// ReSharper disable once CheckNamespace
namespace Aspid.MVVM.Editor
{
    internal static class RoslynSolution
    {
        private const string RoslynDirectory = "Roslyn/";
        private const string SdkCSharpProjectType = "{9A19103F-16F7-4668-BE54-9A1E7A4F7556}";
        private const string ProjectEntry =
            "^Project\\(\"[^\"]+\"\\) = \"[^\"]+\", \"(?<path>[^\"]+)\", \"(?<id>\\{[^}]+\\})\"\\r?\\n"
            + "(?:(?!EndProject\\r?$)[^\\r\\n]*\\r?\\n)*EndProject\\r?\\n";

        internal static string Merge(string path, string content, XDocument roslynSolution)
        {
            var projects = roslynSolution.Descendants("Project")
                .Select(project => (string?)project.Attribute("Path"))
                .OfType<string>()
                .Select(project => RoslynDirectory + NormalizePath(project))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            return Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".sln" => MergeLegacySolution(content, projects),
                ".slnx" => MergeXmlSolution(content, projects),
                _ => content,
            };
        }

        private static string MergeLegacySolution(string content, string[] projects)
        {
            var newline = content.Contains("\r\n") ? "\r\n" : "\n";
            var global = $"{newline}Global{newline}";
            const string configurations = "GlobalSection(ProjectConfigurationPlatforms) = postSolution";

            var section = Regex.Match(content,
                @"GlobalSection\(SolutionConfigurationPlatforms\) = preSolution\r?\n(?<rows>[\s\S]*?)EndGlobalSection");

            if (!content.Contains(global) || !content.Contains(configurations) || !section.Success) return content;

            var solutionConfigurations = Regex.Matches(section.Groups["rows"].Value,
                    @"^[ \t]*(?<key>[^=\r\n]+?)\s*=", RegexOptions.Multiline)
                .Cast<Match>()
                .Select(match => match.Groups["key"].Value.Trim())
                .ToArray();

            var replacedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            content = Regex.Replace(content, ProjectEntry, match =>
            {
                if (!IsRoslynProject(match.Groups["path"].Value)) return match.Value;
                replacedIds.Add(match.Groups["id"].Value);
                return string.Empty;
            }, RegexOptions.Multiline);
            content = Regex.Replace(content, @"^[ \t]*(?<id>\{[^}\r\n]+\})(?:\.|[ \t]*=)[^\r\n]*\r?\n",
                match => replacedIds.Contains(match.Groups["id"].Value) ? string.Empty : match.Value,
                RegexOptions.Multiline);

            var entries = new StringBuilder();
            var settings = new StringBuilder();
            using var md5 = MD5.Create();

            foreach (var project in projects)
            {
                var name = Path.GetFileNameWithoutExtension(project);
                var projectPath = project.Replace('/', '\\');
                var guid = new Guid(md5.ComputeHash(Encoding.UTF8.GetBytes(name))).ToString("B");
                var entry = $"Project(\"{SdkCSharpProjectType}\") = \"{name}\", \"{projectPath}\", \"{guid}\"";

                entries.Append(entry).Append(newline).Append("EndProject").Append(newline);
                foreach (var configuration in solutionConfigurations)
                {
                    settings.Append($"\t\t{guid}.{configuration}.ActiveCfg = {configuration}").Append(newline);
                    settings.Append($"\t\t{guid}.{configuration}.Build.0 = {configuration}").Append(newline);
                }
            }

            return content.Replace(global, $"{newline}{entries}Global{newline}")
                .Replace(configurations + newline, configurations + newline + settings);
        }

        private static string MergeXmlSolution(string content, string[] projects)
        {
            var solution = XDocument.Parse(content.TrimStart('\uFEFF'));
            var root = solution.Root;
            if (root?.Name.LocalName != "Solution") return content;

            var projectElement = root.Name.Namespace + "Project";
            root.Descendants(projectElement)
                .Where(element => IsRoslynProject((string?)element.Attribute("Path") ?? string.Empty))
                .Remove();
            root.Add(projects.Select(path => new XElement(projectElement, new XAttribute("Path", path))));

            var newline = content.Contains("\r\n") ? "\r\n" : "\n";
            var prefix = content.StartsWith("\uFEFF", StringComparison.Ordinal) ? "\uFEFF" : string.Empty;
            var suffix = content.EndsWith("\n", StringComparison.Ordinal) ? newline : string.Empty;
            var text = solution.ToString().Replace("\r\n", "\n").Replace("\n", newline);
            return prefix + text + suffix;
        }

        private static bool IsRoslynProject(string path) =>
            NormalizePath(path).StartsWith(RoslynDirectory, StringComparison.OrdinalIgnoreCase);

        private static string NormalizePath(string path)
        {
            var normalized = path.Replace('\\', '/');
            while (normalized.StartsWith("./", StringComparison.Ordinal))
                normalized = normalized.Substring(2);
            return normalized;
        }
    }
}
