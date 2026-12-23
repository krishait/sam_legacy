using System.Collections.Generic;
using UEObjectDef;
using UEPlatform;
using UnityEngine;

// Target list: holding the target-switch button (HUD button on touch, Tab on PC) opens a window
// with every selectable player / monster / NPC around, so the right one can be picked in a crowd.
// Built in code like SamServantSlots (own UIPanel, generated textures, common font).
public class SamTargetList : MonoBehaviour
{
	private enum Kind
	{
		EnemyPlayer = 0,
		TeamPlayer = 1,
		Player = 2,
		Boss = 3,
		Monster = 4,
		Npc = 5
	}

	private enum Filter
	{
		All = 0,
		Players = 1,
		Monsters = 2
	}

	private class Entry
	{
		public long id;

		public Kind kind;

		public string name;

		public int level;

		public float dist;
	}

	private class RowView
	{
		public long id;

		public UITexture back;

		public UILabel distLabel;
	}

	private const float MAX_DIST = 50f;

	private const int PANEL_DEPTH = 5100;

	private const int DEPTH = 400;

	private const int ROW_H = 52;

	private const int ROW_GAP = 4;

	private const int HEADER_H = 52;

	private const int TABS_H = 48;

	private const int FOOTER_H = 52;

	private const float REFRESH_TIME = 0.5f;

	private static SamTargetList sInstance;

	private Object mFont;

	private Filter mFilter;

	private int mPage;

	private float mNextRefresh;

	private bool mDirty;

	private List<Entry> mEntries = new List<Entry>();

	private List<RowView> mRows = new List<RowView>();

	private UEWorld mWorld;

	private int mWorldInstance;

	private float mWidth;

	private float mHeight;

	public static bool IsOpen
	{
		get
		{
			return sInstance != null && sInstance.gameObject.activeSelf;
		}
	}

	public static void Open()
	{
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		if (host == null || host.IsDead())
		{
			return;
		}
		UIRoot root = FindRoot();
		if (root == null)
		{
			return;
		}
		if (sInstance == null)
		{
			GameObject go = new GameObject("SamTargetList");
			go.layer = root.gameObject.layer;
			go.transform.SetParent(root.transform, false);
			go.transform.localPosition = Vector3.zero;
			go.transform.localScale = Vector3.one;
			// Own panel above the whole HUD: draws on top and wins the click raycast.
			UIPanel panel = go.AddComponent<UIPanel>();
			panel.depth = PANEL_DEPTH;
			sInstance = go.AddComponent<SamTargetList>();
		}
		else if (sInstance.transform.parent != root.transform)
		{
			sInstance.gameObject.layer = root.gameObject.layer;
			sInstance.transform.SetParent(root.transform, false);
		}
		sInstance.mPage = 0;
		sInstance.mWorld = UEGlobal.GetCurWorld();
		sInstance.mWorldInstance = (sInstance.mWorld != null) ? sInstance.mWorld.InstanceID : 0;
		sInstance.gameObject.SetActive(true);
		sInstance.Collect();
		sInstance.Rebuild();
	}

