using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEditLoadMan
	{
		private const string ResourcePath = "";

		private Dictionary<string, string> mDicFilePath = new Dictionary<string, string>();

		private Dictionary<string, object> mDicFileObject = new Dictionary<string, object>();

		private const string UI_ATLAS_PATH = "Assets/Resources/Interface/Atlas";

		public const string ALTAS_NAME_PATH = "Interface&Atlas&{0}&{0}";

		private GameObject mEditLoadMan;

		public UEEditLoadMan()
		{
			mEditLoadMan = UEGameObjectUtil.NewGameObject("EditLoadMan");
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(mEditLoadMan);
			}
		}

		public bool InitEditLoad()
		{
			return true;
		}

		public bool GetAsset(string name, Action<string, object> func)
		{
			if (string.IsNullOrEmpty(name))
			{
				if (func != null)
				{
					func(name, null);
				}
				return false;
			}
			object value = null;
			if (mDicFileObject.TryGetValue(name, out value))
			{
				if (func != null)
				{
					func(name, value);
				}
				return true;
			}
			string value2 = string.Empty;
			if (!mDicFilePath.TryGetValue(name, out value2))
			{
				value2 = UEEngineFileUtil.GetResourcesLoadPathByName(name);
				mDicFilePath.Add(name, value2);
			}
			if (value2 != null && value2 != string.Empty)
			{
				value = LoadAndRegisterAssetByFullName(value2, name);
			}
			if (value == null)
			{
				UELogMan.LogError("cant find asset of name: " + name + " in Resources for editor!");
			}
			if (func != null)
			{
				func(name, value);
			}
			return value != null;
		}

		public object GetObjectInResources(string name)
		{
			return LoadAndRegisterAssetByFullName(UEEngineFileUtil.GetResourcesLoadPathByName(name), name);
		}

		protected object LoadAndRegisterAssetByFullName(string fullName, string name)
		{
			UnityEngine.Object obj = Resources.Load(fullName, typeof(UnityEngine.Object));
			if (obj != null && UEEngineFileUtil.GetFileNameByPathName(name).Equals(obj.name) && UEDistrictConf.IsMultiLanguage() && fullName.StartsWith("Interface/Dialog"))
			{
				GameObject gameObject = UEGameObjectUtil.Instantiate(obj) as GameObject;
				if (null != gameObject)
				{
					RemoveUIPrefabAtlasAndFont(gameObject);
					gameObject.transform.parent = mEditLoadMan.transform;
					gameObject.SetActive(false);
				}
				obj = gameObject;
			}
			if (obj != null && !mDicFileObject.ContainsKey(name))
			{
				mDicFileObject.Add(name, obj);
			}
			return obj;
		}

		public bool GetScene(string name, Action callback)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (callback != null)
			{
				callback();
			}
			Application.LoadLevelAsync(name);
			return true;
		}

		public void RemoveUIPrefabAtlasAndFont(GameObject ui)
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
			UISprite[] componentsInChildren = UEMonoTools.GetComponentsInChildren<UISprite>(ui, true);
			if (componentsInChildren != null)
			{
				foreach (UISprite uISprite in componentsInChildren)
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
			UIPopupList[] componentsInChildren2 = UEMonoTools.GetComponentsInChildren<UIPopupList>(ui, true);
			if (componentsInChildren2 != null)
			{
				foreach (UIPopupList uIPopupList in componentsInChildren2)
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
			DlgRichLabel[] componentsInChildren3 = UEMonoTools.GetComponentsInChildren<DlgRichLabel>(ui, true);
			if (componentsInChildren3 == null)
			{
				return;
			}
			foreach (DlgRichLabel dlgRichLabel in componentsInChildren3)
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

		private string GetAtlasPath(string atlasname)
		{
			return string.Format("Interface&Atlas&{0}&{0}", atlasname);
		}

		internal bool HasAsset(string assetname)
		{
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(assetname);
			UnityEngine.Object obj = Resources.Load(resourcesLoadPathByName, typeof(UnityEngine.Object));
			return obj != null;
		}

		internal void Release()
		{
			if (null != mEditLoadMan)
			{
				UEGameObjectUtil.Destroy(mEditLoadMan);
			}
			mDicFileObject.Clear();
			mDicFilePath.Clear();
		}
	}
}
