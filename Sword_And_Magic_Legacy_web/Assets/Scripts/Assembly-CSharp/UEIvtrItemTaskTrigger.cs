public class UEIvtrItemTaskTrigger : UEIvtrItem
{
	public int taskID
	{
		get
		{
			return 0;
		}
	}

	public TASKDICE_ESSENCE DBEssence { get; set; }

	public UEIvtrItemTaskTrigger(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_ITEM_TASKTRIGGER;
		DBEssence = UEDataUtil.GetQuickUseItemConfig(tid);
		if (DBEssence != null)
		{
			base.Name = DBEssence.name;
			InitItemCommonData(DBEssence.item_prop);
		}
	}

	public override bool CanUse(IVTR_TYPE ivtr, int slot, bool notifyerr = true)
	{
		if (ivtr != IVTR_TYPE.IVTR_NORMAL_PACK)
		{
			if (notifyerr)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TASKDICE_BAG_ERROR"));
			}
			return false;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return false;
		}
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(27);
		if (coolTime != null && coolTime.CurTime > 0)
		{
			if (notifyerr)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TASKDICE_COOLDOWN"));
			}
			return false;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(ivtr);
		if (hostPack == null)
		{
			return false;
		}
		int itemNumBySlot = hostPack.GetItemNumBySlot(slot);
		if (itemNumBySlot <= 0)
		{
			if (notifyerr)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TASKDICE_NO_ITEM"));
			}
			return false;
		}
		return true;
	}

	public override bool Use(IVTR_TYPE ivtr, int slot)
	{
		if (CanUse(ivtr, slot, false))
		{
			UEC2SCmd.UseTaskDiceItem((int)base.Tid, (byte)ivtr, (ushort)slot);
			return true;
		}
		return false;
	}
}
