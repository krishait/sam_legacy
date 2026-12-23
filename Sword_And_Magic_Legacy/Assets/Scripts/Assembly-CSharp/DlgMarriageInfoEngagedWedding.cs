using UEPlayerDef;
using UnityEngine;

public class DlgMarriageInfoEngagedWedding : DlgPanel
{
	private enum CostType
	{
		None = 0,
		Gold = 1,
		BindDiamond = 2,
		Diamond = 3
	}

	public DlgSimpleTabView TabView;

	public GameObject NormalRoot;

	public GameObject RemoveSendRoot;

	public GameObject RemoveRecRoot;

	public DlgButton RemoveEngagedBtn;

	public DlgButton RevokeRemoveBtn;

	public DlgButton ForceRemoveBtn;

	public UILabel SenderForceLabel;

	public DlgButton AgreeRemoveBtn;

	public UILabel ReceiverForceLabel;

	public DlgButton BuyBtn;

	public UISprite BuyCostIcon;

	public UILabel BuyCostLabel;

	public DlgButton UpBtn;

	public UISprite UpCostIcon;

	public UILabel UpCostLabel;

	public GameObject GotFlag;

	public DlgButton NextPageBtn;

	private UEHostMarry mHostMarry;

	private UEHostPlayer mHostPlayer;

	private MARRIED_CONFIG mMarryConfig;

	private int mCurSelectIndex = -1;

	private CostType mCostType;

	private int mCostNum;

	private UECounter mCounter;

	public override void OnInit()
	{
		base.OnInit();
		if (TabView != null)
		{
			TabView.Init(OnTabInit, OnTabSelect);
			TabView.UpdateView(0);
		}
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(OnBuyClick);
		}
		if (UpBtn != null)
		{
			UpBtn.SetOnClickCallback(OnUpClick);
		}
		if (NextPageBtn != null)
		{
			NextPageBtn.SetOnClickCallback(OnNextPageClick);
		}
		if (RemoveEngagedBtn != null)
		{
			RemoveEngagedBtn.SetOnClickCallback(OnRemoveEngagedClick);
		}
		if (RevokeRemoveBtn != null)
		{
			RevokeRemoveBtn.SetOnClickCallback(OnRevokeClick);
		}
		if (ForceRemoveBtn != null)
		{
			ForceRemoveBtn.SetOnClickCallback(OnForceClick);
		}
		if (AgreeRemoveBtn != null)
		{
			AgreeRemoveBtn.SetOnClickCallback(OnAgreeClick);
		}
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public override void OnShow()
	{
		base.OnShow();
		mMarryConfig = UEDataUtil.GetMarryConfig();
		mHostPlayer = UEGlobal.GetHostPlayer();
		mHostMarry = UEGlobal.GetHostMerry();
		Refresh();
	}

	private void OnTabInit(DlgGridCell cell, int index)
	{
		DlgMarrySpecCell dlgMarrySpecCell = cell as DlgMarrySpecCell;
		if (dlgMarrySpecCell != null)
		{
			dlgMarrySpecCell.SetWedSpecIndex(index);
		}
	}

	private void OnTabSelect(DlgGridCell cell, int index)
	{
		mCurSelectIndex = index;
		Refresh();
	}

