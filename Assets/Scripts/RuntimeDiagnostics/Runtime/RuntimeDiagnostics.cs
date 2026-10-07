using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RuntimeDiagnosticsToolkit
{
    /// <summary>
    /// Writes lightweight, development-only diagnostic logs to Application.persistentDataPath.
    /// This class has no project-specific dependencies and is safe to export to another Unity project.
    /// </summary>
    public static class RuntimeDiagnostics
    {
        public const string DefaultDirectoryName = "RuntimeDiagnostics";

        private const int DefaultMaximumRetainedFiles = 20;
        private static readonly object SyncRoot = new object();
        private static readonly Dictionary<string, double> LastLogTimes = new Dictionary<string, double>();
        private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(false);

        private static string directoryName = DefaultDirectoryName;
        private static string directoryPath;
        private static string logFilePath;
        private static int maximumRetainedFiles = DefaultMaximumRetainedFiles;
        private static int mainThreadId;
        private static bool initialized;
        private static bool enabled = true;

        /// <summary>Whether diagnostic writing is enabled for the current development session.</summary>
        public static bool Enabled
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return enabled;
#else
                return false;
#endif
            }
        }

        /// <summary>Absolute directory containing all diagnostic files for this application.</summary>
        public static string LogDirectory
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                lock (SyncRoot)
                {
                    EnsureInitialized();
                    return directoryPath;
                }
#else
                return string.Empty;
#endif
            }
        }

        /// <summary>Absolute path of the current session file, or an empty string before the first log is written.</summary>
        public static string CurrentLogFilePath
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                lock (SyncRoot)
                    return logFilePath ?? string.Empty;
#else
                return string.Empty;
#endif
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeAtRuntime()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            lock (SyncRoot)
            {
                mainThreadId = Thread.CurrentThread.ManagedThreadId;
                EnsureInitialized();
            }
#endif
        }

        /// <summary>
        /// Changes diagnostic settings before the first log of a session is written.
        /// directoryName must be a single folder name below persistentDataPath.
        /// </summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void Configure(string newDirectoryName = DefaultDirectoryName, int maxRetainedFiles = DefaultMaximumRetainedFiles, bool writeEnabled = true)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (string.IsNullOrWhiteSpace(newDirectoryName))
                throw new ArgumentException("A diagnostics directory name is required.", nameof(newDirectoryName));
            if (Path.IsPathRooted(newDirectoryName) || newDirectoryName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                newDirectoryName.IndexOf(Path.DirectorySeparatorChar) >= 0 || newDirectoryName.IndexOf(Path.AltDirectorySeparatorChar) >= 0 ||
                newDirectoryName.Contains(".."))
                throw new ArgumentException("The diagnostics directory name must be one safe folder name.", nameof(newDirectoryName));
            if (maxRetainedFiles < 1)
                throw new ArgumentOutOfRangeException(nameof(maxRetainedFiles), "At least one log file must be retained.");

            lock (SyncRoot)
            {
                directoryName = newDirectoryName.Trim();
                maximumRetainedFiles = maxRetainedFiles;
                enabled = writeEnabled;
                directoryPath = null;
                logFilePath = null;
                LastLogTimes.Clear();
                EnsureInitialized();
            }
#endif
        }

        /// <summary>Starts a new file on the next write. Useful after changing scene or beginning a reproduction attempt.</summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void BeginNewSession()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            lock (SyncRoot)
            {
                logFilePath = null;
                LastLogTimes.Clear();
            }
#endif
        }

        /// <summary>Writes one structured diagnostic event.</summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void Log(string category, string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Write("Info", category, message);
#endif
        }

        /// <summary>Writes a warning-level diagnostic event.</summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void LogWarning(string category, string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Write("Warning", category, message);
#endif
        }

        /// <summary>Writes an exception with its stack trace.</summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void LogException(string category, Exception exception)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (exception == null)
            {
                Write("Error", category, "exception=<null>");
                return;
            }

            Write("Error", category, exception.ToString());
