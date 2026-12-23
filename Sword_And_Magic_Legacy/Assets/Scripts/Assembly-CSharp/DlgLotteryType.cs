using System.Collections.Generic;
using UnityEngine;

public class DlgLotteryType : MonoBehaviour
{
	public GameObject CostNode;

	public UILabel CostLabel;

	public GameObject FreeNode;

	public UILabel FreeTimeLabel;

	public GameObject CoolDownNode;

	public UILabel CoolTimeLabel;

	public GameObject NoFreeNode;

	public DlgButton LotteryBtn;

	public DlgGridView AwardView;

	public Transform EffectNode;

	public string EffectPath;

	public int MINIONLINK = 150;

	private UELottery.FUND_TYPE mFundType;

	private UELottery.DRAW_TYPE mDrawType;

	private UELottery mLotteryMan;

	private UIEffect mEffect;

	private List<LOTTERY_CONFIG.Award> mAwardLst;

	private bool mIsFree;

	public void SetLotteryType(UELottery.FUND_TYPE fundType, UELottery.DRAW_TYPE drawType)
	{
		mFundType = fundType;
		mDrawType = drawType;
	}

	public void Init()
	{
		mLotteryMan = UEGlobal.GetLottery();
		if (mLotteryMan != null)
		{
			if (mEffect == null && EffectNode != null && !string.IsNullOrEmpty(EffectPath))
			{
				UEGlobal.AddUIEffect(EffectPath, EffectNode, AddEffectCallback);
			}
			if (CostLabel != null)
			{
				CostLabel.text = mLotteryMan.GetCost(mFundType, mDrawType).ToString();
			}
			if (AwardView != null)
			{
				mAwardLst = mLotteryMan.GetLotteryAwardShow(mFundType);
				AwardView.Init(mAwardLst.Count, OnCreateAwardCell, OnSelectAwardCell);
				AwardView.UpdateView();
			}
			if (LotteryBtn != null)
			{
				LotteryBtn.SetOnClickCallback(OnLotteryBtnClick);
			}
			Refresh();
		}
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			if (mAwardLst[index].type == 0)
			{
				component.SetItem(mAwardLst[index].tid);
			}
			else if (mAwardLst[index].type == 1)
			{
				DATA_TYPE dt;
				SERVANT_CONFIG sERVANT_CONFIG = UEGlobal.GetDataMan().GetData(mAwardLst[index].tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_CONFIG;
				component.SetItem(sERVANT_CONFIG.stone_id);
				component.ShowFakeQuality(5);
			}
		}
	}

	private void OnSelectAwardCell(DlgGridCell cell, int index)
	{
		if (mAwardLst[index].type == 0)
		{
			UIUtility.ShowIvtrItemHover(mAwardLst[index].tid);
		}
		else if (mAwardLst[index].type == 1)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(MINIONLINK, mAwardLst[index].tid.ToString());
		}
	}

	private void OnLotteryBtnClick()
	{
		mLotteryMan.RequestLuckyDraw(mFundType, mDrawType);
	}

	public void Refresh()
	{
		if (mLotteryMan == null)
		{
			return;
		}
		if (mDrawType == UELottery.DRAW_TYPE.TEN_TIME)
		{
			if (CostNode != null)
			{
				CostNode.SetActive(true);
			}
			if (FreeNode != null)
			{
				FreeNode.SetActive(false);
			}
			if (CoolDownNode != null)
			{
				CoolDownNode.SetActive(false);
			}
			if (NoFreeNode != null)
			{
				NoFreeNode.SetActive(false);
			}
			mIsFree = false;
			return;
		}
		if (!mLotteryMan.IsFreeLotteryType(mFundType))
		{
			if (CostNode != null)
			{
				CostNode.SetActive(true);
			}
			if (FreeNode != null)
			{
				FreeNode.SetActive(false);
			}
			if (CoolDownNode != null)
			{
				CoolDownNode.SetActive(false);
			}
			if (NoFreeNode != null)
			{
				NoFreeNode.SetActive(false);
			}
			mIsFree = false;
			return;
		}
		if (mLotteryMan.IsFreeNow(mFundType))
		{
			if (FreeNode != null)
			{
				FreeNode.SetActive(true);
			}
			if (FreeTimeLabel != null)
			{
				FreeTimeLabel.text = UIUtility.GetProgressText(mLotteryMan.GetFreeLeftTime(mFundType), mLotteryMan.GetMaxFreeTime(mFundType));
			}
			if (CostNode != null)
			{
				CostNode.SetActive(false);
			}
			if (CoolDownNode != null)
			{
				CoolDownNode.SetActive(false);
			}
			if (NoFreeNode != null)
			{
				NoFreeNode.SetActive(false);
			}
			mIsFree = true;
		}
		else
		{
			if (FreeNode != null)
			{
				FreeNode.SetActive(false);
			}
			if (CostNode != null)
			{
				CostNode.SetActive(true);
			}
			int freeCoolDownTime = mLotteryMan.GetFreeCoolDownTime(mFundType);
			if (freeCoolDownTime <= 0)
			{
				if (NoFreeNode != null)
				{
					NoFreeNode.SetActive(true);
				}
				if (CoolDownNode != null)
				{
					CoolDownNode.SetActive(false);
				}
			}
			else
			{
				if (CoolDownNode != null)
				{
					CoolDownNode.SetActive(true);
				}
				if (CoolTimeLabel != null)
				{
					CoolTimeLabel.text = string.Format(UEGlobal.GetString("LOTTERY_COOL_TIME"), UIUtility.TimeToString(freeCoolDownTime));
				}
				if (NoFreeNode != null)
				{
					NoFreeNode.SetActive(false);
				}
			}
			mIsFree = false;
		}
		if (LotteryBtn != null)
		{
			LotteryBtn.ShowRedPoint(mIsFree);
		}
	}

	public void Tick()
	{
		if (mLotteryMan != null && mDrawType == UELottery.DRAW_TYPE.ONE_TIME && mLotteryMan.IsFreeLotteryType(mFundType))
		{
			bool flag = mLotteryMan.IsFreeNow(mFundType);
			if (mIsFree != flag)
			{
				Refresh();
			}
			else if (!mIsFree && CoolTimeLabel != null)
			{
				CoolTimeLabel.text = string.Format(UEGlobal.GetString("LOTTERY_COOL_TIME"), UIUtility.TimeToString(mLotteryMan.GetFreeCoolDownTime(mFundType)));
			}
		}
	}

	private void AddEffectCallback(UIEffect effect)
	{
		mEffect = effect;
	}

	public void Show(bool isShow)
	{
		base.gameObject.SetActive(isShow);
	}

	public void Close()
	{
		if (mEffect != null)
		{
			mEffect.Destory();
			mEffect = null;
		}
		mAwardLst = null;
	}
}
