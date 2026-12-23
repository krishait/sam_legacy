using UnityEngine;

public class DlgTouchScreen : DlgPanel
{
	private static DlgTouchScreen msDlgTouchScreen;

	public Transform Offset;

	public GameObject PadObj;

	public GameObject PhoneObj;

	public static void ShowTouchPos(Vector3 screenPos)
	{
		if (msDlgTouchScreen == null)
		{
			msDlgTouchScreen = DlgPanel.CreateFromResource<DlgTouchScreen>("Update/DlgTouchScreen");
		}
		if (msDlgTouchScreen != null)
		{
			msDlgTouchScreen.SetPos(screenPos);
		}
	}

	public static void HideTouch()
	{
		if (msDlgTouchScreen != null)
		{
			msDlgTouchScreen.Hide();
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetUIMan() != null)
		{
			ShowPadObj(UEGlobal.GetUIMan().IsPhone());
		}
	}

	private void ShowPadObj(bool isPhone)
	{
		if (msDlgTouchScreen != null && !msDlgTouchScreen.IsShow())
		{
			msDlgTouchScreen.Show();
		}
		if (PadObj != null)
		{
			PadObj.SetActive(!isPhone);
		}
		if (PhoneObj != null)
		{
			PhoneObj.SetActive(isPhone);
		}
	}

	public void SetPos(Vector3 screenPos)
	{
		if (Offset != null)
		{
			Offset.position = UEUITools.GetWorldPos(screenPos);
		}
		Show();
		Play();
	}

	public void Play()
	{
		UEUITools.PlayTween(this, 0, true, "Hide");
	}

	public override void ResetLayer()
	{
		NGUITools.SetLayer(base.gameObject, 21);
	}
}
