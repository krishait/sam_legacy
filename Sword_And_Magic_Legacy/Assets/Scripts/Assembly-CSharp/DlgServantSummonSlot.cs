using UnityEngine;

public class DlgServantSummonSlot : DlgChild
{
	public DlgGridView ServantFightView;

	public override void OnInit()
	{
		base.OnInit();
		ServantFightView.Init(5, OnCreateServantCell, OnSelectServantCell);
	}

	public void UpdateView()
	{
		if (UEGlobal.GetHostServant() != null)
		{
			ServantFightView.UpdateView();
		}
	}

	private void OnCreateServantCell(DlgGridCell cell, int index)
	{
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (!(dlgServantCell != null) || UEGlobal.GetHostServant() == null)
		{
			return;
		}
		if (index < UEGlobal.GetHostServant().SummonLocationNum)
		{
			UEHostServant.ServantItem summonServant = UEGlobal.GetHostServant().GetSummonServant(index);
			dlgServantCell.Init(summonServant);
		}
		else
		{
			dlgServantCell.Init(null, true);
		}
		if (base.ParentPanel is DlgServantCollection)
		{
			Transform cellComponent = dlgServantCell.GetCellComponent<Transform>(0);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(dlgServantCell.IsSummoned());
			}
		}
	}

	private void OnSelectServantCell(DlgGridCell cell, int index)
	{
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (UEGlobal.GetHostServant() != null && index > UEGlobal.GetHostServant().SummonLocationNum)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("SERVANT_UMLOCK_IN_ORDER"), UEGlobal.GetHostServant().SummonLocationNum + 1));
		}
		else
		{
			if (!(dlgServantCell != null))
			{
				return;
			}
			if (dlgServantCell.IsLocked && UEGlobal.GetHostServant() != null)
			{
				if (UIUtility.CheckPlayerLevel(UEGlobal.GetHostServant().GetUnlockSummonLocationRequireLevel(index)))
				{
					string text = string.Format(UEGlobal.GetString("SERVANT_SUMMON_SLOT_UMLOCK"), UEGlobal.GetHostServant().GetUnlockSummonLocationCost());
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, UnlockSlotCallback);
				}
			}
			else if (dlgServantCell.IsEmptySlot())
			{
				DlgServantPropertyMain dialog = UEGlobal.GetUIMan().GetDialog<DlgServantPropertyMain>();
				if (dialog != null)
				{
					dialog.ShowCollect();
				}
			}
			else if (base.ParentPanel is DlgServantCollection)
			{
				if (dlgServantCell.Item == null || dlgServantCell.Item.BaseConf == null)
				{
					return;
				}
				for (int i = 0; i < dlgServantCell.Item.Equips.Length; i++)
				{
					if (dlgServantCell.Item.Equips[i] != null)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_COLLECTION_UNLAY_EQUIP"));
						return;
					}
				}
				UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
				if (coolTimeMan == null)
				{
					return;
				}
				UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(8);
				if (coolTime != null && coolTime.CurTime <= 0)
				{
					if (UEGlobal.GetHostServant() != null)
					{
						UEGlobal.GetHostServant().RequestRecallServant(dlgServantCell.Item.BaseConf.id);
					}
					DlgServantCollection dlgServantCollection = base.ParentPanel as DlgServantCollection;
					if (dlgServantCollection != null && UEGlobal.GetHostServant() != null)
					{
						dlgServantCollection.PlayTweenCell(index, UEGlobal.GetHostServant().GetActivedServantIndex(dlgServantCell.Item.GetID()), false);
					}
				}
			}
			else if (base.ParentPanel is DlgServantMain)
			{
				DlgServantInfo dlgServantInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantInfo>();
				if (dlgServantInfo != null)
				{
					dlgServantInfo.UpdateView(dlgServantCell.Item, false);
				}
			}
			else if (base.ParentPanel is DlgServantEquip)
			{
				DlgServantEquip dlgServantEquip = base.ParentPanel as DlgServantEquip;
				if (dlgServantEquip != null)
				{
					dlgServantEquip.UpdateView(dlgServantCell.Item);
				}
			}
		}
	}

	private void UnlockSlotCallback(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdSummonLocationUnlock();
		}
	}

	public void SelectFirstServant()
	{
		UEHostServant.ServantItem servantItem = null;
		int num = -1;
		for (int i = 0; i < 5; i++)
		{
			servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetSummonServant(i));
			if (servantItem != null)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && ServantFightView != null)
		{
			ServantFightView.SelectCell(num);
		}
	}
}
