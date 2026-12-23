using UnityEngine;

namespace UEEngine
{
	public class UEEntityShakeComponent : UEEntityComponent
	{
		private UEShakeAlgorithm mShake;

		internal void BeginShake(uint time, Vector3 oneside, Vector3 weakvalue)
		{
			base.Enable = true;
			if (mShake == null)
			{
				if (null == base.Entity.GameObject)
				{
					base.Enable = false;
					return;
				}
				mShake = new UEShakeAlgorithm(base.Entity.GameObject);
			}
			mShake.BeginShake(time, oneside, weakvalue);
		}

		protected override void OnDisabled()
		{
			base.OnDisabled();
			if (mShake != null)
			{
				mShake.StopShake();
				mShake = null;
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (mShake != null)
			{
				mShake.OnDestroy();
			}
			mShake = null;
		}

		internal override void Update()
		{
			if (mShake != null && base.Enable)
			{
				mShake.Update();
				if (!mShake.Enable)
				{
					mEnable = false;
				}
			}
		}
	}
}
