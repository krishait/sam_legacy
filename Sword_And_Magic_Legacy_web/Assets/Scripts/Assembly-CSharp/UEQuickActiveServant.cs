using UnityEngine;

public class UEQuickActiveServant : UEQuickActionBase
{
	public UEHostServant.ServantItem servantItem;

	public UEQuickActiveServant(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.ACTIVE_SERVANT, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		servantItem = (UEHostServant.ServantItem)data;
	}

	public override void DoAction()
	{
		DlgMinionMain dlgMinionMain = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
		if (dlgMinionMain != null)
		{
			if (dlgMinionMain._gridViewTab != null)
			{
				dlgMinionMain._gridViewTab.SelectCell(0);
			}
			DlgServantPropertyMain dlgServantPropertyMain = UEGlobal.GetUIMan().OpenDialog<DlgServantPropertyMain>();
			if (dlgServantPropertyMain != null && dlgServantPropertyMain._gridViewTab != null)
			{
				dlgServantPropertyMain.ShowCollect();
			}
		}
	}

	public override void SetContent(GameObject obj)
	{
		if (obj != null)
		{
			DlgServantCell component = obj.GetComponent<DlgServantCell>();
			if (component != null)
			{
				servantItem.Actived = true;
				component.Init(servantItem);
				servantItem.Actived = false;
			}
		}
	}

	public override uint GetID()
	{
		if (servantItem != null && servantItem.BaseConf != null)
		{
			return servantItem.BaseConf.id;
		}
		return base.GetID();
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_active_servant)
		{
			return false;
		}
		if (servantItem != null && servantItem.Actived)
		{
			return false;
		}
		return true;
	}
}
