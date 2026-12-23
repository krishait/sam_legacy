using System.Collections.Generic;
using UnityEngine;

// Quick companion (servant shape) switch: long press on the servant skill button opens
// a row of slots; each slot holds a companion chosen by the player (saved per character).
public class SamServantSlots : MonoBehaviour
{
	public const int SLOT_COUNT = 4;

	private const int SLOT_SIZE = 58;

	private const int ICON_SIZE = 48;

	private const int STEP = 64;

	private const int PICKER_COLUMNS = 5;

	private const int PICKER_ROWS = 2;

	private const int PICKER_STEP_Y = 78;

	private const int PANEL_DEPTH = 5000;

	private const float ROW_Y = 84f;

	private const int DEPTH = 400;

	private static SamServantSlots sInstance;

	private Transform mAnchor;

	private uint[] mSlots = new uint[SLOT_COUNT];

	private long mLoadedFor = -1L;

	private bool mEditMode;

	private int mPickSlot = -1;

	private int mPickPage;

	private Object mFont;

	// Edit mode or a slot picker is open: the panel stays even when the touch skill buttons fold.
	public static bool IsEditing
	{
		get
		{
			return IsOpen && (sInstance.mEditMode || sInstance.mPickSlot >= 0);
		}
	}

	private Vector3 mOpenPos;

	public static bool IsOpen
	{
		get
		{
			return sInstance != null && sInstance.gameObject.activeSelf;
		}
	}

	public static void Open(Transform anchor)
	{
		if (anchor == null || anchor.parent == null)
		{
			return;
		}
		if (sInstance == null)
		{
			GameObject go = new GameObject("SamServantSlots");
			go.layer = anchor.gameObject.layer;
			go.transform.SetParent(anchor.parent, false);
			go.transform.localScale = Vector3.one;
			// Own panel above the whole HUD: draws on top and wins the click raycast (quest tracker etc.).
			UIPanel panel = go.AddComponent<UIPanel>();
			panel.depth = PANEL_DEPTH;
			sInstance = go.AddComponent<SamServantSlots>();
		}
		sInstance.mAnchor = anchor;
		// Position fixed at opening: the servant button moves away when the skill buttons fold.
		sInstance.mOpenPos = anchor.localPosition;
		sInstance.mEditMode = false;
		sInstance.mPickSlot = -1;
		sInstance.gameObject.SetActive(true);
		sInstance.Rebuild();
	}

	public static void Close()
	{
		if (sInstance != null && sInstance.gameObject.activeSelf)
		{
			sInstance.mPickSlot = -1;
			sInstance.mEditMode = false;
			sInstance.gameObject.SetActive(false);
		}
	}

	// PC: keys 1..4 while the slots are open.
	public static void SelectSlot(int slot)
	{
		if (!IsOpen || slot < 0 || slot >= SLOT_COUNT)
		{
			return;
		}
		sInstance.OnClickSlot(slot);
	}

	private void OnDestroy()
	{
		if (sInstance == this)
		{
			sInstance = null;
		}
	}

	// ---------------- Data ----------------

