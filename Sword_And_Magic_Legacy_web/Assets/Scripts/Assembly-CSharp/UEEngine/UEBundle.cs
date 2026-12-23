using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UEEngine
{
	public class UEBundle
	{
		private const string PNGEND = "_Png";

		private List<string> mSetFile = new List<string>();

		private List<string> mAssetNameSet = new List<string>();

		private AssetBundle mPreLoad;

		private BUNDLE_QUOTE_STATE mQuoteState;

		private Dictionary<string, List<int>> mAssetReference = new Dictionary<string, List<int>>();

		public string BundleName { get; set; }

		public int Size { get; set; }

		public string MD5 { get; set; }

		public List<string> SetFile
		{
			get
			{
				return mSetFile;
			}
		}

		public AssetBundle Bundle
		{
			get
			{
				return mPreLoad;
			}
			set
			{
				mPreLoad = value;
			}
		}

		public UNBUNDLE_PRIORITY Priority { get; set; }

		public AssetBundleRequest Request { get; set; }

		public float FreeTime { get; set; }

		public ASSET_STAY_TYPE StayType { get; set; }

		public BUNDLE_STATE BundleState { get; set; }

		public float MaxStayTime { get; set; }

		public bool IsLoaded
		{
			get
			{
				return mPreLoad != null;
			}
		}

		public List<AssetCallBack> LstCallBack { get; set; }

		public UEBundle(string bundlename)
		{
			BundleName = bundlename;
			LstCallBack = new List<AssetCallBack>();
			BundleState = BUNDLE_STATE.NO_DEPENDENT_PACKAGE;
			MaxStayTime = 180f;
		}

		internal int GetReferenceCount()
		{
			return mAssetReference.Count;
		}

		public bool NeedLoadInInit(RESOURCE_LOADING_LEVEL level)
		{
			if (BundleState == BUNDLE_STATE.NOT_UNLOAD_NO_DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.NOT_UNLOAD_DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.NOT_UNLOAD_AND_LOADASSET_DEPENDENT_PACKAGE)
			{
				return true;
			}
			if (level >= RESOURCE_LOADING_LEVEL.COMMONLY)
			{
				return StayType == ASSET_STAY_TYPE.GAME_LIFE || StayType == ASSET_STAY_TYPE.SCENE_LIEF;
			}
			return StayType > ASSET_STAY_TYPE.USE_LIFE;
		}

		public string GetBundlePathName()
		{
			return UEEngineRoot.PersistentDataPath + "/" + BundleName;
		}

		internal string GetUIAtlasPathNameByLanguage()
		{
			string text = BundleName.Replace(".bundle", string.Empty);
			int num = text.LastIndexOf("&");
			if (num == -1)
			{
				return string.Empty;
			}
			try
			{
				string text2 = text.Substring(num + 1);
				text = text + "&" + text2;
				string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(text);
				if (mAssetNameSet.Contains(localizeFilePath))
				{
					return localizeFilePath;
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
			return text;
		}

		internal void AddFile(string file)
		{
			if (!mSetFile.Contains(file))
			{
				mSetFile.Add(file);
			}
		}

		internal bool HasAsset(string assetname)
		{
			return mSetFile.Contains(assetname);
		}

		internal bool IsDependentPackage()
		{
			return BundleState == BUNDLE_STATE.NOT_UNLOAD_DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.NOT_UNLOAD_AND_LOADASSET_DEPENDENT_PACKAGE;
		}

		internal bool IsNotUnLoadPackage()
		{
			if (!string.IsNullOrEmpty(BundleName) && (BundleName.Contains("audio") || BundleName.Contains("music") || BundleName.Contains("sound")))
			{
				return true;
			}
			return BundleState == BUNDLE_STATE.NOT_UNLOAD_DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.NOT_UNLOAD_NO_DEPENDENT_PACKAGE || BundleState == BUNDLE_STATE.NOT_UNLOAD_AND_LOADASSET_DEPENDENT_PACKAGE;
		}

		internal bool CanUnLoad()
		{
			if (mQuoteState != BUNDLE_QUOTE_STATE.FREE)
			{
				return false;
			}
			if (IsNotUnLoadPackage())
			{
				return false;
			}
			return Time.realtimeSinceStartup - FreeTime >= MaxStayTime;
		}

		internal void SetEffectDependentBundle(AssetBundle bundle)
		{
			mPreLoad = bundle;
		}

		internal bool SetAssetBundle(AssetBundle bundle)
		{
			if (null == bundle)
			{
				mQuoteState = BUNDLE_QUOTE_STATE.FREE;
				UELogMan.LogError("SetAssetBundle assetbundle is null may be bundle not matching c#: " + BundleName);
				return false;
			}
			mPreLoad = bundle;
			if (!string.IsNullOrEmpty(BundleName) && BundleName.Contains("shader"))
			{
				UERoot.s_ShaderBundle = bundle;
				UERoot.PopulateShaderCache(bundle);
				try { bundle.LoadAllAssets(); } catch {}
			}
			if (mQuoteState == BUNDLE_QUOTE_STATE.NONE)
			{
				mQuoteState = BUNDLE_QUOTE_STATE.LOADED;
			}
			return true;
		}

		internal void AddAssetReference(string assetname, int hashcode)
		{
			if (!mAssetReference.ContainsKey(assetname))
			{
				List<int> list = new List<int>();
				list.Add(hashcode);
				mAssetReference.Add(assetname, list);
			}
			else
			{
				mAssetReference[assetname].Add(hashcode);
			}
			if (mAssetReference.Count > 0)
			{
				mQuoteState = BUNDLE_QUOTE_STATE.QUOTE;
			}
		}

		internal void ReleaseAssetReference(string assetname, int hashcode)
		{
			List<int> value = null;
			if (mAssetReference.TryGetValue(assetname, out value))
			{
				if (value.Contains(hashcode))
				{
					value.Remove(hashcode);
				}
				if (value.Count == 0)
				{
					mAssetReference.Remove(assetname);
				}
			}
			if (mAssetReference.Count == 0 && mQuoteState == BUNDLE_QUOTE_STATE.QUOTE)
			{
				mQuoteState = BUNDLE_QUOTE_STATE.FREE;
				FreeTime = Time.realtimeSinceStartup;
			}
		}

		internal bool CheckBundle()
		{
			string fileName = UEEngineRoot.PersistentDataPath + "//" + BundleName;
			FileInfo fileInfo = new FileInfo(fileName);
			if (fileInfo.Exists)
			{
				return true;
			}
			return false;
		}

		internal void AddAssetCallBack(string assetname, Action<string, object> callabck, Action scenecallback = null, LOADPRIORITY prority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE, LOAD_ASYNC async = LOAD_ASYNC.ASYNC)
		{
			AssetCallBack assetCallBack = GetAssetCallBack(assetname);
			if (assetCallBack == null)
			{
				assetCallBack = new AssetCallBack();
				assetCallBack.AssetName = assetname;
				LstCallBack.Add(assetCallBack);
			}
			assetCallBack.Priority = prority;
			AssetCallBack assetCallBack2 = assetCallBack;
			assetCallBack2.Callback = (Action<string, object>)Delegate.Remove(assetCallBack2.Callback, callabck);
			AssetCallBack assetCallBack3 = assetCallBack;
			assetCallBack3.Callback = (Action<string, object>)Delegate.Combine(assetCallBack3.Callback, callabck);
			assetCallBack.StayType = staytype;
			assetCallBack.AsyncType = async;
			if (scenecallback != null)
			{
				AssetCallBack assetCallBack4 = assetCallBack;
				assetCallBack4.SceneCallBack = (Action)Delegate.Remove(assetCallBack4.SceneCallBack, scenecallback);
				AssetCallBack assetCallBack5 = assetCallBack;
				assetCallBack5.SceneCallBack = (Action)Delegate.Combine(assetCallBack5.SceneCallBack, scenecallback);
			}
		}

		internal void ReleaseAssetCallBack(string assetname, Action<string, object> callabck)
		{
			for (int i = 0; i < LstCallBack.Count; i++)
			{
				if (LstCallBack[i].AssetName == assetname)
				{
					LstCallBack[i].ReleaseCallBack(callabck);
				}
			}
		}

		internal AssetCallBack GetAssetCallBack(string assetname)
		{
			for (int i = 0; i < LstCallBack.Count; i++)
			{
				if (LstCallBack[i].AssetName == assetname)
				{
					return LstCallBack[i];
				}
			}
			return null;
		}

		internal AssetBundleRequest LoadAssetAsync(string assetname)
		{
			if (null == mPreLoad)
			{
				UELogMan.LogError("assetbundle is null: " + BundleName);
				return null;
			}
			Application.backgroundLoadingPriority = ThreadPriority.Low;
			int num = mSetFile.IndexOf(assetname);
			if (num == -1)
			{
				num = mSetFile.FindIndex((string s) => string.Equals(s, assetname, StringComparison.OrdinalIgnoreCase));
				if (num == -1)
				{
					return null;
				}
			}
			string name = mAssetNameSet[num];
			if (!mPreLoad.Contains(name) && name.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
			{
				string ogg = Path.ChangeExtension(name, ".ogg");
				if (mPreLoad.Contains(ogg))
				{
					name = ogg;
				}
			}
			if (!mPreLoad.Contains(name))
			{
				string fn = Path.GetFileNameWithoutExtension(name);
				if (mPreLoad.Contains(fn))
				{
					name = fn;
				}
			}
			Request = mPreLoad.LoadAssetAsync(name, typeof(UnityEngine.Object));
			return Request;
		}

		internal UnityEngine.Object LoadAsset(string assetname)
		{
			UnityEngine.Object result = null;
			if (null == mPreLoad)
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				return null;
#else
				mPreLoad = AssetBundle.LoadFromFile(UEWWWUtil.GetBundleFilePathForLoadFromFile(BundleName));
				mQuoteState = BUNDLE_QUOTE_STATE.FREE;
				FreeTime = Time.realtimeSinceStartup;
#endif
			}
			if (null != mPreLoad)
			{
				int num = mSetFile.IndexOf(assetname);
				if (num == -1)
				{
					num = mSetFile.FindIndex((string s) => string.Equals(s, assetname, StringComparison.OrdinalIgnoreCase));
					if (num == -1)
					{
						return null;
					}
				}
				string name = mAssetNameSet[num];
				result = mPreLoad.LoadAsset(name, typeof(UnityEngine.Object));
				if (result == null && name.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
				{
					result = mPreLoad.LoadAsset(Path.ChangeExtension(name, ".ogg"), typeof(UnityEngine.Object));
				}
				if (result == null)
				{
					result = mPreLoad.LoadAsset(Path.GetFileNameWithoutExtension(name), typeof(UnityEngine.Object));
				}
			}
			else
			{
				UELogMan.LogError("assetbundle is null: " + BundleName);
			}
			return result;
		}

		internal UnityEngine.Object[] LoadAllAssets()
		{
			if (null == mPreLoad)
			{
				return null;
			}
			return mPreLoad.LoadAllAssets();
		}

		internal AssetBundle LoadScene(string scenename)
		{
			mPreLoad = AssetBundle.LoadFromFile(GetBundlePathName());
			return mPreLoad;
		}

		internal void PreLoadBundle()
		{
			mPreLoad = AssetBundle.LoadFromFile(GetBundlePathName());
		}

		internal bool UnloadBundle(bool allasset = false)
		{
			if (null == mPreLoad)
			{
				UELogMan.LogError(" unload bundle error no bundle exist: " + BundleName);
				return true;
			}
			if (IsNotUnLoadPackage())
			{
				return false;
			}
			if (mQuoteState == BUNDLE_QUOTE_STATE.FREE)
			{
				mQuoteState = BUNDLE_QUOTE_STATE.NONE;
				mPreLoad.Unload(allasset);
				mPreLoad = null;
				return true;
			}
			return false;
		}

		internal void Release(bool all = true)
		{
			mAssetReference.Clear();
			LstCallBack.Clear();
			Request = null;
			mQuoteState = BUNDLE_QUOTE_STATE.NONE;
			if (IsNotUnLoadPackage())
			{
				return;
			}
			if (null != mPreLoad)
			{
				mPreLoad.Unload(all);
				mPreLoad = null;
			}
		}

		public void AddAssetDic(Dictionary<string, UEBundle> dic)
		{
			List<string>.Enumerator enumerator = SetFile.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!dic.ContainsKey(enumerator.Current))
				{
					dic.Add(enumerator.Current, this);
				}
				else
				{
					UELogMan.LogError("bundle add asset dic error: is in dic of " + enumerator.Current + " bundlename:" + BundleName);
				}
			}
		}

		public bool LoadText(UETextFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			SetFile.Clear();
			BundleName = fs.Reader.ReadLine();
			Size = int.Parse(fs.Reader.ReadLine());
			MD5 = fs.Reader.ReadLine();
			if (version > 3)
			{
				Priority = (UNBUNDLE_PRIORITY)Enum.Parse(typeof(UNBUNDLE_PRIORITY), fs.Reader.ReadLine());
			}
			if (version > 4)
			{
				StayType = (ASSET_STAY_TYPE)Enum.Parse(typeof(ASSET_STAY_TYPE), fs.Reader.ReadLine());
			}
			if (version > 5)
			{
				BundleState = (BUNDLE_STATE)Enum.Parse(typeof(BUNDLE_STATE), fs.Reader.ReadLine());
			}
			int num = int.Parse(fs.Reader.ReadLine());
			for (int i = 0; i < num; i++)
			{
				SetFile.Add(fs.Reader.ReadLine());
			}
			return true;
		}

		public bool SaveText(UETextFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			fs.Writer.WriteLine(BundleName);
			fs.Writer.WriteLine(Size);
			fs.Writer.WriteLine(MD5);
			fs.Writer.WriteLine(Priority);
			fs.Writer.WriteLine(StayType);
			fs.Writer.WriteLine(BundleState);
			int count = SetFile.Count;
			fs.Writer.WriteLine(count);
			List<string>.Enumerator enumerator = SetFile.GetEnumerator();
			while (enumerator.MoveNext())
			{
				fs.Writer.WriteLine(enumerator.Current);
			}
			return true;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			SetFile.Clear();
			mAssetNameSet.Clear();
			try
			{
				BundleName = EditSLBinary.LoadString(fs);
				Size = fs.Reader.ReadInt32();
				MD5 = EditSLBinary.LoadString(fs);
				if (version > 3)
				{
					Priority = (UNBUNDLE_PRIORITY)fs.Reader.ReadInt32();
				}
				StayType = (ASSET_STAY_TYPE)fs.Reader.ReadInt32();
				if (version > 5)
				{
					BundleState = (BUNDLE_STATE)fs.Reader.ReadInt32();
				}
				int num = fs.Reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					string text = EditSLBinary.LoadString(fs);
					string path = string.Empty;
					if (text.Contains("Assets&Resources&"))
					{
						path = text.Replace("Assets&Resources&", string.Empty);
					}
					else if (text.Contains("Assets&BundleResources&"))
					{
						path = text.Replace("Assets&BundleResources&", string.Empty);
					}
					path = Path.GetFileNameWithoutExtension(path);
					text = UEEngineFileUtil.GetPathByName(text);
					if (text.EndsWith(".unity"))
					{
						path = UEEngineFileUtil.GetPathByName(path);
						path = Path.GetFileNameWithoutExtension(path);
					}
					if (string.IsNullOrEmpty(path))
					{
						path = Path.GetFileNameWithoutExtension(text);
					}
					mAssetNameSet.Add(text);
					SetFile.Add(path);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogErrorInEitorPack("load bundle error: " + BundleName + " version: " + version);
				UELogMan.LogException(ex);
				return false;
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, BundleName);
			fs.Writer.Write(Size);
			EditSLBinary.SaveString(fs, MD5);
			fs.Writer.Write((int)Priority);
			fs.Writer.Write((int)StayType);
			fs.Writer.Write((int)BundleState);
			int count = (mAssetNameSet != null && mAssetNameSet.Count > 0) ? mAssetNameSet.Count : SetFile.Count;
			fs.Writer.Write(count);
			if (mAssetNameSet != null && mAssetNameSet.Count > 0)
			{
				for (int i = 0; i < mAssetNameSet.Count; i++)
				{
					EditSLBinary.SaveString(fs, mAssetNameSet[i].Replace('/', '&'));
				}
			}
			else
			{
				for (int i = 0; i < SetFile.Count; i++)
				{
					string s = SetFile[i].Replace('/', '&');
					string full = s.Contains("Assets&Resources&") ? s : ("Assets&Resources&" + s);
					EditSLBinary.SaveString(fs, full);
				}
			}
			return true;
		}

		public bool Equal(UEBundle bundle)
		{
			if (!UEEngineFileUtil.StringEqualsIgnoreCase(BundleName, bundle.BundleName))
			{
				return false;
			}
			if (Priority != bundle.Priority)
			{
				return false;
			}
			if (StayType != bundle.StayType)
			{
				return false;
			}
			if (BundleState != bundle.BundleState)
			{
				return false;
			}
			if (SetFile.Count != bundle.SetFile.Count)
			{
				return false;
			}
			List<string>.Enumerator enumerator = SetFile.GetEnumerator();
			List<string>.Enumerator enumerator2 = bundle.SetFile.GetEnumerator();
			while (enumerator.MoveNext() && enumerator2.MoveNext())
			{
				if (!UEEngineFileUtil.StringEqualsIgnoreCase(enumerator.Current, enumerator2.Current))
				{
					return false;
				}
			}
			return true;
		}

		public static int SortByTime(UEBundle leftbundle, UEBundle rightbundle)
		{
			if (leftbundle == null || rightbundle == null)
			{
				return 0;
			}
			if (leftbundle.FreeTime < rightbundle.FreeTime)
			{
				return -1;
			}
			if (leftbundle.FreeTime == rightbundle.FreeTime)
			{
				return 0;
			}
			return 1;
		}
	}
}
