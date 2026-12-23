public class DlgMemoryDeficiency : Dlg3DPanel
{
	public DlgButton ModeBtn;

	public int animGroup = 4;

	public override void OnInit()
	{
		base.OnInit();
		if (ModeBtn != null)
		{
			ModeBtn.SetOnClickCallback(ModeClickHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (ModeBtn != null)
		{
			UEUITools.ResetTween(ModeBtn.gameObject, animGroup, !UEGlobal.GetConfig().SysSet.FastMode);
		}
	}

	private void ModeClickHandler()
	{
		if (UEGlobal.GetConfig().SysSet.FastMode)
		{
			UEUITools.ResetTween(ModeBtn.gameObject, animGroup, true);
			UEUITools.PlayTween(ModeBtn.gameObject, animGroup, false);
			UEGlobal.GetConfig().SysSet.FastMode = false;
		}
		else
		{
			UEUITools.ResetTween(ModeBtn.gameObject, animGroup, false);
			UEUITools.PlayTween(ModeBtn.gameObject, animGroup);
			UEGlobal.GetConfig().SysSet.FastMode = true;
		}
		UEGlobal.GetConfig().ApplySystemSetting();
	}
}
