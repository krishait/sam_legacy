using UnityEngine;

public class DlgMilitaryMedalBagCell : DlgGridCell
{
	public GameObject InlaySprite;

	public GameObject CantInlaySprite;

	private bool mCanInlay;

	public void SetCanInlay(bool canInlay)
	{
		mCanInlay = canInlay;
		if (InlaySprite != null)
		{
			InlaySprite.SetActive(canInlay);
		}
		if (CantInlaySprite != null)
		{
			CantInlaySprite.SetActive(!canInlay);
		}
	}

	public bool GetCanInlay()
	{
		return mCanInlay;
	}
}
