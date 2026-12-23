using GNET.Rpcdata;

public class DlgRankOccupationLevelCell : DlgRankCell
{
	public UILabel _fightPower;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.show1.ToString();
		}
	}

	protected override void ResetUI()
	{
		base.ResetUI();
		if (_fightPower != null)
		{
			_fightPower.text = string.Empty;
		}
	}
}
