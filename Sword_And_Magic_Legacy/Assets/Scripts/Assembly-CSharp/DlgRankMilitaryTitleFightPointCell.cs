using GNET.Rpcdata;

public class DlgRankMilitaryTitleFightPointCell : DlgRankCell
{
	public UILabel _fightPower;

	public UILabel _stage;

	public override void OnInit()
	{
		base.OnInit();
	}

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_fightPower != null)
		{
			_fightPower.text = data.value.ToString();
		}
		if (_stage != null)
		{
			_stage.text = UEGlobal.GetMilitaryTitleStageLevelDesc((int)data.show1, (int)data.show2);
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
