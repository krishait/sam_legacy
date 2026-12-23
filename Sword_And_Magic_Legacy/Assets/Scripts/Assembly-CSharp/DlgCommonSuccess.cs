using UnityEngine;

internal class DlgCommonSuccess : DlgPanel
{
	public UILabel label;

	public UILabel label_bg;

	public float closeTime;

	private float mPlayTime;

	public string[] ExceptDialogs;

	public void CloseDlgs()
	{
		if (ExceptDialogs == null || ExceptDialogs.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < ExceptDialogs.Length; i++)
		{
			if (!string.IsNullOrEmpty(ExceptDialogs[i]))
			{
				DlgPanel dialog = UEGlobal.GetUIMan().GetDialog(ExceptDialogs[i]);
				if (dialog != null && dialog.IsShow())
				{
					Close();
					break;
				}
			}
		}
	}

	public void ShowMessage(string mess)
	{
		CloseDlgs();
		label.text = mess;
		label_bg.text = mess;
		mPlayTime = 0f;
		UEUITools.PlayTween(base.gameObject, -2);
	}

	protected override void Tick()
	{
		base.Tick();
		mPlayTime += Time.deltaTime;
		if (mPlayTime >= closeTime)
		{
			mPlayTime = 0f;
			UEGlobal.GetUIMan().CloseDialog<DlgCommonSuccess>();
		}
	}
}
