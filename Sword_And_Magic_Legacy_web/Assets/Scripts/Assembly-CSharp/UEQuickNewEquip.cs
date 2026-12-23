using UnityEngine;

public class UEQuickNewEquip : UEQuickActionBase
{
	private int mSlot;

	private UEIvtrEquip mEquip;

	public UEQuickNewEquip(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.NEW_EQUIP, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		mSlot = (int)data;
		if (mSlot >= 0)
		{
			mEquip = UEGlobal.GetPackItem(IVTR_TYPE.IVTR_EQUIP_PACK, mSlot) as UEIvtrEquip;
		}
	}

	public override bool CanShow()
	{
		if (mEquip == null)
		{
			return false;
		}
		UEIvtrItem packItem = UEGlobal.GetPackItem(IVTR_TYPE.IVTR_EQUIP_PACK, mSlot);
		if (packItem != mEquip)
		{
			return false;
		}
		return UIUtility.IsEquipBetter(mEquip);
	}

	public override void DoAction()
	{
		int equipSlot = (int)mEquip.GetEquipSlot();
		mEquip.Use(IVTR_TYPE.IVTR_EQUIP_PACK, mSlot, equipSlot);
	}

	public override void SetContent(GameObject obj)
	{
		if (obj != null)
		{
			DlgInventoryItem component = obj.GetComponent<DlgInventoryItem>();
			if (component != null)
			{
				component.SetItem(mEquip);
			}
		}
	}

	public override uint GetID()
	{
		if (mEquip != null)
		{
			return mEquip.Tid;
		}
		return base.GetID();
	}

	public override bool UseCounter()
	{
		if (UEGlobal.GetHostPlayerLevel() < 30)
		{
			return true;
		}
		return false;
	}
}
