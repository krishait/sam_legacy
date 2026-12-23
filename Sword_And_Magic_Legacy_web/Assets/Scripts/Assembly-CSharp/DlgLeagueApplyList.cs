using System;
using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgLeagueApplyList : DlgPanel
{
	public DlgScrollView LeaguesScrollView;

	public UILabel TipLabel;

	private RpcDataVector<LeagueApplyInfo> mRpcDataVector;

	public DlgButton PageDownBtn;

	public DlgButton PageUpBtn;

	public UILabel PageLabel;

	public uint Page;

	public uint PageTotal;

	public DlgCheckBox AutoJoinInCheckBox;

	public DlgButton AllRefuseBtn;

	public UISlider LevelSlider;

	public UILabel LevelLabel;

	public UILabel LevelTipLabel;

	public DlgButton CloseBtn;

	public DlgButton ShowBtn;

	public GameObject SliderRoot;

	public GameObject AutoRoot;

	protected EventDelegate mSliderDelegate;

	private const int MinLevel = 20;

	private int NowLevel;

	private int MaxLevel;

	private UECounter mCntFreshInfo;

	private int mOriLevelSet;

	private bool mOriIsAutoJoinSwitch;

	protected int LevelSet
	{
		get
		{
			return NowLevel;
		}
		set
		{
			NowLevel = value;
			UpdateUI();
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 10000u;
		mCntFreshInfo.Reset();
		LeaguesScrollView.Init(0, OnCreateGridCell);
		LeaguesScrollView.UpdateView();
		TipLabel.gameObject.SetActive(false);
		if (AllRefuseBtn != null)
		{
			AllRefuseBtn.SetOnClickCallback(OnAllRefuseBtnClicked);
		}
		if (AutoJoinInCheckBox != null)
		{
			AutoJoinInCheckBox.SetOnCheckCallback(OnAutoJoinChecked);
		}
		LevelSet = 20;
		MaxLevel = UEGlobal.GetPlayerMaxLevelLimit();
		mSliderDelegate = new EventDelegate(SliderValueChange);
		if (SliderRoot != null)
		{
			SliderRoot.SetActive(false);
		}
		if (CloseBtn != null)
		{
			CloseBtn.SetOnClickCallback(OnCloseSliderClicked);
		}
		if (ShowBtn != null)
		{
			ShowBtn.SetOnClickCallback(OnShowSliderClicked);
		}
	}

	public void SetData()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (hostLeague == null)
		{
			return;
		}
		Page = hostLeague.ApplyPageNow;
		PageTotal = hostLeague.ApplyPageTotal;
		if (PageLabel != null)
		{
			if (PageTotal == 0)
			{
				PageLabel.text = "1/1";
			}
			else
			{
				PageLabel.text = string.Format("{0}/{1}", Page + 1, PageTotal);
			}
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
			if (Page + 1 == PageTotal || PageTotal == 0)
			{
				PageDownBtn.SetEnable(false);
			}
			else
			{
				PageDownBtn.SetEnable(true);
			}
			PageDownBtn.SetOnClickCallback(OnPageDownClicked);
		}
		mRpcDataVector = hostLeague.GetDetail().GetLeagueApplyList();
		if (mRpcDataVector.Count == 0 && TipLabel != null)
		{
			TipLabel.gameObject.SetActive(true);
		}
		else if (TipLabel != null)
		{
			TipLabel.gameObject.SetActive(false);
		}
		RpcDataComparer comparer = new RpcDataComparer();
		mRpcDataVector.Sort(comparer);
		LeaguesScrollView.Init(mRpcDataVector.Count, OnCreateGridCell);
		LeaguesScrollView.UpdateView();
		if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT))
		{
			AutoRoot.SetActive(true);
			ShowBtn.SetEnable(true);
			AllRefuseBtn.SetEnable(true);
		}
		else
		{
			AutoRoot.SetActive(false);
			ShowBtn.SetEnable(false);
			AllRefuseBtn.SetEnable(false);
		}
		mOriIsAutoJoinSwitch = ((hostLeague.GetDetail().GetLeagueInfo().auto_join_switch > 0) ? true : false);
		mOriLevelSet = hostLeague.GetDetail().GetLeagueInfo().auto_join_level_min;
		AutoJoinInCheckBox.SetChecked(mOriIsAutoJoinSwitch);
		LevelSet = mOriLevelSet;
		UpdateUI();
	}

	private int SortByApplyTime(LeagueApplyInfo i, LeagueApplyInfo j)
	{
		return (i.apply_time <= j.apply_time) ? 1 : (-1);
	}

	private void OnCreateGridCell(DlgGridCell cell, int index)
	{
		DlgLeagueApplyListCell dlgLeagueApplyListCell = cell as DlgLeagueApplyListCell;
		if (!(dlgLeagueApplyListCell != null))
		{
			return;
		}
		dlgLeagueApplyListCell.Init(mRpcDataVector[index] as LeagueApplyInfo);
		if (index % 2 == 0)
		{
			if (dlgLeagueApplyListCell.Back1 != null)
			{
				dlgLeagueApplyListCell.Back1.SetActive(true);
			}
			if (dlgLeagueApplyListCell.Back2 != null)
			{
				dlgLeagueApplyListCell.Back2.SetActive(false);
			}
		}
		else
		{
			if (dlgLeagueApplyListCell.Back1 != null)
			{
				dlgLeagueApplyListCell.Back1.SetActive(false);
			}
			if (dlgLeagueApplyListCell.Back2 != null)
			{
				dlgLeagueApplyListCell.Back2.SetActive(true);
			}
		}
	}

	public void OnPageUpClicked()
	{
		if (Page - 1 >= 0 && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueApplyList(Page - 1);
		}
	}

	public void OnPageDownClicked()
	{
		if (Page + 1 <= PageTotal && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueApplyList(Page + 1);
		}
	}

	public void OnAllRefuseBtnClicked()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RefuseAllApply();
		}
	}

	public void OnAutoJoinChecked(bool isChecked)
	{
		if (!isChecked && UEGlobal.GetLeagueMan() != null)
		{
			SetLeagueAutoJoin(NowLevel, false);
		}
	}

	private void SliderValueChange()
	{
		LevelSet = (int)Math.Round(LevelSlider.value * (float)(MaxLevel - 20), 0) + 20;
	}

	private void UpdateSlider()
	{
		if (UICamera.hoveredObject == null || UICamera.hoveredObject != LevelSlider.thumb.gameObject)
		{
			LevelSlider.onChange.Clear();
			LevelSlider.value = (float)(LevelSet - 20) / (float)(MaxLevel - 20);
			LevelSlider.onChange.Add(mSliderDelegate);
		}
	}

	protected virtual void UpdateUI()
	{
		if (LevelLabel != null)
		{
			LevelLabel.text = string.Format("Lv.{0}", LevelSet);
		}
		if (LevelTipLabel != null)
		{
			LevelTipLabel.text = string.Format(UEGlobal.GetString("LEAGUE_AUTO_JOIN_LEVEL"), LevelSet);
		}
		UpdateSlider();
	}

	private void OnCloseSliderClicked()
	{
		if (SliderRoot != null)
		{
			SliderRoot.SetActive(false);
		}
		if (AutoJoinInCheckBox.IsChecked() && UEGlobal.GetLeagueMan() != null)
		{
			SetLeagueAutoJoin(NowLevel, true);
		}
	}

	private void OnShowSliderClicked()
	{
		if (SliderRoot != null)
		{
			SliderRoot.SetActive(true);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				UpdateUI();
				mCntFreshInfo.Reset();
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UELeagueDetail detail = hostLeague.GetDetail();
			if (detail != null && UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_RECRUIT) && AutoJoinInCheckBox.IsChecked() && UEGlobal.GetLeagueMan() != null)
			{
				SetLeagueAutoJoin(NowLevel, true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSliderDelegate = null;
	}

	private void SetLeagueAutoJoin(int setLevel, bool isAutoJoinSwitch)
	{
		if (setLevel != mOriLevelSet || isAutoJoinSwitch != mOriIsAutoJoinSwitch)
		{
			UEGlobal.GetLeagueMan().SetLeagueAutoJoin((byte)setLevel, (byte)(isAutoJoinSwitch ? 1u : 0u));
		}
	}
}
