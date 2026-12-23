using System.Collections.Generic;

namespace UEEngine
{
	public class UEAnimationData : UEModelCompData
	{
		protected List<UEModelAnimationData> mClipData = new List<UEModelAnimationData>();

		private List<string> mAnimBundleList = new List<string>();

		private List<string> mLoadNameList = new List<string>();

		private List<string> mCatchForDestroy = new List<string>();

		public List<UEModelAnimationData> ClipData
		{
			get
			{
				return mClipData;
			}
		}

		public UEAnimationData()
			: base(UEMODEL_TYPE.ANIMATION)
		{
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			mClipData.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEModelAnimationData uEModelAnimationData = new UEModelAnimationData(null);
				if (uEModelAnimationData.Load(fs, version))
				{
					mClipData.Add(uEModelAnimationData);
				}
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			int count = mClipData.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				mClipData[i].Save(fs);
			}
			return true;
		}

		public override bool Load()
		{
			ReleaseData();
			string empty = string.Empty;
			for (int i = 0; i < mClipData.Count; i++)
			{
				empty = mClipData[i].AnimName;
				string bundleName = UEEngineRoot.ResMgr.GetBundleName(empty);
				if (!string.IsNullOrEmpty(bundleName) || !UEEngineRoot.LoadFromBundle)
				{
					if (!mLoadNameList.Contains(empty))
					{
						mLoadNameList.Add(empty);
					}
					else
					{
						UELogMan.LogError("Load Anim of the same name: " + empty);
					}
				}
			}
			base.State = MODEL_PART_LOAD_STATE.LOADING_COMPONENT;
			if (mLoadNameList.Count == 0)
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
				SendOnLoaded();
			}
			else
			{
				LoadAllClips();
			}
			return true;
		}

		internal override void ReleaseData()
		{
			if (base.State == MODEL_PART_LOAD_STATE.LOADING_COMPONENT)
			{
				for (int i = 0; i < mLoadNameList.Count; i++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mLoadNameList[i], OnLoadAnimRes);
				}
			}
			if (base.State >= MODEL_PART_LOAD_STATE.LOADING_FAILED)
			{
				for (int j = 0; j < mLoadNameList.Count; j++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAsset(mLoadNameList[j]);
				}
			}
			base.State = MODEL_PART_LOAD_STATE.INIT;
		}

		protected void LoadAllClips()
		{
			mCatchForDestroy.Clear();
			for (int i = 0; i < mLoadNameList.Count; i++)
			{
				UEEngineRoot.ResMgr.GetAsset(mLoadNameList[i], OnLoadAnimRes, base.LoadPriority, base.StayType);
			}
		}

		private void OnLoadAnimRes(string name, object obj)
		{
			if (!mCatchForDestroy.Contains(name))
			{
				mCatchForDestroy.Add(name);
			}
			if (IsAllAnimFinished())
			{
				base.State = MODEL_PART_LOAD_STATE.LOADING_SUCCED;
				SendOnLoaded();
			}
		}

		private bool IsAllAnimFinished()
		{
			if (base.State != MODEL_PART_LOAD_STATE.LOADING_COMPONENT)
			{
				return false;
			}
			return mCatchForDestroy.Count == mLoadNameList.Count;
		}
	}
}