	public void Refresh()
	{
		if (mMarryConfig == null || mHostPlayer == null || mHostMarry == null || mHostMarry.CoupleInfo == null)
		{
			return;
		}
		if (TabView != null)
		{
			for (int i = 0; i < TabView.GetCellCount(); i++)
			{
				DlgMarrySpecCell dlgMarrySpecCell = TabView.GetCell(i) as DlgMarrySpecCell;
				if (dlgMarrySpecCell != null)
				{
					dlgMarrySpecCell.Refresh();
				}
			}
		}
		if (mHostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT)
		{
			if (NormalRoot != null)
			{
				NormalRoot.SetActive(true);
			}
			if (RemoveSendRoot != null)
			{
				RemoveSendRoot.SetActive(false);
			}
			if (RemoveRecRoot != null)
			{
				RemoveRecRoot.SetActive(false);
			}
			switch (mHostMarry.CoupleInfo.wedding_index)
			{
			case -1:
				if (BuyBtn != null)
				{
					BuyBtn.Show(true);
				}
				if (GotFlag != null)
				{
					GotFlag.SetActive(false);
				}
				if (UpBtn != null)
				{
					UpBtn.Show(false);
				}
				mCostType = GetCostType(false);
				if (BuyCostIcon != null)
				{
					UEUITools.SetSpriteName(BuyCostIcon, GetCostSp(mCostType));
				}
				mCostNum = GetCost(false);
				if (BuyCostLabel != null)
				{
					BuyCostLabel.text = mCostNum.ToString();
				}
				break;
			case 0:
				if (mCurSelectIndex == 0)
				{
					if (BuyBtn != null)
					{
						BuyBtn.Show(false);
					}
					if (GotFlag != null)
					{
						GotFlag.SetActive(true);
					}
					if (UpBtn != null)
					{
						UpBtn.Show(false);
					}
					mCostNum = 0;
				}
				else if (mCurSelectIndex == 1)
				{
					if (BuyBtn != null)
					{
						BuyBtn.Show(false);
					}
					if (GotFlag != null)
					{
						GotFlag.SetActive(false);
					}
					if (UpBtn != null)
					{
						UpBtn.Show(true);
					}
					mCostType = GetCostType(true);
					if (UpCostIcon != null)
					{
						UEUITools.SetSpriteName(UpCostIcon, GetCostSp(mCostType));
					}
					mCostNum = GetCost(true);
					if (UpCostLabel != null)
					{
						UpCostLabel.text = mCostNum.ToString();
					}
				}
				break;
			case 1:
				if (BuyBtn != null)
				{
					BuyBtn.Show(false);
				}
				if (UpBtn != null)
				{
					UpBtn.Show(false);
				}
				if (GotFlag != null)
				{
					GotFlag.SetActive(mCurSelectIndex == 1);
				}
				mCostNum = 0;
				break;
			}
		}
		else if (mHostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			if (NormalRoot != null)
			{
				NormalRoot.SetActive(false);
			}
			bool flag = false;
			if (mHostMarry.CoupleInfo != null && mHostMarry.CoupleInfo.remove_eng_sponser == mHostPlayer.CID)
			{
				flag = true;
			}
			if (RemoveSendRoot != null)
			{
				RemoveSendRoot.SetActive(flag);
			}
			if (RemoveRecRoot != null)
			{
				RemoveRecRoot.SetActive(!flag);
			}
			SetForceInfo();
		}
	}

