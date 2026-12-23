public class DlgApocalypseMazeSpecialEventCell : DlgGridCell
{
	public UILabel conditionDesc_Label;

	private APOCALYPSE_MYSTIC_CONFIG.MysticConditionInfo mCondition;

	public void SetEventCondition(APOCALYPSE_MYSTIC_CONFIG.MysticConditionInfo condition)
	{
		mCondition = condition;
		if (mCondition == null)
		{
			return;
		}
		switch ((UEHostApocalypseMaze.ConditionType)mCondition.condition)
		{
		}
		if (conditionDesc_Label != null)
		{
			conditionDesc_Label.text = UEGlobal.GetDataMan().GetTextByID(mCondition.condition_description);
		}
	}
}
