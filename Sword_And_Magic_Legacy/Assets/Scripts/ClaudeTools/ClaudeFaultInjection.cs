#if UNITY_EDITOR
// Claude: Editor-only fault injection for testing update/network error handling.
// Control file: <project>/ClaudeCLI/fault.txt, one setting per line, e.g.
//   download_fail=1     -> every update download attempt fails (simulated network error)
//   download_fail=0     -> normal behaviour
//   download_stall=1    -> connection stays open but no data arrives (real WebClient path, triggers the 15s watchdog)
// The file is re-read at most once per second.
using System;
using System.IO;
using UnityEngine;

public static class ClaudeFaultInjection
{
    private static string _file;
    private static DateTime _lastRead = DateTime.MinValue;
    private static bool _downloadFail;
    private static bool _downloadStall;
    private static readonly object Lock = new object();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Init()
    {
        _file = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeCLI", "fault.txt"));
        _lastRead = DateTime.MinValue;
        _downloadFail = false;
        _downloadStall = false;
    }

    public static bool DownloadShouldStall()
    {
        Refresh();
        return _downloadStall;
    }

    public static bool DownloadShouldFail()
    {
        Refresh();
        return _downloadFail;
    }

    private static void Refresh()
    {
        lock (Lock)
        {
            if (_file == null || (DateTime.UtcNow - _lastRead).TotalSeconds < 1.0) return;
            _lastRead = DateTime.UtcNow;
            bool fail = false;
            bool stall = false;
            try
            {
                if (File.Exists(_file))
                {
                    foreach (string raw in File.ReadAllLines(_file))
                    {
                        string line = raw.Trim();
                        if (line.StartsWith("download_fail=", StringComparison.OrdinalIgnoreCase))
                        {
                            fail = line.EndsWith("=1");
                        }
                        else if (line.StartsWith("download_stall=", StringComparison.OrdinalIgnoreCase))
                        {
                            stall = line.EndsWith("=1");
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            if (fail != _downloadFail)
            {
                _downloadFail = fail;
                Debug.Log("[ClaudeFault] download_fail=" + (fail ? 1 : 0));
            }
            if (stall != _downloadStall)
            {
                _downloadStall = stall;
                Debug.Log("[ClaudeFault] download_stall=" + (stall ? 1 : 0));
            }
        }
    }
}
#endif
