using GNET.Rpcdata;

internal class DlgRankServentFightPointCell : DlgRankCell
{
	public UILabel _fightPower;

	public UILabel _star;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.value.ToString();
		}
		if (_star != null)
		{
			_star.text = data.show2.ToString();
		}
	}

	protected override void ResetUI()
	{
		base.ResetUI();
		if (_fightPower != null)
		{
			_fightPower.text = string.Empty;
		}
		if (_star != null)
		{
			_star.text = string.Empty;
		}
	}
}
