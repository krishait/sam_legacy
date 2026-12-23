using GNET.Rpcdata;

public class DlgRankPretigeCell : DlgRankCell
{
	public UILabel _value;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (_value != null)
		{
			_value.text = data.value.ToString();
		}
		if (_lv != null)
		{
			_lv.text = data.show1.ToString();
		}
	}
}
