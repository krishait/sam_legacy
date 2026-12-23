using System.Collections.Generic;
using UnityEngine;

public class DlgLotteryResult : Dlg3DPanel
{
	public DlgSimpleGridView TenResultView;

	public DlgButton OnceAgainBtn;

	public DlgButton OpenBtn;

	public UILabel AgainCastLabel;

	public UISprite AgainCastSp;

	public UILabel BasicAwardLabel;

	public DlgLotteryResultCell OneResult;

	public List<DlgLotteryResultCell> TenResult;

	public float AutoOpenInterval = 0.2f;

	public float OneResultShowTime = 2f;

	public UIPlayTween ShowOrHideTween;

	private UEGSS2CLuckyDrawResult.Item[] mItems;

	private int mCurOpenIndex;

	private bool mTriggerAutoOpen;

	private bool mIsShowAllResult;

	private float mCurInterval;

	private float mCurShowTime;

	private bool mIsShowServant;

	public override void OnInit()
	{
		base.OnInit();
		OnceAgainBtn.SetOnClickCallback(OnceAgainBtnOnClick);
		OpenBtn.SetOnClickCallback(OpenOnClick);
		mCurShowTime = 0f;
		if (UEGlobal.GetLottery() == null)
		{
			return;
		}
		mItems = UEGlobal.GetLottery().ResultItems;
		if (mItems == null || mItems.Length == 0)
		{
			return;
		}
		BackButton.Show(false);
		if (mItems.Length == 1)
		{
			OneResult.Show(true);
			TenResultView.Show(false);
			OneResult.Init();
			OneResult.Init(mItems[0]);
			OnceAgainBtn.Show(false);
			OpenBtn.Show(false);
		}
		else
		{
			TenResult = new List<DlgLotteryResultCell>();
			OneResult.Show(false);
			TenResultView.Show(true);
			TenResultView.Init(OnInitTenCell);
			OnceAgainBtn.Show(false);
			OpenBtn.Show(true);
		}
		if (AgainCastLabel != null)
		{
			AgainCastLabel.text = UEGlobal.GetLottery().GetAgainCost().ToString();
		}
		if (AgainCastSp != null)
		{
			string costItemIcon = UEGlobal.GetLottery().GetCostItemIcon(UEGlobal.GetLottery().GetLastFunType(), UEGlobal.GetLottery().GetLastDrawType());
			UEUITools.SetSpriteName(AgainCastSp, costItemIcon);
		}
		if (!(BasicAwardLabel != null))
		{
			return;
		}
		UELottery.FUND_TYPE lastFunType = UEGlobal.GetLottery().GetLastFunType();
		UELottery.DRAW_TYPE lastDrawType = UEGlobal.GetLottery().GetLastDrawType();
		LOTTERY_CONFIG lotteryConf = UEGlobal.GetLottery().GetLotteryConf(lastFunType);
		if (lotteryConf == null)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		string empty = string.Empty;
		int num = 0;
		if (lotteryConf.fix_award_one_id1 > 0 && lotteryConf.fix_award_one_num1 > 0)
		{
			empty = UEDataUtil.GetItemName((uint)lotteryConf.fix_award_one_id1);
			num = lotteryConf.fix_award_one_num1;
			if (lastDrawType == UELottery.DRAW_TYPE.TEN_TIME)
			{
				num *= 10;
			}
			text = string.Format(UEGlobal.GetString("LOTTERY_AWARD_TIP_ITEM"), empty, num);
		}
		if (lotteryConf.fix_award_one_id2 > 0 && lotteryConf.fix_award_one_num2 > 0)
		{
			empty = UEDataUtil.GetItemName((uint)lotteryConf.fix_award_one_id2);
			num = lotteryConf.fix_award_one_num2;
			if (lastDrawType == UELottery.DRAW_TYPE.TEN_TIME)
			{
				num *= 10;
			}
			text2 = string.Format(UEGlobal.GetString("LOTTERY_AWARD_TIP_ITEM"), empty, num);
		}
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			BasicAwardLabel.text = string.Empty;
		}
		else
		{
			BasicAwardLabel.text = UEGlobal.GetString(string.Format(UEGlobal.GetString("LOTTERY_BASIC_AWARD"), text, text2));
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mItems.Length == 1)
		{
			OneResult.Init(mItems[0]);
		}
		else
		{
			TenResultView.Init(OnInitTenCell);
		}
	}

	private void OnInitTenCell(DlgGridCell cell, int index)
	{
		DlgLotteryResultCell dlgLotteryResultCell = cell as DlgLotteryResultCell;
		if (!(dlgLotteryResultCell == null) && !(dlgLotteryResultCell == null) && index < mItems.Length)
		{
			dlgLotteryResultCell.Init(mItems[index]);
			TenResult.Add(dlgLotteryResultCell);
		}
	}

	private void OnceAgainBtnOnClick()
	{
		UEGlobal.GetLottery().RequestDrawAgain();
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (dialog != null)
		{
			dialog.ShowAll(true);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mItems == null)
		{
			return;
		}
		if (mItems.Length == 1)
		{
			if (OneResult.CurPlayState == DlgLotteryResultCell.PlayState.playEnd)
			{
				BackButton.Show(true);
				OnceAgainBtn.Show(true);
				ShowResultChat();
			}
			if (mCurShowTime != -1f)
			{
				mCurShowTime += Time.deltaTime;
				if (mCurShowTime >= OneResultShowTime)
				{
					OneResult.OpenResult();
					mCurShowTime = -1f;
				}
			}
			return;
		}
		if (mTriggerAutoOpen && !mIsShowServant)
		{
			mCurInterval += Time.deltaTime;
			if (mCurInterval >= AutoOpenInterval)
			{
				OpenNextResult();
				mCurInterval = 0f;
			}
		}
		if (mIsShowAllResult)
		{
			return;
		}
		mIsShowAllResult = true;
		for (int i = 0; i < TenResult.Count; i++)
		{
			if (TenResult[i].CurPlayState == DlgLotteryResultCell.PlayState.unPlay)
			{
				mIsShowAllResult = false;
				break;
			}
		}
		if (mIsShowAllResult)
		{
			OnceAgainBtn.Show(true);
			ShowResultChat();
			OpenBtn.Show(false);
			if (BackButton != null)
			{
				BackButton.Show(true);
			}
		}
	}

	private void ShowResultChat()
	{
		if (UEGlobal.GetLottery() != null)
		{
			UEGlobal.GetLottery().ShowResultChatInfo();
		}
	}

	private void OpenOnClick()
	{
		if (!mIsShowAllResult && !mTriggerAutoOpen)
		{
			mTriggerAutoOpen = true;
			OpenNextResult();
		}
	}

	private void OpenNextResult()
	{
		DlgLotteryResultCell nextResult = GetNextResult();
		if (nextResult != null)
		{
			nextResult.OpenResult();
			return;
		}
		OnceAgainBtn.Show(true);
		ShowResultChat();
		OpenBtn.Show(false);
		mTriggerAutoOpen = false;
		mIsShowAllResult = true;
	}

	private DlgLotteryResultCell GetNextResult()
	{
		if (mCurOpenIndex < 0 || mCurOpenIndex >= TenResult.Count)
		{
			return null;
		}
		DlgLotteryResultCell dlgLotteryResultCell = TenResult[mCurOpenIndex];
		if (!dlgLotteryResultCell.CanOpen())
		{
			mCurOpenIndex++;
			dlgLotteryResultCell = GetNextResult();
		}
		return dlgLotteryResultCell;
	}

	public void UpdataAuto()
	{
		if (mItems.Length == 1 || !mTriggerAutoOpen)
		{
			return;
		}
		for (int i = 0; i < TenResult.Count; i++)
		{
			if (TenResult[i].CurPlayState == DlgLotteryResultCell.PlayState.playing)
			{
				TenResult[i].SetToOpenOver();
			}
		}
		mCurInterval = AutoOpenInterval;
	}

	public void ShowServant(bool isShowServant)
	{
		if (!(ShowOrHideTween == null))
		{
			ShowOrHideTween.StopAll();
			mIsShowServant = isShowServant;
			if (isShowServant)
			{
				ShowOrHideTween.tweenGroup = 2;
			}
			else
			{
				ShowOrHideTween.tweenGroup = 3;
			}
			ShowOrHideTween.ResetTween(true);
			ShowOrHideTween.Play(true);
		}
	}
}
