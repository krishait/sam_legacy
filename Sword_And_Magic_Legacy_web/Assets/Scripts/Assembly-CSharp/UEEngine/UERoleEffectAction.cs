using UnityEngine;

namespace UEEngine
{
	public class UERoleEffectAction : UEActionBase
	{
		private EffectParam mEffectParam;

		public UERoleEffectAction()
			: base(UEActionType.ActorEffect)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActionRoleEffectData data = GetData<UEActionRoleEffectData>();
			if (!base.ActionBar.Param.showeffect || data == null)
			{
				base.Enable = false;
				return true;
			}
			mEffectParam = new EffectParam();
			mEffectParam.Name = data.EffectName;
			mEffectParam.EffectLv = base.ActionBar.Param.effectlv;
			mEffectParam.StayType = base.Entity.StayType;
			mEffectParam.CanRelease = !data.DestroyByAction;
			if (!data.AttachToActor)
			{
				Transform bindPoint = base.Entity.GetBindPoint(data.BindPoint);
				if (null != bindPoint)
				{
					mEffectParam.Rotation = bindPoint.rotation;
					mEffectParam.Position = bindPoint.position;
				}
				UEScene.AddSceneEffect(mEffectParam);
			}
			else
			{
				mEffectParam.BindPoint = data.BindPoint;
				base.Entity.AddEffect(mEffectParam);
			}
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEActionRoleEffectData data = GetData<UEActionRoleEffectData>();
			if (mEffectParam != null && data != null)
			{
				if (mEffectParam.Effect == null)
				{
					UELogMan.LogError("remove effect error: Effect is null" + data.EffectName);
				}
				else if (!mEffectParam.CanLeave(data.DestroyByAction))
				{
					mEffectParam.Destroy();
				}
				else
				{
					mEffectParam.SetEffectParentToEffectPool();
					mEffectParam.Effect = null;
				}
				mEffectParam = null;
			}
		}

		internal override bool HasMissing()
		{
			UEActionRoleEffectData data = GetData<UEActionRoleEffectData>();
			if (data == null || string.IsNullOrEmpty(data.EffectName))
			{
				return true;
			}
			Object objectInResources = UEEngineRoot.ResMgr.GetObjectInResources(data.EffectName);
			return objectInResources == null;
		}
	}
}
