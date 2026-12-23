using UnityEngine;

public class DlgGemItem : DlgInventoryItem
{
	public GameObject CanInlayTip;

	public GameObject CanNotInlayTip;

	public void ShowInlayUI(bool canInlay)
	{
		if (CanInlayTip != null)
		{
			CanInlayTip.SetActive(canInlay);
		}
		if (CanNotInlayTip != null)
		{
			CanNotInlayTip.SetActive(!canInlay);
		}
	}

	public void HideInlayUI()
	{
		if (CanInlayTip != null)
		{
			CanInlayTip.SetActive(false);
		}
		if (CanNotInlayTip != null)
		{
			CanNotInlayTip.SetActive(false);
		}
	}
}
