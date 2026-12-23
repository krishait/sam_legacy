using System.Collections.Generic;
using UEServantDef;
using UnityEngine;

public class DlgServantExpStone : DlgPanel
{
	public DlgScrollView ServantView;

	public GameObject NoServantObj;

	public DlgGridView StoneView;

	public List<UEHostServant.ServantItem> mServantItems;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetHostServant() != null)
		{
			mServantItems = UEGlobal.GetHostServant().GetActivedServants();
			if (ServantView != null && mServantItems != null)
			{
				ServantView.Init(mServantItems.Count, OnCreateItemCell, OnSelectItemCell);
				ServantView.UpdateView();
				SelectDefaultItem();
			}
			if (NoServantObj != null)
			{
				NoServantObj.SetActive(mServantItems != null && mServantItems.Count <= 0);
			}
			if (StoneView != null)
			{
				StoneView.Init(3, OnCreateStoneCell);
			}
			UpdateStone();
		}
	}

	private void OnCreateStoneCell(DlgGridCell cell, int index)
	{
		DlgServantStoneItemCell dlgServantStoneItemCell = cell as DlgServantStoneItemCell;
		if (dlgServantStoneItemCell != null)
		{
			dlgServantStoneItemCell.Init((ExpStoneType)index);
		}
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		DlgServantExpStoneCell dlgServantExpStoneCell = cell as DlgServantExpStoneCell;
		if (dlgServantExpStoneCell != null)
		{
			dlgServantExpStoneCell.Init(mServantItems[index]);
		}
	}

	private void OnSelectItemCell(DlgGridCell cell, int index)
	{
	}

	public void UpdateView()
	{
		UpdateStone();
	}

	private void UpdateStone()
	{
		if (StoneView != null)
		{
			StoneView.UpdateView();
		}
	}

	public void ShowAddExpResult(uint servantID, bool isLevelUp)
	{
		int num = -1;
		for (int i = 0; i < mServantItems.Count; i++)
		{
			if (mServantItems[i].GetID() == servantID)
			{
				num = i;
				break;
			}
		}
		if (num < 0 || !(ServantView != null))
		{
			return;
		}
		DlgServantExpStoneCell dlgServantExpStoneCell = ServantView.GetCell(num) as DlgServantExpStoneCell;
		if (dlgServantExpStoneCell != null && dlgServantExpStoneCell.Item != null)
		{
			if (!dlgServantExpStoneCell.IsInView())
			{
				ServantView.ScrollToCell(num);
			}
			dlgServantExpStoneCell.PlayEffect(isLevelUp);
		}
	}

	private void SelectDefaultItem()
	{
		DlgServantInfo dialog = UEGlobal.GetUIMan().GetDialog<DlgServantInfo>();
		int index = 0;
		if (dialog != null && dialog.Item != null)
		{
			for (int i = 0; i < mServantItems.Count; i++)
			{
				if (mServantItems[i].GetID() == dialog.Item.GetID())
				{
					index = i;
					break;
				}
			}
		}
		if (ServantView != null)
		{
			ServantView.SelectAndScrollToCell(index);
		}
	}

	public void UpdateItemExp(uint id)
	{
		if (!(ServantView != null))
		{
			return;
		}
		List<DlgGridCell> cellList = ServantView.GetCellList();
		if (cellList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgServantExpStoneCell dlgServantExpStoneCell = cellList[i] as DlgServantExpStoneCell;
			if (dlgServantExpStoneCell != null && dlgServantExpStoneCell.Item.GetID() == id)
			{
				dlgServantExpStoneCell.UpdateItemContent();
				break;
			}
		}
	}

	public void UpdateItem(UEHostServant.ServantItem item)
	{
		if (!(ServantView != null))
		{
			return;
		}
		List<DlgGridCell> cellList = ServantView.GetCellList();
		if (cellList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgServantExpStoneCell dlgServantExpStoneCell = cellList[i] as DlgServantExpStoneCell;
			if (dlgServantExpStoneCell != null && dlgServantExpStoneCell.Item.GetID() == item.GetID())
			{
				dlgServantExpStoneCell.Init(item);
				break;
			}
		}
	}
}
