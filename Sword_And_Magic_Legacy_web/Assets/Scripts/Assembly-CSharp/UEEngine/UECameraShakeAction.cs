using UnityEngine;

namespace UEEngine
{
	public class UECameraShakeAction : UEActionBase
	{
		public UECameraShakeAction()
			: base(UEActionType.CameraShake)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActionCameraShakeData data = GetData<UEActionCameraShakeData>();
			if (base.ActionBar.Param.shakecamera && data != null)
			{
				UEEngineRoot.UECamera.CameraShake((uint)data.Period, data.OneSide, data.WeakValue);
				base.Enable = false;
			}
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (UEEngineRoot.UECamera != null)
			{
				UEEngineRoot.UECamera.CameraShake(0u, Vector3.zero, Vector3.zero);
			}
		}
	}
}
