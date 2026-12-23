using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Login Scene Editor: the scene behind the login / role select screens.
// - location + music: InstanceInfoConfig.xml, instance 0 (<path>, <music>)
// - camera + character: LoginRoleConf.xml <SelectRoleConf> (create role models move together with the character)
// - flying actors: LoginRoleConf.xml <SkyActor> rows, played by LoginSkyActor.cs in the game
// Both files are in the config bundle; "Save + build config" rebuilds it.
public class SamLoginSceneEditor : EditorWindow
{
	private const string ROLE_CONF = "Assets/bundleresources/config/LoginRoleConf.xml";

	private const string INSTANCE_CONF = "Assets/bundleresources/config/InstanceInfoConfig.xml";

	private const string MAPRES_DIR = "Assets/bundleresources/mapres";

	private const string MODEL_DIR = "Assets/bundleresources/model/npc";

	private const string CONFIG_BUNDLE = "assets&resources&config.bundle";

	private const float CHARACTER_DISTANCE = 3.5f;

	private class SkyActor
	{
		public bool enabled = true;

		public string model = string.Empty;

		public string action = string.Empty;

		public Vector3 center = new Vector3(0f, 20f, 0f);

		public float radius = 35f;

		public float speed = 12f;

		public float scale = 1f;

		public float startAngle;

		public bool clockwise;

		public float bob;

		public float bobSpeed = 1f;

		public float yawOffset;

		public float animSpeed = 1f;

		public bool foldout = true;

		public SkyActor Clone()
		{
			return (SkyActor)MemberwiseClone();
		}
	}

	private class ModelEntry
	{
		public string label;

		public string path;

		public string[] clips;
	}

	// Location
	private string mScenePath = string.Empty;

	private string mMusic = string.Empty;

	private List<string> mMaps = new List<string>();

	private List<string> mMusics = new List<string>();

	// Camera + character
	private Vector3 mCamPos;

	private Vector3 mCamRot;

	private Vector3 mCharPos;

	private float mCharYaw;

	// Character position in the file when it was loaded (create role models are moved by the difference).
	private Vector3 mLoadedCharPos;

	// Actors
	private List<SkyActor> mActors = new List<SkyActor>();

	private List<ModelEntry> mModels;

	private string[] mModelLabels = new string[0];

	private bool mDirty;

	private bool mLoaded;

	private string mStatus = string.Empty;

	private Vector2 mScroll;

	private bool mShowInScene = true;

	private bool mEditHandles = true;

	private bool mPreview = true;

	private double mPreviewStart;

	[MenuItem("Tools/Login Scene Editor")]
	private static void Open()
	{
		GetWindow<SamLoginSceneEditor>("Login Scene").Show();
	}

	private void OnEnable()
	{
		SceneView.duringSceneGui += OnSceneGUI;
		EditorApplication.update += OnEditorUpdate;
		mPreviewStart = EditorApplication.timeSinceStartup;
		if (!mLoaded)
		{
			Load();
		}
	}

	private void OnDisable()
	{
		SceneView.duringSceneGui -= OnSceneGUI;
		EditorApplication.update -= OnEditorUpdate;
	}

	private void OnEditorUpdate()
	{
		if (mShowInScene && mPreview && mActors.Count > 0)
		{
			SceneView.RepaintAll();
		}
	}

	// ---------------------------------------------------------------- load

