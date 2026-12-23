using GNET.Rpcdata;

public class DlgRankPlayerFightPointCell : DlgRankCell
{
	public UILabel _fightPower;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.value.ToString();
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
