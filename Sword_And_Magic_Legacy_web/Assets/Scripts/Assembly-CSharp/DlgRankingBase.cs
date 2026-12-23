using System.Collections.Generic;
using GNET;

public class DlgRankingBase : DlgPanel
{
	public DlgScrollView _scrollView;

	public DlgButton _nextPageBtn;

	public DlgButton _lastPageBtn;

	public UILabel _pageLabel;

	public UILabel _hostRank;

	public UILabel _noDataNotice;

	protected Dictionary<int, GetIntimeTop_Re> _data = new Dictionary<int, GetIntimeTop_Re>();

	protected int curIndex;

	protected int PAGE_CELL_COUNT = 20;

	protected int MAX_PAGE_COUNT = 1;

	protected int REQUEST_ID = -1;

	public override void OnInit()
	{
		base.OnInit();
		curIndex = 0;
		if (_scrollView != null)
		{
			_scrollView.Init(0, OnCreateScrollCell);
			_scrollView.UpdateView();
		}
		if (_nextPageBtn != null)
		{
			_nextPageBtn.SetOnClickCallback(OnClickNextPageBtnCallBack);
		}
		if (_lastPageBtn != null)
		{
			_lastPageBtn.SetOnClickCallback(OnClicLastPageBtnCallBack);
		}
		if (_hostRank != null)
		{
			_hostRank.text = "0";
		}
		if ((bool)_noDataNotice)
		{
			_noDataNotice.gameObject.SetActive(false);
		}
	}

	public void Init(int requestID)
	{
		_data.Clear();
		REQUEST_ID = requestID;
		ShowCurPage();
	}

	protected void OnClickNextPageBtnCallBack()
	{
		if (curIndex + 1 < MAX_PAGE_COUNT)
		{
			curIndex++;
			UpdatePageIndexShow();
			ShowCurPage();
		}
	}

	protected void OnClicLastPageBtnCallBack()
	{
		if (curIndex > 0)
		{
			curIndex--;
			UpdatePageIndexShow();
			ShowCurPage();
		}
	}

	protected void ShowCurPage()
	{
		if (_data.ContainsKey(curIndex))
		{
			RefreshUI();
		}
		else
		{
			RequestPageData(curIndex);
		}
		int num = curIndex - 1;
		if (num >= 0 && num < MAX_PAGE_COUNT && !_data.ContainsKey(num))
		{
			RequestPageData(num);
		}
		int num2 = curIndex + 1;
		if (num2 >= 0 && num2 < MAX_PAGE_COUNT && !_data.ContainsKey(num2))
		{
			RequestPageData(num2);
		}
	}

	protected virtual void OnCreateScrollCell(DlgGridCell item, int index)
	{
	}

	protected virtual void RequestPageData(int pageIndex)
	{
	}

	public void RequestCurPageData()
	{
		RequestPageData(curIndex);
	}

	public void HandleRankingData(GetIntimeTop_Re data)
	{
		if (data != null && _data != null)
		{
			if (_data.ContainsKey(data.pageid))
			{
				_data[data.pageid] = data;
			}
			else
			{
				_data.Add(data.pageid, data);
			}
			if (data.maxsize > 0)
			{
				MAX_PAGE_COUNT = ((data.maxsize % PAGE_CELL_COUNT != 0) ? (data.maxsize / PAGE_CELL_COUNT + 1) : (data.maxsize / PAGE_CELL_COUNT));
			}
			UpdatePageIndexShow();
			if (curIndex == data.pageid)
			{
				RefreshUI();
			}
		}
	}

	private void UpdatePageIndexShow()
	{
		_pageLabel.text = string.Format(UEGlobal.GetString("RANK_PAGE_INDEX"), (curIndex + 1).ToString(), MAX_PAGE_COUNT.ToString());
	}

	protected void RefreshUI()
	{
		RefreshPageBtn();
		if (!(_scrollView != null) || !_data.ContainsKey(curIndex) || _data[curIndex] == null)
		{
			return;
		}
		if (_data[curIndex].items.Count == 0)
		{
			if (_noDataNotice != null)
			{
				_noDataNotice.gameObject.SetActive(true);
			}
		}
		else if ((bool)_noDataNotice)
		{
			_noDataNotice.gameObject.SetActive(false);
		}
		_scrollView.Init(_data[curIndex].items.Count, OnCreateScrollCell);
		_scrollView.UpdateView();
		if (_hostRank != null)
		{
			if (_data[curIndex].selfrank == 0)
			{
				_hostRank.text = UEGlobal.GetString("NO_RANK");
			}
			else
			{
				_hostRank.text = _data[curIndex].selfrank.ToString();
			}
		}
	}

	public void RefreshPageBtn()
	{
		if (MAX_PAGE_COUNT == 1)
		{
			_nextPageBtn.SetEnable(false);
			_lastPageBtn.SetEnable(false);
		}
		else if (curIndex == 0)
		{
			_lastPageBtn.SetEnable(false);
			_nextPageBtn.SetEnable(true);
		}
		else if (curIndex + 1 == MAX_PAGE_COUNT)
		{
			_lastPageBtn.SetEnable(true);
			_nextPageBtn.SetEnable(false);
		}
		else
		{
			_lastPageBtn.SetEnable(true);
			_nextPageBtn.SetEnable(true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_data = null;
	}
}
