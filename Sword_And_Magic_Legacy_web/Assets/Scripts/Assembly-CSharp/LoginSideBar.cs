using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

// Vertical column of icon buttons on the right side of the login screen (notice, language, account, logout...).
// Icons are PNG files stored as TextAssets in Resources/LoginIcons/<name>.bytes (no texture import settings needed).
public class LoginSideBar
{
	public class Item
	{
		public string Key;

		public GameObject Root;

		public UITexture Icon;

		public UILabel Label;

		public Action OnClick;
	}

	public const string ICON_RESOURCE_DIR = "LoginIcons/";

	private const int ICON_WIDTH = 54;

	private const int ICON_HEIGHT = 78;

	private const float ICON_SCALE = 1.15f;

	private const float ITEM_SPACING = 96f;

	private const int LABEL_WIDTH = 150;

	private const int LABEL_HEIGHT = 26;

	private static readonly Dictionary<string, Texture2D> sTextures = new Dictionary<string, Texture2D>();

	private readonly List<Item> mItems = new List<Item>();

	private GameObject mRoot;

	private UILabel mFontTemplate;

	private int mBaseDepth;

	public GameObject Root
	{
		get
		{
			return mRoot;
		}
	}

	// anchorTemplate: an existing anchor object of the dialog (it is cloned, its children are removed).
	public static LoginSideBar Create(Transform anchorTemplate, Transform parent, UILabel fontTemplate, int baseDepth)
	{
		if (anchorTemplate == null || parent == null)
		{
			return null;
		}
		GameObject anchorObj = UnityEngine.Object.Instantiate(anchorTemplate.gameObject, parent, false);
		anchorObj.name = "Anchor_Right_SideBar";
		for (int i = anchorObj.transform.childCount - 1; i >= 0; i--)
		{
			GameObject child = anchorObj.transform.GetChild(i).gameObject;
			child.SetActive(false);
			UnityEngine.Object.Destroy(child);
		}
		UIAnchor anchor = anchorObj.GetComponent<UIAnchor>();
		if (anchor != null)
		{
			anchor.side = UIAnchor.Side.Right;
		}
		anchorObj.SetActive(true);
		LoginSideBar bar = new LoginSideBar();
		bar.mRoot = anchorObj;
		bar.mFontTemplate = fontTemplate;
		bar.mBaseDepth = baseDepth;
		return bar;
	}

	public Item AddItem(string key, string iconName, Action onClick)
	{
		GameObject itemObj = NewChild(mRoot, "Item_" + key);
		Item item = new Item();
		item.Key = key;
		item.Root = itemObj;
		item.OnClick = onClick;

		GameObject iconObj = NewChild(itemObj, "Icon");
		UITexture icon = iconObj.AddComponent<UITexture>();
		icon.mainTexture = LoadIcon(iconName);
		icon.width = Mathf.RoundToInt(ICON_WIDTH * ICON_SCALE);
		icon.height = Mathf.RoundToInt(ICON_HEIGHT * ICON_SCALE);
		icon.depth = mBaseDepth;
		item.Icon = icon;

		GameObject labelObj = NewChild(itemObj, "Label");
		// Icon PNG has empty space at the bottom (diamond is in the upper part), so the label sits a bit higher than the icon edge.
		labelObj.transform.localPosition = new Vector3(0f, -ICON_HEIGHT * ICON_SCALE * 0.5f + 4f, 0f);
		UILabel label = labelObj.AddComponent<UILabel>();
		if (mFontTemplate != null)
		{
			label.ambigiousFont = mFontTemplate.ambigiousFont;
			label.fontSize = Mathf.Max(18, Mathf.Min(mFontTemplate.fontSize, 22));
		}
		else
		{
			label.fontSize = 20;
		}
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.alignment = NGUIText.Alignment.Center;
		label.width = LABEL_WIDTH;
		label.height = LABEL_HEIGHT;
		label.color = Color.white;
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.85f);
		label.depth = mBaseDepth + 1;
		item.Label = label;

		BoxCollider collider = itemObj.AddComponent<BoxCollider>();
		collider.size = new Vector3(Mathf.Max(icon.width, 100), icon.height + LABEL_HEIGHT, 0f);
		collider.center = new Vector3(0f, -LABEL_HEIGHT * 0.5f + 6f, 0f);

		UIEventListener listener = UIEventListener.Get(itemObj);
		listener.onClick = delegate
		{
			if (item.OnClick != null)
			{
				item.OnClick();
			}
		};
		listener.onPress = delegate(GameObject go, bool pressed)
		{
			if (item.Icon != null)
			{
				item.Icon.transform.localScale = pressed ? new Vector3(0.9f, 0.9f, 1f) : Vector3.one;
			}
		};
		mItems.Add(item);
		Layout();
		return item;
	}

	public Item GetItem(string key)
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems[i].Key == key)
			{
				return mItems[i];
			}
		}
		return null;
	}

	public void SetItemVisible(string key, bool visible)
	{
		Item item = GetItem(key);
		if (item != null && item.Root.activeSelf != visible)
		{
			item.Root.SetActive(visible);
			Layout();
		}
	}

	public void SetLabel(string key, string text)
	{
		Item item = GetItem(key);
		if (item != null && item.Label != null)
		{
			item.Label.text = text;
		}
	}

	public void SetLabelColor(string key, Color color)
	{
		Item item = GetItem(key);
		if (item != null && item.Label != null)
		{
			item.Label.color = color;
		}
	}

	public void SetVisible(bool visible)
	{
		if (mRoot != null && mRoot.activeSelf != visible)
		{
			mRoot.SetActive(visible);
		}
	}

	// Items are stacked from top to bottom and centered vertically on the right edge.
	private void Layout()
	{
		int count = 0;
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems[i].Root.activeSelf)
			{
				count++;
			}
		}
		float y = (count - 1) * ITEM_SPACING * 0.5f + 10f;
		for (int j = 0; j < mItems.Count; j++)
		{
			if (mItems[j].Root.activeSelf)
			{
				mItems[j].Root.transform.localPosition = new Vector3(-82f, y, 0f);
				y -= ITEM_SPACING;
			}
		}
	}

	private static GameObject NewChild(GameObject parent, string name)
	{
		GameObject go = new GameObject(name);
		go.layer = parent.layer;
		go.transform.SetParent(parent.transform, false);
		go.transform.localPosition = Vector3.zero;
		go.transform.localScale = Vector3.one;
		return go;
	}

	public static Texture2D LoadIcon(string name)
	{
		Texture2D tex;
		if (sTextures.TryGetValue(name, out tex) && tex != null)
		{
			return tex;
		}
		TextAsset asset = Resources.Load<TextAsset>(ICON_RESOURCE_DIR + name);
		if (asset == null)
		{
			UELogMan.LogError("LoginSideBar: icon not found: " + ICON_RESOURCE_DIR + name);
			return null;
		}
		tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
		tex.name = "LoginIcon_" + name;
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.filterMode = FilterMode.Bilinear;
		if (!tex.LoadImage(asset.bytes))
		{
			UELogMan.LogError("LoginSideBar: can't decode icon " + name);
			UnityEngine.Object.Destroy(tex);
			return null;
		}
		Resources.UnloadAsset(asset);
		sTextures[name] = tex;
		return tex;
	}
}
