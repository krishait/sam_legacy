using UnityEngine;

[ExecuteInEditMode]
public class DlgGridView : DlgDynGridViewBase
{
	public Vector2 _cellSize;

	public bool _isUpForward;

	public bool _isCenterAlign;

	protected override void ChangeCellContainer()
	{
		base.ChangeCellContainer();
		DlgGrid dlgGrid = _uiGridBase as DlgGrid;
		if (dlgGrid != null)
		{
			dlgGrid.cellWidth = _cellSize.x;
			dlgGrid.cellHeight = _cellSize.y;
			if (_isUpForward)
			{
				dlgGrid.pivot = UIWidget.Pivot.BottomLeft;
			}
			else
			{
				dlgGrid.pivot = UIWidget.Pivot.TopLeft;
			}
			dlgGrid.centerAlign = _isCenterAlign;
		}
	}
}
