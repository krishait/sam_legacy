namespace UEEngine
{
	public class UECachedItem
	{
		protected UEEffect mData;

		protected int mLastAccess;

		public string DataName { get; set; }

		public bool InUse { get; set; }

		public int LastAccess
		{
			get
			{
				return mLastAccess;
			}
			set
			{
				mLastAccess = value;
			}
		}

		public UEEffect Effect
		{
			get
			{
				return mData;
			}
		}

		public void ReleaseAccess()
		{
			LastAccess = 0;
		}

		public void SetData<T>(T data)
		{
			mData = data as UEEffect;
		}

		public UEEffect GetData()
		{
			if (mData == null)
			{
				return null;
			}
			mLastAccess++;
			return mData;
		}

		internal long GetUseMask()
		{
			if (mData == null)
			{
				return -1L;
			}
			return mData.UseMask;
		}

		internal long AddUseMask()
		{
			if (mData == null)
			{
				return -1L;
			}
			return mData.AddUseMask();
		}

		internal bool CanRelease()
		{
			if (mData == null)
			{
				return true;
			}
			if (InUse)
			{
				return false;
			}
			if (mData.StayType == ASSET_STAY_TYPE.GAME_LIFE)
			{
				return false;
			}
			return true;
		}

		internal bool IsGameStay()
		{
			if (mData == null)
			{
				return false;
			}
			return mData.StayType == ASSET_STAY_TYPE.GAME_LIFE;
		}

		public bool OnLeaveScene()
		{
			if (InUse)
			{
				return false;
			}
			if (mData != null && CanReleaseInLoading(mData.StayType))
			{
				ReleaseItem();
				return true;
			}
			return false;
		}

		internal void ReleaseItem()
		{
			if (mData != null)
			{
				InUse = false;
				ReleaseAccess();
				mData.Destroy();
				mData = null;
			}
		}

		private bool CanReleaseInLoading(ASSET_STAY_TYPE staytype)
		{
			if (staytype == ASSET_STAY_TYPE.GAME_LIFE)
			{
				return false;
			}
			return staytype <= ASSET_STAY_TYPE.SCENE_LIEF;
		}

		public static int SortByNum(UECachedItem left, UECachedItem right)
		{
			if (left.LastAccess < right.LastAccess)
			{
				return -1;
			}
			if (left.LastAccess == right.LastAccess)
			{
				return 0;
			}
			return 1;
		}
	}
}