	private void Load()
	{
		mLoaded = true;
		mDirty = false;
		mStatus = string.Empty;
		ScanMaps();
		try
		{
			string inst = File.ReadAllText(INSTANCE_CONF);
			string block = Instance0Block(inst);
			mScenePath = Cdata(block, "path");
			mMusic = Cdata(block, "music");
			mMusics.Clear();
			foreach (Match m in Regex.Matches(inst, "<music><!\\[CDATA\\[([^\\]]*)\\]\\]></music>"))
			{
				if (!mMusics.Contains(m.Groups[1].Value))
				{
					mMusics.Add(m.Groups[1].Value);
				}
			}
			mMusics.Sort(StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception ex)
		{
			mStatus = "InstanceInfoConfig.xml: " + ex.Message;
		}
		try
		{
			XmlDocument doc = LoadRoleConf();
			XmlElement select = doc.DocumentElement["SelectRoleConf"];
			if (select != null)
			{
				mCharPos = ParseVec(select.GetAttribute("pos"));
				mLoadedCharPos = mCharPos;
				mCharYaw = ParseVec(select.GetAttribute("rotate")).y;
				mCamPos = ParseVec(select.GetAttribute("campos"));
				mCamRot = ParseVec(select.GetAttribute("camrotate"));
			}
			mActors.Clear();
			foreach (XmlElement e in doc.DocumentElement.GetElementsByTagName("SkyActor"))
			{
				SkyActor a = new SkyActor();
				a.enabled = e.GetAttribute("enable") != "0";
				a.model = e.GetAttribute("model");
				a.action = e.GetAttribute("action");
				if (e.HasAttribute("center"))
				{
					a.center = ParseVec(e.GetAttribute("center"));
				}
				a.radius = GetFloat(e, "radius", a.radius);
				a.speed = GetFloat(e, "speed", a.speed);
				a.scale = GetFloat(e, "scale", a.scale);
				a.startAngle = GetFloat(e, "startAngle", a.startAngle);
				a.clockwise = e.GetAttribute("clockwise") == "1";
				a.bob = GetFloat(e, "bob", a.bob);
				a.bobSpeed = GetFloat(e, "bobSpeed", a.bobSpeed);
				a.yawOffset = GetFloat(e, "yawOffset", a.yawOffset);
				a.animSpeed = GetFloat(e, "animSpeed", a.animSpeed);
				mActors.Add(a);
			}
		}
		catch (Exception ex)
		{
			mStatus = "LoginRoleConf.xml: " + ex.Message;
		}
	}

	private void ScanMaps()
	{
		mMaps.Clear();
		if (!Directory.Exists(MAPRES_DIR))
		{
			return;
		}
		foreach (string dir in Directory.GetDirectories(MAPRES_DIR))
		{
			string name = Path.GetFileName(dir);
			if (File.Exists(Path.Combine(dir, name + ".unity")))
			{
				mMaps.Add(name);
			}
		}
		mMaps.Sort(delegate(string a, string b)
		{
			int na = MapNumber(a);
			int nb = MapNumber(b);
			return (na != nb) ? na.CompareTo(nb) : string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
		});
	}

	private static int MapNumber(string name)
	{
		Match m = Regex.Match(name, "\\d+");
		return m.Success ? int.Parse(m.Value) : int.MaxValue;
	}

	private void ScanModels()
	{
		mModels = new List<ModelEntry>();
		if (Directory.Exists(MODEL_DIR))
		{
			foreach (string file in Directory.GetFiles(MODEL_DIR, "*.mod.bytes", SearchOption.AllDirectories))
			{
				ModelEntry entry = ReadModel(file.Replace('\\', '/'));
				if (entry != null)
				{
					mModels.Add(entry);
				}
			}
		}
		mModels.Sort((a, b) => string.Compare(a.label, b.label, StringComparison.OrdinalIgnoreCase));
		mModelLabels = new string[mModels.Count];
		for (int i = 0; i < mModels.Count; i++)
		{
			mModelLabels[i] = mModels[i].label;
		}
	}

	// The game path of the model ("Model&NPC&GroundMount&LongZuoQi&LongZuoQi.mod") and its animation clips,
	// read from the UTF-16 strings of the .mod file.
	private static ModelEntry ReadModel(string file)
	{
		string modName = Path.GetFileName(file);
		modName = modName.Substring(0, modName.Length - ".mod.bytes".Length);
		string folder = Path.GetFileName(Path.GetDirectoryName(file));
		string category = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(file)));
		List<string> strings;
		try
		{
			strings = Utf16Strings(File.ReadAllBytes(file));
		}
		catch (Exception)
		{
			return null;
		}
		string dir = null;
		List<string> clips = new List<string>();
		foreach (string raw in strings)
		{
			string s = raw;
			if (s.StartsWith("Assets&Resources&", StringComparison.OrdinalIgnoreCase))
			{
				s = s.Substring("Assets&Resources&".Length);
			}
			string[] seg = s.Split('&');
			if (s.IndexOf("&Fbx&", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				// "BenPao", "BenPao.anim(" ... -> the leading name only.
				string clip = Regex.Match(seg[seg.Length - 1], "^[A-Za-z0-9_]+").Value;
				if (clip.Length > 0 && !clips.Contains(clip))
				{
					clips.Add(clip);
				}
			}
			else if (dir == null && seg.Length >= 4 && seg[0].Equals("Model", StringComparison.OrdinalIgnoreCase) && seg[seg.Length - 2].Equals(folder, StringComparison.OrdinalIgnoreCase))
			{
				dir = string.Join("&", seg, 0, seg.Length - 1);
			}
		}
		if (dir == null)
		{
			// Fallback: the folder path itself (lower case on disk; bundle names are case-insensitive).
			string rel = Path.GetDirectoryName(file).Replace('\\', '/');
			rel = rel.Substring("Assets/bundleresources/".Length);
			dir = "Model" + rel.Substring("model".Length).Replace('/', '&');
		}
		ModelEntry entry = new ModelEntry();
		entry.path = dir + "&" + modName + ".mod";
		entry.label = category + "/" + modName;
		entry.clips = clips.ToArray();
		return entry;
	}

