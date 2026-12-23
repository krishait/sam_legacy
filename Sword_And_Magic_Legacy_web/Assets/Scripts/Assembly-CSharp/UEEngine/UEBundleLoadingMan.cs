using System.Collections.Generic;

namespace UEEngine
{
	public class UEBundleLoadingMan
	{
		private List<UEBundleLoading> mLstWaiting = new List<UEBundleLoading>();

		private List<UEBundleLoading> mLstLoading = new List<UEBundleLoading>();

		private bool mSortDirty;

		internal int MaxLoadingNum { get; set; }

		public UEBundleLoadingMan()
		{
			MaxLoadingNum = 3;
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

		internal UEBundleLoading GetLoadingInMan(string bundlename)
		{
			UEBundleLoading waiting = GetWaiting(bundlename);
			if (waiting != null)
			{
				return waiting;
			}
			return GetLoading(bundlename);
		}

		internal UEBundleLoading GetLoading(string name)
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

		internal UEBundleLoading GetWaiting(string name)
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

		internal UEBundleLoading GetDownLoadingByIndex(int index)
		{
			if (index < 0 || index >= mLstLoading.Count)
			{
				return null;
			}
			return mLstLoading[index];
		}

		internal UEBundleLoading GetWaitForLoaderByIndex(int index)
		{
			if (index < 0 || index >= mLstWaiting.Count)
			{
				return null;
			}
			return mLstWaiting[index];
		}

		internal bool AddLoader(UEBundleLoadParam param)
		{
			UEBundleLoading waiting = GetWaiting(param.Name);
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
			UEBundleLoading uEBundleLoading = new UEBundleLoading(param);
			uEBundleLoading.State = LoadState.Wait;
			mLstWaiting.Add(uEBundleLoading);
			mSortDirty = true;
			return true;
		}

		internal void Update()
		{
			for (int i = 0; i < mLstLoading.Count; i++)
			{
				UEBundleLoading uEBundleLoading = mLstLoading[i];
				uEBundleLoading.Update();
				if (uEBundleLoading.CanDestroy())
				{
					mLstLoading.RemoveAt(i);
					uEBundleLoading.Release();
					break;
				}
			}
			if (mLstLoading.Count < MaxLoadingNum && mLstWaiting.Count > 0)
			{
				SortLoader();
				UEBundleLoading uEBundleLoading2 = mLstWaiting[0];
				mLstWaiting.RemoveAt(0);
				mLstLoading.Add(uEBundleLoading2);
				uEBundleLoading2.BeginLoad();
				uEBundleLoading2.Update();
			}
		}

		private void SortLoader()
		{
			if (mSortDirty)
			{
				mSortDirty = false;
				if (mLstWaiting.Count >= 2)
				{
					// Claude: stable insertion sort, highest priority first, equal priorities keep their order.
					// The old List.Sort comparator returned -1 for equal items (even an item compared with itself),
					// which is invalid for List.Sort and threw NullReferenceException / "Failed to compare two elements".
					for (int i = 1; i < mLstWaiting.Count; i++)
					{
						UEBundleLoading item = mLstWaiting[i];
						int j = i - 1;
						while (j >= 0 && mLstWaiting[j].Param.Priority < item.Param.Priority)
						{
							mLstWaiting[j + 1] = mLstWaiting[j];
							j--;
						}
						mLstWaiting[j + 1] = item;
					}
				}
			}
		}
	}
}
