using UEWelfare;

public class DlgWelfareLuckyWheelRewardPreviewCell : DlgAwardCell
{
	public UILabel Probability;

	public UILabel BatchAwardName;

	private UEWelfareLuckyWheel.WheelAward mWheelAward;

	public override void OnInit()
	{
		base.OnInit();
	}

	public void SetInfo(UEWelfareLuckyWheel.WheelAward wheelAward)
	{
		if (wheelAward != null)
		{
			mWheelAward = wheelAward;
			Award award = wheelAward.batchAward.ProfAwards[0];
			InitAward(award.GetAwardType(), award.awardAmount, (uint)award.awardID);
			SetFrameSprite(wheelAward.quality);
			AddQualityEffect(wheelAward.quality);
			SetProbability();
			SetBatchAwardName();
		}
	}

	private void SetProbability()
	{
		if (mWheelAward != null && Probability != null)
		{
			Probability.text = string.Format(UEGlobal.GetString("LUCKYWHEEL_PROBABILITY"), (mWheelAward.weight * 100f).ToString("F2"));
		}
	}

	private void SetBatchAwardName()
	{
		if (mWheelAward != null && BatchAwardName != null)
		{
			BatchAwardName.text = mWheelAward.batchAward.GetName();
		}
	}
}
