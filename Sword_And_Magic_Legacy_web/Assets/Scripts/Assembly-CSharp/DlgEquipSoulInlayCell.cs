using UnityEngine;

public class DlgEquipSoulInlayCell : DlgGridCell
{
	public DlgEquipSoulItem SoulItem;

	public GameObject CanInlaySign;

	public GameObject NotCanInlaySign;

	public DlgButton HoverBtn;

	private UEIvtrEquipSoul mSoul;

	public override void OnInit()
	{
		base.OnInit();
		if (HoverBtn != null)
		{
			HoverBtn.SetOnClickCallback(HoverOnClick);
		}
	}

	private void HoverOnClick()
	{
		if (mSoul != null)
		{
			UIUtility.ShowIvtrItemHover(mSoul);
		}
	}

	public void SetInlayState(bool canInlay, bool showInlay)
	{
		if (!showInlay)
		{
			if (CanInlaySign != null)
			{
				CanInlaySign.SetActive(false);
			}
			if (NotCanInlaySign != null)
			{
				NotCanInlaySign.SetActive(false);
			}
		}
		else
		{
			if (CanInlaySign != null)
			{
				CanInlaySign.SetActive(canInlay);
			}
			if (NotCanInlaySign != null)
			{
				NotCanInlaySign.SetActive(!canInlay);
			}
		}
	}

	public void SetItem(UEIvtrEquipSoul soul)
	{
		if (SoulItem != null)
		{
			SoulItem.SetItem(soul);
		}
	}

	public void RefreshNewTag()
	{
		if (SoulItem != null)
		{
			SoulItem.ReFreshFlag();
		}
	}
}
