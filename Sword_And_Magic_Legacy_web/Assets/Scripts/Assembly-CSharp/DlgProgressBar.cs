using System;

public class DlgProgressBar : DlgPanel
{
	public UIProgressBar _progressBar;

	public UILabel _title;

	public UILabel _text;

	private UEProgressDescriptorBase mCurrentDescriptor;

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	protected override void Tick()
	{
		Refresh();
	}

	private void Refresh()
	{
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		if (progerssMan == null)
		{
			Close();
			return;
		}
		UEProgressDescriptorBase curShowProgress = progerssMan.GetCurShowProgress();
		if (curShowProgress == null)
		{
			Close();
			return;
		}
		SetTitle(curShowProgress.GetTitle());
		SetProgress(curShowProgress.GetCurProgress(), curShowProgress.GetMaxProgress(), curShowProgress.IsForward());
		string text = Math.Round(curShowProgress.GetCurProgress() / curShowProgress.GetMaxProgress(), 2) * 100.0 + "%";
		SetText(text);
	}

	private void SetProgress(double current, double max, bool forward)
	{
		if (forward)
		{
			_progressBar.value = (float)(current / max);
		}
		else
		{
			_progressBar.value = 1f - (float)(current / max);
		}
	}

	private void SetText(string szText)
	{
		_text.text = szText;
	}

	private void SetTitle(string szText)
	{
		_title.text = szText;
	}
}
