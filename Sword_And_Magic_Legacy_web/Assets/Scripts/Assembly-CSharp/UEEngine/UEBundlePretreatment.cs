using System;
using System.Collections.Generic;
using UEPlatform;
using UnityEngine;

namespace UEEngine
{
	public class UEBundlePretreatment
	{
		private UEDLCMan mParent;

		private Dictionary<string, UEBundle> mDicBundle = new Dictionary<string, UEBundle>();

		private Dictionary<string, UEBundle> mDicDepBundle = new Dictionary<string, UEBundle>();

		private const string PNGEND = "_Png";

		private List<string> mLoadNameListForJiaYuan = new List<string>();

		private Dictionary<string, AnimationClip> mAnimDicForJiaYuan = new Dictionary<string, AnimationClip>();

		public BUNDLE_PRETREATMENT_STATE State { get; set; }

		public UEBundlePretreatment(UEDLCMan parent)
		{
			mParent = parent;
			State = BUNDLE_PRETREATMENT_STATE.NONE;
		}

		internal bool IsError()
		{
			return State == BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
		}

		internal bool IsFinished()
		{
			return State == BUNDLE_PRETREATMENT_STATE.FINISHED;
		}

		public void Release()
		{
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Value.IsNotUnLoadPackage())
				{
					enumerator.Current.Value.Release(false);
				}
			}
			mDicBundle.Clear();
			enumerator = mDicDepBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Value.IsNotUnLoadPackage())
				{
					enumerator.Current.Value.Release(false);
				}
			}
			mDicDepBundle.Clear();
		}

		public void BeginPretreatment()
		{
			Release();
			RESOURCE_LOADING_LEVEL loadingLevel = UEEngineRoot.ResMgrImp.LoadingLevel;
			State = BUNDLE_PRETREATMENT_STATE.NONE;
			for (int i = 0; i < mParent.BundleMap.GetCount(); i++)
			{
				UEBundle bundleByIndex = mParent.BundleMap.GetBundleByIndex(i);
				if (!bundleByIndex.NeedLoadInInit(loadingLevel))
				{
					continue;
				}
				if (bundleByIndex.IsDependentPackage())
				{
					if (!mDicDepBundle.ContainsKey(bundleByIndex.BundleName))
					{
						mDicDepBundle.Add(bundleByIndex.BundleName, bundleByIndex);
					}
				}
				else if (!mDicBundle.ContainsKey(bundleByIndex.BundleName))
				{
					mDicBundle.Add(bundleByIndex.BundleName, bundleByIndex);
				}
			}
			if (mDicBundle.Count == 0 && mDicDepBundle.Count == 0)
			{
				State = BUNDLE_PRETREATMENT_STATE.FINISHED;
				mParent.InitBundleCount = 0;
				return;
			}
			if (mDicDepBundle.Count == 0)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_DEPDENT_BUNDLE;
				LoadNoDepBundle();
				return;
			}
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("pretreatment BeginloadDepBundle: " + Time.realtimeSinceStartup + " count: " + mDicDepBundle.Count);
			}
			State = BUNDLE_PRETREATMENT_STATE.LOADING_BUNDLE;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicDepBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				LoadBundle(enumerator.Current.Value, OnLoadDepBundle);
			}
		}

		private bool LoadBundle(UEBundle bundle, Action<string, UEBundleLoading> callback)
		{
			if (bundle == null)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
				return false;
			}
			if (bundle.IsLoaded)
			{
				return true;
			}
			UEBundleLoadParam param = new UEBundleLoadParam
			{
				Name = bundle.BundleName,
				CallAction = callback
			};
			UEEngineRoot.ResMgrImp.LoadingMan.AddLoader(param);
			return true;
		}

		private void OnLoadDepBundle(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundleInDepDic = GetLoadingBundleInDepDic(name);
			if (loadingBundleInDepDic == null)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
				UELogMan.LogError("Pretreatment load depdent bundle error: cant find uebundle in game! " + name);
				return;
			}
			if (!loadingBundleInDepDic.IsLoaded)
			{
				if (loading == null || !loading.IsDone)
				{
					State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
					UELogMan.LogError("Pretreatment load depdent bundle error: www is null! " + name);
					return;
				}
				try
				{
					if (!loadingBundleInDepDic.SetAssetBundle(loading.GetAssetBundle()))
					{
						State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
						return;
					}
					mParent.CompressedAssetMan.AddLoadedBundle(loadingBundleInDepDic);
				}
				catch (Exception ex)
				{
					State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
					UELogMan.LogError("Pretreatment load depdent bundle error: bundle may not match C#! " + name);
					UELogMan.LogException(ex);
				}
			}
			if (IsALLDepBundleLoaded())
			{
				LoadDepdentAssets();
				LoadNoDepBundle();
			}
		}

		private void LoadNoDepBundle()
		{
			if (mDicBundle.Count == 0)
			{
				Release();
				State = BUNDLE_PRETREATMENT_STATE.FINISHED;
				mParent.InitBundleCount = 0;
				return;
			}
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("pretreatment BeginLoadNoDepBundle: " + Time.realtimeSinceStartup + " count: " + mDicBundle.Count);
			}
			State = BUNDLE_PRETREATMENT_STATE.LOADING_BUNDLE;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				LoadBundle(enumerator.Current.Value, OnLoadInitBundle);
			}
		}

		private void OnLoadInitBundle(string name, UEBundleLoading loading)
		{
			UEBundle loadingBundle = GetLoadingBundle(name);
			if (loadingBundle == null)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
				UELogMan.LogError("load bundle error: cant find uebundle in game! " + name);
				return;
			}
			if (loading == null || !loading.IsDone)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
				UELogMan.LogError("load bundle error: www is null! " + name);
				return;
			}
			try
			{
				if (!loadingBundle.SetAssetBundle(loading.GetAssetBundle()))
				{
					State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
					UELogMan.LogError("Pretreatment load depdent bundle error: bundle may not match C#! " + name);
					return;
				}
			}
			catch (Exception ex)
			{
				State = BUNDLE_PRETREATMENT_STATE.LOADING_FAILED;
				UELogMan.LogError("Pretreatment load depdent bundle error: bundle may not match C#! " + name);
				UELogMan.LogException(ex);
			}
			if (AllBundleLoaded())
			{
				if (Platform.ShowLoadDebugLog)
				{
					UELogMan.LogMsg("pretreatment AfterLoadNoDepBundle: " + Time.realtimeSinceStartup + " count: " + mDicBundle.Count);
				}
				LoadAllAssets();
			}
		}

		private void LoadDepdentAssets()
		{
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicDepBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.BundleState == BUNDLE_STATE.NOT_UNLOAD_AND_LOADASSET_DEPENDENT_PACKAGE)
				{
					SaveAsset(enumerator.Current.Value);
				}
			}
		}

		private void LoadAllAssets()
		{
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("Pretreatment BeginLoadAllAssets: " + Time.realtimeSinceStartup + " count: " + mDicBundle.Count);
			}
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.BundleState == BUNDLE_STATE.NO_DEPENDENT_PACKAGE || enumerator.Current.Value.BundleState == BUNDLE_STATE.UI_ATLAS_NO_DEPENDENT_PACKAGE)
				{
					SaveAsset(enumerator.Current.Value);
				}
			}
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("Pretreatment AfterLoadAllAssets: " + Time.realtimeSinceStartup + " count: " + mDicBundle.Count);
			}
			Release();
			State = BUNDLE_PRETREATMENT_STATE.FINISHED;
			mParent.InitBundleCount = 0;
		}

		public void PreLoadJiaYuanAnim()
		{
			for (int i = 0; i < mLoadNameListForJiaYuan.Count; i++)
			{
				UEEngineRoot.ResMgr.GetAsset(mLoadNameListForJiaYuan[i], OnLoadAnimResForJiaYuan, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.USE_LIFE, LOAD_ASYNC.SYNC);
			}
		}

		private void OnLoadAnimResForJiaYuan(string name, object obj)
		{
			if (!mAnimDicForJiaYuan.ContainsKey(name))
			{
				mAnimDicForJiaYuan.Add(name, obj as AnimationClip);
			}
		}

		public void ReleaseJiaYuanAnim()
		{
			Dictionary<string, AnimationClip>.Enumerator enumerator = mAnimDicForJiaYuan.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEEngineRoot.ResMgr.ReleaseAsset(enumerator.Current.Key);
			}
			mAnimDicForJiaYuan.Clear();
		}

		private void SaveAsset(UEBundle bundle)
		{
			if (bundle == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (bundle.BundleState == BUNDLE_STATE.UI_ATLAS_NO_DEPENDENT_PACKAGE)
			{
				ProcessUIAtlasByLanguage(bundle);
			}
			else
			{
				List<string>.Enumerator enumerator = bundle.SetFile.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (mParent.HasAssetInLoadedDic(enumerator.Current))
					{
						continue;
					}
					if (enumerator.Current.Contains("JiaYuan_"))
					{
						if (!mLoadNameListForJiaYuan.Contains(enumerator.Current))
						{
							mLoadNameListForJiaYuan.Add(enumerator.Current);
						}
						continue;
					}
					UnityEngine.Object obj = bundle.LoadAsset(enumerator.Current);
					if (null != obj)
					{
						UEAsset uEAsset = mParent.CompressedAssetMan.AddAsset(enumerator.Current, obj);
						uEAsset.SetStayType(bundle.StayType);
					}
				}
			}
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("SaveAsset : " + bundle.BundleName + " time: " + (Time.realtimeSinceStartup - realtimeSinceStartup) + " count: " + bundle.SetFile.Count);
			}
		}

		private bool ProcessUIAtlasByLanguage(UEBundle bundle)
		{
			if (bundle == null || bundle.BundleState != BUNDLE_STATE.UI_ATLAS_NO_DEPENDENT_PACKAGE)
			{
				return true;
			}
			string uIAtlasPathNameByLanguage = bundle.GetUIAtlasPathNameByLanguage();
			if (string.IsNullOrEmpty(uIAtlasPathNameByLanguage))
			{
				return false;
			}
			if (mParent.HasAssetInLoadedDic(uIAtlasPathNameByLanguage))
			{
				return true;
			}
			GameObject gameObject = bundle.LoadAsset(uIAtlasPathNameByLanguage) as GameObject;
			if (null == gameObject)
			{
				return false;
			}
			UEAsset uEAsset = mParent.CompressedAssetMan.AddAsset(uIAtlasPathNameByLanguage, gameObject);
			uEAsset.SetStayType(bundle.StayType);
			return true;
		}

		private bool IsALLDepBundleLoaded()
		{
			bool flag = true;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicDepBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				flag &= enumerator.Current.Value.IsLoaded;
			}
			return flag;
		}

		private bool AllBundleLoaded()
		{
			bool flag = true;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				flag &= enumerator.Current.Value.IsLoaded;
			}
			return flag;
		}

		private UEBundle GetLoadingBundleInDepDic(string bundlename)
		{
			UEBundle value;
			mDicDepBundle.TryGetValue(bundlename, out value);
			return value;
		}

		private UEBundle GetLoadingBundle(string bundlename)
		{
			UEBundle value;
			mDicBundle.TryGetValue(bundlename, out value);
			return value;
		}

		public void GetProgress(out int loaded, out int total, out float progress01)
		{
			loaded = 0;
			total = mDicDepBundle.Count + mDicBundle.Count;
			if (State == BUNDLE_PRETREATMENT_STATE.FINISHED)
			{
				loaded = total;
				progress01 = 1f;
				return;
			}
			if (total <= 0)
			{
				progress01 = 0f;
				return;
			}
			float sum = 0f;
			Dictionary<string, UEBundle>.Enumerator enumerator = mDicDepBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEBundle bundle = enumerator.Current.Value;
				if (bundle != null && bundle.IsLoaded)
				{
					loaded++;
					sum += 1f;
				}
				else if (bundle != null && UEEngineRoot.ResMgrImp != null && UEEngineRoot.ResMgrImp.LoadingMan != null)
				{
					UEBundleLoading loading = UEEngineRoot.ResMgrImp.LoadingMan.GetLoading(bundle.BundleName);
					if (loading != null)
					{
						sum += Mathf.Clamp01(loading.Progress);
					}
				}
			}
			enumerator = mDicBundle.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEBundle bundle = enumerator.Current.Value;
				if (bundle != null && bundle.IsLoaded)
				{
					loaded++;
					sum += 1f;
				}
				else if (bundle != null && UEEngineRoot.ResMgrImp != null && UEEngineRoot.ResMgrImp.LoadingMan != null)
				{
					UEBundleLoading loading = UEEngineRoot.ResMgrImp.LoadingMan.GetLoading(bundle.BundleName);
					if (loading != null)
					{
						sum += Mathf.Clamp01(loading.Progress);
					}
				}
			}
			progress01 = Mathf.Clamp01(sum / (float)total);
		}
	}
}
