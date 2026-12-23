using System.Collections.Generic;

public class DlgCommonCultivate : DlgPanel
{
	public DlgScrollView CultivatePackageView;

	private UECommonCultivateMan mCommonCultivateMan;

	private UECommonCultivate mCommonCultivate;

	private UECommonCultivateDef.CultivateStorageType mStorage;

	private List<UECultivateInfo> mCultivateInfos;

	private UECultivateInfo mCurSelectCultivateInfo;

	private int mDisplayType;

	public override void OnInit()
	{
		base.OnInit();
		if (CultivatePackageView != null)
		{
			CultivatePackageView.Init(0, null);
			CultivatePackageView.UpdateView();
		}
	}

	public void Init(UECommonCultivateDef.CultivateStorageType storage, int displayType = 0)
	{
		mStorage = storage;
		mDisplayType = displayType;
		mCommonCultivateMan = UEGlobal.GetCommonCultivateMan();
		if (mCommonCultivateMan == null)
		{
			return;
		}
		mCommonCultivate = mCommonCultivateMan.GetCommonCultivate(storage);
		if (mCommonCultivate != null)
		{
			mCultivateInfos = mCommonCultivate.GetCultivateInfos(displayType);
			if (CultivatePackageView != null)
			{
				CultivatePackageView.Init(mCultivateInfos.Count, OnCreateCultivatePackageCell, OnSelectCultivatePackageCell);
				CultivatePackageView.UpdateView(0);
			}
		}
	}

	private void OnCreateCultivatePackageCell(DlgGridCell cell, int index)
	{
		DlgCommonCultivateCell dlgCommonCultivateCell = cell as DlgCommonCultivateCell;
		if (dlgCommonCultivateCell != null)
		{
			dlgCommonCultivateCell.Init(mCultivateInfos[index]);
		}
	}

	private void OnSelectCultivatePackageCell(DlgGridCell cell, int index)
	{
		mCurSelectCultivateInfo = mCultivateInfos[index];
		RefreshInfoView();
	}

	private void RefreshInfoView()
	{
		DlgCommonCultivateInfo dialog = GetDialog<DlgCommonCultivateInfo>();
		if (dialog != null)
		{
			dialog.SetInfo(mCurSelectCultivateInfo);
		}
	}

	public void UpgradeRe(uint stroage, uint cultivateId, int index)
	{
		RefreshPackageCell(cultivateId);
		uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCurSelectCultivateInfo.Storage);
		if (commonCultivateStorageId != stroage || mCurSelectCultivateInfo.CultivateId != cultivateId)
		{
			return;
		}
		if (mCurSelectCultivateInfo.StateType == UECultivateInfo.CultivateState.Break)
		{
			RefreshCellInfo(stroage, cultivateId);
			return;
		}
		DlgCommonCultivateUpgradeChild dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateUpgradeChild>();
		if (dialog != null)
		{
			dialog.CultivateUpgradeRe(stroage, cultivateId, index);
		}
	}

	public void BreakRe(bool isSuccess, uint stroage, uint cultivateId)
	{
		RefreshPackageCell(cultivateId);
		if (isSuccess)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			RefreshCellInfo(stroage, cultivateId);
			return;
		}
		uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCurSelectCultivateInfo.Storage);
		if (commonCultivateStorageId == stroage && mCurSelectCultivateInfo.CultivateId == cultivateId)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_FAIL"), DlgTipMan.MessageType.SUCCES);
			DlgCommonCultivateInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateInfo>();
			if (dialog != null)
			{
				dialog.BreakRe(isSuccess);
			}
			DlgCommonCultivateBreakChild dialog2 = UEGlobal.GetUIMan().GetDialog<DlgCommonCultivateBreakChild>();
			if (dialog2 != null)
			{
				dialog2.BreakRe(isSuccess);
			}
		}
	}

	public void UnlockRe(uint stroage, uint cultivateId)
	{
		if (mCommonCultivate.IsOpenSort)
		{
			mCultivateInfos = mCommonCultivate.GetCultivateInfos(mDisplayType);
			int index = 0;
			for (int i = 0; i < mCultivateInfos.Count; i++)
			{
				if (mCultivateInfos[i].CultivateId == cultivateId)
				{
					index = i;
					break;
				}
			}
			if (CultivatePackageView != null)
			{
				CultivatePackageView.Init(mCultivateInfos.Count, OnCreateCultivatePackageCell, OnSelectCultivatePackageCell);
				CultivatePackageView.UpdateView();
				CultivatePackageView.SelectAndScrollToCell(index);
			}
		}
		else
		{
			RefreshPackageCell(cultivateId);
			RefreshCellInfo(stroage, cultivateId);
		}
	}

	public bool RefreshCellInfo(uint stroage, uint cultivateId)
	{
		uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCurSelectCultivateInfo.Storage);
		if (commonCultivateStorageId != stroage)
		{
			return false;
		}
		if (mCurSelectCultivateInfo.CultivateId != cultivateId)
		{
			return false;
		}
		RefreshInfoView();
		return true;
	}

	public void RefreshPackageCell(uint cultivateId)
	{
		if (mCultivateInfos == null || CultivatePackageView == null)
		{
			return;
		}
		for (int i = 0; i < mCultivateInfos.Count; i++)
		{
			if (mCultivateInfos[i].CultivateId == cultivateId)
			{
				DlgCommonCultivateCell dlgCommonCultivateCell = CultivatePackageView.GetCell(i) as DlgCommonCultivateCell;
				if (dlgCommonCultivateCell != null)
				{
					dlgCommonCultivateCell.RefreshHorState();
				}
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (mCultivateInfos == null)
		{
			return;
		}
		for (int i = 0; i < mCultivateInfos.Count; i++)
		{
			if (mCultivateInfos[i].CultivateId == num)
			{
				SelectCell(i);
				break;
			}
		}
	}

	private void SelectCell(int index)
	{
		if (CultivatePackageView != null)
		{
			CultivatePackageView.SelectCell(index);
		}
	}
}
