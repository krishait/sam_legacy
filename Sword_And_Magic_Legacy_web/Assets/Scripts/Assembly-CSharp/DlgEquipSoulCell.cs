using UnityEngine;

public class DlgEquipSoulCell : DlgGridCell
{
	public GameObject NotInlaySign;

	public GameObject InlaySign;

	public DlgInventoryItem InventoryItem;

	private UEIvtrEquipSoul mSoul;

	public void SetInfo(UEIvtrEquipSoul soul, UEIvtrEquip equip)
	{
		mSoul = soul;
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(soul);
		}
		bool flag = soul.CheckInlay(equip);
		if (NotInlaySign != null)
		{
			NotInlaySign.SetActive(!flag);
		}
		if (InlaySign != null)
		{
			InlaySign.SetActive(flag);
		}
	}

	public UEIvtrEquipSoul GetSoul()
	{
		return mSoul;
	}
}
