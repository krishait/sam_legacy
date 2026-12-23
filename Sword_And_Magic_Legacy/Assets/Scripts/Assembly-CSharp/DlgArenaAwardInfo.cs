public class DlgArenaAwardInfo : DlgPanel
{
	public UILabel _curRank;

	public UILabel _curRankRange;

	public UILabel _diamondCount;

	public UILabel _moneyCount;

	public DlgScrollView _scrollView;

	public DlgButton _ruleBtn;

	public DlgButton JusticeBtn;

	private PVPLADDER_CONFIG _pvpConf;

	public void Init(int curRank)
	{
		_pvpConf = UEDataUtil.GetPVPLadderConfig();
		if (_pvpConf == null)
		{
			return;
		}
		if (_scrollView != null)
		{
			_scrollView.Init(_pvpConf.dataArray.Length, OnCreateScrollCell);
			_scrollView.UpdateView();
		}
		int curIndex = _pvpConf.GetCurIndex(curRank);
		if (curIndex >= 0)
		{
			if (_curRank != null)
			{
				_curRank.text = curRank.ToString();
			}
			int num = 1;
			if (curIndex - 1 > 0)
			{
				num = _pvpConf.dataArray[curIndex - 1].rank_limit + 1;
			}
			int rank_limit = _pvpConf.dataArray[curIndex].rank_limit;
			if (_curRankRange != null)
			{
				_curRankRange.text = string.Format(UEGlobal.GetString("ARENA_OFFLINE_AWARD_CUR_RANGE"), num.ToString(), rank_limit.ToString());
			}
			if (_diamondCount != null)
			{
				_diamondCount.text = _pvpConf.dataArray[curIndex].daily_award_cash.ToString();
			}
			if (_moneyCount != null)
			{
				_moneyCount.text = _pvpConf.dataArray[curIndex].daily_award_token.ToString();
			}
		}
		else
		{
			if (_curRank != null)
			{
				_curRank.text = UEGlobal.GetString("ARENA_OFFLINE_AWARD_NEW_PLAYER_LV");
			}
			if (_curRankRange != null)
			{
				_curRankRange.text = UEGlobal.GetString("ARENA_OFFLINE_AWARD_OUT_OF_RANGE");
			}
			if (_diamondCount != null)
			{
				_diamondCount.text = "0";
			}
			if (_moneyCount != null)
			{
				_moneyCount.text = "0";
			}
		}
		_ruleBtn.SetOnClickCallback(OpenArenaAwardDes);
		if (JusticeBtn != null)
		{
			JusticeBtn.SetOnClickCallback(JusticeBtnClickHandler);
		}
	}

	private void OpenArenaAwardDes()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArenaAwardDesc>();
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_pvpConf == null)
		{
			return;
		}
		DlgArenaAwardCell component = item.GetComponent<DlgArenaAwardCell>();
		if (component != null)
		{
			int num = 1;
			if (index - 1 >= 0)
			{
				num = _pvpConf.dataArray[index - 1].rank_limit + 1;
			}
			int rank_limit = _pvpConf.dataArray[index].rank_limit;
			string empty = string.Empty;
			empty = ((num != rank_limit) ? string.Format(UEGlobal.GetString("ARENA_OFFLINE_AWARD_CELL_RANGE1"), num.ToString(), rank_limit.ToString()) : string.Format(UEGlobal.GetString("ARENA_OFFLINE_AWARD_CELL_RANGE2"), num.ToString()));
			component.Init(empty, _pvpConf.dataArray[index].daily_award_cash, _pvpConf.dataArray[index].daily_award_token, index);
		}
	}

	private void JusticeBtnClickHandler()
	{
		UIUtility.ShowIvtrItemHover(1890u);
	}
}
