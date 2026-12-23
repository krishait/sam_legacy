using UnityEngine;

public class UEQuickActionServantActiveSkill : UEQuickActionBase
{
	private uint mShapeID;

	public UEQuickActionServantActiveSkill(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.UNLOCK_SERVANT_ACTIVE_SKILL, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		mShapeID = (uint)data;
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
				dlgServantPropertyMain.ShowShape();
			}
		}
	}

	public override void SetContent(GameObject obj)
	{
		if (!(obj != null))
		{
		}
	}

	public override uint GetID()
	{
		return mShapeID;
	}

	public override bool CanShow()
	{
		if (UEGlobal.GetHostServant() != null)
		{
			return UEGlobal.GetHostServant().CanUnlockServantShape(mShapeID);
		}
		return false;
	}
}
