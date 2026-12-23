using System.Collections.Generic;

public class DlgAdventureName : DlgPanel
{
	public DlgScrollView _scrollView;

	public DlgButton _allAttribute;

	public UILabel _allFightPower;

	private List<UETitleInfo> mTitleInfo;

	public override void OnInit()
	{
		base.OnInit();
		UETitleMan.Get().SortTitle();
		mTitleInfo = UETitleMan.Get().titleInfo;
		if (_scrollView != null)
		{
			_scrollView.Init(mTitleInfo.Count, OnCreateScrollCell, OnSelectScrollCell);
			_scrollView.UpdateView(0);
		}
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Title, false);
		}
		if (_allAttribute != null)
		{
			_allAttribute.SetOnClickCallback(OnClickAllAttributeBtn);
		}
		if (_allFightPower != null)
		{
			_allFightPower.text = UETitleMan.Get().GetAllHaveTitleFightPower().ToString();
		}
	}

	public void UpdateView()
	{
		if (_scrollView != null)
		{
			UETitleMan.Get().SortTitle();
			mTitleInfo = UETitleMan.Get().titleInfo;
			_scrollView.Init(mTitleInfo.Count, OnCreateScrollCell, OnSelectScrollCell);
			_scrollView.UpdateView(0);
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgAdventureNameCell dlgAdventureNameCell = cell as DlgAdventureNameCell;
		if (dlgAdventureNameCell != null)
		{
			dlgAdventureNameCell.Init(mTitleInfo[index]);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgAdventureNameCell dlgAdventureNameCell = cell as DlgAdventureNameCell;
		if (dlgAdventureNameCell != null)
		{
			DlgAdventureNameDetail dialog = UEGlobal.GetUIMan().GetDialog<DlgAdventureNameDetail>();
			if (dialog != null)
			{
				dialog.Init(dlgAdventureNameCell.info);
			}
			if (dlgAdventureNameCell.info.isRed)
			{
				int[] title = new int[1] { dlgAdventureNameCell.info.id };
				UEC2SCmd.TitleView(title);
				UETitleMan.Get().getTitleInfo(dlgAdventureNameCell.info.id).isRed = false;
				dlgAdventureNameCell.ShowRedPoint(false);
			}
		}
	}

	private void OnClickAllAttributeBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAdventureNameAllAttribute>();
	}

	public void SelectID(int id)
	{
		for (int i = 0; i < mTitleInfo.Count; i++)
		{
			if (mTitleInfo[i].id == id)
			{
				_scrollView.SelectAndScrollToCell(i);
				break;
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int id = int.Parse(str);
		SelectID(id);
	}
}
