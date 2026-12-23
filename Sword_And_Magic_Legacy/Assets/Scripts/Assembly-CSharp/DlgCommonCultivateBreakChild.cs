using UEDialog;
using UnityEngine;

public class DlgCommonCultivateBreakChild : DlgChild
{
	public DlgInventoryItem NeedItem;

	public UILabel ItemNumLabel;

	public DlgButton ItemHoverBtn;

	public DlgButton BuyBtn;

	public DlgButton BreakBtn;

	public UILabel NeedMoneyLabel;

	public DlgCheckBox AutoBreakCheck;

	public DlgCheckBox AutoBuyCheckBox;

	public UISlider ProbabilityProgress;

	public UILabel ProbabilityLabel;

	public TweenUISlider Tween;

	public GameObject EffectNodeProgressBar;

	public GameObject EffectNode;

	public string BREAKLOOPEFFECT = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	private string mProgressEffectPath = "Effect&UI&Prefabs&UI_JingDuTiao";

	private string mFlayEffectPath = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	private uint mCultivateId;

	private UECultivateInfo mCultivateInfo;

	private UECounter mAutoBreakCounter;

	private bool mAutoBreak;

	private bool mWaitForBuyItem;

	private float mWaitTime;

	private float mBuyItemTime;

	private float mBuyItemTimeOut = 3f;

	private bool mWaitForBreak;

	private float mBreakTime;

	private COMMON_CULTIVATE_STAGE_CONFIG mStageConfig;

	private string JINGYANEFFECT = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	private GameObject mBreakEffectNodeBegin;

	private GameObject mBreakEffectNodeEnd;

	private GameObject mBreakEffectNodeEndSecond;

	public GameObject UpgradeEffectNode;

	private GameObject mBreakLoopEffectNode;

	private GameObject mUpragdeEffectNode;

	private bool mFireBreak;

	private float mFireBreakTime;

	private bool FireEffect;

	private float mFlyBegin;

	private bool mProgressInrc;

	private float mBlessDelta;

	private Vector3 mDeltaEffectPos = Vector3.zero;

	private bool mFireSecond;

	private string BLESSEFFECT = "Effect&UI&Prefabs&UI_JingDuTiao";

	public override void OnInit()
	{
		base.OnInit();
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(ItemHoverBtnOnClick);
		}
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
		if (BreakBtn != null)
		{
			BreakBtn.SetOnClickCallback(BreakBtnOnClick);
		}
		mAutoBreakCounter = new UECounter();
		mAutoBreakCounter.period = 200u;
		FireEffect = false;
		if (AutoBreakCheck != null)
		{
			AutoBreakCheck.SetOnCheckCallback(AutoCheckOnClick);
			AutoBreakCheck.SetChecked(false);
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && EffectNode != null && JINGYANEFFECT != null)
		{
			mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
			mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
			mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
			mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeBegin.layer = 16;
			mBreakEffectNodeEnd = UEMonoTools.NewGameObject();
			mBreakEffectNodeEnd.transform.parent = ProbabilityProgress.transform;
			mBreakEffectNodeEnd.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEnd.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEnd.layer = 16;
			mBreakEffectNodeEndSecond = UEMonoTools.NewGameObject();
			mBreakEffectNodeEndSecond.transform.parent = ProbabilityProgress.transform;
			mBreakEffectNodeEndSecond.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEndSecond.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEndSecond.layer = 16;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
			}
			mBreakLoopEffectNode = UEMonoTools.NewGameObject();
			mBreakLoopEffectNode.transform.parent = UpgradeEffectNode.transform;
			mBreakLoopEffectNode.transform.localPosition = Vector3.zero;
			mBreakLoopEffectNode.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakLoopEffectNode.layer = 16;
			mBreakEffectNodeBegin.SetActive(false);
			mBreakLoopEffectNode.SetActive(false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshConsumes();
	}

	public void ResetCultivateInfo(UECultivateInfo info)
	{
		FireEffect = false;
		mCultivateInfo = info;
		if (info == null)
		{
			return;
		}
		if (Tween != null)
		{
			Tween.enabled = false;
		}
		mStageConfig = mCultivateInfo.GetStageConfig();
		if (mStageConfig != null)
		{
			if (NeedItem != null)
			{
				NeedItem.SetItem(mStageConfig.break_item_id);
			}
			if ((bool)NeedMoneyLabel)
			{
				NeedMoneyLabel.text = mStageConfig.break_need_money.ToString();
			}
		}
		RefreshConsumes();
		RefreshProgress();
	}

