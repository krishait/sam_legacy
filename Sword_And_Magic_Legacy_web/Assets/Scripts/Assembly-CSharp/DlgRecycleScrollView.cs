using UEEngine;
using UnityEngine;

public class DlgRecycleScrollView : DlgScrollView
{
	public UIWidget _scrollBound;

	private int mToSelectIndex = -1;

	private bool mIsToInvokeCallback = true;

	public override void OnInit()
	{
		base.OnInit();
		if (_scrollView != null)
		{
			_scrollView.disableDragIfFits = true;
		}
		DlgGridRecycle dlgGridRecycle = _uiGridBase as DlgGridRecycle;
		if (dlgGridRecycle != null)
		{
			dlgGridRecycle.onInitializeItem = OnInitializeItem;
			dlgGridRecycle.minIndex = 0;
			dlgGridRecycle.maxIndex = mCellCount - 1;
			dlgGridRecycle.cullContent = false;
		}
	}

	private void OnInitializeItem(GameObject go, int wrapIndex, int realIndex, bool isScroll)
	{
		if (isScroll)
		{
			InitCell(wrapIndex, realIndex, true);
		}
	}

	public override void Init(int cellCount, DelegateCellEvent createCellCallback, DelegateCellEvent selectCellCallback = null)
	{
		if (mScrollViewPanel == null)
		{
			mScrollViewPanel = _scrollView.GetComponent<UIPanel>();
		}
		if (mScrollViewPanel != null)
		{
			mScrollViewPanel.callOnMoveWhenClipRegionChangeThisTime = false;
		}
		base.Init(cellCount, createCellCallback, selectCellCallback);
	}

	protected override void InitCell(int index, int realIndex, bool checkCurSelect)
	{
		base.InitCell(index, realIndex, checkCurSelect);
		if (!mIsToInvokeCallback && mToSelectIndex == realIndex)
		{
			SelectCell(realIndex, false);
			mToSelectIndex = -1;
			mIsToInvokeCallback = true;
		}
	}

	public override void UpdateView(int defaultSelectedIndex = -1)
	{
		base.UpdateView(defaultSelectedIndex);
		_scrollView.panel.callOnMoveWhenClipRegionChangeThisTime = true;
	}

	public override void SelectAndScrollToCell(int index, bool withAnim = false, bool invokeCallback = true)
	{
		if (mCellList == null || index < 0 || index >= mCellCount)
		{
			UELogMan.LogError("_cellList == null || nIndex < 0 || nIndex >= mCellCount , index = " + index);
			return;
		}
		ScrollToCell(index, withAnim);
		SelectCell(index, invokeCallback);
		if (invokeCallback)
		{
			mDefaultSelectedIndex = index;
			return;
		}
		mToSelectIndex = index;
		mIsToInvokeCallback = invokeCallback;
	}

	protected override void OnCenterFinished()
	{
	}

	public override DlgGridCell AddCell()
	{
		UELogMan.LogWarning("Error : Only use for cell not full fill view, other invoke could cause terrible error !");
		return base.AddCell();
	}

	public override void RemoveCell(int index)
	{
		UELogMan.LogWarning("Error : Only use for cell not full fill view, other invoke could cause terrible error !");
		base.RemoveCell(index);
	}

	public override void RemoveCell(DlgGridCell cell)
	{
		UELogMan.LogWarning("Error : Only use for cell not full fill view, other invoke could cause terrible error !");
		base.RemoveCell(cell);
	}

	protected override bool CheckResourceReference()
	{
		if (!base.CheckResourceReference())
		{
			return false;
		}
		if (_scrollBound == null)
		{
			UELogMan.LogError("_scrollBound == null");
			return false;
		}
		InitScrollBound();
		return true;
	}

	private void InitScrollBound()
	{
		if (_scrollBound != null && _scrollView != null)
		{
			UEMonoTools.SetChildIdentity(_scrollView.gameObject, _scrollBound.gameObject);
			_scrollBound.pivot = UIWidget.Pivot.TopLeft;
			_scrollBound.transform.localPosition = _firstCellPos + new Vector2((0f - _cellSize.x) * 0.5f, _cellSize.y * 0.5f);
		}
	}

	protected override int ObjIndexToRealIndex(int objIndex)
	{
		if (mCellList != null && objIndex >= 0 && objIndex < mCellList.Count)
		{
			return mCellList[objIndex].Index;
		}
		return -1;
	}

	protected override int RealIndexToObjIndex(int realIndex)
	{
		if (mCellList != null)
		{
			for (int i = 0; i < mCellList.Count; i++)
			{
				if (mCellList[i] != null && mCellList[i].Index == realIndex)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected override string GetCellObjName(int index, int realIndex)
	{
		if (_sourceCellObj != null)
		{
			return index + "_" + realIndex + "_" + _sourceCellObj.gameObject.name;
		}
		return null;
	}

	protected override int HandleIndex(int index, bool isFirst)
	{
		int num = RealIndexToObjIndex(index);
		if (num < 0)
		{
			RefeshOutsideCells(index, isFirst);
			num = RealIndexToObjIndex(index);
		}
		return num;
	}

	protected void RefeshOutsideCells(int index, bool isFirst)
	{
		if (mCellList != null)
		{
			int num = index - index % _rowCount;
			int num2 = ((!isFirst) ? (num - _rowCount * GetCellPerRow()) : num);
			while (mCellList.Count + num2 >= mCellCount)
			{
				num2 -= GetCellPerRow();
			}
			DlgGridRecycle dlgGridRecycle = _uiGridBase as DlgGridRecycle;
			if (dlgGridRecycle != null)
			{
				dlgGridRecycle.ResetChildPositions(num2);
			}
			for (int i = 0; i < mCellList.Count; i++)
			{
				InitCell(i, num2 + i, true);
			}
		}
	}

	protected override int GetCreateCellCount()
	{
		return Mathf.Min((GetCellPerRow() + 1) * _rowCount, mCellCount);
	}

	public int GetLogicCellCount()
	{
		return mCellCount;
	}

	protected override void ChangeScrollbarShowType()
	{
		base.ChangeScrollbarShowType();
		if (_scrollBound != null)
		{
			_scrollBound.gameObject.SetActive(_scrollBarType != ScrollBarShowType.NotDisplay);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		HandleScrollBarBounds();
	}

	protected void HandleScrollBarBounds()
	{
		if (_scrollBound != null && _scrollBarType != ScrollBarShowType.NotDisplay)
		{
			int num = mCellCount / _rowCount + ((mCellCount % _rowCount > 0) ? 1 : 0);
			if (_direction == ViewDirection.Horizontal)
			{
				_scrollBound.height = Mathf.RoundToInt(_cellSize.y) * _rowCount;
				_scrollBound.width = Mathf.RoundToInt(_cellSize.x) * num;
			}
			else
			{
				_scrollBound.width = Mathf.RoundToInt(_cellSize.x) * _rowCount;
				_scrollBound.height = Mathf.RoundToInt(_cellSize.y) * num;
			}
		}
	}
}