	public static void Close()
	{
		if (sInstance != null && sInstance.gameObject.activeSelf)
		{
			sInstance.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		if (sInstance == this)
		{
			sInstance = null;
		}
	}

	private static UIRoot FindRoot()
	{
		UIManager uiMan = UEGlobal.GetUIMan();
		DlgMain dlgMain = (uiMan != null) ? uiMan.GetDialog<DlgMain>() : null;
		UIRoot root = (dlgMain != null) ? NGUITools.FindInParents<UIRoot>(dlgMain.gameObject) : null;
		if (root == null && UIRoot.list.Count > 0)
		{
			root = UIRoot.list[0];
		}
		return root;
	}

	// ---------------- Data ----------------

	private static bool IsBattleDungeon()
	{
		UEDungeon dungeon = UEGlobal.GetDungeon();
		return dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE;
	}

	private static bool IsTeammate(UETeamMan teamMan, UETeam hostTeam, long cid)
	{
		if (teamMan == null || hostTeam == null)
		{
			return false;
		}
		return teamMan.GetTeamByPlayId(cid) == hostTeam;
	}

	private void Collect()
	{
		mEntries.Clear();
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		if (host == null)
		{
			return;
		}
		bool battle = IsBattleDungeon();
		UETeamMan teamMan = UEGlobal.GetTeamMan();
		UETeam hostTeam = (teamMan != null) ? teamMan.GetTeamByPlayId(host.CID) : null;
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		Dictionary<long, UEElsePlayer> playerDict = (playerMan != null) ? playerMan.GetPlayerDict() : null;
		if (playerDict != null && mFilter != Filter.Monsters)
		{
			foreach (KeyValuePair<long, UEElsePlayer> pair in playerDict)
			{
				UEElsePlayer player = pair.Value;
				if (player == null || player.CID == host.CID || player.IsDead() || player.IsHide() || !player.CanSelect() || player.DistToHost > MAX_DIST)
				{
					continue;
				}
				bool attackable = host.AttackableJudgeByID(player.CID) == TARGET_JUDGE.JUDGE_OK;
				if (battle && !attackable)
				{
					continue;
				}
				Entry e = new Entry();
				e.id = player.CID;
				e.kind = attackable ? Kind.EnemyPlayer : (IsTeammate(teamMan, hostTeam, player.CID) ? Kind.TeamPlayer : Kind.Player);
				e.name = player.Name;
				e.level = player.Level;
				e.dist = player.DistToHost;
				mEntries.Add(e);
			}
		}
		UENPCMan npcMan = UEGlobal.GetNPCMan();
		Dictionary<long, UENPC> npcDict = (npcMan != null) ? npcMan.GetNpcDict() : null;
		if (npcDict != null && mFilter != Filter.Players)
		{
			foreach (KeyValuePair<long, UENPC> pair2 in npcDict)
			{
				UENPC npc = pair2.Value;
				if (npc == null || npc.IsPetNPC() || npc.IsDead() || npc.IsHide() || !npc.CanSelect() || npc.DistToHost > MAX_DIST)
				{
					continue;
				}
				bool monster = npc.IsMonsterNPC();
				if (mFilter == Filter.Monsters && !monster)
				{
					continue;
				}
				if (battle && host.AttackableJudgeByID(npc.NID) != TARGET_JUDGE.JUDGE_OK)
				{
					continue;
				}
				Entry e2 = new Entry();
				e2.id = npc.NID;
				e2.kind = monster ? (IsBossSafe(npc) ? Kind.Boss : Kind.Monster) : Kind.Npc;
				e2.name = npc.Name;
				e2.level = npc.Level;
				e2.dist = npc.DistToHost;
				mEntries.Add(e2);
			}
		}
		// Players first, then by distance.
		mEntries.Sort(delegate(Entry a, Entry b)
		{
			bool pa = a.kind <= Kind.Player;
			bool pb = b.kind <= Kind.Player;
			if (pa != pb)
			{
				return pa ? (-1) : 1;
			}
			return a.dist.CompareTo(b.dist);
		});
	}

	private static bool IsBossSafe(UENPC npc)
	{
		try
		{
			return npc.IsBoss();
		}
		catch
		{
			return false;
		}
	}

	private static float GetDist(long id)
	{
		if (UENetDef.IsNPCID(id))
		{
			UENPC npc = UEGlobal.GetNPC(id);
			return (npc != null && !npc.IsDead() && !npc.IsHide()) ? npc.DistToHost : (-1f);
		}
		UEElsePlayer player = UEGlobal.GetElsePlayer(id);
		return (player != null && !player.IsDead() && !player.IsHide()) ? player.DistToHost : (-1f);
	}

	private static Color KindColor(Kind kind)
	{
		switch (kind)
		{
		case Kind.EnemyPlayer:
			return new Color(1f, 0.3f, 0.3f);
		case Kind.TeamPlayer:
			return new Color(0.35f, 0.7f, 1f);
		case Kind.Player:
			return new Color(0.4f, 1f, 0.45f);
		case Kind.Boss:
			return new Color(0.85f, 0.4f, 1f);
		case Kind.Monster:
			return new Color(1f, 0.6f, 0.2f);
		default:
			return new Color(0.75f, 0.75f, 0.75f);
		}
	}

	private void SelectEntry(long id)
	{
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		Close();
		if (host == null || GetDist(id) < 0f)
		{
			return;
		}
		// Same call the tap / click selection ends in (UEHostPlayer.OnMsgHstTap).
		host.UCSelectTarget(id);
	}

	// ---------------- Update ----------------

	private void Update()
	{
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		UEWorld world = UEGlobal.GetCurWorld();
		if (host == null || host.IsDead() || world != mWorld || (world != null && world.InstanceID != mWorldInstance))
		{
			Close();
			return;
		}
		if (Time.unscaledTime < mNextRefresh)
		{
			return;
		}
		mNextRefresh = Time.unscaledTime + REFRESH_TIME;
		// Rows that left: rebuild (not while a finger / button is down, so a press is not lost).
		bool changed = mDirty;
		for (int i = 0; i < mEntries.Count && !changed; i++)
		{
			float d = GetDist(mEntries[i].id);
			if (d < 0f || d > MAX_DIST + 5f)
			{
				changed = true;
			}
			else
			{
				mEntries[i].dist = d;
			}
		}
		if (!changed)
		{
			// New objects nearby also trigger a rebuild.
			List<Entry> keep = mEntries;
			mEntries = new List<Entry>();
			Collect();
			changed = mEntries.Count != keep.Count;
			mEntries = keep;
		}
		bool pressed = Input.GetMouseButton(0) || Input.touchCount > 0;
		if (changed)
		{
			if (pressed)
			{
				mDirty = true;
				return;
			}
			mDirty = false;
			Collect();
			Rebuild();
			return;
		}
		UpdateRows();
	}

	private void UpdateRows()
	{
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		long sel = (host != null) ? host.GetSelTarget() : 0;
		for (int i = 0; i < mRows.Count; i++)
		{
			RowView row = mRows[i];
			float d = GetDist(row.id);
			if (row.distLabel != null && d >= 0f)
			{
				row.distLabel.text = Mathf.RoundToInt(d) + " m";
			}
			if (row.back != null)
			{
				row.back.color = RowBackColor(row.id == sel);
			}
		}
	}

	private static Color RowBackColor(bool selected)
	{
		return selected ? new Color(0.55f, 0.42f, 0.08f, 0.85f) : new Color(1f, 1f, 1f, 0.08f);
	}

	// ---------------- UI ----------------

	private void Rebuild()
	{
		if (mFont == null)
		{
			mFont = UIAtlasMan.Instance.GetCommonFont();
		}
		for (int i = base.transform.childCount - 1; i >= 0; i--)
		{
			Object.Destroy(base.transform.GetChild(i).gameObject);
		}
		mRows.Clear();

		// Screen size in UI units; the window stays inside the safe area (notch offsets are symmetric).
		float adjust = UIRoot.GetPixelSizeAdjustment(base.gameObject);
		float uiH = Screen.height * adjust;
		float uiW = Screen.width * adjust;
		float safeW = uiW;
		try
		{
			safeW = UEPlatformUtil.Get().GetScreenSafeWidth() * adjust;
		}
		catch
		{
		}
		mWidth = Mathf.Min(600f, safeW - 40f);
		mHeight = Mathf.Min(560f, uiH - 30f);
		int w = Mathf.RoundToInt(mWidth);
		int h = Mathf.RoundToInt(mHeight);
		float top = h * 0.5f;
		float left = -w * 0.5f;

		// Full-screen catcher: a tap outside the window closes it.
		GameObject blocker = NewChild("Blocker", Vector3.zero);
		UIWidget blockerWidget = blocker.AddComponent<UIWidget>();
		blockerWidget.width = 6000;
		blockerWidget.height = 6000;
		blockerWidget.depth = DEPTH - 1;
		AddCollider(blocker, 6000, 6000);
		UIEventListener.Get(blocker).onClick = delegate
		{
			Close();
		};

		CreateRect("Bg", Vector3.zero, w, h, new Color(0.04f, 0.04f, 0.07f, 0.88f), DEPTH, true, 18);

		// Header: title + close.
		CreateLabel("Title", new Vector3(0f, top - HEADER_H * 0.5f, 0f), PCLocalization.GetString("TARGET_LIST_TITLE"), w - 140, 22, new Color(1f, 0.9f, 0.55f), NGUIText.Alignment.Center);
		CreateButton("Close", new Vector3(-left - 34f, top - HEADER_H * 0.5f, 0f), 48, 40, "X", new Color(0.6f, 0.2f, 0.2f, 0.9f), delegate
		{
			Close();
		});

		// Filter tabs.
		string[] tabKeys = new string[3] { "TARGET_LIST_ALL", "TARGET_LIST_PLAYERS", "TARGET_LIST_MONSTERS" };
		float tabW = (w - 24f) / 3f;
		float tabsY = top - HEADER_H - TABS_H * 0.5f;
		for (int t = 0; t < 3; t++)
		{
			Filter f = (Filter)t;
			bool active = f == mFilter;
			CreateButton("Tab" + t, new Vector3(left + 12f + tabW * (t + 0.5f), tabsY, 0f), Mathf.RoundToInt(tabW - 8f), TABS_H - 8, PCLocalization.GetString(tabKeys[t]), active ? new Color(0.75f, 0.55f, 0.1f, 0.95f) : new Color(1f, 1f, 1f, 0.12f), delegate
			{
				if (mFilter != f)
				{
					mFilter = f;
					mPage = 0;
					Collect();
					Rebuild();
				}
			});
		}

		// Rows.
		float listTop = top - HEADER_H - TABS_H - 6f;
		float listH = h - HEADER_H - TABS_H - FOOTER_H - 6f;
		int perPage = Mathf.Max(1, Mathf.FloorToInt(listH / (ROW_H + ROW_GAP)));
		int pageCount = Mathf.Max(1, (mEntries.Count + perPage - 1) / perPage);
		if (mPage >= pageCount)
		{
			mPage = pageCount - 1;
		}
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		long sel = (host != null) ? host.GetSelTarget() : 0;
		int rowW = w - 24;
		for (int r = 0; r < perPage; r++)
		{
			int index = mPage * perPage + r;
			if (index >= mEntries.Count)
			{
				break;
			}
			Entry e = mEntries[index];
			float y = listTop - r * (ROW_H + ROW_GAP) - ROW_H * 0.5f;
			long id = e.id;
			GameObject rowGo = NewChild("Row" + r, new Vector3(0f, y, 0f));
			UITexture back = AddRect(rowGo, rowW, ROW_H, RowBackColor(id == sel), DEPTH + 1, 10);
			AddCollider(rowGo, rowW, ROW_H);
			UIEventListener.Get(rowGo).onClick = delegate
			{
				SelectEntry(id);
			};
			Color kc = KindColor(e.kind);
			// Type marker: coloured bar on the left edge of the row.
			GameObject markGo = NewChild("Mark" + r, new Vector3(-rowW * 0.5f + 8f, y, 0f));
			AddRect(markGo, 8, ROW_H - 12, kc, DEPTH + 2, 3);
			string lv = (e.level > 0) ? e.level.ToString() : string.Empty;
			UILabel lvLabel = CreateLabel("Lv" + r, new Vector3(-rowW * 0.5f + 22f + 30f, y, 0f), lv, 60, 18, new Color(1f, 0.9f, 0.4f), NGUIText.Alignment.Center);
			lvLabel.depth = DEPTH + 4;
			UILabel nameLabel = CreateLabel("Name" + r, new Vector3(-rowW * 0.5f + 90f + (rowW - 190f) * 0.5f, y, 0f), string.IsNullOrEmpty(e.name) ? "?" : e.name, Mathf.RoundToInt(rowW - 190f), 20, kc, NGUIText.Alignment.Left);
			nameLabel.depth = DEPTH + 4;
			UILabel distLabel = CreateLabel("Dist" + r, new Vector3(rowW * 0.5f - 50f, y, 0f), Mathf.RoundToInt(e.dist) + " m", 90, 18, new Color(0.85f, 0.85f, 0.85f), NGUIText.Alignment.Right);
			distLabel.depth = DEPTH + 4;
			RowView view = new RowView();
			view.id = id;
			view.back = back;
			view.distLabel = distLabel;
			mRows.Add(view);
		}
		if (mEntries.Count == 0)
		{
			CreateLabel("Empty", new Vector3(0f, listTop - listH * 0.5f, 0f), PCLocalization.GetString("TARGET_LIST_EMPTY"), w - 40, 20, new Color(0.8f, 0.8f, 0.8f), NGUIText.Alignment.Center);
		}

		// Footer: pages.
		float footY = -top + FOOTER_H * 0.5f + 4f;
		if (pageCount > 1)
		{
			CreateButton("Prev", new Vector3(-110f, footY, 0f), 80, FOOTER_H - 10, "<", new Color(1f, 1f, 1f, 0.15f), delegate
			{
				mPage = (mPage + pageCount - 1) % pageCount;
				Rebuild();
			});
			CreateLabel("Page", new Vector3(0f, footY, 0f), (mPage + 1) + " / " + pageCount, 120, 20, Color.white, NGUIText.Alignment.Center);
			CreateButton("Next", new Vector3(110f, footY, 0f), 80, FOOTER_H - 10, ">", new Color(1f, 1f, 1f, 0.15f), delegate
			{
				mPage = (mPage + 1) % pageCount;
				Rebuild();
			});
		}
		mNextRefresh = Time.unscaledTime + REFRESH_TIME;
	}

	private GameObject NewChild(string name, Vector3 pos)
	{
		GameObject go = new GameObject(name);
		go.layer = base.gameObject.layer;
		go.transform.SetParent(base.transform, false);
		go.transform.localPosition = pos;
		go.transform.localScale = Vector3.one;
		return go;
	}

	private static Dictionary<int, Texture2D> sRoundedTextures = new Dictionary<int, Texture2D>();

	// White rounded rectangle (alpha mask, soft 1px edge); tinted by the UITexture color.
	private static Texture2D GetRoundedTexture(int width, int height, int radius)
	{
		width = Mathf.Clamp(width, 4, 1024);
		height = Mathf.Clamp(height, 4, 1024);
		radius = Mathf.Clamp(radius, 0, Mathf.Min(width, height) / 2);
		int key = (width * 1031 + height) * 557 + radius;
		Texture2D cached;
		if (sRoundedTextures.TryGetValue(key, out cached) && cached != null)
		{
			return cached;
		}
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.filterMode = FilterMode.Bilinear;
		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				float cx = Mathf.Clamp(x + 0.5f, radius, width - radius);
				float cy = Mathf.Clamp(y + 0.5f, radius, height - radius);
				float dx = x + 0.5f - cx;
				float dy = y + 0.5f - cy;
				float d = Mathf.Sqrt(dx * dx + dy * dy) - radius;
				byte a = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(0.5f - d));
				pixels[y * width + x] = new Color32(255, 255, 255, a);
			}
		}
		tex.SetPixels32(pixels);
		tex.Apply(false, true);
		sRoundedTextures[key] = tex;
		return tex;
	}

	private static UITexture AddRect(GameObject go, int width, int height, Color color, int depth, int radius)
	{
		UITexture tex = go.AddComponent<UITexture>();
		tex.mainTexture = GetRoundedTexture(width, height, radius);
		tex.color = color;
		tex.width = width;
		tex.height = height;
		tex.depth = depth;
		return tex;
	}

	private UITexture CreateRect(string name, Vector3 pos, int width, int height, Color color, int depth, bool blockClicks, int radius)
	{
		GameObject go = NewChild(name, pos);
		UITexture tex = AddRect(go, width, height, color, depth, radius);
		if (blockClicks)
		{
			// Clicks on the window itself must not fall through to the close catcher.
			AddCollider(go, width, height);
		}
		return tex;
	}

	private static void AddCollider(GameObject go, int width, int height)
	{
		BoxCollider box = go.AddComponent<BoxCollider>();
		box.size = new Vector3(width, height, 0f);
		box.isTrigger = true;
	}

	private void CreateButton(string name, Vector3 pos, int width, int height, string text, Color color, UIEventListener.VoidDelegate onClick)
	{
		GameObject go = NewChild(name, pos);
		AddRect(go, width, height, color, DEPTH + 1, 10);
		AddCollider(go, width, height);
		UIEventListener.Get(go).onClick = onClick;
		GameObject labelGo = new GameObject("Label");
		labelGo.layer = go.layer;
		labelGo.transform.SetParent(go.transform, false);
		UILabel label = SetupLabel(labelGo.AddComponent<UILabel>(), text, width - 8, 18, Color.white, NGUIText.Alignment.Center);
		label.depth = DEPTH + 5;
	}

	private UILabel CreateLabel(string name, Vector3 pos, string text, int width, int fontSize, Color color, NGUIText.Alignment alignment)
	{
		GameObject go = NewChild(name, pos);
		UILabel label = SetupLabel(go.AddComponent<UILabel>(), text, width, fontSize, color, alignment);
		label.depth = DEPTH + 5;
		return label;
	}

	private UILabel SetupLabel(UILabel label, string text, int width, int fontSize, Color color, NGUIText.Alignment alignment)
	{
		if (mFont != null)
		{
			label.ambigiousFont = mFont;
		}
		label.text = text;
		label.fontSize = fontSize;
		label.color = color;
		label.width = Mathf.Max(8, width);
		label.height = fontSize + 8;
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.alignment = alignment;
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.9f);
		label.effectDistance = new Vector2(1f, 1f);
		return label;
	}
}
