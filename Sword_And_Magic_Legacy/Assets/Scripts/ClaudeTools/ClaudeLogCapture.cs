#if UNITY_EDITOR
// Claude: captures every Unity log message (incl. exceptions from background threads)
// into <project>/ClaudeCLI/logs/game_latest.log so that it can be read outside the Editor.
// Editor-only: excluded from player builds.
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class ClaudeLogCapture
{
    private static readonly object Lock = new object();
    private static StreamWriter _writer;
    private static string _path;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Init()
    {
        Shutdown();
        try
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI", "logs"));
            Directory.CreateDirectory(dir);
            _path = Path.Combine(dir, "game_latest.log");
            string prev = Path.Combine(dir, "game_prev.log");
            if (File.Exists(_path))
            {
                File.Copy(_path, prev, true);
            }
            _writer = new StreamWriter(new FileStream(_path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false));
            _writer.AutoFlush = true;
            _writer.WriteLine("=== Play session started " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");

            Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.ScriptOnly);
            Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.ScriptOnly);
            Application.SetStackTraceLogType(LogType.Assert, StackTraceLogType.ScriptOnly);

            Application.logMessageReceivedThreaded += OnLog;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandled;
            TaskScheduler.UnobservedTaskException += OnUnobservedTask;
            Application.quitting += Shutdown;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[ClaudeLogCapture] init failed: " + e.Message);
        }
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        bool withStack = type == LogType.Error || type == LogType.Exception || type == LogType.Assert;
        Write(type.ToString(), condition, withStack ? stackTrace : null);
    }

    private static void OnUnhandled(object sender, UnhandledExceptionEventArgs e)
    {
        Write("Unhandled", e.ExceptionObject?.ToString(), null);
    }

    private static void OnUnobservedTask(object sender, UnobservedTaskExceptionEventArgs e)
    {
        Write("UnobservedTask", e.Exception?.ToString(), null);
    }

    private static void Write(string type, string message, string stack)
    {
        lock (Lock)
        {
            if (_writer == null) return;
            try
            {
                _writer.Write(DateTime.Now.ToString("HH:mm:ss.fff"));
                _writer.Write(" [");
                _writer.Write(type);
                _writer.Write("] ");
                _writer.WriteLine(message);
                if (!string.IsNullOrEmpty(stack))
                {
                    _writer.WriteLine(stack.TrimEnd());
                }
            }
            catch (Exception)
            {
            }
        }
    }

    private static void Shutdown()
    {
        Application.logMessageReceivedThreaded -= OnLog;
        AppDomain.CurrentDomain.UnhandledException -= OnUnhandled;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTask;
        lock (Lock)
        {
            if (_writer != null)
            {
                try { _writer.WriteLine("=== Play session ended " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ==="); } catch (Exception) { }
                try { _writer.Dispose(); } catch (Exception) { }
                _writer = null;
            }
        }
    }
}
#endif
