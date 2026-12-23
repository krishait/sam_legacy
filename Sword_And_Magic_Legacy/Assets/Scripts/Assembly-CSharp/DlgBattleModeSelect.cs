public class DlgBattleModeSelect : DlgPanel
{
	public delegate void CellDelegate(DlgBattleModeCell cell, int index);

	public DlgBattleModeCell[] cells;

	private CellDelegate onselectcell;

	public void InitModelSelect(DlgBattle battle, CellDelegate oncreate, CellDelegate onselect)
	{
		if (cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Length; i++)
		{
			if (cells[i] != null)
			{
				cells[i].InitCell(this, i);
				if (oncreate != null)
				{
					oncreate(cells[i], i);
				}
			}
		}
		onselectcell = onselect;
	}

	public void OnCellClick(DlgBattleModeCell cell, int index)
	{
		if (onselectcell != null)
		{
			onselectcell(cell, index);
		}
	}

	public void UnCheckOtherCellBut(int index)
	{
		if (cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Length; i++)
		{
			if (cells[i] != null && i != index)
			{
				cells[i].SetSelectEffect(false);
			}
		}
	}

	public void SelectModeCell(int index)
	{
		if (cells != null && index >= 0 && index <= cells.Length && cells[index] != null && cells[index].checkbox != null)
		{
			cells[index].SimulateCellClick();
		}
	}

	protected override void CloseButtonOnClick()
	{
		Close();
	}
}
