#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using RuntimeDiagnosticsToolkit;
using UnityEditor;

namespace RuntimeDiagnosticsToolkit.Editor
{
    /// <summary>Editor-only file management commands for RuntimeDiagnostics.</summary>
    public static class RuntimeDiagnosticsMenu
    {
        [MenuItem("Tools/Debug/Runtime Diagnostics/Open Folder")]
        private static void OpenFolder()
        {
            string directory = RuntimeDiagnostics.LogDirectory;
            Directory.CreateDirectory(directory);
            Process.Start(new ProcessStartInfo(directory) { UseShellExecute = true });
        }

        [MenuItem("Tools/Debug/Runtime Diagnostics/Clear Logs")]
        private static void ClearLogs()
        {
            if (!EditorUtility.DisplayDialog("Clear Runtime Diagnostics", "Delete all Runtime Diagnostics .log files? This cannot be undone.", "Delete Logs", "Cancel"))
                return;

            RuntimeDiagnostics.ClearLogFiles();
        }
    }
}
#endif
