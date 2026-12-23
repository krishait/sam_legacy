using UnityEngine;

public class DlgMountEquipItem : DlgInventoryItem
{
	public new enum State
	{
		BETTER = 0,
		WORSE = 1,
		CANNOTINLAY = 2
	}

	public GameObject BetterInlayTip;

	public GameObject WorseInlayTip;

	public GameObject CanNotInlayTip;

	public void ShowBetterInlayUI(State state)
	{
		if (BetterInlayTip != null)
		{
			BetterInlayTip.SetActive(state == State.BETTER);
		}
		if (WorseInlayTip != null)
		{
			WorseInlayTip.SetActive(state == State.WORSE);
		}
		if (CanNotInlayTip != null)
		{
			CanNotInlayTip.SetActive(state == State.CANNOTINLAY);
		}
	}

	public void HideInlayUI()
	{
		if (BetterInlayTip != null)
		{
			BetterInlayTip.SetActive(false);
		}
		if (WorseInlayTip != null)
		{
			WorseInlayTip.SetActive(false);
		}
		if (CanNotInlayTip != null)
		{
			CanNotInlayTip.SetActive(false);
		}
	}
}
