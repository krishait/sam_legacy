using UnityEngine;

public class DlgChangeLoginType : DlgPanel
{
	public DlgButton FaceBookBtn;

	public GameObject GooglePlayObj;

	public DlgButton GooglePlayBtn;

	public GameObject GameCenterObj;

	public DlgButton GameCenterBtn;

	public override void OnInit()
	{
		base.OnInit();
	}

	private void OnClickFaceBook()
	{
	}

	private void LoginFaceBook(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
	}

	private void OnClickGooglePlay()
	{
	}

	private void LoginGooglePlay(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
	}

	private void OnClickGameCenter()
	{
	}

	private void LoginGameCenter(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
	}
}
