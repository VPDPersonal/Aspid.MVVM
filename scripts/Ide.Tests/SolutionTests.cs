using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace Aspid.MVVM.Editor;

public sealed class SolutionTests
{
    private static readonly XDocument Manifest = XDocument.Parse("""
        <Solution>
          <Folder Name="/Shared/"><File Path="Shared/Common.cs" /></Folder>
          <Project Path="Tools/Tools.csproj" />
          <Project Path="Tools.Tests\Tools.Tests.csproj" />
        </Solution>
        """);

    [Theory]
    [InlineData("\n", false)]
    [InlineData("\r\n", true)]
    public void ClassicSolutionKeepsUnityProjectsAndMatchesConfigurations(string newline, bool release)
    {
        const string unity = @"Project(""{TYPE}"") = ""Game"", ""Game.csproj"", ""{GAME}""";
        var input = $$"""
            Microsoft Visual Studio Solution File, Format Version 12.00
            {{unity}}
            EndProject
            Project("{TYPE}") = "Old", ".\Roslyn\Old\Old.csproj", "{OLD}"
            EndProject
            Global
                GlobalSection(SolutionConfigurationPlatforms) = preSolution
                    Debug|Any CPU = Debug|Any CPU
                    {{(release ? "Release|Any CPU = Release|Any CPU" : "")}}
                EndGlobalSection
                GlobalSection(ProjectConfigurationPlatforms) = postSolution
                    {GAME}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
                    {OLD}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
                EndGlobalSection
            EndGlobal
            """.ReplaceLineEndings(newline);

        var merged = RoslynSolution.Merge("Game.sln", input, Manifest);
        Assert.Contains(unity, merged);
        Assert.Contains("{GAME}.Debug", merged);
        Assert.DoesNotContain("Old.csproj", merged);
        Assert.DoesNotContain("{OLD}", merged);
        Assert.Contains(@"Roslyn\Tools\Tools.csproj", merged);
        Assert.Contains(@"Roslyn\Tools.Tests\Tools.Tests.csproj", merged);
        Assert.Equal(2, merged.Split(".Debug|Any CPU.Build.0").Length - 1);
        Assert.Equal(release ? 2 : 0, merged.Split(".Release|Any CPU.Build.0").Length - 1);
        Assert.Equal(merged, RoslynSolution.Merge("Game.sln", merged, Manifest));
    }

    [Fact]
    public void XmlSolutionRefreshesOnlyRoslynAndPreservesOtherFolders()
    {
        const string input = """
            <Solution>
              <Project Path="Game.csproj" />
              <Project Path="./Roslyn/Old.csproj" />
              <Project Path="Roslyn\Tools\Tools.csproj" />
              <Folder Name="/Other/"><Project Path="Other/A.csproj" /></Folder>
            </Solution>
            """;
        var merged = RoslynSolution.Merge("Game.slnx", input, Manifest);
        var paths = XDocument.Parse(merged).Descendants("Project").Select(p => (string?)p.Attribute("Path"));
        Assert.Equal(new[] { "Game.csproj", "Other/A.csproj", "Roslyn/Tools/Tools.csproj",
            "Roslyn/Tools.Tests/Tools.Tests.csproj" }, paths);
        Assert.Equal(merged, RoslynSolution.Merge("Game.slnx", merged, Manifest));
    }

    [Fact]
    public void RiderSkipsIncompatibleSdksAndPreservesOverrides()
    {
        var root = Directory.CreateTempSubdirectory("unity & sdk ");
        try
        {
            var solution = Path.Combine(root.FullName, "Game.sln");
            var required = new Version(10, 0, 300);
            var settings = solution + ".DotSettings";
            var host = Path.Combine(root.FullName, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");
            var roots = new[] { root.FullName };
            File.WriteAllText(host, "");
            File.WriteAllText(settings + ".user", "personal");
            foreach (var version in new[] { "8.0.318", "10.0.200", "10.0.400", "11.0.300", "10.0.303-preview" })
                Install(version);

            Assert.False(RiderToolset.Configure(solution, required, roots));
            Assert.False(File.Exists(settings));
            Install("10.0.303");
            Assert.True(RiderToolset.Configure(solution, required, roots));
            Assert.Equal(host, XDocument.Load(settings).Root!.Elements().Single().Value);
            Assert.Equal("personal", File.ReadAllText(settings + ".user"));
            var customized = File.ReadAllText(settings).Replace("</wpf:ResourceDictionary>",
                "<!-- shared setting --></wpf:ResourceDictionary>");
            File.WriteAllText(settings, customized);
            RiderToolset.Configure(solution, required, roots);
            Assert.Equal(customized, File.ReadAllText(settings));
            File.WriteAllText(settings, "existing team settings");
            RiderToolset.Configure(solution, required, roots);
            Assert.Equal("existing team settings", File.ReadAllText(settings));

            void Install(string version)
            {
                var folder = root.CreateSubdirectory(Path.Combine("sdk", version));
                File.WriteAllText(Path.Combine(folder.FullName, "MSBuild.dll"), "");
            }
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
