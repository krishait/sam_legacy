using GNET.Rpcdata;

public class DlgRankFlower : DlgRankingBase
{
	public bool IsThisWeekRank()
	{
		return REQUEST_ID == 13;
	}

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
		DlgRankFlowerCell component = item.GetComponent<DlgRankFlowerCell>();
		if (!(component != null))
		{
			return;
		}
		component.Init(_data[curIndex].items[index] as TopItem, _data[curIndex].pageid * PAGE_CELL_COUNT + index + 1);
		if (index % 2 == 0)
		{
			if (component.Back1 != null)
			{
				component.Back1.SetActive(true);
			}
			if (component.Back2 != null)
			{
				component.Back2.SetActive(false);
			}
		}
		else
		{
			if (component.Back1 != null)
			{
				component.Back1.SetActive(false);
			}
			if (component.Back2 != null)
			{
				component.Back2.SetActive(true);
			}
		}
	}
}
