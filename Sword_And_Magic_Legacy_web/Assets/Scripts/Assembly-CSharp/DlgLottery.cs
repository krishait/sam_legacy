using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DlgLottery : Dlg3DPanel
{
	public enum SHOW_LOTTERY_TYPE
	{
		LUCK = 0,
		MOUNT = 1,
		CAMP = 2,
		MEDAL = 3,
		COUNT = 4
	}

	public GameObject[] Dlg2DWidgets;

	public Transform EffectRootBall;

	public Transform EffectRootPrize;

	public Transform EffectRootNormal;

	public string EffectPathBall = "Effect&UI&Prefabs&UI_10LianChou_Qiu";

	public string EffectPathPrize = "Effect&UI&Prefabs&UI_10LianChou_Qiu";

	public string EffectPathNormal = "Effect&UI&Prefabs&UI_10LianChou_FaZhen";

	public string EffectPathNormal1 = "Effect&UI&Prefabs&UI_10LianChou_BeiJing";

	public float ShowResultDlgTime = 3f;

	public DlgLotteryType MoneyOneLottery;

	public DlgLotteryType MoneyTenLottery;

	public DlgLotteryType CashOneLottery;

	public DlgLotteryType CashTenLottery;

	public DlgLotteryType HornorLottery;

	public DlgLotteryType JusticeLottery;

	public DlgLotteryType MountMoneyOneLottery;

	public DlgLotteryType MountMoneyTenLottery;

	public DlgLotteryType MountCashOneLottery;

	public DlgLotteryType MountCashTenLottery;

	public DlgLotteryType CampAOneLottery;

	public DlgLotteryType CampATenLottery;

	public DlgLotteryType CampBOneLottery;

	public DlgLotteryType CampBTenLottery;

	public DlgLotteryType MedalBindCashOneLottery;

	public DlgLotteryType MedalBindCashTenLottery;

	public DlgLotteryType MedalCashOneLottery;

	public DlgLotteryType MedalCashTenLottery;

	public DlgButton HelpBtn;

	public DlgSimpleGridView LotteryTypeView;

	public DlgButton JapanlinkBtn;

	public DlgButton Japanlink2Btn;

	private SHOW_LOTTERY_TYPE mCurShowLotteryType;

	private List<DlgLotteryType> mCurShowLotteryTypeLst;

	private UECounter mCounter;

	private UIEffect mBallEffect;

	private UIEffect mBgEffect;

	private UIEffect mBgEffect1;

	private bool haveInitEffects;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		if (MoneyOneLottery != null)
		{
			MoneyOneLottery.SetLotteryType(UELottery.FUND_TYPE.MONEY, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MoneyTenLottery != null)
		{
			MoneyTenLottery.SetLotteryType(UELottery.FUND_TYPE.MONEY, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (CashOneLottery != null)
		{
			CashOneLottery.SetLotteryType(UELottery.FUND_TYPE.CASH, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (CashTenLottery != null)
		{
			CashTenLottery.SetLotteryType(UELottery.FUND_TYPE.CASH, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (HornorLottery != null)
		{
			HornorLottery.SetLotteryType(UELottery.FUND_TYPE.HONOR, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (JusticeLottery != null)
		{
			JusticeLottery.SetLotteryType(UELottery.FUND_TYPE.JUSTICE, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MountMoneyOneLottery != null)
		{
			MountMoneyOneLottery.SetLotteryType(UELottery.FUND_TYPE.MONEY_MOUNT, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MountMoneyTenLottery != null)
		{
			MountMoneyTenLottery.SetLotteryType(UELottery.FUND_TYPE.MONEY_MOUNT, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (MountCashOneLottery != null)
		{
			MountCashOneLottery.SetLotteryType(UELottery.FUND_TYPE.CASH_MOUNT, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MountCashTenLottery != null)
		{
			MountCashTenLottery.SetLotteryType(UELottery.FUND_TYPE.CASH_MOUNT, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (CampAOneLottery != null)
		{
			CampAOneLottery.SetLotteryType(UELottery.FUND_TYPE.CAMPA, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (CampATenLottery != null)
		{
			CampATenLottery.SetLotteryType(UELottery.FUND_TYPE.CAMPA, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (CampBOneLottery != null)
		{
			CampBOneLottery.SetLotteryType(UELottery.FUND_TYPE.CAMPB, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (CampBTenLottery != null)
		{
			CampBTenLottery.SetLotteryType(UELottery.FUND_TYPE.CAMPB, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (MedalBindCashOneLottery != null)
		{
			MedalBindCashOneLottery.SetLotteryType(UELottery.FUND_TYPE.MEDAL_BINDCASH, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MedalBindCashTenLottery != null)
		{
			MedalBindCashTenLottery.SetLotteryType(UELottery.FUND_TYPE.MEDAL_BINDCASH, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (MedalCashOneLottery != null)
		{
			MedalCashOneLottery.SetLotteryType(UELottery.FUND_TYPE.MEDAL_CASH, UELottery.DRAW_TYPE.ONE_TIME);
		}
		if (MedalCashTenLottery != null)
		{
			MedalCashTenLottery.SetLotteryType(UELottery.FUND_TYPE.MEDAL_CASH, UELottery.DRAW_TYPE.TEN_TIME);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		if (EffectRootBall != null)
		{
			UEGlobal.AddUIEffect(EffectPathBall, EffectRootBall, AddEffectBallBack);
		}
		if (EffectRootNormal != null)
		{
			UEGlobal.AddUIEffect(EffectPathNormal, EffectRootNormal, AddBgEffectBallBack);
			UEGlobal.AddUIEffect(EffectPathNormal1, EffectRootNormal, AddFZEffectBallBack);
		}
		if (LotteryTypeView != null)
		{
			LotteryTypeView.Init(null, OnSelectLotteryTypeCell);
			LotteryTypeView.UpdateView();
		}
		if (JapanlinkBtn != null)
		{
			JapanlinkBtn.Show(false);
		}
		if (Japanlink2Btn != null)
		{
			Japanlink2Btn.Show(false);
		}
		ShowAll(true);
	}

	public void OnSelectLotteryTypeCell(DlgGridCell cell, int index)
	{
		ChangeLotteryType((SHOW_LOTTERY_TYPE)index);
	}

	public void UpdateView()
	{
		if (mCurShowLotteryTypeLst == null)
		{
			return;
		}
		for (int i = 0; i < mCurShowLotteryTypeLst.Count; i++)
		{
			if (mCurShowLotteryTypeLst[i] != null)
			{
				mCurShowLotteryTypeLst[i].Refresh();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter == null || !mCounter.IncCounter(cnt))
		{
			return;
		}
		if (mCurShowLotteryTypeLst != null)
		{
			for (int i = 0; i < mCurShowLotteryTypeLst.Count; i++)
			{
				if (mCurShowLotteryTypeLst[i] != null)
				{
					mCurShowLotteryTypeLst[i].Tick();
				}
			}
		}
		RefreshRedPoint();
		mCounter.Reset();
	}

	public void ShowLotteryType(SHOW_LOTTERY_TYPE showType)
	{
		mCurShowLotteryType = showType;
		if (LotteryTypeView != null)
		{
			LotteryTypeView.UpdateView((int)mCurShowLotteryType);
		}
		for (int i = 0; i < 4; i++)
		{
			List<DlgLotteryType> showLotteryType = GetShowLotteryType((SHOW_LOTTERY_TYPE)i);
			if (i == (int)showType)
			{
				mCurShowLotteryTypeLst = showLotteryType;
			}
			for (int j = 0; j < showLotteryType.Count; j++)
			{
				if (showLotteryType[j] != null)
				{
					if (i == (int)showType)
					{
						showLotteryType[j].Show(true);
						showLotteryType[j].Init();
					}
					else
					{
						showLotteryType[j].Show(false);
					}
				}
			}
		}
		ShowLotteryHelp();
		RefreshRedPoint();
	}

	private List<DlgLotteryType> GetShowLotteryType(SHOW_LOTTERY_TYPE showType)
	{
		List<DlgLotteryType> list = new List<DlgLotteryType>();
		if (showType == SHOW_LOTTERY_TYPE.LUCK)
		{
			list.Add(MoneyOneLottery);
			list.Add(MoneyTenLottery);
			list.Add(CashOneLottery);
			list.Add(CashTenLottery);
			list.Add(HornorLottery);
			list.Add(JusticeLottery);
		}
		if (showType == SHOW_LOTTERY_TYPE.MOUNT)
		{
			list.Add(MountMoneyOneLottery);
			list.Add(MountMoneyTenLottery);
			list.Add(MountCashOneLottery);
			list.Add(MountCashTenLottery);
		}
		if (showType == SHOW_LOTTERY_TYPE.CAMP)
		{
			list.Add(CampAOneLottery);
			list.Add(CampATenLottery);
			list.Add(CampBOneLottery);
			list.Add(CampBTenLottery);
		}
		if (showType == SHOW_LOTTERY_TYPE.MEDAL)
		{
			list.Add(MedalBindCashOneLottery);
			list.Add(MedalBindCashTenLottery);
			list.Add(MedalCashOneLottery);
			list.Add(MedalCashTenLottery);
		}
		return list;
	}

	public void ShowLotteryResult()
	{
		Reset3DState();
		UpdateView();
		ShowAll(false);
		ShowResultEffect();
		EffectRootBall.gameObject.SetActive(false);
		UEGlobal.GetUIMan().CloseDialog<DlgLotteryResult>();
		StartCoroutine(ShowResultDlg());
		UEUITools.PlayTween(base.gameObject, 9);
	}

	private void ShowResultEffect()
	{
		UEGlobal.AddUIEffect(EffectPathPrize, EffectRootPrize);
	}

	private IEnumerator ShowResultDlg()
	{
		yield return new WaitForSeconds(ShowResultDlgTime);
		UEGlobal.GetUIMan().OpenDialog<DlgLotteryResult>();
	}

	public void ShowAll(bool isShow)
	{
		for (int i = 0; i < Dlg2DWidgets.Length; i++)
		{
			Dlg2DWidgets[i].SetActive(isShow);
		}
		if (isShow)
		{
			Reset3DState();
		}
		ShowLotteryHelp(isShow);
	}

	public void Reset3DState()
	{
		if (EffectRootPrize != null)
		{
			UEMonoTools.DestroyAllChildren(EffectRootPrize.gameObject, false);
		}
		if (EffectRootBall != null)
		{
			EffectRootBall.gameObject.SetActive(true);
		}
	}

	private void AddEffectBallBack(UIEffect effect)
	{
		mBallEffect = effect;
	}

	private void AddBgEffectBallBack(UIEffect effect)
	{
		mBgEffect = effect;
	}

	private void AddFZEffectBallBack(UIEffect effect)
	{
		mBgEffect1 = effect;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (mBallEffect != null)
		{
			mBallEffect.Destory();
			mBallEffect = null;
		}
		if (mBgEffect != null)
		{
			mBgEffect.Destory();
			mBgEffect = null;
		}
		if (mBgEffect1 != null)
		{
			mBgEffect1.Destory();
			mBgEffect1 = null;
		}
		if (mCurShowLotteryTypeLst == null)
		{
			return;
		}
		for (int i = 0; i < mCurShowLotteryTypeLst.Count; i++)
		{
			if (mCurShowLotteryTypeLst[i] != null)
			{
				mCurShowLotteryTypeLst[i].Close();
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && result >= 0 && result < 4)
		{
			ShowLotteryType((SHOW_LOTTERY_TYPE)result);
		}
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLotteryHelp>();
	}

	private void ShowLotteryHelp(bool isShow = true)
	{
		if (UEDistrictConf.IsSouthEastLotteryHelp() && isShow)
		{
			if (mCurShowLotteryType == SHOW_LOTTERY_TYPE.LUCK || mCurShowLotteryType == SHOW_LOTTERY_TYPE.MOUNT)
			{
				if (HelpBtn != null)
				{
					HelpBtn.Show(true);
				}
			}
			else if (HelpBtn != null)
			{
				HelpBtn.Show(false);
			}
		}
		else if (HelpBtn != null)
		{
			HelpBtn.Show(false);
		}
	}

	private void ChangeLotteryType(SHOW_LOTTERY_TYPE type)
	{
		if (type != mCurShowLotteryType)
		{
			UEUITools.ResetTween(this, 0, true);
			UEUITools.PlayTween(this, 0);
			ShowLotteryType(type);
		}
	}

	private void RefreshRedPoint()
	{
		if (UEGlobal.GetLottery() != null && !(LotteryTypeView == null))
		{
			DlgGridCell cell = LotteryTypeView.GetCell(0);
			if (cell != null)
			{
				cell.ShowRedPoint(UEGlobal.GetLottery().CanFreeLuckyLottery());
			}
			DlgGridCell cell2 = LotteryTypeView.GetCell(1);
			if (cell2 != null)
			{
				cell2.ShowRedPoint(UEGlobal.GetLottery().CanFreeLotteryMount());
			}
		}
	}

	private void OnJapanLinkBtnClick()
	{
	}

	private void OnJapanLink2BtnClick()
	{
	}
}
