namespace UEEngine
{
	public class UECameraShakeComponent : UECameraComponent
	{
		private UEShakeAlgorithm mShake;

		private UECameraShakeParam _LastParam;

		internal void BeginShake(UECameraShakeParam param)
		{
			if (SamClientSettings.NoCameraShake && param.Time > 0)
			{
				return;
			}
			base.Enable = true;
			if (mShake == null)
			{
				if (null == base.UECamera.Camera)
				{
					base.Enable = false;
					return;
				}
				mShake = new UEShakeAlgorithm(base.UECamera.Camera.gameObject);
			}
			_LastParam = param;
			mShake.BeginShake(param.Time, param.OneSize, param.WeakValue);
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
				mShake = null;
			}
		}

		internal override void Update()
		{
			if (mShake == null || !base.Enable)
			{
				return;
			}
			mShake.Update();
			if (!mShake.Enable)
			{
				if (_LastParam.Loop)
				{
					BeginShake(_LastParam);
				}
				else
				{
					mEnable = false;
				}
			}
		}
	}
}
