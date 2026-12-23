using System.Collections.Generic;

public class DlgSkin : DlgPanel
{
	public DlgScrollView _scrollView;

	private List<UIDataSkin> mDatas;

	public override void OnInit()
	{
		base.OnInit();
		mDatas = ((UEGlobal.GetUserSkin() == null) ? null : UEGlobal.GetUserSkin().GetHostSkins());
		if (_scrollView != null && mDatas != null)
		{
			_scrollView.NotSelectIfIndexSame = true;
			_scrollView.Init(mDatas.Count, OnCreateScrollCell, OnSelectScrollCell);
			_scrollView.UpdateView(GetHostSkinIndex());
		}
	}

	private int GetHostSkinIndex()
	{
		if (mDatas != null && UEGlobal.GetHostPlayer() != null)
		{
			for (int i = 0; i < mDatas.Count; i++)
			{
				if (mDatas[i] != null && mDatas[i].tid == UEGlobal.GetHostPlayer().SkinID)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void UpdateView()
	{
		if (_scrollView != null)
		{
			_scrollView.NotSelectIfIndexSame = false;
			_scrollView.UpdateView(_scrollView.CurSelectlIndex);
			_scrollView.NotSelectIfIndexSame = true;
			_scrollView.SelectAndScrollToCell(_scrollView.CurSelectlIndex);
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgSkinCell dlgSkinCell = cell as DlgSkinCell;
		if (dlgSkinCell != null && mDatas != null && mDatas.Count > index)
		{
			dlgSkinCell.Init(mDatas[index]);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgSkinCell dlgSkinCell = cell as DlgSkinCell;
		if (dlgSkinCell == null || dlgSkinCell.BaseConf == null)
		{
			return;
		}
		DlgSkinDemoPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgSkinDemoPlayer>();
		if (dialog != null)
		{
			dialog.Init(dlgSkinCell.SkinUIData.tid);
		}
		if (dlgSkinCell.BaseConf.unlock_type == 1)
		{
			DlgSkinFashion dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkinFashion>();
			if (dialog2 != null)
			{
				dialog2.Hide();
			}
			DlgSkinDetail dialog3 = UEGlobal.GetUIMan().GetDialog<DlgSkinDetail>();
			if (dialog3 != null)
			{
				dialog3.Init(dlgSkinCell);
				dialog3.Show();
				uint num = ((dlgSkinCell.BaseConf != null) ? dlgSkinCell.BaseConf.id : 0u);
			}
		}
		else
		{
			DlgSkinDetail dialog4 = UEGlobal.GetUIMan().GetDialog<DlgSkinDetail>();
			if (dialog4 != null)
			{
				dialog4.Hide();
			}
			DlgSkinFashion dialog5 = UEGlobal.GetUIMan().GetDialog<DlgSkinFashion>();
			if (dialog5 != null)
			{
				dialog5.Show();
				dialog5.Init(dlgSkinCell.SkinUIData.tid);
				uint num2 = ((dlgSkinCell.BaseConf != null) ? dlgSkinCell.BaseConf.id : 0u);
			}
		}
	}

	public void SelectSkin(uint skinID)
	{
		if (mDatas == null)
		{
			return;
		}
		for (int i = 0; i < mDatas.Count; i++)
		{
			if (mDatas[i] != null && mDatas[i].tid == skinID)
			{
				if (_scrollView != null)
				{
					_scrollView.SelectAndScrollToCell(i);
				}
				break;
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		uint skinID = uint.Parse(str);
		SelectSkin(skinID);
	}

	public void Refresh()
	{
		if (_scrollView != null)
		{
			_scrollView.ReselectCurCell();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().StopCurAction(UEQuickActionMan.ActionType.UNLOCK_SKIN);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mDatas = null;
	}
}
