using System.Collections.Generic;

namespace UEEngine
{
	public class UEMaterialMan
	{
		protected Dictionary<UEMaterialType, UEMaterialChannel> mMaterialChannelMap = new Dictionary<UEMaterialType, UEMaterialChannel>();

		protected UEEntity mParent;

		protected UEMaterial mCurActiveAct;

		protected bool mMaterialChanged;

		public bool MaterialChanged
		{
			get
			{
				return mMaterialChanged;
			}
			set
			{
				mMaterialChanged = value;
			}
		}

		public UEMaterialMan(UEEntity actor)
		{
			mParent = actor;
		}

		public bool CanSetMaterial(UEMaterialType type, bool restart)
		{
			if (restart)
			{
				return true;
			}
			UEMaterialChannel value = null;
			if (mMaterialChannelMap.TryGetValue(type, out value) && value.IsMatPlaying())
			{
				return false;
			}
			return true;
		}

		public bool SetMaterial(MaterialParam param)
		{
			if (param == null)
			{
				return false;
			}
			UEMaterialChannel value = null;
			if (!mMaterialChannelMap.TryGetValue(param.MatType, out value))
			{
				value = new UEMaterialChannel(param.MatType, this);
				mMaterialChannelMap.Add(param.MatType, value);
			}
			if (!param.ReStart && value.IsMatPlaying())
			{
				return false;
			}
			param.CanPlay = false;
			UEMaterial uEMaterial = UEMaterial.CreateMat(param.MatType);
			if (uEMaterial == null)
			{
				return false;
			}
			return value.PlayMat(uEMaterial, param);
		}

		public bool SetMat(MaterialParam param)
		{
			if (param == null)
			{
				return false;
			}
			UEMaterialChannel uEMaterialChannel = null;
			uEMaterialChannel = new UEMaterialChannel(param.MatType, this);
			if (!param.ReStart && uEMaterialChannel.IsMatPlaying())
			{
				return false;
			}
			param.CanPlay = false;
			UEMaterial uEMaterial = UEMaterial.CreateMat(param.MatType);
			if (uEMaterial == null)
			{
				return false;
			}
			uEMaterialChannel.OnDestroy();
			uEMaterialChannel.ActiveMat = uEMaterial;
			uEMaterialChannel.ActiveMat.Begin(param);
			uEMaterialChannel.ActiveMat.Play();
			return true;
		}

		public void ResetAllMaterial()
		{
			Dictionary<UEMaterialType, UEMaterialChannel>.Enumerator enumerator = mMaterialChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.IsMatPlaying())
				{
					enumerator.Current.Value.ResetMat();
				}
			}
		}

		public UEMaterial GetMaterial(UEMaterialType type)
		{
			UEMaterialChannel value = null;
			if (!mMaterialChannelMap.TryGetValue(type, out value))
			{
				return null;
			}
			return mMaterialChannelMap[type].ActiveMat;
		}

		public void StopMaterial(UEMaterialType type)
		{
			if (mMaterialChannelMap.ContainsKey(type))
			{
				mMaterialChannelMap[type].StopMat();
				mMaterialChannelMap[type].Update();
			}
		}

		public bool IsInMaterialActive()
		{
			return GetCurActiveChannelMat() != null;
		}

		internal void StopAllMaterial()
		{
			Dictionary<UEMaterialType, UEMaterialChannel>.Enumerator enumerator = mMaterialChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.StopMat();
				enumerator.Current.Value.Update();
			}
		}

		internal void Update()
		{
			UpdateActionChannels();
			if (mMaterialChanged)
			{
				OnActionChanged();
				mMaterialChanged = false;
			}
		}

		internal void OnActionChanged()
		{
			UEMaterial curActiveChannelMat = GetCurActiveChannelMat();
			if (curActiveChannelMat == mCurActiveAct)
			{
				return;
			}
			if (mCurActiveAct == null || !mCurActiveAct.Enable)
			{
				if (curActiveChannelMat != null)
				{
					curActiveChannelMat.Play();
				}
			}
			else if (curActiveChannelMat == null)
			{
				mCurActiveAct.Enable = false;
			}
			else if (mCurActiveAct.MaterialType <= curActiveChannelMat.MaterialType)
			{
				if (mCurActiveAct.Enable)
				{
					mCurActiveAct.Pause();
				}
				curActiveChannelMat.Play();
			}
			mCurActiveAct = curActiveChannelMat;
		}

		private UEMaterial GetCurActiveChannelMat()
		{
			UEMaterial uEMaterial = null;
			Dictionary<UEMaterialType, UEMaterialChannel>.Enumerator enumerator = mMaterialChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEMaterial uEMaterial2 = ((enumerator.Current.Value == null) ? null : enumerator.Current.Value.ActiveMat);
				if (uEMaterial2 != null)
				{
					if (uEMaterial == null)
					{
						uEMaterial = uEMaterial2;
					}
					else if (enumerator.Current.Value.Type > uEMaterial.MaterialType)
					{
						uEMaterial = uEMaterial2;
					}
				}
			}
			return uEMaterial;
		}

		internal void Destroy()
		{
			Dictionary<UEMaterialType, UEMaterialChannel>.Enumerator enumerator = mMaterialChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					enumerator.Current.Value.OnDestroy();
				}
			}
			mMaterialChannelMap.Clear();
		}

		private void UpdateActionChannels()
		{
			Dictionary<UEMaterialType, UEMaterialChannel>.Enumerator enumerator = mMaterialChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Update();
			}
		}
	}
}