	// UTF-16 strings in the .mod file can start on an even or an odd byte, so both alignments are scanned.
	private static List<string> Utf16Strings(byte[] b)
	{
		List<string> list = Utf16StringsNoShift(b);
		if (b.Length > 2)
		{
			byte[] shifted = new byte[b.Length - 1];
			Array.Copy(b, 1, shifted, 0, shifted.Length);
			list.AddRange(Utf16StringsNoShift(shifted));
		}
		return list;
	}

	private static List<string> Utf16StringsNoShift(byte[] b)
	{
		List<string> list = new List<string>();
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i + 1 < b.Length; i += 2)
		{
			char c = (char)(b[i] | (b[i + 1] << 8));
			if (c >= 0x20 && c < 0x7f)
			{
				sb.Append(c);
				continue;
			}
			if (sb.Length >= 3)
			{
				list.Add(sb.ToString());
			}
			sb.Length = 0;
		}
		if (sb.Length >= 3)
		{
			list.Add(sb.ToString());
		}
		return list;
	}

	private ModelEntry FindModel(string path)
	{
		if (mModels == null)
		{
			ScanModels();
		}
		for (int i = 0; i < mModels.Count; i++)
		{
			if (mModels[i].path.Equals(path, StringComparison.OrdinalIgnoreCase))
			{
				return mModels[i];
			}
		}
		return null;
	}

	// ---------------------------------------------------------------- GUI

	private void OnGUI()
	{
		mScroll = EditorGUILayout.BeginScrollView(mScroll);
		EditorGUI.BeginChangeCheck();

		DrawLocation();
		EditorGUILayout.Space();
		DrawCamera();
		EditorGUILayout.Space();
		DrawActors();

		if (EditorGUI.EndChangeCheck())
		{
			mDirty = true;
			SceneView.RepaintAll();
		}
		EditorGUILayout.EndScrollView();

		EditorGUILayout.Space();
		if (!string.IsNullOrEmpty(mStatus))
		{
			EditorGUILayout.HelpBox(mStatus, MessageType.Info);
		}
		using (new EditorGUILayout.HorizontalScope())
		{
			GUI.enabled = mDirty;
			if (GUILayout.Button(mDirty ? "Зберегти *" : "Зберегти", GUILayout.Height(28f)))
			{
				Save();
			}
			GUI.enabled = true;
			if (GUILayout.Button("Зберегти + зібрати config", GUILayout.Height(28f)))
			{
				if (!mDirty || Save())
				{
					BuildConfigBundle();
				}
				GUIUtility.ExitGUI();
			}
			if (GUILayout.Button("Перечитати файли", GUILayout.Height(28f), GUILayout.Width(130f)))
			{
				if (!mDirty || EditorUtility.DisplayDialog("Login Scene", "Скинути незбережені зміни?", "Так", "Ні"))
				{
					Load();
				}
				GUIUtility.ExitGUI();
			}
		}
	}

	private void DrawLocation()
	{
		EditorGUILayout.LabelField("Локація", EditorStyles.boldLabel);
		string current = MapFromPath(mScenePath);
		int idx = mMaps.IndexOf(current);
		using (new EditorGUILayout.HorizontalScope())
		{
			int newIdx = EditorGUILayout.Popup("Сцена", idx, mMaps.ToArray());
			if (newIdx != idx && newIdx >= 0)
			{
				mScenePath = "MapRes&" + mMaps[newIdx] + "&" + mMaps[newIdx];
			}
			if (GUILayout.Button("Відкрити", GUILayout.Width(80f)))
			{
				OpenMapScene(MapFromPath(mScenePath));
				GUIUtility.ExitGUI();
			}
		}
		mScenePath = EditorGUILayout.TextField("Шлях у грі", mScenePath);
		int mi = mMusics.IndexOf(mMusic);
		int newMi = EditorGUILayout.Popup("Музика", mi, mMusics.ToArray());
		if (newMi != mi && newMi >= 0)
		{
			mMusic = mMusics[newMi];
		}
		mMusic = EditorGUILayout.TextField(" ", mMusic);
		string open = EditorSceneManager.GetActiveScene().name;
		if (!string.IsNullOrEmpty(current) && !open.Equals(current, StringComparison.OrdinalIgnoreCase))
		{
			EditorGUILayout.HelpBox("Відкрита сцена: " + open + ". Щоб ставити камеру й акторів, відкрий " + current + ".", MessageType.None);
		}
	}

	private void DrawCamera()
	{
		EditorGUILayout.LabelField("Камера й персонаж (notice, логін, вибір персонажа)", EditorStyles.boldLabel);
		mCamPos = EditorGUILayout.Vector3Field("Камера: позиція", mCamPos);
		Vector2 rot = EditorGUILayout.Vector2Field("Камера: нахил / поворот", new Vector2(mCamRot.x, mCamRot.y));
		mCamRot = new Vector3(rot.x, rot.y, 0f);
		mCharPos = EditorGUILayout.Vector3Field("Персонаж: позиція", mCharPos);
		mCharYaw = EditorGUILayout.FloatField("Персонаж: поворот", mCharYaw);
		using (new EditorGUILayout.HorizontalScope())
		{
			if (GUILayout.Button("Камера з Scene view"))
			{
				CameraFromSceneView(false);
			}
			if (GUILayout.Button("Камера + персонаж з Scene view"))
			{
				CameraFromSceneView(true);
			}
		}
		using (new EditorGUILayout.HorizontalScope())
		{
			if (GUILayout.Button("Подивитись з камери"))
			{
				LookThroughCamera();
			}
			if (GUILayout.Button("Персонаж обличчям до камери"))
			{
				Vector3 to = mCamPos - mCharPos;
				mCharYaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
				mDirty = true;
			}
		}
		using (new EditorGUILayout.HorizontalScope())
		{
			mShowInScene = EditorGUILayout.ToggleLeft("Показувати в сцені", mShowInScene, GUILayout.Width(150f));
			mEditHandles = EditorGUILayout.ToggleLeft("Ручки для перетягування", mEditHandles, GUILayout.Width(180f));
			mPreview = EditorGUILayout.ToggleLeft("Анімація польоту", mPreview);
		}
	}

	private void DrawActors()
	{
		EditorGUILayout.LabelField("Літаючі актори", EditorStyles.boldLabel);
		if (mModels == null)
		{
			ScanModels();
		}
		for (int i = 0; i < mActors.Count; i++)
		{
			SkyActor a = mActors[i];
			ModelEntry model = FindModel(a.model);
			using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					a.enabled = EditorGUILayout.Toggle(a.enabled, GUILayout.Width(16f));
					string title = (model != null) ? model.label : (string.IsNullOrEmpty(a.model) ? "(без моделі)" : a.model);
					a.foldout = EditorGUILayout.Foldout(a.foldout, "#" + (i + 1) + "  " + title + (string.IsNullOrEmpty(a.action) ? string.Empty : ("  [" + a.action + "]")), true);
					if (GUILayout.Button("Копія", GUILayout.Width(55f)))
					{
						SkyActor copy = a.Clone();
						copy.startAngle = (copy.startAngle + 180f) % 360f;
						mActors.Insert(i + 1, copy);
						mDirty = true;
						GUIUtility.ExitGUI();
					}
					if (GUILayout.Button("X", GUILayout.Width(24f)))
					{
						mActors.RemoveAt(i);
						mDirty = true;
						GUIUtility.ExitGUI();
					}
				}
				if (!a.foldout)
				{
					continue;
				}
				int mIdx = (model != null) ? mModels.IndexOf(model) : -1;
				int newIdx = EditorGUILayout.Popup("Модель", mIdx, mModelLabels);
				if (newIdx != mIdx && newIdx >= 0)
				{
					a.model = mModels[newIdx].path;
					model = mModels[newIdx];
					if (Array.IndexOf(model.clips, a.action) < 0)
					{
						a.action = PickDefaultClip(model.clips);
					}
				}
				a.model = EditorGUILayout.TextField("Шлях моделі", a.model);
				if (model != null && model.clips.Length > 0)
				{
					int cIdx = Array.IndexOf(model.clips, a.action);
					int newC = EditorGUILayout.Popup("Анімація", cIdx, model.clips);
					if (newC != cIdx && newC >= 0)
					{
						a.action = model.clips[newC];
					}
				}
				a.action = EditorGUILayout.TextField("Анімація (назва)", a.action);
				using (new EditorGUILayout.HorizontalScope())
				{
					a.center = EditorGUILayout.Vector3Field("Центр кола", a.center);
					if (GUILayout.Button("Сюди", GUILayout.Width(50f)))
					{
						SceneView sv = SceneView.lastActiveSceneView;
						if (sv != null)
						{
							a.center = new Vector3(sv.pivot.x, a.center.y, sv.pivot.z);
							mDirty = true;
						}
					}
				}
				a.radius = Mathf.Max(1f, EditorGUILayout.FloatField("Радіус", a.radius));
				a.speed = EditorGUILayout.FloatField("Швидкість (м/с)", a.speed);
				a.scale = EditorGUILayout.FloatField("Масштаб", a.scale);
				a.startAngle = EditorGUILayout.Slider("Старт (градуси)", a.startAngle, 0f, 360f);
				a.clockwise = EditorGUILayout.Toggle("За годинниковою", a.clockwise);
				a.bob = EditorGUILayout.FloatField("Хитання вгору-вниз (м)", a.bob);
				a.bobSpeed = EditorGUILayout.FloatField("Швидкість хитання", a.bobSpeed);
				a.yawOffset = EditorGUILayout.FloatField("Поворот моделі (градуси)", a.yawOffset);
				a.animSpeed = EditorGUILayout.FloatField("Швидкість анімації", a.animSpeed);
			}
		}
		if (GUILayout.Button("+ Додати актора"))
		{
			SkyActor a = new SkyActor();
			a.center = new Vector3(mCharPos.x, mCharPos.y + 20f, mCharPos.z);
			mActors.Add(a);
			mDirty = true;
			GUIUtility.ExitGUI();
		}
		if (GUILayout.Button("Оновити список моделей", EditorStyles.miniButton))
		{
			ScanModels();
			GUIUtility.ExitGUI();
		}
	}

	private static string PickDefaultClip(string[] clips)
	{
		string[] prefer = { "QiangZhiYiDong_FeiXing_XunHuan", "FeiXing", "BenPao", "XingZou", "ZhanLi" };
		foreach (string p in prefer)
		{
			if (Array.IndexOf(clips, p) >= 0)
			{
				return p;
			}
		}
		return (clips.Length > 0) ? clips[0] : string.Empty;
	}

	// ---------------------------------------------------------------- scene view

	private void OnSceneGUI(SceneView view)
	{
		if (!mShowInScene)
		{
			return;
		}
		// Camera: position + view direction
		Quaternion camQ = Quaternion.Euler(mCamRot.x, mCamRot.y, 0f);
		Handles.color = new Color(0.3f, 0.8f, 1f);
		Handles.DrawWireCube(mCamPos, Vector3.one * 0.4f);
		Handles.DrawLine(mCamPos, mCamPos + camQ * Vector3.forward * 6f);
		DrawFrustum(mCamPos, camQ, 60f, 16f / 9f, 6f);
		Handles.Label(mCamPos + Vector3.up * 0.5f, "Камера логіну");
		// Character
		Handles.color = new Color(1f, 0.85f, 0.2f);
		Handles.DrawWireDisc(mCharPos, Vector3.up, 0.5f);
		Handles.DrawLine(mCharPos, mCharPos + Vector3.up * 1.8f);
		Vector3 face = Quaternion.Euler(0f, mCharYaw, 0f) * Vector3.forward;
		Handles.DrawLine(mCharPos + Vector3.up, mCharPos + Vector3.up + face * 0.8f);
		Handles.Label(mCharPos + Vector3.up * 2f, "Персонаж");
		if (mEditHandles)
		{
			EditorGUI.BeginChangeCheck();
			Vector3 c = Handles.PositionHandle(mCamPos, camQ);
			Vector3 p = Handles.PositionHandle(mCharPos, Quaternion.identity);
			if (EditorGUI.EndChangeCheck())
			{
				mCamPos = c;
				mCharPos = p;
				mDirty = true;
				Repaint();
			}
		}
		// Actors: flight circle + current position
		float t = (float)(EditorApplication.timeSinceStartup - mPreviewStart);
		for (int i = 0; i < mActors.Count; i++)
		{
			SkyActor a = mActors[i];
			Handles.color = a.enabled ? new Color(1f, 0.4f, 0.3f) : new Color(0.5f, 0.5f, 0.5f);
			Handles.DrawWireDisc(a.center, Vector3.up, a.radius);
			Handles.Label(a.center, "#" + (i + 1));
			if (mPreview)
			{
				Vector3 pos;
				Vector3 dir;
				FlightPose(a, mPreview ? t : 0f, out pos, out dir);
				Handles.ArrowHandleCap(0, pos, Quaternion.LookRotation(dir), Mathf.Max(2f, a.scale * 2f), EventType.Repaint);
				Handles.SphereHandleCap(0, pos, Quaternion.identity, Mathf.Max(0.6f, a.scale * 0.6f), EventType.Repaint);
			}
			if (mEditHandles)
			{
				EditorGUI.BeginChangeCheck();
				Vector3 center = Handles.PositionHandle(a.center, Quaternion.identity);
				Vector3 edge = a.center + Vector3.right * a.radius;
				float size = HandleUtility.GetHandleSize(edge) * 0.12f;
				Vector3 newEdge = Handles.Slider(edge, Vector3.right, size, Handles.DotHandleCap, 0f);
				if (EditorGUI.EndChangeCheck())
				{
					a.radius = Mathf.Max(1f, a.radius + (newEdge.x - edge.x));
					a.center = center;
					mDirty = true;
					Repaint();
				}
			}
		}
	}

	// Same movement as LoginSkyActor in the game.
	private static void FlightPose(SkyActor a, float time, out Vector3 pos, out Vector3 dir)
	{
		float radius = Mathf.Max(1f, a.radius);
		float sign = a.clockwise ? -1f : 1f;
		float angle = a.startAngle * Mathf.Deg2Rad + sign * a.speed / radius * time;
		float bob = (a.bob != 0f) ? (a.bob * Mathf.Sin(time * Mathf.Max(0.01f, a.bobSpeed))) : 0f;
		pos = a.center + new Vector3(Mathf.Cos(angle) * radius, bob, Mathf.Sin(angle) * radius);
		dir = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * sign;
		if (dir.sqrMagnitude < 0.0001f)
		{
			dir = Vector3.forward;
		}
	}

	private static void DrawFrustum(Vector3 pos, Quaternion rot, float fov, float aspect, float dist)
	{
		float h = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * dist;
		float w = h * aspect;
		Vector3 f = rot * Vector3.forward * dist;
		Vector3 u = rot * Vector3.up * h;
		Vector3 r = rot * Vector3.right * w;
		Vector3[] c = { pos + f + u - r, pos + f + u + r, pos + f - u + r, pos + f - u - r };
		for (int i = 0; i < 4; i++)
		{
			Handles.DrawLine(pos, c[i]);
			Handles.DrawLine(c[i], c[(i + 1) % 4]);
		}
	}

	private void CameraFromSceneView(bool moveCharacter)
	{
		SceneView view = SceneView.lastActiveSceneView;
		if (view == null || view.camera == null)
		{
			mStatus = "Немає відкритого Scene view.";
			return;
		}
		Transform cam = view.camera.transform;
		mCamPos = cam.position;
		mCamRot = new Vector3(NormalizeAngle(cam.eulerAngles.x), NormalizeAngle(cam.eulerAngles.y), 0f);
		if (moveCharacter)
		{
			Vector3 flat = cam.forward;
			flat.y = 0f;
			if (flat.sqrMagnitude < 0.0001f)
			{
				flat = Vector3.forward;
			}
			flat.Normalize();
			Vector3 p = mCamPos + flat * CHARACTER_DISTANCE;
			RaycastHit hit;
			p.y = Physics.Raycast(new Vector3(p.x, mCamPos.y + 2f, p.z), Vector3.down, out hit, 200f) ? hit.point.y : mCharPos.y;
			mCharPos = p;
			Vector3 to = mCamPos - mCharPos;
			mCharYaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
		}
		mDirty = true;
		mStatus = "Камера взята з Scene view" + (moveCharacter ? " (персонаж за " + CHARACTER_DISTANCE + " м перед нею)." : ".");
		SceneView.RepaintAll();
	}

	private void LookThroughCamera()
	{
		SceneView view = SceneView.lastActiveSceneView;
		if (view == null)
		{
			return;
		}
		GameObject tmp = new GameObject("LoginCameraPreview");
		tmp.hideFlags = HideFlags.HideAndDontSave;
		tmp.transform.position = mCamPos;
		tmp.transform.rotation = Quaternion.Euler(mCamRot.x, mCamRot.y, 0f);
		view.AlignViewToObject(tmp.transform);
		DestroyImmediate(tmp);
	}

	private void OpenMapScene(string map)
	{
		if (string.IsNullOrEmpty(map))
		{
			return;
		}
		string path = MAPRES_DIR + "/" + map + "/" + map + ".unity";
		if (!File.Exists(path))
		{
			mStatus = "Не знайдено " + path;
			return;
		}
		if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
		{
			EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		}
	}

	// ---------------------------------------------------------------- save

	private bool Save()
	{
		try
		{
			string backupDir = BackupDir();
			Directory.CreateDirectory(backupDir);
			File.Copy(INSTANCE_CONF, Path.Combine(backupDir, "InstanceInfoConfig.xml"), true);
			File.Copy(ROLE_CONF, Path.Combine(backupDir, "LoginRoleConf.xml"), true);

			SaveInstanceConf();
			int moved = SaveRoleConf();
			mLoadedCharPos = mCharPos;
			AssetDatabase.ImportAsset(INSTANCE_CONF);
			AssetDatabase.ImportAsset(ROLE_CONF);
			mDirty = false;
			mStatus = "Збережено " + DateTime.Now.ToString("HH:mm:ss") + (moved > 0 ? (", моделі створення персонажа пересунуто: " + moved) : string.Empty) + ". Копія: " + backupDir + "\nЩоб побачити в грі, перезбери config bundle.";
			return true;
		}
		catch (Exception ex)
		{
			mStatus = "Помилка збереження: " + ex.Message;
			Debug.LogException(ex);
			return false;
		}
	}

	private static string BackupDir()
	{
		string project = Directory.GetCurrentDirectory();
		string root = Path.Combine(Directory.GetParent(project).FullName, "ClaudeCLI", "code_backup");
		return Path.Combine(root, "login_scene_editor_" + DateTime.Now.ToString("yyyy-MM-dd_HHmmss"));
	}

	private void SaveInstanceConf()
	{
		byte[] raw = File.ReadAllBytes(INSTANCE_CONF);
		bool bom = HasBom(raw);
		string text = Encoding.UTF8.GetString(raw, bom ? 3 : 0, raw.Length - (bom ? 3 : 0));
		Match block = Regex.Match(text, "<Instance\\s+id=\"0\"[^>]*>.*?</Instance>", RegexOptions.Singleline);
		if (!block.Success)
		{
			throw new Exception("instance 0 not found in InstanceInfoConfig.xml");
		}
		string b = block.Value;
		b = Regex.Replace(b, "<path><!\\[CDATA\\[[^\\]]*\\]\\]></path>", "<path><![CDATA[" + mScenePath.Trim() + "]]></path>");
		b = Regex.Replace(b, "<music><!\\[CDATA\\[[^\\]]*\\]\\]></music>", "<music><![CDATA[" + mMusic.Trim() + "]]></music>");
		text = text.Substring(0, block.Index) + b + text.Substring(block.Index + block.Length);
		File.WriteAllBytes(INSTANCE_CONF, Encode(text, bom));
	}

	private int SaveRoleConf()
	{
		byte[] raw = File.ReadAllBytes(ROLE_CONF);
		bool bom = HasBom(raw);
		XmlDocument doc = LoadRoleConf();
		XmlElement root = doc.DocumentElement;
		XmlElement select = root["SelectRoleConf"];
		if (select == null)
		{
			select = doc.CreateElement("SelectRoleConf");
			root.PrependChild(select);
		}
		Vector3 oldChar = ParseVec(select.GetAttribute("pos"));
		select.SetAttribute("pos", Vec(mCharPos));
		select.SetAttribute("rotate", Vec(new Vector3(0f, mCharYaw, 0f)));
		select.SetAttribute("campos", Vec(mCamPos));
		select.SetAttribute("camrotate", Vec(new Vector3(mCamRot.x, mCamRot.y, 0f)));

		// Create role models stand where the character stands; their camera start moves with them
		// (the camera fly-around animations are relative to the model).
		int moved = 0;
		Vector3 delta = mCharPos - oldChar;
		if (delta.sqrMagnitude > 0.000001f)
		{
			foreach (XmlElement p in root.GetElementsByTagName("Player"))
			{
				p.SetAttribute("pos", Vec(ParseVec(p.GetAttribute("pos")) + delta));
				XmlElement cam = p["Camera"];
				if (cam != null && cam.HasAttribute("initpos"))
				{
					cam.SetAttribute("initpos", Vec(ParseVec(cam.GetAttribute("initpos")) + delta));
				}
				moved++;
			}
		}

		// SkyActor rows are rewritten right after SelectRoleConf (comments stay where they are).
		List<XmlNode> old = new List<XmlNode>();
		foreach (XmlNode n in root.ChildNodes)
		{
			if (n is XmlElement && n.Name == "SkyActor")
			{
				old.Add(n);
				if (n.PreviousSibling != null && n.PreviousSibling.NodeType == XmlNodeType.Whitespace)
				{
					old.Add(n.PreviousSibling);
				}
			}
		}
		XmlNode anchor = select;
		foreach (XmlNode n in root.ChildNodes)
		{
			if (n.NodeType == XmlNodeType.Comment && n.Value.Contains("SkyActor"))
			{
				anchor = n;
			}
		}
		foreach (XmlNode n in old)
		{
			if (n.ParentNode != null && n != anchor)
			{
				n.ParentNode.RemoveChild(n);
			}
		}
		XmlNode after = anchor;
		foreach (SkyActor a in mActors)
		{
			XmlElement e = doc.CreateElement("SkyActor");
			if (!a.enabled)
			{
				e.SetAttribute("enable", "0");
			}
			e.SetAttribute("model", a.model.Trim());
			e.SetAttribute("action", a.action.Trim());
			e.SetAttribute("center", Vec(a.center));
			e.SetAttribute("radius", Num(a.radius));
			e.SetAttribute("speed", Num(a.speed));
			e.SetAttribute("scale", Num(a.scale));
			e.SetAttribute("startAngle", Num(a.startAngle));
			if (a.clockwise)
			{
				e.SetAttribute("clockwise", "1");
			}
			e.SetAttribute("bob", Num(a.bob));
			e.SetAttribute("bobSpeed", Num(a.bobSpeed));
			if (a.yawOffset != 0f)
			{
				e.SetAttribute("yawOffset", Num(a.yawOffset));
			}
			if (a.animSpeed != 1f)
			{
				e.SetAttribute("animSpeed", Num(a.animSpeed));
			}
			XmlNode ws = doc.CreateWhitespace("\n  ");
			root.InsertAfter(ws, after);
			root.InsertAfter(e, ws);
			after = e;
		}

		XmlWriterSettings settings = new XmlWriterSettings();
		settings.OmitXmlDeclaration = true;
		settings.Encoding = new UTF8Encoding(false);
		settings.NewLineHandling = NewLineHandling.None;
		StringBuilder sb = new StringBuilder();
		using (XmlWriter w = XmlWriter.Create(sb, settings))
		{
			doc.Save(w);
		}
		string text = sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
		File.WriteAllBytes(ROLE_CONF, Encode(text, bom));
		return moved;
	}

	private void BuildConfigBundle()
	{
		BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
		string targetName = (target == BuildTarget.Android) ? "Android" : target.ToString();
		if (!EditorUtility.DisplayDialog("Login Scene", "Зібрати config bundle для " + targetName + "?", "Зібрати", "Скасувати"))
		{
			return;
		}
		Directory.CreateDirectory("Temp");
		File.WriteAllText("Temp/custom_bundles.txt", CONFIG_BUNDLE);
		File.WriteAllText("Temp/custom_target.txt", targetName);
		AssetDatabase.Refresh();
		AssetBundleBuilder.BuildCustomBatch();
		mStatus = "Config bundle зібрано для " + targetName + " (лог: Temp/BuildCustomBundles.log).";
	}

	// ---------------------------------------------------------------- helpers

	private static XmlDocument LoadRoleConf()
	{
		XmlDocument doc = new XmlDocument();
		doc.PreserveWhitespace = true;
		doc.Load(ROLE_CONF);
		return doc;
	}

	private static string Instance0Block(string text)
	{
		Match m = Regex.Match(text, "<Instance\\s+id=\"0\"[^>]*>.*?</Instance>", RegexOptions.Singleline);
		return m.Success ? m.Value : string.Empty;
	}

	private static string Cdata(string block, string tag)
	{
		Match m = Regex.Match(block, "<" + tag + "><!\\[CDATA\\[([^\\]]*)\\]\\]></" + tag + ">");
		return m.Success ? m.Groups[1].Value : string.Empty;
	}

	private static string MapFromPath(string path)
	{
		string[] seg = (path ?? string.Empty).Split('&');
		return (seg.Length >= 2) ? seg[seg.Length - 1] : string.Empty;
	}

	private static bool HasBom(byte[] raw)
	{
		return raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF;
	}

	private static byte[] Encode(string text, bool bom)
	{
		byte[] body = new UTF8Encoding(false).GetBytes(text);
		if (!bom)
		{
			return body;
		}
		byte[] all = new byte[body.Length + 3];
		all[0] = 0xEF;
		all[1] = 0xBB;
		all[2] = 0xBF;
		Array.Copy(body, 0, all, 3, body.Length);
		return all;
	}

	private static float GetFloat(XmlElement e, string name, float def)
	{
		float v;
		return (e.HasAttribute(name) && float.TryParse(e.GetAttribute(name).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) ? v : def;
	}

	private static float NormalizeAngle(float a)
	{
		a %= 360f;
		if (a > 180f)
		{
			a -= 360f;
		}
		if (a < -180f)
		{
			a += 360f;
		}
		return a;
	}

	private static Vector3 ParseVec(string s)
	{
		string[] parts = (s ?? string.Empty).Trim().Trim('(', ')').Split(',');
		Vector3 v = Vector3.zero;
		for (int i = 0; i < 3 && i < parts.Length; i++)
		{
			float f;
			if (float.TryParse(parts[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out f))
			{
				v[i] = f;
			}
		}
		return v;
	}

	private static string Num(float f)
	{
		return f.ToString("0.####", CultureInfo.InvariantCulture);
	}

	private static string Vec(Vector3 v)
	{
		return "(" + Num(v.x) + ", " + Num(v.y) + ", " + Num(v.z) + ")";
	}
}
