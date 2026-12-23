using System.Collections.Generic;
using UEServantDef;
using UnityEngine;

public class DlgServantSummon : DlgPanel
{
	public DlgScrollView AllItemsView;

	public DlgButton FightBtn;

	public DlgContainer SortViewRoot;

	public DlgTabView SortView;

	public UILabel SortTypeLabel;

	public DlgServantCell TweenCell;

	public float TweenAlphaTime = 0.2f;

	public float TweenPosTime = 1f;

	private string[] mTabNames;

	private List<UEHostServant.ServantItem> mServantItems;

	public override void OnInit()
	{
		base.OnInit();
		if (FightBtn != null)
		{
			FightBtn.SetOnClickCallback(FightBtnOnClick);
		}
		mTabNames = new string[5];
		for (int i = 0; i < mTabNames.Length; i++)
		{
			mTabNames[i] = UEGlobal.GetString("SERVANT_SORT_TAB" + (i + 1));
		}
		if (SortView != null)
		{
			SortView.Init(mTabNames, OnSelectTabSort);
			SortView.UpdateView();
		}
		if (SortViewRoot != null)
		{
			SortViewRoot.Hide();
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			hostServant.SortItemList(GetCurSortType());
			UpdateView();
			if (TweenCell != null)
			{
				TweenCell.Hide();
			}
		}
	}

	public void UpdateView()
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		mServantItems = hostServant.GetActivedServants();
		if (mServantItems != null && AllItemsView != null)
		{
			AllItemsView.Init(mServantItems.Count, OnCreateItemCell, OnSelectItemCell);
			AllItemsView.UpdateView();
		}
		DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		if (SortTypeLabel != null)
		{
			int num = (int)(GetCurSortType() - 1);
			if (mTabNames != null && num >= 0 && num < mTabNames.Length)
			{
				SortTypeLabel.text = mTabNames[num];
			}
		}
		if (SortView != null)
		{
			SortView.SelectCell((int)(GetCurSortType() - 1), false);
		}
	}

	private SORT_TYPE GetCurSortType()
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

	private void OnSelectTabSort(DlgGridCell cell, int index)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null)
		{
			SORT_TYPE sorttype = (SORT_TYPE)(index + 1);
			hostServant.AutoSummonServant(sorttype);
			UpdateView();
		}
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		DlgServantCollectionCell dlgServantCollectionCell = cell as DlgServantCollectionCell;
		if (dlgServantCollectionCell != null)
		{
			dlgServantCollectionCell.Init(mServantItems[index]);
			dlgServantCollectionCell.ShowCanSummon();
		}
	}

	private void OnSelectItemCell(DlgGridCell cell, int index)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		DlgServantCollectionCell dlgServantCollectionCell = cell as DlgServantCollectionCell;
		if (!(dlgServantCollectionCell != null) || dlgServantCollectionCell.Item == null || dlgServantCollectionCell.Item.BaseConf == null || !dlgServantCollectionCell.CanSummon())
		{
			return;
		}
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

	private void FightBtnOnClick()
	{
		if (AllItemsView != null)
		{
			SortViewRoot.ToggleShow();
			if (SortViewRoot.IsShow())
			{
				UEUITools.PlayTween(SortViewRoot.gameObject, 1);
			}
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

	private void OnChangeStoped()
	{
		if (TweenCell != null)
		{
			TweenCell.Hide();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mServantItems = null;
	}
}
