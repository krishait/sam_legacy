public class DlgTabView : DlgGridView
{
	protected string[] _tabNames;

	public override void OnInit()
	{
		base.OnInit();
		base.NotSelectIfIndexSame = true;
	}

	public void Init(string[] tabNames, DelegateCellEvent selectCellCallback = null)
	{
		_tabNames = tabNames;
		Init(_tabNames.Length, OnCreateGridCell, selectCellCallback);
	}

	public virtual void OnCreateGridCell(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			dlgTabCell.Init(_tabNames[index]);
		}
	}

	protected override void ChangeView()
	{
		base.ChangeView();
		_rowCount = 1;
	}
}
