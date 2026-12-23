using GNET.Rpcdata;

public class DlgRankAchievementCell : DlgRankCell
{
	public UILabel _value;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_lv != null)
		{
			_lv.text = data.show1.ToString();
		}
		if (_value != null)
		{
			_value.text = data.value.ToString();
		}
	}
}