	public void RefreshConsumes()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (mStageConfig != null && hostPackSet != null)
		{
			int itemNum = hostPackSet.GetItemNum(mStageConfig.break_item_id);
			if (ItemNumLabel != null)
			{
				ItemNumLabel.text = itemNum + "/" + mStageConfig.break_item_num;
			}
			RefershBtnShowState();
		}
	}

	private void RefreshProgress()
	{
		if (mCultivateInfo != null)
		{
			if (ProbabilityProgress != null)
			{
				ProbabilityProgress.value = (float)mCultivateInfo.BreakPro / 100f;
			}
			if (ProbabilityLabel != null)
			{
				ProbabilityLabel.text = string.Format(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_PROBABILITY"), mCultivateInfo.BreakPro);
			}
		}
	}

	private void RefershBtnShowState()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (mStageConfig == null || hostPackSet == null)
		{
			return;
		}
		int itemNum = hostPackSet.GetItemNum(mStageConfig.break_item_id);
		if (BuyBtn != null)
		{
			if (itemNum < mStageConfig.break_item_num && mCultivateInfo.IsOpenBreakItemBuy())
			{
				BuyBtn.Show(true);
			}
			else
			{
				BuyBtn.Show(false);
			}
		}
		if (AutoBreakCheck != null)
		{
			AutoBreakCheck.Show(mCultivateInfo.IsOpenAutoBreak());
		}
		if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.Show(mCultivateInfo.IsOpenAutoBreakItemBuy());
		}
	}

	private void AutoCheckOnClick(bool check)
	{
		mAutoBreak = check;
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if ((mAutoBreak || mWaitForBuyItem) && mAutoBreakCounter != null && mAutoBreakCounter.IncCounter(cnt))
		{
			mAutoBreakCounter.Reset();
			if (mCultivateInfo == null)
			{
				mAutoBreak = false;
				if (AutoBreakCheck != null)
				{
					AutoBreakCheck.SetChecked(false, false);
				}
			}
			else
			{
				CultivateBreak();
			}
		}
		if (!FireEffect)
		{
			return;
		}
		if (Time.realtimeSinceStartup - mFlyBegin > 0.25f && Time.realtimeSinceStartup - mFlyBegin <= 0.45f)
		{
			mFireSecond = true;
		}
		else if (Time.realtimeSinceStartup - mFlyBegin > 0.45f)
		{
			mFireSecond = false;
			if (mBreakEffectNodeBegin != null)
			{
				mBreakEffectNodeBegin.SetActive(false);
				mBreakEffectNodeBegin.transform.position = EffectNode.transform.position;
			}
		}
		if (mFireSecond)
		{
			iTween.MoveTo(mBreakEffectNodeBegin, mBreakEffectNodeEndSecond.transform.position, 0.2f);
		}
	}

	private void CultivateBreak()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		if (mWaitForBreak)
		{
			mWaitTime = Time.realtimeSinceStartup - mBreakTime;
			if (mWaitTime >= mBuyItemTimeOut)
			{
				ResetAutoSign();
				if (AutoBreakCheck != null)
				{
					AutoBreakCheck.SetChecked(false);
				}
			}
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return;
		}
		int itemNum = hostPackSet.GetItemNum(mCultivateInfo.GetBreakNeedItemId());
		int breakNeedItemNum = mCultivateInfo.GetBreakNeedItemNum();
		if (mWaitForBuyItem)
		{
			if (itemNum < breakNeedItemNum)
			{
				mWaitTime = Time.realtimeSinceStartup - mBuyItemTime;
				if (mWaitTime >= mBuyItemTimeOut)
				{
					mBuyItemTime = 0f;
					mWaitForBuyItem = false;
					if (AutoBreakCheck != null)
					{
						AutoBreakCheck.SetChecked(false);
					}
				}
				return;
			}
			mBuyItemTime = 0f;
			mWaitForBuyItem = false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(mCultivateInfo.GetBreakNeedMoney()))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_UPGRADE_MONEY_LESS"));
			AutoBreakCheck.SetChecked(false);
		}
		else if (UEGlobal.GetHostPackSet() != null && itemNum < breakNeedItemNum)
		{
			int num = breakNeedItemNum - itemNum;
			int itemPrice = UEGlobal.GetItemPrice((int)mCultivateInfo.GetBreakNeedItemId());
			UEItemPriceConf.CostType itemCostType = UEGlobal.GetItemCostType((int)mCultivateInfo.GetBreakNeedItemId());
			if (itemPrice > 0 && AutoBuyCheckBox != null && AutoBuyCheckBox.IsChecked())
			{
				long unbindcost = 0L;
				int num2 = num * itemPrice;
				if (itemPrice > 0 && hostTreasure.CheckCash(num2, ref unbindcost, itemCostType == UEItemPriceConf.CostType.BIND_CASH, true) && UEGlobal.GetHostPackSet().CheckPackRoom(1, 0, 0, true))
				{
					UEC2SCmd.CmdFastShopping(mCultivateInfo.GetBreakNeedItemId(), num);
					mWaitForBuyItem = true;
					mBuyItemTime = Time.realtimeSinceStartup;
				}
				else
				{
					AutoBreakCheck.SetChecked(false);
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_ERRO_ITEM"));
				AutoBreakCheck.SetChecked(false);
			}
		}
		else if (mCultivateInfo.CheckBreak(true))
		{
			uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCultivateInfo.Storage);
			UEC2SCmd.GeneralGrowthOp(UECommonCultivateDef.OpType.BREAK, (int)commonCultivateStorageId, (int)mCultivateInfo.CultivateId);
			mWaitForBreak = true;
			mBreakTime = Time.realtimeSinceStartup;
		}
	}

	private void ResetAutoSign()
	{
		mWaitForBreak = false;
		mBreakTime = 0f;
		mWaitForBuyItem = false;
		mBuyItemTime = 0f;
	}

	private void ItemHoverBtnOnClick()
	{
		if (mCultivateInfo != null && mStageConfig != null)
		{
			UIUtility.ShowIvtrItemHover(mStageConfig.break_item_id);
		}
	}

	private void BuyBtnOnClick()
	{
		if (mCultivateInfo != null && mStageConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(mStageConfig.break_item_id);
			}
		}
	}

	private void BreakBtnOnClick()
	{
		if (mCultivateInfo != null && mCultivateInfo.CheckBreak(true))
		{
			uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCultivateInfo.Storage);
			UEC2SCmd.GeneralGrowthOp(UECommonCultivateDef.OpType.BREAK, (int)commonCultivateStorageId, (int)mCultivateInfo.CultivateId);
		}
	}

	public void BreakRe(bool success)
	{
		mWaitForBreak = false;
		RefreshConsumes();
		if (!success && mCultivateInfo != null)
		{
			EffectFly(mCultivateInfo.BreakPro);
			if (ProbabilityLabel != null)
			{
				ProbabilityLabel.text = string.Format(UEGlobal.GetString("COMMON_CULTIVATE_BREAK_PROBABILITY"), mCultivateInfo.BreakPro);
			}
			PlaySliderTween(ProbabilityProgress.value, (float)mCultivateInfo.BreakPro / 100f);
		}
	}

	public void PlaySliderTween(float from, float to)
	{
		if (Tween != null)
		{
			Tween.from = from;
			Tween.to = to;
			Tween.ResetToBeginning();
			Tween.Play(true);
		}
	}

	public void EffectFly(short bless)
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			EffectNodeProgressBar.SetActive(false);
			FireEffect = true;
			mBreakEffectNodeBegin.SetActive(true);
			mBreakEffectNodeEnd.transform.localPosition = new Vector3((ProbabilityProgress.value - 0.5f) * (float)ProbabilityProgress.foregroundWidget.width + ProbabilityProgress.transform.localPosition.x, ProbabilityProgress.transform.localPosition.y, 0f);
			Vector3 position = mBreakEffectNodeBegin.transform.position;
			Vector3 position2 = mBreakEffectNodeEnd.transform.position;
			Vector3 vector = position2 - position;
			UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: mBreakEffectNodeBegin, fromPos: position, toPos: position2, flyTime: 0.25f);
			mFlyBegin = Time.realtimeSinceStartup;
			mBreakEffectNodeEndSecond.transform.localPosition = new Vector3(((float)bless / 100f - 0.5f) * (float)ProbabilityProgress.foregroundWidget.width + ProbabilityProgress.transform.localPosition.x, ProbabilityProgress.transform.localPosition.y, 0f);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		mBreakEffectNodeBegin.SetActive(false);
	}
}
