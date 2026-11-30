using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Legado.Client.Editor
{
    /// <summary>
    /// Build de Windows por código (CI con GameCI y uso local).
    /// Uso: <c>-batchmode -executeMethod Legado.Client.Editor.BuildScript.BuildWindows -quit</c>.
    /// Acepta opcionalmente <c>-customBuildPath &lt;ruta&gt;</c> (lo pasa GameCI); si no, usa
    /// <c>Builds/Windows/Legado.exe</c> relativo al proyecto.
    /// </summary>
    public static class BuildScript
    {
        public const string DefaultWindowsPath = "Builds/Windows/Legado.exe";

        public static void BuildWindows()
        {
            ProjectSetup.Run();

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.MainScenePath },
                locationPathName = GetArgument("-customBuildPath") ?? DefaultWindowsPath,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("[BuildScript] Build fallida: " + summary.result
                    + " (" + summary.totalErrors + " errores).");
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
                return;
            }

            Debug.Log("[BuildScript] Build correcta en " + summary.outputPath
                + " (" + summary.totalSize + " bytes).");
        }

        private static string GetArgument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.Ordinal)
                    && !string.IsNullOrWhiteSpace(args[i + 1]))
                    return args[i + 1];
            }
            return null;
        }
    }
}
