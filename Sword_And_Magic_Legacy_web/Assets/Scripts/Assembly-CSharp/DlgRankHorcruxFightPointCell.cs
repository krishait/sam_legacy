using GNET.Rpcdata;

public class DlgRankHorcruxFightPointCell : DlgRankCell
{
	public UILabel _fightPower;

	public UILabel _stage;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.value.ToString();
		}
		if (_stage != null)
		{
			_stage.text = data.show2.ToString();
		}
	}

	protected override void ResetUI()
	{
		base.ResetUI();
		if (_fightPower != null)
		{
			_fightPower.text = string.Empty;
		}
		if (_stage != null)
		{
			_stage.text = string.Empty;
		}
	}
}
