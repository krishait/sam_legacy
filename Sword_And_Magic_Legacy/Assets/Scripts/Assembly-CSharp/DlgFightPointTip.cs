using System.Collections.Generic;
using System.Linq;

internal class DlgFightPointTip : DlgPanel
{
	public DlgGridView _girdView;

	public const int SHOW_THREE_PANEL = 3;

	private List<KeyValuePair<UEFightPowerMan.FPType, float>> mfighlist;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetFightPowerMan() != null && UEGlobal.GetFightPowerMan().mFightPowerDifferList != null)
		{
			mfighlist = UEGlobal.GetFightPowerMan().mFightPowerDifferList.ToList();
		}
		if (_girdView != null)
		{
			_girdView.Init(3, OnCreateGirdView, OnSelectGirdView);
			_girdView.UpdateView();
		}
	}

	private void OnCreateGirdView(DlgGridCell cell, int index)
	{
		DlgFightPointCell dlgFightPointCell = cell as DlgFightPointCell;
		if (dlgFightPointCell != null && mfighlist != null && index < mfighlist.Count)
		{
			dlgFightPointCell.Init(mfighlist[index].Key, mfighlist[index].Value);
		}
	}

	private void OnSelectGirdView(DlgGridCell cell, int index)
	{
		UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();
		if (fightPowerMan == null || mfighlist == null || index >= mfighlist.Count)
		{
			return;
		}
		int dialogLimitID = fightPowerMan.GetDialogLimitID(mfighlist[index].Key);
		if (UEGlobal.IsLimited(dialogLimitID))
		{
			UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(dialogLimitID));
			return;
		}
		switch (mfighlist[index].Key)
		{
		case UEFightPowerMan.FPType.EQUIP:
		{
			DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
			if (dlgEquipMain != null)
			{
				dlgEquipMain._gridViewTab.UpdateView(1);
			}
			break;
		}
		case UEFightPowerMan.FPType.GEM:
		{
			DlgEquipMain dlgEquipMain2 = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
			if (dlgEquipMain2 != null)
			{
				dlgEquipMain2._gridViewTab.UpdateView(3);
			}
			break;
		}
		case UEFightPowerMan.FPType.MOUNT:
		{
			DlgMinionMain dlgMinionMain3 = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
			if (dlgMinionMain3 != null)
			{
				dlgMinionMain3._gridViewTab.UpdateView(1);
			}
			break;
		}
		case UEFightPowerMan.FPType.SERVANT:
		{
			DlgMinionMain dlgMinionMain2 = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
			if (dlgMinionMain2 != null)
			{
				dlgMinionMain2._gridViewTab.UpdateView(0);
			}
			break;
		}
		case UEFightPowerMan.FPType.SKILL:
			UEGlobal.GetUIMan().OpenDialog<DlgSkillMain>();
			break;
		case UEFightPowerMan.FPType.WING:
		{
			DlgMinionMain dlgMinionMain = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
			if (dlgMinionMain != null)
			{
				dlgMinionMain._gridViewTab.UpdateView(2);
			}
			break;
		}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mfighlist = null;
	}
}
