public class DlgRedPacketSendSuccess : DlgPanel
{
	public UILabel sendAmoutLable;

	public DlgButton sureBtn;

	public UILabel worldPacketLabel;

	public UILabel leaguePacketLabel;

	public override void OnInit()
	{
		base.OnInit();
		sureBtn.SetOnClickCallback(Close);
	}

	public void SetSendAmout(int sendAmout, int type)
	{
		sendAmoutLable.text = "x" + sendAmout;
		if (worldPacketLabel != null && leaguePacketLabel != null)
		{
			switch (type)
			{
			case 32:
				worldPacketLabel.gameObject.SetActive(false);
				leaguePacketLabel.gameObject.SetActive(true);
				break;
			case 16:
				worldPacketLabel.gameObject.SetActive(true);
				leaguePacketLabel.gameObject.SetActive(false);
				break;
			}
		}
	}
}
