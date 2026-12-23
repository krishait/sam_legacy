using UnityEngine;

namespace UEEngine
{
	public class UESceneEffectAction : UEActionBase
	{
		private EffectParam mEffectParam;

		public UESceneEffectAction()
			: base(UEActionType.SceneEffect)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActionSceneEffectData data = GetData<UEActionSceneEffectData>();
			if (!base.ActionBar.Param.showeffect || data == null)
			{
				base.Enable = false;
				return true;
			}
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			if (data.UsingBeginCastPos)
			{
				zero = base.ActionBar.BeginCastPos;
				identity = Quaternion.Euler(data.Rot);
			}
			else
			{
				UEEntity entity = base.Entity;
				Vector3 vector = data.Offset;
				if (data.OffsetFollow)
				{
					Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, entity.Rotation, new Vector3(1f, 1f, 1f));
					vector = matrix4x * vector;
				}
				zero = entity.Position + vector;
				identity = ((!data.RotFollow) ? Quaternion.Euler(data.Rot) : (entity.Rotation * Quaternion.Euler(data.Rot)));
			}
			if (data.SetToGround)
			{
				zero.y = base.Entity.Scene.GetGroundHeight(zero);
			}
			mEffectParam = new EffectParam();
			mEffectParam.Name = data.EffectName;
			mEffectParam.EffectLv = base.ActionBar.Param.effectlv;
			mEffectParam.Rotation = identity;
			mEffectParam.Position = zero;
			mEffectParam.StayType = base.Entity.StayType;
			mEffectParam.CanRelease = false;
			UEScene.AddSceneEffect(mEffectParam);
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (mEffectParam != null)
			{
				mEffectParam.Destroy();
				mEffectParam = null;
			}
		}

		internal override bool HasMissing()
		{
			UEActionSceneEffectData data = GetData<UEActionSceneEffectData>();
			if (data == null || string.IsNullOrEmpty(data.EffectName))
			{
				return true;
			}
			Object objectInResources = UEEngineRoot.ResMgr.GetObjectInResources(data.EffectName);
			return objectInResources == null;
		}
	}
}
