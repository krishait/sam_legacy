public class DlgRedPacketNothing : DlgPanel
{
	public DlgButton sureBtn;

	public override void OnInit()
	{
		base.OnInit();
		sureBtn.SetOnClickCallback(Close);
	}
}
