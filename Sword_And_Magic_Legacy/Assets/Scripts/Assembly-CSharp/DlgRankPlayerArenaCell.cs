using GNET.Common;
using GNET.Rpcdata;

public class DlgRankPlayerArenaCell : DlgRankCell
{
	public UILabel _fightPower;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		PvpLadderBrief pvpLadderBrief = new PvpLadderBrief();
		OctetsStream octetsStream = OctetsStream.wrap(new Octets(data.extdata));
		if (octetsStream != null && octetsStream.size() > 0)
		{
			pvpLadderBrief.unmarshal(octetsStream);
			if (_lv != null)
			{
				_lv.text = pvpLadderBrief.level.ToString();
			}
			if (_fightPower != null)
			{
				_fightPower.text = pvpLadderBrief.fight_value.ToString();
			}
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
