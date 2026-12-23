using System.Collections.Generic;
using UEPlatform;

namespace UEEngine
{
	public class UEDownLoadingMan
	{
		private List<UEDownLoading> mLstWaiting = new List<UEDownLoading>();

		private List<UEDownLoading> mLstLoading = new List<UEDownLoading>();

		private bool mSortDirty;

		internal int MaxLoadingNum { get; set; }

		public UEDownLoadingMan()
		{
			MaxLoadingNum = 3;
			if (Platform.MaxBundleLoadCount > 0)
			{
				MaxLoadingNum = Platform.MaxBundleLoadCount;
			}
		}

		internal void Release()
		{
			mLstWaiting.Clear();
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				mLstLoading[i].Release();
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

		internal bool ReleaseDownLoading(string bundlename)
		{
			UEDownLoading waiting = GetWaiting(bundlename);
			if (waiting != null)
			{
				waiting.Release();
				return true;
			}
			waiting = GetLoading(bundlename);
			if (waiting != null)
			{
				waiting.Release();
				return true;
			}
			return false;
		}

		internal UEDownLoading GetLoadingInMan(string bundlename)
		{
			UEDownLoading waiting = GetWaiting(bundlename);
			if (waiting != null)
			{
				return waiting;
			}
			return GetLoading(bundlename);
		}

		internal UEDownLoading GetLoading(string name)
		{
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				if (mLstLoading[i].IsLoading(name))
				{
					return mLstLoading[i];
				}
			}
			return null;
		}

		internal UEDownLoading GetWaiting(string name)
		{
			for (int i = 0; i < mLstWaiting.Count; i++)
			{
				if (mLstWaiting[i].IsLoading(name))
				{
					return mLstWaiting[i];
				}
			}
			return null;
		}

		internal UEDownLoading GetDownLoadingByIndex(int index)
		{
			if (index < 0 || index >= mLstLoading.Count)
			{
				return null;
			}
			return mLstLoading[index];
		}

		internal UEDownLoading GetWaitForLoaderByIndex(int index)
		{
			if (index < 0 || index >= mLstWaiting.Count)
			{
				return null;
			}
			return mLstWaiting[index];
		}

		internal bool AddLoader(UELoadParam param)
		{
			UEDownLoading waiting = GetWaiting(param.Name);
			if (waiting != null)
			{
				if (waiting.Param.Priority < param.Priority)
				{
					waiting.Param = param;
					mSortDirty = true;
				}
				return false;
			}
			waiting = GetLoading(param.Name);
			if (waiting != null)
			{
				return false;
			}
			UEDownLoading uEDownLoading = new UEDownLoading(param);
			uEDownLoading.State = LoadState.Wait;
			mLstWaiting.Add(uEDownLoading);
			mSortDirty = true;
			return true;
		}

		internal void Update()
		{
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				UEDownLoading uEDownLoading = mLstLoading[i];
				uEDownLoading.Update();
				if (uEDownLoading.CanDestroy())
				{
					mLstLoading.RemoveAt(i);
					uEDownLoading.Release();
					break;
				}
			}
			if (UEEngineRoot.ResMgr.CanLoadBundleByCount(MaxLoadingNum) && mLstLoading.Count < MaxLoadingNum && mLstWaiting.Count > 0)
			{
				SortLoader();
				UEDownLoading uEDownLoading2 = mLstWaiting[0];
				mLstWaiting.RemoveAt(0);
				mLstLoading.Add(uEDownLoading2);
				uEDownLoading2.BeginLoad();
				uEDownLoading2.Update();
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

		private int SortLoaderByPriority(UEDownLoading l, UEDownLoading r)
		{
			if (r.Param.Priority <= l.Param.Priority)
			{
				return -1;
			}
			return 1;
		}
	}
}
