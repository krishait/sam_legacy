using GNET.Rpcdata;

public class DlgRankMountFightPointCell : DlgRankCell
{
	public UILabel _fightPower;

	public UILabel _num;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.value.ToString();
		}
		if (_num != null)
		{
			_num.text = data.show2.ToString();
		}
	}

	protected override void ResetUI()
	{
		base.ResetUI();
		if (_fightPower != null)
		{
			_fightPower.text = string.Empty;
		}
		if (_num != null)
		{
			_num.text = string.Empty;
		}
	}
}
