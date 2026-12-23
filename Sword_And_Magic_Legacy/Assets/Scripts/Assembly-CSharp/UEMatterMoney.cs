using UEEngine;

public class UEMatterMoney : UEMatter
{
	public UEMatterMoney(UEMatterMan man)
		: base(man)
	{
	}

	public override bool InitDataConfig(uint tid, long mid)
	{
		if (!base.InitDataConfig(tid, mid))
		{
			return false;
		}
		if (string.IsNullOrEmpty(mMatterModelPath))
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				mMatterModelPath = UEGlobal.GetDataMan().GetPathByID(specialIDConfig.drop_money_model);
				mPickFlyEffectPath = UEGlobal.GetDataMan().GetPathByID(specialIDConfig.money_pick_fly_effect);
				base.PickHitEffectPath = UEGlobal.GetDataMan().GetPathByID(specialIDConfig.money_fly_reach_effect);
			}
		}
		return true;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
	}
}
