using System.Collections.Generic;
using UEServantDef;
using UnityEngine;

public class DlgServantCollection : DlgPanel
{
	public DlgScrollView AllItemsView;

	public DlgGridView SortView;

	public DlgButton BackBtn;

	public DlgButton SortBtn;

	public UILabel SortLabel;

	private string[] mSortTabNames;

	public DlgButton FightBtn;

	public DlgContainer FightTabViewRoot;

	public DlgTabView FightTabView;

	public UILabel FightTypeLabel;

	public DlgServantCell TweenCell;

	public float TweenAlphaTime = 0.2f;

	public float TweenPosTime = 1f;

	private string[] mFightTabNames;

	public override void OnInit()
	{
		base.OnInit();
		if (BackBtn != null)
		{
			BackBtn.SetOnClickCallback(BackBtnOnClick);
			BackBtn.Show(false);
		}
		if (SortBtn != null)
		{
			SortBtn.SetOnClickCallback(SortBtnOnClick);
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		if (AllItemsView != null)
		{
			AllItemsView.Init(hostServant.LstServantItem.Count, OnCreateItemCell, OnSelectItemCell);
			AllItemsView.SetOnLongPressCallback(OnLongPressItemCell);
		}
		mSortTabNames = new string[5];
		for (int i = 0; i < mSortTabNames.Length; i++)
		{
			if (i == 0)
			{
				mSortTabNames[i] = UEGlobal.GetString("SERVANT_COLLECT_SORT_TAB" + i);
			}
			else
			{
				mSortTabNames[i] = UEGlobal.GetString("SERVANT_COLLECT_SORT_TAB" + (i + 1));
			}
		}
		if (SortView != null)
		{
			SortView.Init(mSortTabNames.Length, OnCreateTabSort, OnSelectTabSort);
			SortView.UpdateView();
			SortView.SelectCell(GetCurSortTabIndex(), false);
			SortView.Hide();
		}
		if (FightBtn != null)
		{
			FightBtn.SetOnClickCallback(FightBtnOnClick);
		}
		mFightTabNames = new string[5];
		for (int j = 0; j < mFightTabNames.Length; j++)
		{
			mFightTabNames[j] = UEGlobal.GetString("SERVANT_SORT_TAB" + (j + 1));
		}
		if (FightTabView != null)
		{
			FightTabView.Init(mFightTabNames, OnSelectFightTabSort);
			FightTabView.UpdateView();
		}
		if (FightTabViewRoot != null)
		{
			FightTabViewRoot.Hide();
		}
		if (TweenCell != null)
		{
			TweenCell.Hide();
		}
		UpdateView(true, false);
		UpdateSummonView();
	}

	private void OnCreateTabSort(DlgGridCell cell, int index)
	{
		if (!(cell == null))
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = mSortTabNames[index];
			}
			UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
			if (!(cellComponent2 != null))
			{
			}
		}
	}

	private void OnSelectTabSort(DlgGridCell cell, int index)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			if (index == 0)
			{
				hostServant.SortItemList(SORT_TYPE.SORT_BY_DEFAULT, true);
			}
			else
			{
				hostServant.SortItemList((SORT_TYPE)(index + 1), true);
			}
			UpdateView(false, false);
			if (SortView != null)
			{
				SortView.Hide();
			}
			UpdateSummonView();
		}
	}

	public void UpdateView(bool needResort = false, bool updateContentOnly = true)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		if (needResort)
		{
			hostServant.SortItemList(hostServant.CurSortType, true);
		}
		if (AllItemsView != null)
		{
			if (!updateContentOnly)
			{
				AllItemsView.UpdateView();
			}
			else
			{
				AllItemsView.UpdateViewOnly();
			}
		}
		if (SortLabel != null)
		{
			int curSortTabIndex = GetCurSortTabIndex();
			SortLabel.text = ((curSortTabIndex < 0 || curSortTabIndex >= mSortTabNames.Length) ? string.Empty : mSortTabNames[curSortTabIndex]);
		}
	}

	public void UpdateSummonView()
	{
		DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		if (FightTypeLabel != null)
		{
			int num = (int)(GetCurFightSortType() - 1);
			if (mFightTabNames != null && num >= 0 && num < mFightTabNames.Length)
			{
				FightTypeLabel.text = mFightTabNames[num];
			}
		}
		if (FightTabView != null)
		{
			FightTabView.SelectCell((int)(GetCurFightSortType() - 1), false);
		}
	}

	private SORT_TYPE GetCurFightSortType()
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return SORT_TYPE.SORT_BY_STAR;
		}
		if (hostServant.CurSortType == SORT_TYPE.SORT_BY_DEFAULT || hostServant.CurSortType == SORT_TYPE.SORT_NULL)
		{
			return SORT_TYPE.SORT_BY_STAR;
		}
		return hostServant.CurSortType;
	}

	private int GetCurSortTabIndex()
	{
		if (UEGlobal.GetHostServant() == null || UEGlobal.GetHostServant().CurSortType <= SORT_TYPE.SORT_BY_STAR)
		{
			return 0;
		}
		return (int)(UEGlobal.GetHostServant().CurSortType - 1);
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			DlgServantCollectionCell dlgServantCollectionCell = cell as DlgServantCollectionCell;
			if (dlgServantCollectionCell != null)
			{
				dlgServantCollectionCell.Init(hostServant.LstServantItem[index]);
				dlgServantCollectionCell.ShowActive();
			}
		}
	}

	private void OnSelectItemCell(DlgGridCell cell, int index)
	{
		DlgServantCollectionCell dlgServantCollectionCell = cell as DlgServantCollectionCell;
		if (dlgServantCollectionCell == null)
		{
			return;
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (dlgServantCollectionCell.CanSummon())
		{
			UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
			if (coolTimeMan != null)
			{
				UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(8);
				if (coolTime != null && coolTime.CurTime <= 0)
				{
					hostServant.RequestSummonServant(dlgServantCollectionCell.Item.BaseConf.id);
					PlayTweenCell(index, hostServant.GetFreeSummonSlot(), true);
				}
			}
		}
		else
		{
			OpenServantInfo(dlgServantCollectionCell);
		}
	}

	private void OnLongPressItemCell(DlgGridCell cell, int index)
	{
		DlgServantCollectionCell dlgServantCollectionCell = cell as DlgServantCollectionCell;
		if (dlgServantCollectionCell != null)
		{
			OpenServantInfo(dlgServantCollectionCell);
		}
	}

	public void OpenServantInfo(DlgServantCollectionCell servantCell)
	{
		if (!(servantCell != null) || servantCell.Item == null || servantCell.Item.BaseConf == null)
		{
			return;
		}
		DlgServantInfo dlgServantInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantInfo>();
		if (dlgServantInfo != null)
		{
			dlgServantInfo.UpdateView(servantCell.Item.BaseConf.id);
			if (AllItemsView != null)
			{
				AllItemsView.Hide();
			}
			if (SortBtn != null)
			{
				SortBtn.Hide();
			}
			if (BackBtn != null)
			{
				BackBtn.Show(true);
			}
			if (SortView != null)
			{
				SortView.Hide();
			}
			if (FightBtn != null)
			{
				FightBtn.Hide();
			}
			if (FightTabViewRoot != null)
			{
				FightTabViewRoot.Hide();
			}
		}
	}

	private void BackBtnOnClick()
	{
		if (AllItemsView != null)
		{
			AllItemsView.Show();
		}
		if (SortBtn != null)
		{
			SortBtn.Show();
		}
		UEGlobal.GetUIMan().CloseDialog<DlgServantInfo>();
		if (BackBtn != null)
		{
			BackBtn.Show(false);
		}
		if (FightBtn != null)
		{
			FightBtn.Show();
		}
		UpdateView();
	}

	private void SortBtnOnClick()
	{
		if (FightTabViewRoot != null)
		{
			FightTabViewRoot.Hide();
		}
		if (SortView != null)
		{
			SortView.ToggleShow();
		}
		if (SortView.IsShow())
		{
			UEUITools.PlayTween(SortView.gameObject, 1);
		}
	}

	private void FightBtnOnClick()
	{
		if (SortView != null)
		{
			SortView.Hide();
		}
		if (FightTabViewRoot != null)
		{
			FightTabViewRoot.ToggleShow();
			if (FightTabViewRoot.IsShow())
			{
				UEUITools.PlayTween(FightTabViewRoot.gameObject, 1);
			}
		}
	}

	private void OnSelectFightTabSort(DlgGridCell cell, int index)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			SORT_TYPE sorttype = (SORT_TYPE)(index + 1);
			hostServant.AutoSummonServant(sorttype);
			UpdateSummonView();
		}
	}

	public void PlayTweenCell(int fromIndex, int toIndex, bool isSummon)
	{
		if (TweenCell != null && TweenCell.IsShow())
		{
			return;
		}
		DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
		if (!(AllItemsView == null) && !(dialog == null) && !(dialog.ServantFightView == null))
		{
			DlgServantCell dlgServantCell;
			DlgServantCell dlgServantCell2;
			if (isSummon)
			{
				dlgServantCell = AllItemsView.GetCell(fromIndex) as DlgServantCell;
				dlgServantCell2 = dialog.ServantFightView.GetCell(toIndex) as DlgServantCell;
			}
			else
			{
				dlgServantCell2 = AllItemsView.GetCell(toIndex) as DlgServantCell;
				dlgServantCell = dialog.ServantFightView.GetCell(fromIndex) as DlgServantCell;
			}
			if (!(dlgServantCell == null) && !(dlgServantCell2 == null) && TweenCell != null)
			{
				TweenCell.Init(dlgServantCell.Item);
				TweenCell.Show();
				StartToChange(TweenCell.transform, dlgServantCell.GetCenterPos(), dlgServantCell2.GetCenterPos());
			}
		}
	}

	public void StartToChange(Transform trans, Vector3 from, Vector3 to)
	{
		UIChangeAlpha orAddComponent = UEMonoTools.GetOrAddComponent<UIChangeAlpha>(trans.gameObject);
		orAddComponent.Reset();
		orAddComponent.target = trans;
		orAddComponent.totalTime = TweenAlphaTime;
		orAddComponent.delay = 0f;
		orAddComponent.changeDirection = UIChangeBase.ChangeDirection.Reverse;
		orAddComponent.eventReceiver = base.gameObject;
		orAddComponent.callWhenFinished = "OnChangeStoped";
		orAddComponent.StartToChange();
		UIChangePosition orAddComponent2 = UEMonoTools.GetOrAddComponent<UIChangePosition>(trans.gameObject);
		orAddComponent2.Reset();
		orAddComponent2.isLocal = false;
		orAddComponent2.fromPostion = from;
		orAddComponent2.toPostion = to;
		orAddComponent2.target = trans;
		orAddComponent2.totalTime = TweenPosTime;
		orAddComponent2.delay = 0f;
		orAddComponent2.changeDirection = UIChangeBase.ChangeDirection.Forward;
		orAddComponent2.StartToChange();
	}

	private void OnChangeStoped()
	{
		if (TweenCell != null)
		{
			TweenCell.Hide();
		}
	}

	public override DlgCellBase GetCellByID(uint id)
	{
		if (AllItemsView != null)
		{
			List<DlgGridCell> cellList = AllItemsView.GetCellList();
			for (int i = 0; i < cellList.Count; i++)
			{
				if (cellList[i] != null)
				{
					DlgServantCollectionCell dlgServantCollectionCell = cellList[i] as DlgServantCollectionCell;
					if (dlgServantCollectionCell != null && dlgServantCollectionCell.Item != null && dlgServantCollectionCell.Item.GetID() == id)
					{
						return dlgServantCollectionCell;
					}
				}
			}
		}
		return null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (!string.IsNullOrEmpty(str))
		{
			uint result = 0u;
			uint.TryParse(str, out result);
			DlgServantCollectionCell dlgServantCollectionCell = GetCellByID(result) as DlgServantCollectionCell;
			if (dlgServantCollectionCell != null)
			{
				OpenServantInfo(dlgServantCollectionCell);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSortTabNames = null;
	}
}
