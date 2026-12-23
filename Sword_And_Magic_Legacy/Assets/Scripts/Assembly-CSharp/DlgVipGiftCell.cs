using System.Collections.Generic;
using UnityEngine;

public class DlgVipGiftCell : DlgGridCell
{
	public class AwardData
	{
		public int id;

		public int num;
	}

	public UILabel TitleLabel;

	public UISprite ItemSprite;

	public GameObject UnReachObj;

	public GameObject BuyObj;

	public GameObject FinishObj;

	public DlgGridView GridView;

	public DlgButton BuyGiftBtn;

	public UILabel PriceLabel;

	public UILabel PriceOnSaleLabel;

	private List<AwardData> mAwardList = new List<AwardData>();

	private UEHostVip mVip;

	private int mCellIndex;

	public void Init(int id, int index, DlgVIPGift.CellState state)
	{
		mAwardList.Clear();
		mCellIndex = index;
		if (UEGlobal.GetHostUser() == null)
		{
			return;
		}
		mVip = UEGlobal.GetHostUser().VipInfo;
		if (mVip == null)
		{
			return;
		}
		switch (state)
		{
		case DlgVIPGift.CellState.State_Buy:
			UnReachObj.SetActive(false);
			BuyObj.SetActive(true);
			FinishObj.SetActive(false);
			break;
		case DlgVIPGift.CellState.State_Done:
			UnReachObj.SetActive(false);
			BuyObj.SetActive(false);
			FinishObj.SetActive(true);
			break;
		case DlgVIPGift.CellState.State_Todo:
			UnReachObj.SetActive(true);
			BuyObj.SetActive(false);
			FinishObj.SetActive(false);
			break;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (PriceLabel != null)
		{
			PriceLabel.text = vipConfig.level_conf[mCellIndex + 1].award_gift_original_price.ToString();
		}
		if (PriceOnSaleLabel != null)
		{
			PriceOnSaleLabel.text = vipConfig.level_conf[mCellIndex + 1].award_gift_price.ToString();
		}
		UIDataBatchAward uIDataBatchAward = new UIDataBatchAward();
		List<UIDataBatchAward> lstBatchAward = UIDataUtil.GetLstBatchAward();
		for (int i = 0; i < lstBatchAward.Count; i++)
		{
			if (lstBatchAward[i].id == id)
			{
				uIDataBatchAward = lstBatchAward[i];
				break;
			}
		}
		if (uIDataBatchAward != null)
		{
			int num = 5;
			if (uIDataBatchAward.awards.Count < num)
			{
				num = uIDataBatchAward.awards.Count;
			}
			for (int j = 0; j < num; j++)
			{
				if (uIDataBatchAward.awards[j].awardId != 0 && uIDataBatchAward.awards[j].mount > 0)
				{
					AwardData awardData = new AwardData();
					awardData.id = uIDataBatchAward.awards[j].awardId;
					awardData.num = uIDataBatchAward.awards[j].mount;
					mAwardList.Add(awardData);
				}
			}
			if (TitleLabel != null)
			{
				TitleLabel.text = uIDataBatchAward.name;
			}
		}
		if (GridView != null)
		{
			GridView.Init(mAwardList.Count, OnCreateAwardCell);
			GridView.UpdateView();
		}
		if (BuyGiftBtn != null)
		{
			BuyGiftBtn.SetOnClickCallback(OnBuyGiftClick);
		}
	}

	public void OnCreateAwardCell(DlgGridCell item, int index)
	{
		DlgAwardCell component = item.GetComponent<DlgAwardCell>();
		if (component != null && mAwardList[index] != null)
		{
			AwardType type = AwardType.None;
			if (mAwardList[index].id == -2)
			{
				type = AwardType.Money;
			}
			else if (mAwardList[index].id == -1)
			{
				type = AwardType.BindCash;
			}
			else if (mAwardList[index].id > 0)
			{
				type = AwardType.Item;
			}
			component.InitAward(type, mAwardList[index].num, (uint)mAwardList[index].id);
		}
	}

	public void OnBuyGiftClick()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(vipConfig.level_conf[mCellIndex + 1].award_gift_price, ref unbindcost, true, true))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("VIPGIFT_LACK_MONEY"));
		}
		else if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("VIPGIFT_CASH_PAY_CONFIRM"), vipConfig.level_conf[mCellIndex + 1].award_gift_price);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
			{
				if (witchbth == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.BuyVipGift((byte)info1);
				}
			}, (byte)(mCellIndex + 1));
		}
		else
		{
			UEC2SCmd.BuyVipGift((byte)(mCellIndex + 1));
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mAwardList = null;
	}
}
