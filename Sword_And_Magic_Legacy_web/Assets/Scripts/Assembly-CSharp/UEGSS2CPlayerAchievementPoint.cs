using GNET.Common;

public class UEGSS2CPlayerAchievementPoint : UEGSCmd
{
	public long playerID;

	public int achievementPoint;

	public UEGSS2CPlayerAchievementPoint()
		: base(137)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerID = os.unmarshal_long();
		achievementPoint = os.unmarshal_int();
	}
}
