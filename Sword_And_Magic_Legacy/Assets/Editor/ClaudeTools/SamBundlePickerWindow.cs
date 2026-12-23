// Claude: Editor-only window to pick asset bundles with checkboxes and build them.
// Tools > Asset Bundles > Bundle Picker (checkboxes)...
// Writes Temp/custom_bundles.txt + Temp/custom_target.txt and calls AssetBundleBuilder.BuildCustomBatch(),
// so the build/BundleInfo/deploy logic is exactly the same as "Build Custom Bundles".
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class SamBundlePickerWindow : EditorWindow
{
    private const string MANIFEST_DIR = "Assets/Editor/BundleManifests";
    private const string PREFS_SEL = "SamBundlePicker.Selected";
    private const string PREFS_TARGET = "SamBundlePicker.Target";
    private static readonly string[] TargetNames = { "Active", "Android", "StandaloneWindows", "StandaloneWindows64" };

    private List<string> allBundles = new List<string>();
    private HashSet<string> selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private string search = "";
    private bool onlySelected;
    private int targetIndex;
    private Vector2 scroll;

    [MenuItem("Tools/Asset Bundles/Bundle Picker (checkboxes)...")]
    public static void Open()
    {
        var w = GetWindow<SamBundlePickerWindow>("Bundle Picker");
        w.minSize = new Vector2(460, 400);
        w.Reload();
    }

    private void OnEnable()
    {
        targetIndex = Mathf.Clamp(EditorPrefs.GetInt(PREFS_TARGET, 0), 0, TargetNames.Length - 1);
        selected.Clear();
        foreach (var s in EditorPrefs.GetString(PREFS_SEL, "").Split('\n'))
            if (!string.IsNullOrWhiteSpace(s)) selected.Add(s.Trim());
        Reload();
    }

    private void Reload()
    {
        allBundles.Clear();
        if (Directory.Exists(MANIFEST_DIR))
        {
            foreach (var m in Directory.GetFiles(MANIFEST_DIR, "*.manifest"))
            {
                string n = Path.GetFileNameWithoutExtension(m);
                if (n.Equals("Bundle", StringComparison.OrdinalIgnoreCase)) continue;
                allBundles.Add(n);
            }
        }
        allBundles.Sort(StringComparer.OrdinalIgnoreCase);
        // drop selections whose manifest disappeared
        selected.RemoveWhere(s => !allBundles.Contains(s, StringComparer.OrdinalIgnoreCase));
    }

    private void SaveSelection()
    {
        EditorPrefs.SetString(PREFS_SEL, string.Join("\n", selected.ToArray()));
        EditorPrefs.SetInt(PREFS_TARGET, targetIndex);
    }

    private bool Matches(string name)
    {
        if (onlySelected && !selected.Contains(name)) return false;
        if (string.IsNullOrEmpty(search)) return true;
        foreach (var part in search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            if (name.IndexOf(part, StringComparison.OrdinalIgnoreCase) < 0) return false;
        return true;
    }

    private void OnGUI()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField, GUILayout.ExpandWidth(true));
        if (GUILayout.Button("x", EditorStyles.toolbarButton, GUILayout.Width(20))) { search = ""; GUI.FocusControl(null); }
        onlySelected = GUILayout.Toggle(onlySelected, "Only selected", EditorStyles.toolbarButton, GUILayout.Width(95));
        if (GUILayout.Button("Reload", EditorStyles.toolbarButton, GUILayout.Width(55))) Reload();
        EditorGUILayout.EndHorizontal();

        var visible = allBundles.Where(Matches).ToList();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select shown")) { foreach (var b in visible) selected.Add(b); SaveSelection(); }
        if (GUILayout.Button("Unselect shown")) { foreach (var b in visible) selected.Remove(b); SaveSelection(); }
        if (GUILayout.Button("Clear all")) { selected.Clear(); SaveSelection(); }
        if (GUILayout.Button("Load last build list")) LoadFromCustomFile();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField(string.Format("Shown: {0} / {1}    Selected: {2}", visible.Count, allBundles.Count, selected.Count), EditorStyles.miniLabel);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var b in visible)
        {
            bool was = selected.Contains(b);
            bool now = EditorGUILayout.ToggleLeft(b, was);
            if (now != was)
            {
                if (now) selected.Add(b); else selected.Remove(b);
                SaveSelection();
            }
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Target", GUILayout.Width(50));
        int t = EditorGUILayout.Popup(targetIndex, TargetNames);
        if (t != targetIndex) { targetIndex = t; SaveSelection(); }
        EditorGUILayout.EndHorizontal();
        if (targetIndex == 0)
            EditorGUILayout.LabelField("Active = " + EditorUserBuildSettings.activeBuildTarget, EditorStyles.miniLabel);

        bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
        if (playing) EditorGUILayout.HelpBox("Exit Play mode before building.", MessageType.Warning);

        using (new EditorGUI.DisabledScope(selected.Count == 0 || playing))
        {
            if (GUILayout.Button(string.Format("Build {0} selected bundle(s)", selected.Count), GUILayout.Height(30)))
            {
                var list = selected.ToList();
                list.Sort(StringComparer.OrdinalIgnoreCase);
                string tgt = TargetNames[targetIndex];
                if (EditorUtility.DisplayDialog("Build bundles",
                        "Build " + list.Count + " bundle(s) for " + (targetIndex == 0 ? EditorUserBuildSettings.activeBuildTarget.ToString() : tgt) + "?\n\n" +
                        string.Join("\n", list.Take(15).ToArray()) + (list.Count > 15 ? "\n..." : ""),
                        "Build", "Cancel"))
                {
                    // Run outside OnGUI.
                    EditorApplication.delayCall += () => RunBuild(list, tgt);
                }
            }
        }
    }

    private void LoadFromCustomFile()
    {
        const string f = "Temp/custom_bundles.txt";
        if (!File.Exists(f)) { ShowNotification(new GUIContent("No Temp/custom_bundles.txt")); return; }
        selected.Clear();
        foreach (var l in File.ReadAllLines(f))
        {
            string n = l.Trim();
            if (n.Length == 0) continue;
            string hit = allBundles.FirstOrDefault(b => b.Equals(n, StringComparison.OrdinalIgnoreCase)
                || b.Equals(n + ".bundle", StringComparison.OrdinalIgnoreCase)
                || b.Equals(n + ".unity3d", StringComparison.OrdinalIgnoreCase));
            if (hit != null) selected.Add(hit);
        }
        SaveSelection();
    }

    private static void RunBuild(List<string> bundles, string target)
    {
        if (bundles.Count == 0) return; // empty list would mean "build ALL" in BuildCustomBatch
        Directory.CreateDirectory("Temp");
        File.WriteAllLines("Temp/custom_bundles.txt", bundles.ToArray());
        File.WriteAllText("Temp/custom_target.txt", target == "Active" ? "" : target);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        AssetBundleBuilder.BuildCustomBatch();
        string log = "Temp/BuildCustomBundles.log";
        if (File.Exists(log))
        {
            string text = File.ReadAllText(log);
            Debug.Log("[BundlePicker] " + text);
            EditorUtility.DisplayDialog("Build bundles", text.Length > 1500 ? text.Substring(0, 1500) + "\n..." : text, "OK");
        }
    }
}
