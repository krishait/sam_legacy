using UEEngine;

public class UEMatterItem : UEMatter
{
	public UEMatterItem(UEMatterMan man)
		: base(man)
	{
	}

	public override bool InitDataConfig(uint tid, long mid)
	{
		if (!base.InitDataConfig(tid, mid))
		{
			return false;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (dataMan == null || specialIDConfig == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(mMatterModelPath))
		{
			mMatterModelPath = UEDataUtil.GetDropModel(tid);
			int val = UEDataUtil.GetItemQuality(tid);
			UEMathUtil.Clamp(ref val, 0, 7);
			mBornEffectPath = dataMan.GetPathByID(specialIDConfig.quality_matter_born_effect[val]);
			mShowEffectPath = dataMan.GetPathByID(specialIDConfig.quality_matter_show_effect[val]);
			mPickFlyEffectPath = dataMan.GetPathByID(specialIDConfig.quality_pick_fly_effect[val]);
			base.PickHitEffectPath = dataMan.GetPathByID(specialIDConfig.quality_pick_hit_effect[val]);
		}
		return true;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
		if (param.IsAllLoaded && mMatterEntity != null)
		{
			if (!string.IsNullOrEmpty(mBornEffectPath))
			{
				EffectParam effectParam = new EffectParam();
				effectParam.Name = mBornEffectPath;
				effectParam.CanRelease = true;
				effectParam.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
				UEGlobal.AddEntityEffect(mMatterEntity, effectParam);
			}
			if (!string.IsNullOrEmpty(mShowEffectPath))
			{
				EffectParam effectParam2 = new EffectParam();
				effectParam2.Name = mShowEffectPath;
				effectParam2.CanRelease = true;
				effectParam2.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
				UEGlobal.AddEntityEffect(mMatterEntity, effectParam2);
			}
		}
	}
}
