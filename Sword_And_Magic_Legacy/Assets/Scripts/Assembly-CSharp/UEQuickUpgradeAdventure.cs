using System.Collections.Generic;
using UnityEngine;

public class UEQuickUpgradeAdventure : UEQuickActionBase
{
	public uint taskID;

	public UEQuickUpgradeAdventure(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.UPGRADE_ADVENTURE, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		taskID = (uint)data;
	}

	public override void DoAction()
	{
		DlgAdventureMain dlgAdventureMain = UEGlobal.GetUIMan().OpenDialog<DlgAdventureMain>();
		if (dlgAdventureMain != null)
		{
			dlgAdventureMain.OpenSubPanel(DlgAdventureMain.TabType.ADVENTURE);
			DlgAdventureLevel dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureLevel>();
			if (dialog != null)
			{
				dialog.FocusOnTask(taskID);
			}
		}
	}

	public override void SetContent(GameObject obj)
	{
		base.SetContent(obj);
		List<UIDataAdventure> lstAdventure = UIDataUtil.GetLstAdventure();
		if (lstAdventure == null || !(obj != null))
		{
			return;
		}
		Transform transform = obj.transform.Find("WhiteStar");
		Transform transform2 = obj.transform.Find("GoldStar");
		for (int i = 0; i < lstAdventure.Count; i++)
		{
			if (lstAdventure[i].simple_id == taskID)
			{
				if (transform != null)
				{
					transform.gameObject.SetActive(true);
				}
				if (transform2 != null)
				{
					transform2.gameObject.SetActive(false);
				}
				break;
			}
			if (lstAdventure[i].hard_id == taskID)
			{
				if (transform != null)
				{
					transform.gameObject.SetActive(false);
				}
				if (transform2 != null)
				{
					transform2.gameObject.SetActive(true);
				}
				break;
			}
		}
	}

	public override uint GetID()
	{
		return taskID;
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_upgrade_adventure)
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null && hostTaskMan.GetActiveTaskByID(taskID) == null)
		{
			return false;
		}
		return true;
	}
}