	private void SetForceInfo()
	{
		if (mMarryConfig == null || mHostPlayer == null || mHostMarry == null || mHostMarry.CoupleInfo == null || mHostPlayer.MarriageState != MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			return;
		}
		bool flag = false;
		if (mHostMarry.CoupleInfo.remove_eng_sponser == mHostPlayer.CID)
		{
			flag = true;
		}
		int num = (int)mHostMarry.CoupleInfo.remove_eng_timeout - UEGlobal.GetGame().GetServGMTTime();
		string arg = UIUtility.TimeLengthToString(num);
		if (flag)
		{
			if (num < 0)
			{
				if (ForceRemoveBtn != null)
				{
					ForceRemoveBtn.Show(true);
				}
				if (SenderForceLabel != null)
				{
					SenderForceLabel.gameObject.SetActive(false);
				}
				return;
			}
			if (ForceRemoveBtn != null)
			{
				ForceRemoveBtn.Show(false);
			}
			if (SenderForceLabel != null)
			{
				SenderForceLabel.gameObject.SetActive(true);
				SenderForceLabel.text = string.Format(UEGlobal.GetString("ENGAGE_REMOVE_SENDER_TIME"), arg);
			}
		}
		else if (num < 0)
		{
			if (ReceiverForceLabel != null)
			{
				ReceiverForceLabel.gameObject.SetActive(false);
			}
		}
		else if (ReceiverForceLabel != null)
		{
			ReceiverForceLabel.gameObject.SetActive(true);
			ReceiverForceLabel.text = string.Format(UEGlobal.GetString("ENGAGE_REMOVE_RECEIVE_TIME"), arg);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null && mHostPlayer != null && mHostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter(cnt))
			{
				mCounter.Reset();
				SetForceInfo();
			}
		}
	}

	private CostType GetCostType(bool isUp)
	{
		if (mMarryConfig == null)
		{
			return CostType.None;
		}
		if (mCurSelectIndex >= 0 && mCurSelectIndex < mMarryConfig.weddings.Length)
		{
			int num = 0;
			if (isUp)
			{
				return (CostType)mMarryConfig.weddings[mCurSelectIndex].upgrade_type;
			}
			return (CostType)mMarryConfig.weddings[mCurSelectIndex].cost_type;
		}
		return CostType.None;
	}

	private string GetCostTypeStr(CostType type, long cost)
	{
		switch (type)
		{
		case CostType.Gold:
			return cost + UEGlobal.GetString("BUY_WEDDING_COST_GOLD");
		case CostType.BindDiamond:
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return string.Empty;
			}
			if (!hostTreasure.CheckBindCash(cost))
			{
				if (hostTreasure.BindCash > 0)
				{
					long num = cost - hostTreasure.BindCash;
					return hostTreasure.BindCash + UEGlobal.GetString("BUY_WEDDING_COST_BLUE") + num + UEGlobal.GetString("BUY_WEDDING_COST_DIAMOND");
				}
				return cost + UEGlobal.GetString("BUY_WEDDING_COST_DIAMOND");
			}
			return cost + UEGlobal.GetString("BUY_WEDDING_COST_BLUE");
		}
		case CostType.Diamond:
			return cost + UEGlobal.GetString("BUY_WEDDING_COST_DIAMOND");
		default:
			return string.Empty;
		}
	}

	private string GetCostSp(CostType type)
	{
		switch (type)
		{
		case CostType.Gold:
			return "common_ico_gold";
		case CostType.Diamond:
			return "common_ico_diamond_gold";
		case CostType.BindDiamond:
			return "common_ico_diamond_blue";
		default:
			return string.Empty;
		}
	}

	private int GetCost(bool isUp)
	{
		if (mMarryConfig == null)
		{
			return 0;
		}
		if (mCurSelectIndex >= 0 && mCurSelectIndex < mMarryConfig.weddings.Length)
		{
			if (isUp)
			{
				return mMarryConfig.weddings[mCurSelectIndex].upgrade_num;
			}
			return mMarryConfig.weddings[mCurSelectIndex].cost_num;
		}
		return 0;
	}

	private void OnBuyClick()
	{
		if (mCurSelectIndex >= 0 && mMarryConfig != null && mCurSelectIndex < mMarryConfig.weddings.Length)
		{
			string text = string.Empty;
			string tittle = UEGlobal.GetString("BUY_WEDDING_TITLE");
			int cost_num = mMarryConfig.weddings[mCurSelectIndex].cost_num;
			int cost_type = mMarryConfig.weddings[mCurSelectIndex].cost_type;
			if (mCurSelectIndex == 0)
			{
				text = string.Format(UEGlobal.GetString("BUY_WEDDING_TYPE0"), GetCostTypeStr((CostType)cost_type, cost_num), string.Empty);
			}
			else if (mCurSelectIndex == 1)
			{
				text = string.Format(UEGlobal.GetString("BUY_WEDDING_TYPE1"), GetCostTypeStr((CostType)cost_type, cost_num), string.Empty);
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, tittle, DelegateMsgBox, cost_num, cost_type, mCurSelectIndex);
		}
	}

	private void DelegateMsgBox(DlgMsgBox.MB_BUTTON whichBtn, object costObj = null, object costTypeObj = null, object indexObj = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int cost = (int)costObj;
			int costType = (int)costTypeObj;
			int index = (int)indexObj;
			SelectWedding(cost, costType, index);
		}
	}

	private void OnUpClick()
	{
		if (mCurSelectIndex >= 0 && mMarryConfig != null && mCurSelectIndex < mMarryConfig.weddings.Length)
		{
			string empty = string.Empty;
			string tittle = UEGlobal.GetString("BUY_WEDDING_TITLE");
			int upgrade_num = mMarryConfig.weddings[mCurSelectIndex].upgrade_num;
			int upgrade_type = mMarryConfig.weddings[mCurSelectIndex].upgrade_type;
			empty = string.Format(UEGlobal.GetString("UP_WEDDING_TYPE"), GetCostTypeStr((CostType)upgrade_type, upgrade_num), string.Empty);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, empty, tittle, DelegateMsgBox, upgrade_num, upgrade_type, mCurSelectIndex);
		}
	}

	private void SelectWedding(int cost, int costType, int index)
	{
		if (mMarryConfig == null || mHostMarry == null || mHostMarry.CoupleInfo == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (costType == 1)
			{
				if (!hostTreasure.CheckMoney(cost, true))
				{
					return;
				}
			}
			else
			{
				bool includebind = costType == 2;
				long unbindcost = 0L;
				if (!hostTreasure.CheckCash(cost, ref unbindcost, includebind, true))
				{
					return;
				}
			}
		}
		UEC2SCmd.SelectWedding(mHostMarry.CoupleInfo.wedding_index, index);
	}

	private void OnNextPageClick()
	{
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedDress);
		}
	}

	private void OnRemoveEngagedClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("ENGAGE_REMOVE_POPUP"), string.Empty, RemoveEngagedHandler);
	}

	private void RemoveEngagedHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.RemoveEngagedMent(0);
		}
	}

	private void OnRevokeClick()
	{
		UEC2SDlv.RemoveEngagedMent(1);
	}

	private void OnForceClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("ENGAGE_REMOVE_FORCE_POPUP"), string.Empty, ForceRemoveEngagedHandler);
	}

	private void ForceRemoveEngagedHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.RemoveEngagedMent(2);
		}
	}

	private void OnAgreeClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("ENGAGE_REMOVE_AGREE_POPUP"), string.Empty, AgreeRemoveEngagedHandler);
	}

	private void AgreeRemoveEngagedHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.RemoveEngagedMent(2);
		}
	}
}
