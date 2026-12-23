public class DlgRedPacketGrab : DlgPanel
{
	public UILabel sendAmoutLable;

	public DlgButton sureBtn;

	public override void OnInit()
	{
		base.OnInit();
		sureBtn.SetOnClickCallback(Close);
	}

	public void SetSendAmout(int sendAmout)
	{
		sendAmoutLable.text = "x" + sendAmout;
	}
}