	private static long GetRoleID()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		return (hostPlayer != null) ? hostPlayer.CID : 0L;
	}

	private void LoadSlots()
	{
		long roleID = GetRoleID();
		if (roleID == mLoadedFor)
		{
			return;
		}
		mLoadedFor = roleID;
		for (int i = 0; i < SLOT_COUNT; i++)
		{
			mSlots[i] = 0u;
		}
		string text = PlayerPrefs.GetString("SamServantSlots_" + roleID, string.Empty);
		string[] parts = text.Split(',');
		for (int j = 0; j < parts.Length && j < SLOT_COUNT; j++)
		{
			uint value;
			if (uint.TryParse(parts[j], out value))
			{
				mSlots[j] = value;
			}
		}
	}

	private void SaveSlots()
	{
		string[] parts = new string[SLOT_COUNT];
		for (int i = 0; i < SLOT_COUNT; i++)
		{
			parts[i] = mSlots[i].ToString();
		}
		PlayerPrefs.SetString("SamServantSlots_" + mLoadedFor, string.Join(",", parts));
		PlayerPrefs.Save();
	}

	private static bool IsUnlocked(uint tid)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		return tid != 0 && hostServant != null && hostServant.IsShapeActived(tid);
	}

	private static uint GetCurrentShape()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		return (hostPlayer != null) ? hostPlayer.GetServServantShapeID() : 0u;
	}

	private static List<uint> GetUnlockedShapes()
	{
		List<uint> list = new List<uint>();
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return list;
		}
		List<UIDataServantShape> shapes = hostServant.GetProfServantShapes();
		if (shapes == null)
		{
			return list;
		}
		for (int i = 0; i < shapes.Count; i++)
		{
			if (shapes[i] != null && hostServant.IsShapeActived(shapes[i].tid) && !list.Contains(shapes[i].tid))
			{
				list.Add(shapes[i].tid);
			}
		}
		return list;
	}

	private static string GetShapeIcon(uint tid)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		SERVANT_SHAPE_CONFIG conf = (hostServant != null) ? hostServant.GetShapeConf(tid) : null;
		if (conf == null)
		{
			return string.Empty;
		}
		return UESkill.GetIconName(conf.luck_skill_id);
	}

	private static void ActivateShape(uint tid)
	{
		if (tid == 0 || tid == GetCurrentShape())
		{
			return;
		}
		UEC2SCmd.CmdActiveServantSkill(tid);
	}

	// ---------------- UI ----------------

	private void Rebuild()
	{
		LoadSlots();
		if (mFont == null)
		{
			mFont = UIAtlasMan.Instance.GetCommonFont();
		}
		for (int i = base.transform.childCount - 1; i >= 0; i--)
		{
			Object.Destroy(base.transform.GetChild(i).gameObject);
		}
		base.transform.localPosition = mOpenPos;

		// Full-screen catcher: a tap anywhere else closes the slots.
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

		uint current = GetCurrentShape();
		// Dark backing so the slots stay readable over the world and the quest tracker.
		CreateBacking("SlotsBg", new Vector3(-SLOT_COUNT * STEP * 0.5f, ROW_Y, 0f), (SLOT_COUNT + 1) * STEP + 8, SLOT_SIZE + 12);
		// Slots, right-aligned above the servant button; edit button on the left.
		for (int k = 0; k < SLOT_COUNT; k++)
		{
			int slot = k;
			uint tid = IsUnlocked(mSlots[k]) ? mSlots[k] : 0u;
			Vector3 pos = new Vector3(-(SLOT_COUNT - 1 - k) * STEP, ROW_Y, 0f);
			Color frameColor = Color.white;
			if (mPickSlot == k)
			{
				frameColor = new Color(1f, 0.85f, 0.2f);
			}
			else if (tid != 0 && tid == current)
			{
				frameColor = new Color(0.4f, 1f, 0.4f);
			}
			else if (mEditMode)
			{
				frameColor = new Color(0.6f, 0.85f, 1f);
			}
			CreateIconCell("Slot" + k, pos, tid, frameColor, (tid == 0) ? "+" : null, delegate
			{
				OnClickSlot(slot);
			});
			if (!Application.isMobilePlatform)
			{
				// Key hint (skill keys 1..4 pick the slot on PC).
				UILabel hint = CreateLabel("SlotKey" + k, pos + new Vector3(-SLOT_SIZE * 0.5f + 9f, SLOT_SIZE * 0.5f - 9f, 0f), GetSlotKeyName(k), 24, 14, new Color(1f, 0.92f, 0.3f));
				hint.depth = DEPTH + 6;
			}
		}
		// Edit mode is shown clearly: the button turns yellow and reads "Done", a hint appears above the slots.
		UILabel editLabel = CreateTextButton("Edit", new Vector3(-SLOT_COUNT * STEP, ROW_Y, 0f), PCLocalization.GetString(mEditMode ? "SERVANT_SLOTS_DONE" : "SERVANT_SLOTS_EDIT"), mEditMode ? new Color(1f, 0.85f, 0.2f) : Color.white, delegate
		{
			mEditMode = !mEditMode;
			mPickSlot = -1;
			Rebuild();
		});
		if (mEditMode)
		{
			editLabel.color = new Color(1f, 0.9f, 0.3f);
			if (mPickSlot < 0)
			{
				CreateBacking("EditHintBg", new Vector3(-SLOT_COUNT * STEP * 0.5f, ROW_Y + SLOT_SIZE * 0.5f + 24f, 0f), (SLOT_COUNT + 1) * STEP + 8, 30);
				CreateLabel("EditHint", new Vector3(-SLOT_COUNT * STEP * 0.5f, ROW_Y + SLOT_SIZE * 0.5f + 24f, 0f), PCLocalization.GetString("SERVANT_SLOTS_EDIT_HINT"), (SLOT_COUNT + 1) * STEP - 8, 14, new Color(1f, 0.9f, 0.3f));
			}
		}

		if (mPickSlot < 0)
		{
			return;
		}
		// Picker: unlocked companions, PICKER_COLUMNS x PICKER_ROWS per page, names under icons.
		// Left column: clear slot and page switch.
		List<uint> shapes = GetUnlockedShapes();
		int pageSize = PICKER_COLUMNS * PICKER_ROWS;
		int pageCount = Mathf.Max(1, (shapes.Count + pageSize - 1) / pageSize);
		if (mPickPage >= pageCount)
		{
			mPickPage = 0;
		}
		float topY = ROW_Y + 14f + PICKER_ROWS * PICKER_STEP_Y;
		CreateBacking("PickBg", new Vector3(-PICKER_COLUMNS * STEP * 0.5f, topY - (PICKER_ROWS - 1) * PICKER_STEP_Y * 0.5f - 8f, 0f), (PICKER_COLUMNS + 1) * STEP + 8, PICKER_ROWS * PICKER_STEP_Y + 8);
		CreateIconCell("PickClear", new Vector3(-PICKER_COLUMNS * STEP, topY, 0f), 0u, new Color(1f, 0.5f, 0.5f), "X", delegate
		{
			AssignPick(0u);
		});
		if (pageCount > 1)
		{
			CreateTextButton("PickPage", new Vector3(-PICKER_COLUMNS * STEP, topY - PICKER_STEP_Y, 0f), (mPickPage + 1) + "/" + pageCount + " >", Color.white, delegate
			{
				mPickPage = (mPickPage + 1) % pageCount;
				Rebuild();
			});
		}
		for (int n = 0; n < pageSize; n++)
		{
			int index = mPickPage * pageSize + n;
			if (index >= shapes.Count)
			{
				break;
			}
			int row = n / PICKER_COLUMNS;
			int col = n % PICKER_COLUMNS;
			Vector3 pos2 = new Vector3(-(PICKER_COLUMNS - 1 - col) * STEP, topY - row * PICKER_STEP_Y, 0f);
			uint shapeTid = shapes[index];
			Color color = (shapeTid == mSlots[mPickSlot]) ? new Color(1f, 0.85f, 0.2f) : ((shapeTid == current) ? new Color(0.4f, 1f, 0.4f) : Color.white);
			CreateIconCell("Pick" + n, pos2, shapeTid, color, null, delegate
			{
				AssignPick(shapeTid);
			});
			UEHostServant hostServant = UEGlobal.GetHostServant();
			SERVANT_SHAPE_CONFIG conf = (hostServant != null) ? hostServant.GetShapeConf(shapeTid) : null;
			if (conf != null)
			{
				CreateLabel("PickName" + n, pos2 + new Vector3(0f, -SLOT_SIZE * 0.5f - 7f, 0f), conf.name, STEP - 2, 11, Color.white);
			}
		}
		if (shapes.Count == 0)
		{
			CreateLabel("NoShapes", new Vector3(-(PICKER_COLUMNS - 2) * STEP, topY, 0f), PCLocalization.GetString("SERVANT_SLOTS_NONE"), 260, 16, Color.white);
		}
	}

	private static string GetSlotKeyName(int slot)
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		switch (slot)
		{
		case 0:
			return PCInputConfig.GetKeyName(cfg.KeySkill1);
		case 1:
			return PCInputConfig.GetKeyName(cfg.KeySkill2);
		case 2:
			return PCInputConfig.GetKeyName(cfg.KeySkill3);
		default:
			return PCInputConfig.GetKeyName(cfg.KeySkill4);
		}
	}

	private void OnClickSlot(int slot)
	{
		uint tid = IsUnlocked(mSlots[slot]) ? mSlots[slot] : 0u;
		if (mEditMode || tid == 0)
		{
			mPickSlot = (mPickSlot == slot) ? (-1) : slot;
			mPickPage = 0;
			Rebuild();
			return;
		}
		ActivateShape(tid);
		Close();
	}

	private void AssignPick(uint tid)
	{
		if (mPickSlot < 0 || mPickSlot >= SLOT_COUNT)
		{
			return;
		}
		if (tid != 0)
		{
			// One companion per slot: moving it from another slot frees that one.
			for (int i = 0; i < SLOT_COUNT; i++)
			{
				if (i != mPickSlot && mSlots[i] == tid)
				{
					mSlots[i] = 0u;
				}
			}
		}
		mSlots[mPickSlot] = tid;
		SaveSlots();
		mPickSlot = -1;
		mEditMode = false;
		Rebuild();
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
				// Distance outside the rounded rect, measured from the nearest corner centre.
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

	private void CreateBacking(string name, Vector3 pos, int width, int height)
	{
		GameObject go = NewChild(name, pos);
		UITexture tex = go.AddComponent<UITexture>();
		tex.mainTexture = GetRoundedTexture(width, height, Mathf.Min(height / 2, 36));
		tex.color = new Color(0f, 0f, 0f, 0.65f);
		tex.width = width;
		tex.height = height;
		tex.depth = DEPTH;
		// Clicks on the backing must not fall through to the close catcher.
		AddCollider(go, width, height);
	}

	private static void AddCollider(GameObject go, int width, int height)
	{
		BoxCollider box = go.AddComponent<BoxCollider>();
		box.size = new Vector3(width, height, 0f);
		box.isTrigger = true;
	}

	// Round slot drawn with generated textures (same look on every platform; the button sprites differ
	// between the phone and pad HUD prefabs): dark disc under the icon, coloured ring over its edge.
	private static Texture2D sDiscTex;

	private static Texture2D sRingTex;

	private const int CIRCLE_TEX_SIZE = 128;

	private static Texture2D MakeCircleTexture(float innerRadius)
	{
		int size = CIRCLE_TEX_SIZE;
		Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.filterMode = FilterMode.Bilinear;
		Color32[] pixels = new Color32[size * size];
		float c = size * 0.5f;
		float outer = c - 1f;
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = x + 0.5f - c;
				float dy = y + 0.5f - c;
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				float a = Mathf.Clamp01(outer - d + 0.5f);
				if (innerRadius > 0f)
				{
					a *= Mathf.Clamp01(d - innerRadius + 0.5f);
				}
				pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
			}
		}
		tex.SetPixels32(pixels);
		tex.Apply(false, true);
		return tex;
	}

	private void CreateFrame(GameObject go, int size, Color color, int depth)
	{
		if (sDiscTex == null)
		{
			sDiscTex = MakeCircleTexture(0f);
		}
		if (sRingTex == null)
		{
			// Ring about 3 px wide at the 58 px slot size.
			sRingTex = MakeCircleTexture(CIRCLE_TEX_SIZE * 0.5f - 7f);
		}
		UITexture disc = go.AddComponent<UITexture>();
		disc.mainTexture = sDiscTex;
		disc.color = new Color(0.05f, 0.05f, 0.08f, 0.75f);
		disc.width = size;
		disc.height = size;
		disc.depth = depth;
		GameObject ringGo = new GameObject("Ring");
		ringGo.layer = go.layer;
		ringGo.transform.SetParent(go.transform, false);
		UITexture ring = ringGo.AddComponent<UITexture>();
		ring.mainTexture = sRingTex;
		ring.color = (color == Color.white) ? new Color(0.85f, 0.85f, 0.85f, 0.9f) : color;
		ring.width = size;
		ring.height = size;
		ring.depth = depth + 3;
	}

	private void CreateIconCell(string name, Vector3 pos, uint tid, Color frameColor, string text, UIEventListener.VoidDelegate onClick)
	{
		GameObject go = NewChild(name, pos);
		CreateFrame(go, SLOT_SIZE, frameColor, DEPTH + 1);
		AddCollider(go, SLOT_SIZE, SLOT_SIZE);
		UIEventListener.Get(go).onClick = onClick;
		if (tid != 0)
		{
			string iconName = GetShapeIcon(tid);
			UIAtlas atlas = string.IsNullOrEmpty(iconName) ? null : UIAtlasMan.Instance.GetAtlasBySpriteName(iconName);
			if (atlas != null)
			{
				GameObject iconGo = new GameObject("Icon");
				iconGo.layer = go.layer;
				iconGo.transform.SetParent(go.transform, false);
				UISprite icon = iconGo.AddComponent<UISprite>();
				icon.atlas = atlas;
				icon.spriteName = iconName;
				icon.width = ICON_SIZE;
				icon.height = ICON_SIZE;
				icon.depth = DEPTH + 2;
			}
			else
			{
				UEHostServant hostServant = UEGlobal.GetHostServant();
				SERVANT_SHAPE_CONFIG conf = (hostServant != null) ? hostServant.GetShapeConf(tid) : null;
				text = (conf != null) ? conf.name : tid.ToString();
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			UILabel label = CreateLabelOn(go, text, SLOT_SIZE - 4, (text.Length <= 2) ? 26 : 13, Color.white);
			label.depth = DEPTH + 5;
		}
	}

	private UILabel CreateTextButton(string name, Vector3 pos, string text, Color color, UIEventListener.VoidDelegate onClick)
	{
		GameObject go = NewChild(name, pos);
		CreateFrame(go, SLOT_SIZE, color, DEPTH + 1);
		AddCollider(go, SLOT_SIZE, SLOT_SIZE);
		UIEventListener.Get(go).onClick = onClick;
		UILabel label = CreateLabelOn(go, text, SLOT_SIZE - 6, 13, Color.white);
		label.depth = DEPTH + 5;
		return label;
	}

	private UILabel CreateLabel(string name, Vector3 pos, string text, int width, int fontSize, Color color)
	{
		GameObject go = NewChild(name, pos);
		UILabel label = SetupLabel(go.AddComponent<UILabel>(), text, width, fontSize, color);
		label.depth = DEPTH + 5;
		return label;
	}

	private UILabel CreateLabelOn(GameObject parent, string text, int width, int fontSize, Color color)
	{
		GameObject go = new GameObject("Label");
		go.layer = parent.layer;
		go.transform.SetParent(parent.transform, false);
		return SetupLabel(go.AddComponent<UILabel>(), text, width, fontSize, color);
	}

	private UILabel SetupLabel(UILabel label, string text, int width, int fontSize, Color color)
	{
		if (mFont != null)
		{
			label.ambigiousFont = mFont;
		}
		label.text = text;
		label.fontSize = fontSize;
		label.color = color;
		label.width = width;
		label.height = (fontSize <= 12) ? (fontSize + 6) : (fontSize * 2 + 8);
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.alignment = NGUIText.Alignment.Center;
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.9f);
		label.effectDistance = new Vector2(1f, 1f);
		return label;
	}
}
