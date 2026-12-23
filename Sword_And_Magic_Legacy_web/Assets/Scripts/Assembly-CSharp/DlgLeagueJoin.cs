using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;

public class DlgLeagueJoin : DlgPanel
{
	public DlgScrollView LeaguesScrollView;

	public DlgButton OneKeyJoinBtn;

	public DlgButton CreateBtn;

	public UILabel TipLabel;

	public DlgButton PageDownBtn;

	public DlgButton PageUpBtn;

	public UILabel PageLabel;

	public uint Page;

	public uint PageTotal;

	public List<DlgLeagueJoinCell> CellList = new List<DlgLeagueJoinCell>();

	private RpcDataVector<LeagueBasicInfo> mLeagues;

	public override void OnInit()
	{
		base.OnInit();
		if (OneKeyJoinBtn != null)
		{
			OneKeyJoinBtn.SetOnClickCallback(OneKeyJoinBtnOnClick);
		}
		if (CreateBtn != null)
		{
			CreateBtn.SetOnClickCallback(CreateBtnOnClick);
		}
	}

	public void Init(RpcDataVector<LeagueBasicInfo> leagues, uint page, uint page_total)
	{
		Page = page;
		PageTotal = page_total;
		mLeagues = leagues;
		if (mLeagues.Count == 0 && TipLabel != null)
		{
			TipLabel.gameObject.SetActive(true);
		}
		else if (TipLabel != null)
		{
			TipLabel.gameObject.SetActive(false);
		}
		if (PageLabel != null)
		{
			PageLabel.text = string.Format("{0}/{1}", page + 1, page_total);
		}
		if (PageUpBtn != null)
		{
			if (Page == 0)
			{
				PageUpBtn.SetEnable(false);
			}
			else
			{
				PageUpBtn.SetEnable(true);
			}
			PageUpBtn.SetOnClickCallback(OnPageUpClicked);
		}
		if (PageDownBtn != null)
		{
			if (Page + 1 == PageTotal)
			{
				PageDownBtn.SetEnable(false);
			}
			else
			{
				PageDownBtn.SetEnable(true);
			}
			PageDownBtn.SetOnClickCallback(OnPageDownClicked);
		}
		bool flag = true;
		for (int i = 0; i < mLeagues.Count; i++)
		{
			LeagueBasicInfo leagueBasicInfo = mLeagues[i] as LeagueBasicInfo;
			uint status = leagueBasicInfo.status;
			if ((status & 8) == 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			OneKeyJoinBtn.SetEnable(false);
		}
		CellList.Clear();
		LeaguesScrollView.Init(mLeagues.Count, OnCreateGridCell);
		LeaguesScrollView.UpdateView();
	}

	private void OnCreateGridCell(DlgGridCell cell, int index)
	{
		DlgLeagueJoinCell dlgLeagueJoinCell = cell as DlgLeagueJoinCell;
		if (!(dlgLeagueJoinCell != null))
		{
			return;
		}
		CellList.Add(dlgLeagueJoinCell);
		dlgLeagueJoinCell.Init(mLeagues[index] as LeagueBasicInfo);
		if (index % 2 == 0)
		{
			if (dlgLeagueJoinCell.Back1 != null)
			{
				dlgLeagueJoinCell.Back1.SetActive(true);
			}
			if (dlgLeagueJoinCell.Back2 != null)
			{
				dlgLeagueJoinCell.Back2.SetActive(false);
			}
		}
		else
		{
			if (dlgLeagueJoinCell.Back1 != null)
			{
				dlgLeagueJoinCell.Back1.SetActive(false);
			}
			if (dlgLeagueJoinCell.Back2 != null)
			{
				dlgLeagueJoinCell.Back2.SetActive(true);
			}
		}
	}

	private void OneKeyJoinBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestJoinLeague(0L);
		}
		OneKeyJoinBtn.SetEnable(false);
		for (int i = 0; i < CellList.Count; i++)
		{
			CellList[i].TryDisableJoinBtn();
		}
	}

	private void CreateBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueCreate>();
		Close();
	}

	public void OnPageUpClicked()
	{
		if (Page - 1 >= 0 && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestGetLeagueList((int)(Page - 1));
		}
	}

	public void OnPageDownClicked()
	{
		if (Page + 1 <= PageTotal && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestGetLeagueList((int)(Page + 1));
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		CellList = null;
		mLeagues = null;
	}
}