#endif
        }

        /// <summary>
        /// Writes an event only when the same key has not been logged within intervalSeconds.
        /// Use a stable key for high-frequency code paths.
        /// </summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void LogThrottled(string key, float intervalSeconds, string category, string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!enabled)
                return;

            string throttleKey = string.IsNullOrWhiteSpace(key) ? category ?? "General" : key;
            double now = GetMonotonicSeconds();
            lock (SyncRoot)
            {
                if (LastLogTimes.TryGetValue(throttleKey, out double previous) && now - previous < Math.Max(0f, intervalSeconds))
                    return;
                LastLogTimes[throttleKey] = now;
            }

            Write("Info", category, message);
#endif
        }

        /// <summary>Deletes all .log files owned by this toolkit. Intended for the editor menu or developer tools.</summary>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void ClearLogFiles()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            lock (SyncRoot)
            {
                EnsureInitialized();
                if (!Directory.Exists(directoryPath))
                    return;

                foreach (FileInfo file in new DirectoryInfo(directoryPath).GetFiles("*.log"))
                    file.Delete();

                logFilePath = null;
                LastLogTimes.Clear();
            }
#endif
        }

        private static void Write(string level, string category, string message)
        {
            if (!enabled)
                return;

            try
            {
                lock (SyncRoot)
                {
                    EnsureInitialized();
                    EnsureLogFile();
                    if (string.IsNullOrEmpty(logFilePath))
                        return;

                    string scene = GetSceneName();
                    string frame = IsMainThread() ? Time.frameCount.ToString() : "background";
                    string realtime = IsMainThread() ? Time.realtimeSinceStartup.ToString("F3") : "background";
                    string line = string.Format(
                        "{0:yyyy-MM-dd HH:mm:ss.fff} | level={1} | frame={2} | realtime={3} | scene={4} | thread={5} | category={6} | {7}",
                        DateTime.Now,
                        NormalizeField(level, "Info"),
                        frame,
                        realtime,
                        NormalizeField(scene, "Untitled"),
                        Thread.CurrentThread.ManagedThreadId,
                        NormalizeField(category, "General"),
                        NormalizeMessage(message));
                    File.AppendAllText(logFilePath, line + Environment.NewLine, Utf8WithoutBom);
                }
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning("[RuntimeDiagnostics] Could not write diagnostics: " + exception.Message);
            }
        }

        private static void EnsureInitialized()
        {
            if (initialized)
                return;

            if (mainThreadId == 0)
                mainThreadId = Thread.CurrentThread.ManagedThreadId;

            directoryPath = Path.Combine(Application.persistentDataPath, directoryName);
            initialized = true;
        }

        private static void EnsureLogFile()
        {
            if (!string.IsNullOrEmpty(logFilePath))
                return;

            Directory.CreateDirectory(directoryPath);
            string sceneName = MakeSafeFileName(GetSceneName());
            string fileName = string.Format("runtime_{0}_{1}_{2}.log", DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"), sceneName, Guid.NewGuid().ToString("N").Substring(0, 8));
            logFilePath = Path.Combine(directoryPath, fileName);
            File.WriteAllText(logFilePath, "Runtime diagnostics session started" + Environment.NewLine, Utf8WithoutBom);
            CleanupOldFiles();
            UnityEngine.Debug.Log("[RuntimeDiagnostics] File: " + logFilePath);
        }

        private static void CleanupOldFiles()
        {
            FileInfo[] files = new DirectoryInfo(directoryPath).GetFiles("*.log");
            Array.Sort(files, (left, right) => right.LastWriteTimeUtc.CompareTo(left.LastWriteTimeUtc));
            for (int index = maximumRetainedFiles; index < files.Length; index++)
                files[index].Delete();
        }

        private static bool IsMainThread()
        {
            return mainThreadId != 0 && Thread.CurrentThread.ManagedThreadId == mainThreadId;
        }

        private static string GetSceneName()
        {
            return IsMainThread() ? SceneManager.GetActiveScene().name : "BackgroundThread";
        }

        private static double GetMonotonicSeconds()
        {
            return (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency;
        }

        private static string NormalizeField(string value, string fallback)
        {
            string result = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
            return result.Replace("\r", " ").Replace("\n", " ").Replace("|", "/");
        }

        private static string NormalizeMessage(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "<empty>";
            return value.Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private static string MakeSafeFileName(string value)
        {
            string result = string.IsNullOrWhiteSpace(value) ? "Untitled" : value;
            foreach (char invalid in Path.GetInvalidFileNameChars())
                result = result.Replace(invalid, '_');
            return result;
        }
    }
}
