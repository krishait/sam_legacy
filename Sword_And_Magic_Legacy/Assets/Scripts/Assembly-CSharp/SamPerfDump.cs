using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;

// Diagnostics for FPS drops: Ctrl+Shift+D writes a snapshot of the scene / settings to a text file.
// Editor: <project>/ClaudeCLI/logs/perf_dump.txt, player: <persistentDataPath>/perf_dump.txt
public class SamPerfDump : MonoBehaviour
{
	private static SamPerfDump sInstance;

	private float mAccumTime;

	private int mAccumFrames;

	private float mWorstFrame;

	private float mLastFps;

	private float mLastWorstMs;

	public static void Ensure()
	{
		if (sInstance == null)
		{
			GameObject gameObject = new GameObject("SamPerfDump");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			sInstance = gameObject.AddComponent<SamPerfDump>();
		}
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		mAccumTime += unscaledDeltaTime;
		mAccumFrames++;
		mWorstFrame = Mathf.Max(mWorstFrame, unscaledDeltaTime);
		if (mAccumTime >= 1f)
		{
			mLastFps = (float)mAccumFrames / mAccumTime;
			mLastWorstMs = mWorstFrame * 1000f;
			mAccumTime = 0f;
			mAccumFrames = 0;
			mWorstFrame = 0f;
		}
		bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		if (ctrl && shift && Input.GetKeyDown(KeyCode.D))
		{
			string text = WriteDump();
			if (!string.IsNullOrEmpty(text))
			{
				UEGlobal.ShowNotify("Perf dump: " + text);
			}
		}
	}

	private string WriteDump()
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("==== Perf dump " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " frame=" + Time.frameCount + " uptime=" + Time.realtimeSinceStartup.ToString("F0") + "s");
			sb.AppendLine(string.Format("fps(1s)={0:F1} worstFrame={1:F1}ms smoothDelta={2:F1}ms timeScale={3}", mLastFps, mLastWorstMs, Time.smoothDeltaTime * 1000f, Time.timeScale));
			sb.AppendLine(string.Format("targetFrameRate={0} wanted={1} vSync={2} quality={3}({4}) AA={5} samAA={6} focus={7} runInBackground={8}", Application.targetFrameRate, SamClientSettings.GetTargetFrameRate(), QualitySettings.vSyncCount, QualitySettings.GetQualityLevel(), QualitySettings.names[QualitySettings.GetQualityLevel()], QualitySettings.antiAliasing, SamClientSettings.AntiAliasing, Application.isFocused, Application.runInBackground));
			sb.AppendLine(string.Format("screen={0}x{1} mode={2} dpi={3}", Screen.width, Screen.height, Screen.fullScreenMode, Screen.dpi));
			UEConfig config = UEGlobal.GetConfig();
			if (config != null)
			{
				sb.AppendLine(string.Format("GeneralLevel={0} FastMode={1} EffectLevel={2} ShadowLevel={3} PlayerMaxShowNum={4} NPCMaxShowNum={5}", config.SysSet.GeneralLevel, config.SysSet.FastMode, config.SysSet.EffectLevel, config.SysSet.ShadowLevel, config.SysSet.PlayerMaxShowNum, config.SysSet.NPCMaxShowNum));
			}
			sb.AppendLine(string.Format("mono used={0}MB heap={1}MB, unity allocated={2}MB reserved={3}MB, gfx driver={4}MB, GC count={5}", Profiler.GetMonoUsedSizeLong() >> 20, Profiler.GetMonoHeapSizeLong() >> 20, Profiler.GetTotalAllocatedMemoryLong() >> 20, Profiler.GetTotalReservedMemoryLong() >> 20, Profiler.GetAllocatedMemoryForGraphicsDriver() >> 20, GC.CollectionCount(0)));

			Camera[] cameras = Camera.allCameras;
			sb.AppendLine("cameras enabled=" + cameras.Length);
			for (int i = 0; i < cameras.Length; i++)
			{
				Camera camera = cameras[i];
				sb.AppendLine(string.Format("  cam {0} depth={1} mask={2} rt={3} msaa={4} comps={5}", camera.name, camera.depth, camera.cullingMask, (camera.targetTexture != null) ? (camera.targetTexture.width + "x" + camera.targetTexture.height) : "-", camera.allowMSAA, ComponentNames(camera.gameObject)));
			}

