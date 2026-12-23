using UnityEngine;

public class DlgEndlessScrollView : DlgScrollView
{
	public override void ScrollToCell(int index, bool withAnim = false)
	{
		if (GetMaxPerRow() < mCellCount)
		{
			Vector2 cellPosFirst;
			Vector2 cellPosLast;
			GetCellPos(out cellPosFirst, out cellPosLast);
			mCenterOnPosition.springStrength = ((!withAnim) ? 200000f : _scrollSpeed);
			mCenterOnPosition.CenterOn(mCellList[index].transform, cellPosFirst);
		}
	}

	protected override void ChangeCellContainer()
	{
		base.ChangeCellContainer();
		DlgWrapContent dlgWrapContent = _uiGridBase as DlgWrapContent;
		if (dlgWrapContent != null)
		{
			if (_direction == ViewDirection.Horizontal)
			{
				dlgWrapContent.itemSize = (int)_cellSize.x;
			}
			else if (_direction == ViewDirection.Vertical)
			{
				dlgWrapContent.itemSize = (int)_cellSize.y;
			}
		}
	}

	protected override void ChangeView()
	{
		base.ChangeView();
		_rowCount = 1;
		_scrollBarType = ScrollBarShowType.NotDisplay;
	}
}
