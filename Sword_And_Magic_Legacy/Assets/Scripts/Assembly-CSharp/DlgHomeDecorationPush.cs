public class DlgHomeDecorationPush : DlgPanel
{
	public DlgButton decorationBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (decorationBtn != null)
		{
			decorationBtn.SetOnClickCallback(DecorationBtnOnclick);
		}
	}

	public void DecorationBtnOnclick()
	{
		UEC2SCmd.BeginDecoration();
	}
}
