using UnityEngine;

public class DlgButtonHighlight : MonoBehaviour
{
	private UIBasicSprite[] mWidgets;

	private DlgObject mDlgObj;

	private void Start()
	{
		mWidgets = UEMonoTools.GetComponentsInChildren<UIBasicSprite>(base.gameObject);
		mDlgObj = UEMonoTools.GetComponent<DlgObject>(base.gameObject, true);
	}

	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			SetHighlight(isPressed);
		}
	}

	private void SetHighlight(bool isHighlight)
	{
		if (mWidgets == null || mWidgets.Length == 0)
		{
			return;
		}
		for (int i = 0; i < mWidgets.Length; i++)
		{
			if (mDlgObj == null || !mDlgObj.NoGrayContains(mWidgets[i]))
			{
				mWidgets[i].SetHighlight(isHighlight);
			}
		}
	}
}
