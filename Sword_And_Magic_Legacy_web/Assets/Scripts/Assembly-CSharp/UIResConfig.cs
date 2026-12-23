using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIResConfig : MonoBehaviour
{
	public enum RefType
	{
		DynamicFontLabel = 0,
		BMFontLabel = 1,
		Sprite = 2,
		Texture = 3,
		PopupList = 4,
		RichLabel = 5
	}

	[Serializable]
	public class UIResRef
	{
		public RefType refType;

		public UILabel label;

		public UISprite sprite;

		public UITexture texture;

		public UIPopupList popList;

		public DlgRichLabel richLabel;

		public string fontPath;

		public string altlasPath;

		private GameObject LoadAtlasObject(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			string cleanPath = path.Replace("&", "/");
			if (cleanPath.StartsWith("Assets/Resources/"))
			{
				cleanPath = cleanPath.Substring("Assets/Resources/".Length);
			}
			if (cleanPath.EndsWith(".prefab"))
			{
				cleanPath = cleanPath.Substring(0, cleanPath.Length - 7);
			}
			// If path points to Resources (such as Update&UpdateAtlas&UpdateAltas), load directly via Resources.Load
			if (cleanPath.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 ||
			    path.Contains("Assets&Resources&"))
			{
				GameObject resObj = Resources.Load<GameObject>(cleanPath);
				if (resObj == null)
				{
					resObj = Resources.Load<GameObject>(cleanPath.ToLower());
				}
				if (resObj != null)
				{
					return resObj;
				}
			}

			// Load from AssetBundles via ResMgr
			GameObject assetObj = UEEngineRoot.ResMgr.GetAsset(path) as GameObject;
			if (assetObj == null)
			{
				assetObj = Resources.Load<GameObject>(cleanPath);
				if (assetObj == null)
				{
					assetObj = Resources.Load<GameObject>(cleanPath.ToLower());
				}
			}
			return assetObj;
		}

		private static bool IsWebGLUnifiedCommonFontPath(string path)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			string clean = path.Replace("&", "/");
			if (clean.StartsWith("Assets/Resources/", StringComparison.OrdinalIgnoreCase))
			{
				clean = clean.Substring("Assets/Resources/".Length);
			}
			int dotIdx = clean.LastIndexOf('.');
			if (dotIdx >= 0)
			{
				clean = clean.Substring(0, dotIdx);
			}
			return string.Equals(clean, "Update/Common", StringComparison.OrdinalIgnoreCase)
				|| string.Equals(clean, "Interface/Font/Art", StringComparison.OrdinalIgnoreCase)
				|| string.Equals(clean, "Interface/Font/Art11", StringComparison.OrdinalIgnoreCase);
#else
			return false;
#endif
		}

		private UnityEngine.Object LoadFontObject(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			if (IsWebGLUnifiedCommonFontPath(path))
			{
				Font commonFont = Resources.Load<Font>("update/Common");
				if (commonFont != null)
				{
					return commonFont;
				}
			}
			string cleanPath = path.Replace("&", "/");
			if (cleanPath.StartsWith("Assets/Resources/"))
			{
				cleanPath = cleanPath.Substring("Assets/Resources/".Length);
			}
			if (cleanPath.EndsWith(".prefab") || cleanPath.EndsWith(".ttf") || cleanPath.EndsWith(".otf"))
			{
				int dotIdx = cleanPath.LastIndexOf('.');
				cleanPath = cleanPath.Substring(0, dotIdx);
			}
			if (path.Contains("Assets&Resources&"))
			{
				UnityEngine.Object resObj = Resources.Load(cleanPath);
				if (resObj != null)
				{
					return resObj;
				}
			}
			UnityEngine.Object assetObj = UEEngineRoot.ResMgr.GetAsset(path) as UnityEngine.Object;
			if (assetObj == null)
			{
				assetObj = Resources.Load(cleanPath);
			}
			return assetObj;
		}

		public void Load()
		{
			if (!string.IsNullOrEmpty(fontPath) && fontPath.Contains("Assets&Resources&"))
			{
				fontPath = UEEngineFileUtil.GetResourcesLoadPathByName(fontPath);
				fontPath = fontPath.Replace("/", "&");
			}
			if (!string.IsNullOrEmpty(altlasPath) && altlasPath.Contains("Assets&Resources&"))
			{
				altlasPath = UEEngineFileUtil.GetResourcesLoadPathByName(GetAtlasPathByLanguage());
				altlasPath = altlasPath.Replace("/", "&");
			}
			if (null != label)
			{
				UnityEngine.Object obj = LoadFontObject(fontPath);
				if (null == obj)
				{
					UELogMan.LogError("load font error : fontpath: " + fontPath + " gameobj:" + label.name);
				}
				else if (refType == RefType.DynamicFontLabel)
				{
					label.ambigiousFont = obj;
				}
				else
				{
					GameObject gameObject = obj as GameObject;
					if (null != gameObject)
					{
						label.bitmapFont = gameObject.GetComponent<UIFont>();
					}
				}
			}
			if (null != sprite)
			{
				GameObject gameObject2 = LoadAtlasObject(GetAtlasPathByLanguage());
				if (null == gameObject2)
				{
					UELogMan.LogError("load sprite error : spritepath: " + GetAtlasPathByLanguage() + " gameobj:" + sprite.name);
				}
				else
				{
					sprite.atlas = gameObject2.GetComponent<UIAtlas>();
				}
			}
			if (null != popList)
			{
				UnityEngine.Object obj2 = LoadFontObject(fontPath);
				if (null == obj2)
				{
					UELogMan.LogError("load poplist error : fontpath: " + fontPath + " gameobj:" + popList.name);
				}
				else if (refType == RefType.DynamicFontLabel)
				{
					popList.ambigiousFont = obj2;
				}
				else
				{
					GameObject gameObject3 = obj2 as GameObject;
					if (null != gameObject3)
					{
						popList.bitmapFont = gameObject3.GetComponent<UIFont>();
					}
				}
				GameObject gameObject4 = LoadAtlasObject(GetAtlasPathByLanguage());
				if (null == gameObject4)
				{
					UELogMan.LogError("load font error : fontpath: " + GetAtlasPathByLanguage() + " gameobj:" + popList.name);
				}
				else
				{
					popList.atlas = gameObject4.GetComponent<UIAtlas>();
				}
			}
			if (null != richLabel)
			{
				GameObject gameObject5 = LoadAtlasObject(GetAtlasPathByLanguage());
				if (null == gameObject5)
				{
					UELogMan.LogError("load richLabel error : fontpath: " + GetAtlasPathByLanguage() + " gameobj:" + richLabel.name);
				}
				else
				{
					richLabel.atlas = gameObject5.GetComponent<UIAtlas>();
				}
			}
		}

		public void ReleaseAsset()
		{
			if (null != label)
			{
				if (!string.IsNullOrEmpty(fontPath) && fontPath.IndexOf("Update", StringComparison.OrdinalIgnoreCase) < 0 && !IsWebGLUnifiedCommonFontPath(fontPath))
				{
					UEEngineRoot.ResMgr.ReleaseAsset(fontPath);
				}
				if (refType == RefType.DynamicFontLabel)
				{
					label.ambigiousFont = null;
				}
				else
				{
					label.bitmapFont = null;
				}
			}
			if (null != sprite)
			{
				string atlasPath = GetAtlasPathByLanguage();
				if (!string.IsNullOrEmpty(atlasPath) && atlasPath.IndexOf("Update", StringComparison.OrdinalIgnoreCase) < 0)
				{
					UEEngineRoot.ResMgr.ReleaseAsset(atlasPath);
				}
				sprite.atlas = null;
			}
			if (null != popList)
			{
				if (!string.IsNullOrEmpty(fontPath) && fontPath.IndexOf("Update", StringComparison.OrdinalIgnoreCase) < 0 && !IsWebGLUnifiedCommonFontPath(fontPath))
				{
					UEEngineRoot.ResMgr.ReleaseAsset(fontPath);
				}
				string atlasPath2 = GetAtlasPathByLanguage();
				if (!string.IsNullOrEmpty(atlasPath2) && atlasPath2.IndexOf("Update", StringComparison.OrdinalIgnoreCase) < 0)
				{
					UEEngineRoot.ResMgr.ReleaseAsset(atlasPath2);
				}
				if (refType == RefType.DynamicFontLabel)
				{
					popList.ambigiousFont = null;
				}
				else
				{
					popList.bitmapFont = null;
				}
				popList.atlas = null;
			}
		}

		public string GetAtlasPathByLanguage()
		{
			if (!UEDistrictConf.IsMultiLanguage())
			{
				return altlasPath;
			}
			string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(altlasPath);
			if (UEEngineRoot.ResMgr.HasAsset(localizeFilePath))
			{
				return localizeFilePath;
			}
			return altlasPath;
		}
	}

	[SerializeField]
	public List<UIResRef> RefArray;

	public UIResConfig()
	{
		RefArray = new List<UIResRef>();
	}

	public void Load()
	{
		if (RefArray != null && RefArray.Count != 0)
		{
			for (int i = 0; i < RefArray.Count; i++)
			{
				RefArray[i].Load();
			}
		}
	}

	private void OnDestroy()
	{
		if (RefArray == null || RefArray.Count == 0)
		{
			return;
		}
		if (UEEngineRoot.ResMgr != null)
		{
			for (int i = 0; i < RefArray.Count; i++)
			{
				RefArray[i].ReleaseAsset();
			}
		}
		RefArray.Clear();
	}
}
