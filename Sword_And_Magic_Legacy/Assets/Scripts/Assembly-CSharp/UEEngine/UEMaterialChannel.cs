using System.Collections.Generic;

namespace UEEngine
{
	public class UEMaterialChannel
	{
		protected const int MaxQueuedNum = 3;

		protected UEMaterialType mType;

		protected UEMaterial mActiveMat;

		protected List<UEMaterial> mQueuedActs = new List<UEMaterial>();

		protected UEMaterialMan mParent;

		public UEMaterial ActiveMat
		{
			get
			{
				return mActiveMat;
			}
			set
			{
				mActiveMat = value;
			}
		}

		public List<UEMaterial> QueuedActs
		{
			get
			{
				return mQueuedActs;
			}
			set
			{
				mQueuedActs = value;
			}
		}

		public UEMaterialType Type
		{
			get
			{
				return mType;
			}
			set
			{
				mType = value;
			}
		}

		public UEMaterialChannel(UEMaterialType type, UEMaterialMan parent)
		{
			mType = type;
			mParent = parent;
		}

		public void OnDestroy()
		{
			if (mActiveMat != null)
			{
				mActiveMat.OnDestroy();
				mActiveMat = null;
			}
			RemoveQueuedMats();
		}

		public void ResetMat()
		{
			if (IsMatPlaying())
			{
				mActiveMat.ResetMaterial();
			}
		}

		public void StopMat()
		{
			if (mActiveMat != null)
			{
				mActiveMat.Enable = false;
			}
			RemoveQueuedMats();
		}

		public bool IsMatPlaying()
		{
			return mActiveMat != null && mActiveMat.Enable;
		}

		public bool PlayMat(UEMaterial mat, MaterialParam param)
		{
			if (mat == null || param == null)
			{
				return false;
			}
			if (mActiveMat != null && !param.ReStart)
			{
				return true;
			}
			OnDestroy();
			mActiveMat = mat;
			mActiveMat.Begin(param);
			mParent.OnActionChanged();
			return true;
		}

		public void RemoveQueuedMats()
		{
			for (int i = 0; i < mQueuedActs.Count; i++)
			{
				mQueuedActs[i].OnDestroy();
			}
			mQueuedActs.Clear();
		}

		public void Update()
		{
			if (mActiveMat != null)
			{
				mActiveMat.Update();
				if (!mActiveMat.Enable)
				{
					mActiveMat.OnDestroy();
					mActiveMat = null;
					mParent.OnActionChanged();
				}
			}
		}
	}
}
