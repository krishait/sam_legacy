using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIAtlasMan
{
	public enum AtlasType
	{
		Main = 0,
		Emotion = 1,
		Skill = 2,
		Dungeon = 3,
		Item = 4,
		Item1 = 5,
		ServantSkill = 6,
		Activity = 7,
		Main1 = 8,
		DiscountExplain = 9,
		Count = 10
	}

	public enum BitmapFontType
	{
		number1 = 0,
		number3 = 1,
		Count = 2
	}

	public const string ALTAS_PATH = "Interface&Atlas&Atlas_{0}&Atlas_{0}";

	public const string ALTAS_NAME_PATH = "Interface&Atlas&{0}&{0}";

	private Dictionary<string, UIAtlas> mTypeNameDic = new Dictionary<string, UIAtlas>();

	public const string COMMON_FONT_PATH = "Update&Common";

	public const string BITMAP_FONT_PATH = "Interface&Font&{0}&font_{0}";

	private Object mCommonFont;

	private static UIAtlasMan msInstance;

	private UIAtlas[] mAtlases;

	private UIFont[] mBitmapFonts;

	public static UIAtlasMan Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = new UIAtlasMan();
			}
			return msInstance;
		}
	}

	public UIAtlasMan()
	{
		mAtlases = new UIAtlas[(int)AtlasType.Count];
		mBitmapFonts = new UIFont[2];
	}

	public UIAtlas GetAltas(AtlasType atlasType)
	{
		if (mAtlases[(int)atlasType] == null)
		{
			mAtlases[(int)atlasType] = GetAltas(GetAltasPath(atlasType));
		}
		return mAtlases[(int)atlasType];
	}

	public UIFont GetFont(BitmapFontType fontType)
	{
		if (mBitmapFonts[(int)fontType] == null)
		{
			mBitmapFonts[(int)fontType] = GetFont(GetFontPath(fontType));
		}
		return mBitmapFonts[(int)fontType];
	}

	private string GetFontPath(BitmapFontType atlasType)
	{
		return string.Format("Interface&Font&{0}&font_{0}", atlasType.ToString());
	}

	private string GetAltasPath(AtlasType atlasType)
	{
		string text = string.Format("Interface&Atlas&Atlas_{0}&Atlas_{0}", atlasType.ToString());
		if (UEDistrictConf.IsMultiLanguage())
		{
			string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(text);
			if (UEEngineRoot.ResMgr.HasAsset(localizeFilePath))
			{
				return localizeFilePath;
			}
			return text;
		}
		return text;
	}

	private static string GetAtlasPath(string atlasname)
	{
		return string.Format("Interface&Atlas&{0}&{0}", atlasname);
	}

	private UIAtlas GetAltas(string altlasPath)
	{
		GameObject prefab = UEUITools.GetPrefab(altlasPath);
		if (prefab != null)
		{
			return prefab.GetComponent<UIAtlas>();
		}
		return null;
	}

	private UIFont GetFont(string fontPath)
	{
		GameObject prefab = UEUITools.GetPrefab(fontPath);
		if (prefab != null)
		{
			return prefab.GetComponent<UIFont>();
		}
		return null;
	}

	public UIAtlas GetAtlasBySpriteName(string spriteName)
	{
		if (mTypeNameDic.ContainsKey(spriteName))
		{
			if (null == mTypeNameDic[spriteName])
			{
				mTypeNameDic[spriteName] = SerchAtlasBySpriteName(spriteName);
			}
			return mTypeNameDic[spriteName];
		}
		UIAtlas uIAtlas = SerchAtlasBySpriteName(spriteName);
		mTypeNameDic.Add(spriteName, uIAtlas);
		return uIAtlas;
	}

	private UIAtlas SerchAtlasBySpriteName(string spriteName)
	{
		for (AtlasType atlasType = AtlasType.Main; atlasType < AtlasType.Count; atlasType++)
		{
			UIAtlas altas = GetAltas(atlasType);
			if (altas != null && altas.GetSprite(spriteName) != null)
			{
				return altas;
			}
		}
		return null;
	}

	public Object GetCommonFont()
	{
		if (mCommonFont == null)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			mCommonFont = Resources.Load<Font>("update/Common");
			if (mCommonFont == null)
			{
				mCommonFont = (Object)CommonUtility.GetAsset("Update&Common");
			}
#else
			mCommonFont = (Object)CommonUtility.GetAsset("Update&Common");
#endif
		}
		return mCommonFont;
	}

	public static void RemoveUIPrefabAtlasAndFont(GameObject ui)
	{
		if (null == ui)
		{
			Debug.Log("RemoveUIPrefabAtlasAndFont load obj error: ");
			return;
		}
		UIResConfig uIResConfig = ui.GetComponent<UIResConfig>();
		if (null == uIResConfig)
		{
			uIResConfig = ui.AddComponent<UIResConfig>();
		}
		else
		{
			uIResConfig.RefArray.Clear();
		}
		UITexture[] componentsInChildren = UEMonoTools.GetComponentsInChildren<UITexture>(ui, true);
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (null != componentsInChildren[i].mainTexture)
				{
					UELogMan.LogError("has texture in : " + UEUITools.GetHierarchy(componentsInChildren[i].gameObject) + " prefab: " + ui.name);
				}
			}
		}
		UISprite[] componentsInChildren2 = UEMonoTools.GetComponentsInChildren<UISprite>(ui, true);
		if (componentsInChildren2 != null)
		{
			foreach (UISprite uISprite in componentsInChildren2)
			{
				if (!(null == uISprite))
				{
					UIAtlas atlas = uISprite.atlas;
					if (null == atlas)
					{
						UELogMan.LogMsg("atlas is null in sprite: " + UEUITools.GetHierarchy(uISprite.gameObject) + " prefab: " + ui.name);
						continue;
					}
					string atlasPath = GetAtlasPath(atlas.name);
					UIResConfig.UIResRef uIResRef = new UIResConfig.UIResRef();
					uIResRef.altlasPath = atlasPath;
					uIResRef.sprite = uISprite;
					uIResConfig.RefArray.Add(uIResRef);
					uISprite.atlas = null;
				}
			}
		}
		UIPopupList[] componentsInChildren3 = UEMonoTools.GetComponentsInChildren<UIPopupList>(ui, true);
		if (componentsInChildren3 != null)
		{
			foreach (UIPopupList uIPopupList in componentsInChildren3)
			{
				if (!(null == uIPopupList))
				{
					UIAtlas atlas2 = uIPopupList.atlas;
					if (!(null == atlas2))
					{
						string atlasPath2 = GetAtlasPath(atlas2.name);
						UIResConfig.UIResRef uIResRef2 = new UIResConfig.UIResRef();
						uIResRef2.altlasPath = atlasPath2;
						uIResRef2.popList = uIPopupList;
						uIPopupList.atlas = null;
						uIResConfig.RefArray.Add(uIResRef2);
					}
				}
			}
		}
		DlgRichLabel[] componentsInChildren4 = UEMonoTools.GetComponentsInChildren<DlgRichLabel>(ui, true);
		if (componentsInChildren4 == null)
		{
			return;
		}
		foreach (DlgRichLabel dlgRichLabel in componentsInChildren4)
		{
			if (!(null == dlgRichLabel))
			{
				UIAtlas atlas3 = dlgRichLabel.atlas;
				if (null == atlas3)
				{
					UELogMan.LogMsg("atlas is null in richLabel: " + UEUITools.GetHierarchy(dlgRichLabel.gameObject) + " prefab: " + ui.name);
					continue;
				}
				string atlasPath3 = GetAtlasPath(atlas3.name);
				UIResConfig.UIResRef uIResRef3 = new UIResConfig.UIResRef();
				uIResRef3.altlasPath = atlasPath3;
				uIResRef3.richLabel = dlgRichLabel;
				dlgRichLabel.atlas = null;
				uIResRef3.refType = UIResConfig.RefType.RichLabel;
				uIResConfig.RefArray.Add(uIResRef3);
			}
		}
	}
}
