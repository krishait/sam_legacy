using System;
using GNET.Rpcdata;

public class DlgRank3V3Cell : DlgRankCell
{
	public UILabel WinLabel;

	public UILabel FailLabel;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (WinLabel != null)
		{
			WinLabel.text = data.value.ToString();
		}
		if (FailLabel != null)
		{
			FailLabel.text = Math.Abs(data.value2).ToString();
		}
	}
}
