using UnityEngine;

public class DlgNoticeDialog : DlgPanel
{
	public UILabel content;

	public UIPlayTween onShowAni;

	public GameObject RootOld;

	public GameObject RootNew;

	public UILabel contentNewLabel;

	public void ShowDialog(string text)
	{
		RootOld.SetActive(true);
		RootNew.SetActive(false);
		content.text = UIUtility.ParseText(text);
	}

	public void ShowDialogNew(string text)
	{
		RootOld.SetActive(false);
		RootNew.SetActive(true);
		contentNewLabel.text = UIUtility.ParseText(text);
	}

	public void SetInvisible(bool isVisible)
	{
		if (isVisible != IsShow())
		{
			if (isVisible)
			{
				Show(isVisible);
			}
			else
			{
				Close();
			}
			if (isVisible)
			{
				UEUITools.PlayTween(this, -2);
				onShowAni.Play(true);
			}
		}
	}
}
