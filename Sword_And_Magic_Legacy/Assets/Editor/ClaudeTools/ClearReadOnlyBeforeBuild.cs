// Claude: Google Drive for desktop syncs C:\sam and marks project folders ReadOnly.
// Gradle copies that attribute into its temp folders and then fails with
// "Unable to delete directory ...packageReleaseResources". Clear it before every build.
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class ClearReadOnlyBeforeBuild : IPreprocessBuildWithReport, UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report) => Run();

    // Runs right before Gradle starts: clear the exported Gradle project too.
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        var d = new DirectoryInfo(Path.GetDirectoryName(path));
        int n = Clear(d);
        foreach (var x in d.EnumerateDirectories("*", SearchOption.AllDirectories)) n += Clear(x);
        Debug.Log("ClearReadOnlyBeforeBuild: Gradle project, cleared " + n + " folders");
    }

    [MenuItem("Tools/Claude/Clear ReadOnly On Project Folders")]
    public static void Run()
    {
        string root = Path.GetDirectoryName(Application.dataPath);
        int n = 0;
        n += Clear(new DirectoryInfo(root));
        foreach (var sub in new[] { "Assets", "Library", "ProjectSettings", "Packages", "Temp" })
        {
            var d = new DirectoryInfo(Path.Combine(root, sub));
            if (!d.Exists) continue;
            n += Clear(d);
            foreach (var x in d.EnumerateDirectories("*", SearchOption.AllDirectories))
                n += Clear(x);
        }
        Debug.Log("ClearReadOnlyBeforeBuild: cleared ReadOnly on " + n + " folders");
    }

    static int Clear(DirectoryInfo d)
    {
        try
        {
            if ((d.Attributes & FileAttributes.ReadOnly) == 0) return 0;
            d.Attributes &= ~FileAttributes.ReadOnly;
            return 1;
        }
        catch { return 0; }
    }
}
