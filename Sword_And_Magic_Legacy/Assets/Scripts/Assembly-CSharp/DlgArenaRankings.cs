using GNET.Rpcdata;

public class DlgArenaRankings : DlgRankingBase
{
	protected override void RequestPageData(int pageIndex)
	{
		base.RequestPageData(pageIndex);
		UEC2SDlv.RequestRankList(UEGlobal.GetHostPlayerID(), 8001, pageIndex);
	}

	protected override void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_data.ContainsKey(curIndex) && _data[curIndex] != null)
		{
			DlgArenaRankingsCell component = item.GetComponent<DlgArenaRankingsCell>();
			if (component != null)
			{
				component.Init(_data[curIndex].items[index] as TopItem, _data[curIndex].pageid * PAGE_CELL_COUNT + index + 1, index);
			}
		}
	}
}
