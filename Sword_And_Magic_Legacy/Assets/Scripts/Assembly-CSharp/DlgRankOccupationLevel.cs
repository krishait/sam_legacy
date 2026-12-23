using GNET.Rpcdata;

public class DlgRankOccupationLevel : DlgRankingBase
{
	protected override void RequestPageData(int pageIndex)
	{
		base.RequestPageData(pageIndex);
		UEC2SDlv.RequestRankList(UEGlobal.GetHostPlayerID(), REQUEST_ID + 2000, pageIndex);
	}

	protected override void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (!_data.ContainsKey(curIndex) || _data[curIndex] == null)
		{
			return;
		}
		DlgRankOccupationLevelCell dlgRankOccupationLevelCell = item as DlgRankOccupationLevelCell;
		if (!(dlgRankOccupationLevelCell != null))
		{
			return;
		}
		dlgRankOccupationLevelCell.Init(_data[curIndex].items[index] as TopItem, _data[curIndex].pageid * PAGE_CELL_COUNT + index + 1);
		if (index % 2 == 0)
		{
			if (dlgRankOccupationLevelCell.Back1 != null)
			{
				dlgRankOccupationLevelCell.Back1.SetActive(true);
			}
			if (dlgRankOccupationLevelCell.Back2 != null)
			{
				dlgRankOccupationLevelCell.Back2.SetActive(false);
			}
		}
		else
		{
			if (dlgRankOccupationLevelCell.Back1 != null)
			{
				dlgRankOccupationLevelCell.Back1.SetActive(false);
			}
			if (dlgRankOccupationLevelCell.Back2 != null)
			{
				dlgRankOccupationLevelCell.Back2.SetActive(true);
			}
		}
	}
}
