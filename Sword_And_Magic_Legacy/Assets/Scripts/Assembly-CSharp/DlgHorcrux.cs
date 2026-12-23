using System.Collections.Generic;
using UnityEngine;

public class DlgHorcrux : DlgPanel
{
	public DlgScrollView HorScrollView;

	public UILabel HorcruxNameLabel;

	public DlgWeaponPreivew WeaponPreivew;

	public DlgHorcruxLockChild LockChild;

	public DlgHorcruxUpgradeChild UpgradeChild;

	public DlgHorcruxBreakChild BreakChild;

	public GameObject BreakEffectNode;

	public string BreakLoopEffectPath = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	public string BreakEffectPath = "Effect&UI&Prefabs&UI_ZuoQiJinJie";

	private UEHostHorcrux mHorMan;

	private List<UIDataHorcrux> mHorConfigLst;

	private uint mCurSelectHorId;

	private UIDataHorcrux mCurUIData;

	private UEHostHorcrux.HorcruxStageType mCurstageType;

	private int mBreakFailTweenGroup = 11;

	private HorcruxUIType cachedDisPlayType = HorcruxUIType.All;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (LockChild != null)
		{
			LockChild.Init();
		}
		if (UpgradeChild != null)
		{
			UpgradeChild.Init();
		}
		if (BreakChild != null)
		{
			BreakChild.Init();
		}
		mHorMan = UEGlobal.GetHostHorcruxMan();
		if (BreakEffectNode != null)
		{
			UEGlobal.GetUIMan().AddEffect(BreakLoopEffectPath, BreakEffectNode.transform);
		}
	}

	public void InitDisPlayDataAndPanel(HorcruxUIType type = HorcruxUIType.All)
	{
		List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
		if (lstHorcrux == null)
		{
			return;
		}
		cachedDisPlayType = type;
		if (type == HorcruxUIType.All)
		{
			mHorConfigLst = lstHorcrux;
		}
		else
		{
			mHorConfigLst = new List<UIDataHorcrux>();
			for (int i = 0; i < lstHorcrux.Count; i++)
			{
				if (lstHorcrux[i] != null && lstHorcrux[i].displayType == (int)type)
				{
					mHorConfigLst.Add(lstHorcrux[i]);
				}
			}
		}
		if (!(HorScrollView != null) || mHorConfigLst == null)
		{
			return;
		}
		HorScrollView.Init(mHorConfigLst.Count, HorCellCreate, HorCellSelect);
		UIManager uIMan = UEGlobal.GetUIMan();
		if (mHorConfigLst.Count <= 0)
		{
			return;
		}
		if (uIMan != null)
		{
			DlgHorcruxMain dialog = uIMan.GetDialog<DlgHorcruxMain>();
			if (dialog != null)
			{
				int curHorcIndex = dialog.curHorcIndex;
				if (curHorcIndex < 0 || curHorcIndex >= mHorConfigLst.Count)
				{
					curHorcIndex = 0;
				}
				HorScrollView.UpdateView(dialog.curHorcIndex);
				HorScrollView.ScrollToCell(dialog.curHorcIndex);
			}
		}
		else
		{
			HorScrollView.UpdateView(0);
			HorScrollView.ScrollToCell(0);
		}
	}

	private void HorCellCreate(DlgGridCell cell, int index)
	{
		DlgHorcruxCell dlgHorcruxCell = cell as DlgHorcruxCell;
		if (dlgHorcruxCell != null)
		{
			dlgHorcruxCell.Init(mHorConfigLst[index]);
		}
	}

	private void HorCellSelect(DlgGridCell cell, int index)
	{
		DlgHorcruxCell dlgHorcruxCell = cell as DlgHorcruxCell;
		if (!(dlgHorcruxCell != null))
		{
			return;
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgHorcruxMain dialog = uIMan.GetDialog<DlgHorcruxMain>();
			if (dialog != null)
			{
				dialog.curHorcIndex = index;
			}
		}
		mCurSelectHorId = dlgHorcruxCell.GetHorId();
		mCurUIData = dlgHorcruxCell.GetUIData();
		if (HorcruxNameLabel != null)
		{
			HorcruxNameLabel.text = mHorConfigLst[index].name;
		}
		if (WeaponPreivew != null)
		{
			WeaponPreivew.RefreshUIByHorcrux(mCurSelectHorId, 0);
		}
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (mHorMan == null)
		{
			return;
		}
		UEHostHorcrux.HorcruxStageType horStage = mHorMan.GetHorStage(mCurSelectHorId);
		switch (horStage)
		{
		case UEHostHorcrux.HorcruxStageType.Lock:
			if (LockChild != null)
			{
				LockChild.Show();
				LockChild.ResetHorcruxInfo(mCurUIData);
			}
			if (UpgradeChild != null)
			{
				UpgradeChild.Hide();
			}
			if (BreakChild != null)
			{
				BreakChild.Hide();
			}
			break;
		case UEHostHorcrux.HorcruxStageType.Break:
			if (LockChild != null)
			{
				LockChild.Hide();
			}
			if (UpgradeChild != null)
			{
				UpgradeChild.Hide();
			}
			if (BreakChild != null)
			{
				BreakChild.Show();
				BreakChild.ResetHorcruxInfo(mCurUIData);
			}
			break;
		default:
			if (LockChild != null)
			{
				LockChild.Hide();
			}
			if (UpgradeChild != null)
			{
				UpgradeChild.Show();
				UpgradeChild.ResetHorcruxInfo(mCurUIData);
			}
			if (BreakChild != null)
			{
				BreakChild.Hide();
			}
			break;
		}
		if (mCurstageType != horStage)
		{
			if (mCurstageType == UEHostHorcrux.HorcruxStageType.Break)
			{
				PlayerBreakEffect(false);
			}
			if (horStage == UEHostHorcrux.HorcruxStageType.Break)
			{
				PlayerBreakEffect(true);
			}
			mCurstageType = horStage;
		}
	}

	public void UnlockHorcrux(uint horcruxId)
	{
		RefreshCellInfo(horcruxId);
		if (horcruxId == mCurSelectHorId)
		{
			RefreshUI();
		}
	}

	public void HorcruxBreakRe(uint horcruxId, bool success)
	{
		if (success)
		{
			RefreshUI();
			RefreshCellInfo(horcruxId);
		}
		else if (horcruxId == mCurSelectHorId)
		{
			UEUITools.PlayTween(this, mBreakFailTweenGroup);
			if (BreakEffectNode != null)
			{
				UEGlobal.GetUIMan().AddEffect(BreakEffectPath, BreakEffectNode.transform);
			}
			if (BreakChild != null)
			{
				BreakChild.BreakRe(horcruxId, success);
			}
		}
	}

	public void HorcruxUpgradeRe(uint horcruxId, int attrIndex)
	{
		RefreshCellInfo(horcruxId);
		if (horcruxId == mCurSelectHorId && mHorMan != null)
		{
			UEHostHorcrux.HorcruxStageType horStage = mHorMan.GetHorStage(mCurSelectHorId);
			if (horStage == UEHostHorcrux.HorcruxStageType.Break)
			{
				RefreshUI();
			}
			else if (UpgradeChild != null)
			{
				UpgradeChild.HorcruxUpgradeRe(horcruxId, attrIndex);
			}
		}
	}

	public void ActiveWeaponRe(uint oldHorcurxId, uint newHorcruxId)
	{
		RefreshCellInfo(oldHorcurxId);
		RefreshCellInfo(newHorcruxId);
		if (UpgradeChild != null)
		{
			UpgradeChild.RefreshActive();
		}
		if (BreakChild != null)
		{
			BreakChild.RefreshActive();
		}
	}

	public void RefreshCellInfo(uint horcruxId)
	{
		if (!(HorScrollView != null))
		{
			return;
		}
		for (int i = 0; i < HorScrollView.GetCellCount(); i++)
		{
			DlgHorcruxCell dlgHorcruxCell = HorScrollView.GetCell(i) as DlgHorcruxCell;
			if (dlgHorcruxCell != null && dlgHorcruxCell.GetHorId() == horcruxId)
			{
				dlgHorcruxCell.RefreshHorState();
				break;
			}
		}
	}

	private void PlayerBreakEffect(bool forward)
	{
		UEUITools.PlayTween(this, 9, forward);
		if (BreakEffectNode != null)
		{
			BreakEffectNode.SetActive(forward);
		}
	}
}
