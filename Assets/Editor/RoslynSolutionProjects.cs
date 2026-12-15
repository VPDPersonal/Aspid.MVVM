using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Unity.CodeEditor;
using UnityEditor;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace Aspid.MVVM.Editor
{
    internal sealed class RoslynSolutionProjects : AssetPostprocessor
    {
        private const string Manifest = "Roslyn/Aspid.MVVM.Roslyn.slnx";

        // On first import Unity can generate the solution before this postprocessor is compiled.
        [InitializeOnLoadMethod]
        private static void SyncOnOpen()
        {
            const string key = "Aspid.MVVM.Editor.SolutionSynced";
            if (Application.isBatchMode || SessionState.GetBool(key, false) || !File.Exists(Manifest)) return;

            var solution = new DirectoryInfo(Application.dataPath).Parent.Name + ".sln";
            if (File.Exists(solution))
                ConfigureRider(solution);

            EditorApplication.delayCall += () =>
            {
                CodeEditor.CurrentEditor.SyncAll();
                SessionState.SetBool(key, true);
            };
        }

        private static string OnGeneratedSlnSolution(string path, string content)
        {
            if (!File.Exists(Manifest)) return content;

            if (path.EndsWith(".sln", StringComparison.OrdinalIgnoreCase))
                ConfigureRider(path);

            return RoslynSolution.Merge(path, content, XDocument.Load(Manifest));
        }

        private static void ConfigureRider(string path)
        {
            try
            {
                var sdk = JObject.Parse(File.ReadAllText("global.json"))["sdk"];
                if (!Version.TryParse((string)sdk?["version"], out var version)) return;

                if (!RiderToolset.Configure(path, version, RiderToolset.Installations()))
                    Debug.LogWarning($"Install .NET SDK {version} or a newer patch in the same feature band for Roslyn.");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                or JsonException or XmlException)
            {
                Debug.LogWarning($"Could not configure the Rider SDK for {path}. {exception.Message}");
            }
        }
    }
}
