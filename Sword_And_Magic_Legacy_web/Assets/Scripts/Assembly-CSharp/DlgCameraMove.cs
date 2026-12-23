public class DlgCameraMove : DlgPanel
{
	public DlgButton _skipBtn;

	public override void OnInit()
	{
		base.OnInit();
		_skipBtn.SetOnClickCallback(SkipAnimCallBack);
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void SkipAnimCallBack()
	{
		UECamCtrlMan camCtrlMan = UEGlobal.GetCamCtrlMan();
		if (camCtrlMan != null)
		{
			UEAnimCamCtrl curCtrlAsAnim = camCtrlMan.GetCurCtrlAsAnim();
			if (curCtrlAsAnim != null)
			{
				curCtrlAsAnim.StopCurAnim();
			}
		}
		Close();
	}
}