			ParticleSystem[] array = UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			int num = 0;
			int num2 = 0;
			Dictionary<string, int> effectRoots = new Dictionary<string, int>();
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].isPlaying)
				{
					num++;
				}
				num2 += array[j].particleCount;
				Transform root = EffectRoot(array[j].transform);
				string key = root.name;
				int value;
				effectRoots.TryGetValue(key, out value);
				effectRoots[key] = value + 1;
			}
			sb.AppendLine(string.Format("particle systems active={0} playing={1} particles={2}", array.Length, num, num2));
			AppendTop(sb, "  top particle roots", effectRoots, 25);

			Renderer[] array2 = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			int num3 = 0;
			Dictionary<string, int> rendererRoots = new Dictionary<string, int>();
			for (int k = 0; k < array2.Length; k++)
			{
				if (array2[k].enabled && array2[k].isVisible)
				{
					num3++;
				}
				string name = EffectRoot(array2[k].transform).name;
				int value2;
				rendererRoots.TryGetValue(name, out value2);
				rendererRoots[name] = value2 + 1;
			}
			sb.AppendLine(string.Format("renderers active={0} visible={1}", array2.Length, num3));
			AppendTop(sb, "  top renderer roots", rendererRoots, 25);

			AudioSource[] array3 = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			int num4 = 0;
			for (int l = 0; l < array3.Length; l++)
			{
				if (array3[l].isPlaying)
				{
					num4++;
				}
			}
			sb.AppendLine(string.Format("audio sources={0} playing={1}", array3.Length, num4));
			sb.AppendLine(string.Format("lights={0} animators={1} animations={2} uipanels={3} uiwidgets(active)={4}", UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length, UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Length, UnityEngine.Object.FindObjectsByType<Animation>(FindObjectsSortMode.None).Length, UIPanel.list.Count, UnityEngine.Object.FindObjectsByType<UIWidget>(FindObjectsSortMode.None).Length));

			GameObject[] array4 = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			int num5 = 0;
			Dictionary<string, int> topLevel = new Dictionary<string, int>();
			for (int m = 0; m < array4.Length; m++)
			{
				if (array4[m].activeInHierarchy)
				{
					num5++;
				}
				if (array4[m].transform.parent == null)
				{
					string name2 = array4[m].name;
					int value3;
					topLevel.TryGetValue(name2, out value3);
					topLevel[name2] = value3 + 1;
				}
			}
			sb.AppendLine(string.Format("gameobjects total={0} active={1} roots={2}", array4.Length, num5, topLevel.Count));
			AppendTop(sb, "  top root objects", topLevel, 25);

			MonoBehaviour[] array5 = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			Dictionary<string, int> scripts = new Dictionary<string, int>();
			for (int n = 0; n < array5.Length; n++)
			{
				if (array5[n] != null && array5[n].enabled)
				{
					string name3 = array5[n].GetType().Name;
					int value4;
					scripts.TryGetValue(name3, out value4);
					scripts[name3] = value4 + 1;
				}
			}
			sb.AppendLine("enabled scripts=" + array5.Length);
			AppendTop(sb, "  top scripts", scripts, 30);
			sb.AppendLine();

			string path = GetDumpPath();
			File.AppendAllText(path, sb.ToString());
			Debug.Log("[SamPerfDump] written to " + path);
			return path;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SamPerfDump] error: " + ex);
			return null;
		}
	}

	private static string GetDumpPath()
	{
		if (Application.isEditor)
		{
			string text = Path.Combine(Application.dataPath, "../ClaudeCLI/logs");
			Directory.CreateDirectory(text);
			return Path.GetFullPath(Path.Combine(text, "perf_dump.txt"));
		}
		return Path.Combine(Application.persistentDataPath, "perf_dump.txt");
	}

	// Walks up to the object right below a top-level root, which is usually the effect / model instance.
	private static Transform EffectRoot(Transform t)
	{
		Transform transform = t;
		while (transform.parent != null && transform.parent.parent != null)
		{
			transform = transform.parent;
		}
		return transform;
	}

	private static string ComponentNames(GameObject go)
	{
		Component[] components = go.GetComponents<Component>();
		List<string> list = new List<string>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] != null)
			{
				list.Add(components[i].GetType().Name + ((components[i] is Behaviour && !((Behaviour)components[i]).enabled) ? "(off)" : string.Empty));
			}
		}
		return string.Join(",", list.ToArray());
	}

	private static void AppendTop(StringBuilder sb, string title, Dictionary<string, int> dict, int max)
	{
		List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(dict);
		list.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => b.Value.CompareTo(a.Value));
		sb.Append(title).Append(": ");
		for (int i = 0; i < list.Count && i < max; i++)
		{
			sb.Append(list[i].Key).Append('=').Append(list[i].Value).Append("; ");
		}
		sb.AppendLine();
	}
}
