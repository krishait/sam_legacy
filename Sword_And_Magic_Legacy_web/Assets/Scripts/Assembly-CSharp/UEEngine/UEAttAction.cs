namespace UEEngine
{
	public class UEAttAction : UEActionBase
	{
		public UEAttAction()
			: base(UEActionType.AttackAction)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActionAttackActionData data = GetData<UEActionAttackActionData>();
			if (data == null || !base.ActionBar.Param.showeffect)
			{
				base.Enable = false;
				return true;
			}
			long targetentityid = base.ActionBar.Param.targetentityid;
			if (targetentityid == 0)
			{
				base.Enable = false;
				return false;
			}
			UEAttackActionParam param = new UEAttackActionParam
			{
				HideRoleEffect = base.ActionBar.Param.hideroleeffect,
				EffectLv = base.ActionBar.Param.effectlv,
				CastEntityID = base.Entity.ID,
				TargetEntityID = targetentityid,
				AttName = data.AttackActionName,
				TargetPos = base.ActionBar.Param.targetPos,
				BeginTargetPos = base.ActionBar.BeginTargetPos,
				UsingBeginTargetPos = data.UsingBeginTargetPos,
				StayType = base.Entity.StayType,
				hidehiteffect = base.ActionBar.Param.hidehiteffect
			};
			UEAttackAction uEAttackAction = UEEngineRoot.UEAttackActionMan.AddAttackAction(param);
			return true;
		}

		internal override void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			UEActionAttackActionData data = GetData<UEActionAttackActionData>();
			if (data != null)
			{
				UEAttackActionParam param = new UEAttackActionParam
				{
					AttName = data.AttackActionName,
					StayType = staytype,
					Priority = priority
				};
				UEEngineRoot.UEAttackActionMan.PreLoad(param);
			}
		}
	}
}
