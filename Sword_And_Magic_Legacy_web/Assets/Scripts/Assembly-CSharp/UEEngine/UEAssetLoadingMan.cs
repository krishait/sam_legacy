using System;
using System.Collections.Generic;
using UEPlatform;

namespace UEEngine
{
	public class UEAssetLoadingMan
	{
		private List<UEAssetLoading> mLstWaiting = new List<UEAssetLoading>();

		private List<UEAssetLoading> mLstLoading = new List<UEAssetLoading>();

		private bool mSortDirty;

		internal int MaxLoadingNum { get; set; }

		public UEAssetLoadingMan()
		{
			MaxLoadingNum = 3;
			if (Platform.MaxAssetLoadCount > 0)
			{
				MaxLoadingNum = Platform.MaxAssetLoadCount;
			}
		}

		internal void Release()
		{
			for (int i = 0; i < mLstWaiting.Count; i++)
			{
				mLstWaiting[i].DecBundleReference();
				mLstWaiting[i].Release();
			}
			mLstWaiting.Clear();
			for (int j = 0; j < mLstLoading.Count; j++)
			{
				mLstLoading[j].Release();
			}
			mLstLoading.Clear();
		}

		internal int GetDownLoadingCount()
		{
			return mLstLoading.Count;
		}

		internal int GetWaitingCount()
		{
			return mLstWaiting.Count;
		}

		internal UEAssetLoading GetLoadAsset(string assetname)
		{
			UEAssetLoading uEAssetLoading = GetLoading(assetname);
			if (uEAssetLoading == null)
			{
				uEAssetLoading = GetWaiting(assetname);
			}
			return uEAssetLoading;
		}

		internal UEAssetLoading GetLoading(string assetname)
		{
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				if (mLstLoading[i].IsLoading(assetname))
				{
					return mLstLoading[i];
				}
			}
			return null;
		}

		internal UEAssetLoading GetWaiting(string assetname)
		{
			for (int i = 0; i < mLstWaiting.Count; i++)
			{
				if (mLstWaiting[i].IsLoading(assetname))
				{
					return mLstWaiting[i];
				}
			}
			return null;
		}

		internal UEAssetLoading GetDownLoadingByIndex(int index)
		{
			if (index < 0 || index >= mLstLoading.Count)
			{
				return null;
			}
			return mLstLoading[index];
		}

		internal UEAssetLoading GetWaitForLoaderByIndex(int index)
		{
			if (index < 0 || index >= mLstWaiting.Count)
			{
				return null;
			}
			return mLstWaiting[index];
		}

		internal bool ReleaseAssetCallback(string assetname, Action<string, object> func)
		{
			UEAssetLoading waiting = GetWaiting(assetname);
			if (waiting != null)
			{
				if (waiting.ReleaseCallBack(func))
				{
					waiting.DecBundleReference();
				}
				return true;
			}
			waiting = GetLoading(assetname);
			if (waiting != null)
			{
				waiting.ReleaseCallBack(func);
				return true;
			}
			return false;
		}

		internal bool LoadAsset(UEAssetLoadParam param)
		{
			UEAssetLoading waiting = GetWaiting(param.Name);
			if (waiting != null)
			{
				waiting.ResetParamInfo(param);
				return false;
			}
			waiting = GetLoading(param.Name);
			if (waiting != null)
			{
				waiting.ResetCallBackAndStayType(param.CallAction, param.StayType);
				return false;
			}
			UEAssetLoading uEAssetLoading = new UEAssetLoading(param);
			uEAssetLoading.State = LoadState.Wait;
			mLstWaiting.Add(uEAssetLoading);
			mSortDirty = true;
			return true;
		}

		internal void Update()
		{
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				UEAssetLoading uEAssetLoading = mLstLoading[i];
				uEAssetLoading.Update();
				if (uEAssetLoading.CanDestroy())
				{
					mLstLoading.RemoveAt(i);
					uEAssetLoading.Release();
					break;
				}
			}
			int num = MaxLoadingNum - mLstLoading.Count;
			if (num <= 0 || UEEngineRoot.ResMgrImp.DLCMan.CompressedAssetMan.HasUnloadBundle())
			{
				return;
			}
			SortLoader();
			int num2 = 0;
			while (num2 < mLstWaiting.Count && num > 0)
			{
				UEAssetLoading uEAssetLoading2 = mLstWaiting[num2];
				if (uEAssetLoading2.Param.Bundle.Request == null)
				{
					mLstWaiting.RemoveAt(num2);
					mLstLoading.Add(uEAssetLoading2);
					uEAssetLoading2.BeginLoad();
					uEAssetLoading2.Update();
					uEAssetLoading2.DecBundleReference();
				}
				else
				{
					num2++;
				}
				num = MaxLoadingNum - mLstLoading.Count;
			}
		}

		private void BeginLoad()
		{
			if (mLstWaiting.Count != 0)
			{
				for (int i = 0; i < mLstWaiting.Count; i++)
				{
					UEAssetLoading uEAssetLoading = mLstWaiting[i];
					mLstLoading.Add(uEAssetLoading);
					uEAssetLoading.BeginLoad();
					uEAssetLoading.Update();
				}
				mLstWaiting.Clear();
			}
		}

		private void SortLoader()
		{
			if (mSortDirty)
			{
				mSortDirty = false;
				if (mLstWaiting.Count >= 2)
				{
					mLstWaiting.Sort(SortLoaderByPriority);
				}
			}
		}

		// Higher priority first. Must give 0 for equal items: the old version returned -1 even for an item
		// compared with itself, which makes List.Sort run past the end of the list (null item ->
		// NullReferenceException / "Failed to compare two elements in the array").
		private int SortLoaderByPriority(UEAssetLoading l, UEAssetLoading r)
		{
			if (l == r)
			{
				return 0;
			}
			bool lNull = l == null;
			bool rNull = r == null;
			if (lNull || rNull)
			{
				return (lNull == rNull) ? 0 : (lNull ? 1 : -1);
			}
			if (r.Param.Priority == l.Param.Priority)
			{
				return 0;
			}
			return (r.Param.Priority < l.Param.Priority) ? (-1) : 1;
		}

		public bool HasAssetsLoading()
		{
			return mLstLoading.Count > 0;
		}
	}
}
