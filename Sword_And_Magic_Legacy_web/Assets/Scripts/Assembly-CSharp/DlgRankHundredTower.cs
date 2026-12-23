using GNET.Rpcdata;

public class DlgRankHundredTower : DlgRankingBase
{
	protected override void RequestPageData(int pageIndex)
	{
		base.RequestPageData(pageIndex);
		UEC2SDlv.RequestRankList(UEGlobal.GetHostPlayerID(), REQUEST_ID, pageIndex);
	}

	protected override void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (!_data.ContainsKey(curIndex) || _data[curIndex] == null)
		{
			return;
		}
		DlgRankHundredTowerCell dlgRankHundredTowerCell = item as DlgRankHundredTowerCell;
		if (!(dlgRankHundredTowerCell != null))
		{
			return;
		}
		dlgRankHundredTowerCell.Init(_data[curIndex].items[index] as TopItem, _data[curIndex].pageid * PAGE_CELL_COUNT + index + 1);
		if (index % 2 == 0)
		{
			if (dlgRankHundredTowerCell.Back1 != null)
			{
				dlgRankHundredTowerCell.Back1.SetActive(true);
			}
			if (dlgRankHundredTowerCell.Back2 != null)
			{
				dlgRankHundredTowerCell.Back2.SetActive(false);
			}
		}
		else
		{
			if (dlgRankHundredTowerCell.Back1 != null)
			{
				dlgRankHundredTowerCell.Back1.SetActive(false);
			}
			if (dlgRankHundredTowerCell.Back2 != null)
			{
				dlgRankHundredTowerCell.Back2.SetActive(true);
			}
		}
	}
}
