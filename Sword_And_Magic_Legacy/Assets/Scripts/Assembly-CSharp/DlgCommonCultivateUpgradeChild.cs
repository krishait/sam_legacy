using System.Collections.Generic;
using UnityEngine;

public class DlgCommonCultivateUpgradeChild : DlgChild
{
	public GameObject MaxStageTip;

	public GameObject UnMaxStageTip;

	public UILabel MaxStageLabel;

	public UILabel UnMaxStageLabel;

	public GameObject MaxStageNode;

	public GameObject UpgradeNode;

	public DlgInventoryItem NeedItem;

	public UILabel ItemNumLabel;

	public DlgButton ItemHoverBtn;

	public UILabel MoneyLabel;

	public DlgButton BuyBtn;

	public DlgButton UpgradeBtn;

	public DlgGridView AttrView;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public UILabel DescLabel;

	public DlgTabView AttributeTabView;

	public DlgFitContentScrollView BreakAttributeView;

	public DlgCheckBox AutoUpgradeCheck;

	public DlgCheckBox AutoBuyCheckBox;

	public int AutoUpgredateTime = 200;

	private UECultivateInfo mCultivateInfo;

	private UEHostPackSet mPackSet;

	private uint mCultivateId;

	private COMMON_CULTIVATE_PACKAGE_CONFIG mCultivatePackageConfig;

	private List<UECultivateInfo.CultivateAttr> mAttrLst;

	private List<BreakAttribute> mBreakAttributes;

	private UECultivateInfo.CultivateState mCurState;

	private UECounter mAutoUpgradeCounter;

	private bool mAutoUpgrade;

	private bool mWaitForBuyItem;

	private float mWaitTime;

	private float mBuyItemTime;

	private float mBuyItemTimeOut = 3f;

	private bool mWaitForUpgrade;

	private float mUpgradeTime;

	public override void OnInit()
	{
		base.OnInit();
		mPackSet = UEGlobal.GetHostPackSet();
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnClick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(UpgradeBtnOnClick);
		}
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(ItemHoverOnClick);
		}
		if (AutoUpgradeCheck != null)
		{
			AutoUpgradeCheck.SetOnCheckCallback(AutoCheckOnClick);
			AutoUpgradeCheck.SetChecked(false);
		}
		mAutoUpgradeCounter = new UECounter();
		mAutoUpgradeCounter.period = 200u;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshConsumes();
	}

	public void ResetCultivateInfo(UECultivateInfo info)
	{
		mCultivateInfo = info;
		ResetAutoSign();
		if (AutoUpgradeCheck != null)
		{
			AutoUpgradeCheck.SetChecked(false);
		}
		if (info == null)
		{
			return;
		}
		mCultivateId = info.CultivateId;
		mCultivatePackageConfig = mCultivateInfo.GetPackageConfig();
		if (mCultivateInfo == null || mCultivatePackageConfig == null)
		{
			return;
		}
		mBreakAttributes = mCultivateInfo.GetBreakAttributes();
		mAttrLst = mCultivateInfo.GetCultivateAttr();
		if (mAttrLst != null && AttrView != null)
		{
			AttrView.Init(mAttrLst.Count, AttrCellCreate);
			AttrView.UpdateView();
		}
		COMMON_CULTIVATE_STAGE_CONFIG stageConfig = mCultivateInfo.GetStageConfig();
		if (stageConfig != null)
		{
			if (NeedItem != null)
			{
				NeedItem.SetItem(stageConfig.need_item_id);
			}
			if (MoneyLabel != null)
			{
				MoneyLabel.text = stageConfig.cultivate_need_money.ToString();
			}
		}
		RefreshStageInfo();
		RefreshConsumes();
		RefreshAttributeTabView();
		RefreshFightPower();
	}

	private void AttrCellCreate(DlgGridCell cell, int index)
	{
		DlgCommonCultivateAttrCell dlgCommonCultivateAttrCell = cell as DlgCommonCultivateAttrCell;
		if (dlgCommonCultivateAttrCell != null)
		{
			dlgCommonCultivateAttrCell.InitAttr(mAttrLst[index]);
		}
	}

	private void RefreshStageInfo()
	{
		if (mCultivateInfo != null)
		{
			mCurState = mCultivateInfo.StateType;
			if (MaxStageTip != null)
			{
				MaxStageTip.SetActive(mCultivateInfo.CultivateStage >= mCultivatePackageConfig.max_stage);
			}
			if (UnMaxStageTip != null)
			{
				UnMaxStageTip.SetActive(mCultivateInfo.CultivateStage < mCultivatePackageConfig.max_stage);
			}
			if (MaxStageLabel != null)
			{
				MaxStageLabel.text = mCultivatePackageConfig.max_stage.ToString();
			}
			if (UnMaxStageLabel != null)
			{
				UnMaxStageLabel.text = mCultivatePackageConfig.max_stage.ToString();
			}
			if (MaxStageNode != null)
			{
				MaxStageNode.SetActive(mCurState == UECultivateInfo.CultivateState.Max);
			}
			if (UpgradeNode != null)
			{
				UpgradeNode.SetActive(mCurState == UECultivateInfo.CultivateState.Upgrade);
			}
		}
	}

	private void RefreshConsumes()
	{
		if (mCultivateInfo == null || mCultivatePackageConfig == null)
		{
			return;
		}
		COMMON_CULTIVATE_STAGE_CONFIG stageConfig = mCultivateInfo.GetStageConfig();
		if (stageConfig != null)
		{
			UECultivateInfo.CultivateState stateType = mCultivateInfo.StateType;
			int num = 0;
			if (mPackSet != null)
			{
				num = mPackSet.GetItemNum(stageConfig.need_item_id);
			}
			if (ItemNumLabel != null)
			{
				ItemNumLabel.text = num + "/" + stageConfig.need_item_num;
			}
			RefershBtnShowState();
		}
	}

	private void RefreshAttributeTabView()
	{
		bool flag = RefreshBreakAttributeCells();
		if (!(AttributeTabView != null))
		{
			return;
		}
		if (flag)
		{
			AttributeTabView.Show();
			string[] array = new string[2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = UEGlobal.GetString("COMMON_CULTIVATE_ATTRIBUTE_TAB" + i);
			}
			AttributeTabView.Init(array, OnSelectAttributeCell);
			int defaultSelectedIndex = ((AttributeTabView.CurSelectlIndex != -1) ? AttributeTabView.CurSelectlIndex : 0);
			AttributeTabView.UpdateView(defaultSelectedIndex);
		}
		else
		{
			AttributeTabView.Show(false);
			AttrView.Show(true);
		}
	}

	private void RefreshAttr()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		if (AttrView != null)
		{
			int cellCount = AttrView.GetCellCount();
			for (int i = 0; i < cellCount; i++)
			{
				DlgCommonCultivateAttrCell dlgCommonCultivateAttrCell = AttrView.GetCell(i) as DlgCommonCultivateAttrCell;
				if (dlgCommonCultivateAttrCell != null)
				{
					dlgCommonCultivateAttrCell.RefreshStarView();
				}
			}
		}
		RefreshFightPower();
	}

	public void RefreshFightPower()
	{
		if (mAttrLst == null || !(PowerLabel != null))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < mAttrLst.Count; i++)
		{
			num += mAttrLst[i].GetPower();
		}
		for (int j = 0; j < mBreakAttributes.Count; j++)
		{
			num += mBreakAttributes[j].GetFightPower();
		}
		if (num > 0)
		{
			if (PowerNode != null)
			{
				PowerNode.SetActive(true);
			}
			PowerLabel.text = "+" + num;
		}
		else if (PowerNode != null)
		{
			PowerNode.SetActive(false);
		}
	}

	public bool RefreshBreakAttributeCells()
	{
		if (mBreakAttributes != null && BreakAttributeView != null)
		{
			BreakAttributeView.Clear();
			BreakAttributeView.Init(mBreakAttributes.Count, OnCreateBreakAttributeCell);
			BreakAttributeView.UpdateView();
			return mBreakAttributes.Count != 0;
		}
		return false;
	}

	private void OnSelectAttributeCell(DlgGridCell cell, int index)
	{
		if (AttrView != null)
		{
			AttrView.Show(index == 0);
		}
		if (BreakAttributeView != null)
		{
			BreakAttributeView.Show(index == 1);
		}
	}

	public void OnCreateBreakAttributeCell(DlgGridCell cell, int index)
	{
		DlgBreakAttributeCell dlgBreakAttributeCell = cell as DlgBreakAttributeCell;
		if (dlgBreakAttributeCell != null && mBreakAttributes != null)
		{
			dlgBreakAttributeCell.Init(mBreakAttributes[index]);
		}
	}

	private void RefershBtnShowState()
	{
		if (mCultivateInfo == null || mCultivatePackageConfig == null)
		{
			return;
		}
		COMMON_CULTIVATE_STAGE_CONFIG stageConfig = mCultivateInfo.GetStageConfig();
		if (stageConfig == null)
		{
			return;
		}
		int num = 0;
		if (mPackSet != null)
		{
			num = mPackSet.GetItemNum(stageConfig.need_item_id);
		}
		if (BuyBtn != null)
		{
			if (num < stageConfig.need_item_num && mCultivateInfo.IsOpenUpgradeItemBuy())
			{
				BuyBtn.Show(true);
			}
			else
			{
				BuyBtn.Show(false);
			}
		}
		if (AutoUpgradeCheck != null)
		{
			AutoUpgradeCheck.Show(mCultivateInfo.IsOpenAutoUpgrade());
		}
		if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.Show(mCultivateInfo.IsOpenAutoUpgradeItemBuy());
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if ((!mAutoUpgrade && !mWaitForBuyItem) || mAutoUpgradeCounter == null || !mAutoUpgradeCounter.IncCounter(cnt))
		{
			return;
		}
		mAutoUpgradeCounter.Reset();
		if (mCultivateInfo == null)
		{
			mAutoUpgrade = false;
			if (AutoUpgradeCheck != null)
			{
				AutoUpgradeCheck.SetChecked(false, false);
			}
		}
		else
		{
			CultivateUpgrade();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		mAutoUpgrade = false;
		if (AutoUpgradeCheck != null)
		{
			AutoUpgradeCheck.SetChecked(false, false);
		}
	}

	private void BuyBtnOnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null && mCultivateInfo != null)
		{
			COMMON_CULTIVATE_STAGE_CONFIG stageConfig = mCultivateInfo.GetStageConfig();
			if (stageConfig != null)
			{
				dlgGeneralItemBuy.InitData(stageConfig.need_item_id);
			}
		}
	}

	private void UpgradeBtnOnClick()
	{
		CultivateUpgrade();
	}

	private void ItemHoverOnClick()
	{
		COMMON_CULTIVATE_STAGE_CONFIG stageConfig = mCultivateInfo.GetStageConfig();
		if (stageConfig != null)
		{
			UIUtility.ShowIvtrItemHover(stageConfig.need_item_id);
		}
	}

	private void AutoCheckOnClick(bool check)
	{
		mAutoUpgrade = check;
	}

	private void CultivateUpgrade()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		if (mWaitForUpgrade)
		{
			mWaitTime = Time.realtimeSinceStartup - mUpgradeTime;
			if (mWaitTime >= mBuyItemTimeOut)
			{
				ResetAutoSign();
				if (AutoUpgradeCheck != null)
				{
					AutoUpgradeCheck.SetChecked(false);
				}
			}
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null)
		{
			return;
		}
		int itemNum = hostPackSet.GetItemNum(mCultivateInfo.GetUpgradeNeedItemId());
		int upgradeNeedItemNum = mCultivateInfo.GetUpgradeNeedItemNum();
		if (mWaitForBuyItem)
		{
			if (itemNum < upgradeNeedItemNum)
			{
				mWaitTime = Time.realtimeSinceStartup - mBuyItemTime;
				if (mWaitTime >= mBuyItemTimeOut)
				{
					mBuyItemTime = 0f;
					mWaitForBuyItem = false;
					if (AutoUpgradeCheck != null)
					{
						AutoUpgradeCheck.SetChecked(false);
					}
				}
				return;
			}
			mBuyItemTime = 0f;
			mWaitForBuyItem = false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (!hostTreasure.CheckMoney(mCultivateInfo.GetUpgradeNeedMoney()))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_UPGRADE_MONEY_LESS"));
			AutoUpgradeCheck.SetChecked(false);
		}
		else if (UEGlobal.GetHostPackSet() != null && itemNum < upgradeNeedItemNum)
		{
			int num = upgradeNeedItemNum - itemNum;
			int itemPrice = UEGlobal.GetItemPrice((int)mCultivateInfo.GetUpgradeNeedItemId());
			UEItemPriceConf.CostType itemCostType = UEGlobal.GetItemCostType((int)mCultivateInfo.GetUpgradeNeedItemId());
			if (itemPrice > 0 && AutoBuyCheckBox != null && AutoBuyCheckBox.IsChecked())
			{
				long unbindcost = 0L;
				int num2 = num * itemPrice;
				if (itemPrice > 0 && hostTreasure.CheckCash(num2, ref unbindcost, itemCostType == UEItemPriceConf.CostType.BIND_CASH, true) && UEGlobal.GetHostPackSet().CheckPackRoom(1, 0, 0, true))
				{
					UEC2SCmd.CmdFastShopping(mCultivateInfo.GetUpgradeNeedItemId(), num);
					mWaitForBuyItem = true;
					mBuyItemTime = Time.realtimeSinceStartup;
				}
				else
				{
					AutoUpgradeCheck.SetChecked(false);
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("COMMON_CULTIVATE_UPGRADE_ERR_ITEM"));
				AutoUpgradeCheck.SetChecked(false);
			}
		}
		else if (mCultivateInfo.CheckUpgrade(true))
		{
			uint commonCultivateStorageId = UEGlobal.GetCommonCultivateMan().GetCommonCultivateStorageId(mCultivateInfo.Storage);
			UEC2SCmd.GeneralGrowthOp(UECommonCultivateDef.OpType.UPGRADE, (int)commonCultivateStorageId, (int)mCultivateInfo.CultivateId);
			mWaitForUpgrade = true;
			mUpgradeTime = Time.realtimeSinceStartup;
		}
	}

	private void ResetAutoSign()
	{
		mWaitForUpgrade = false;
		mUpgradeTime = 0f;
		mWaitForBuyItem = false;
		mBuyItemTime = 0f;
	}

	public void CultivateUpgradeRe(uint stroage, uint cultivateId, int attrIndex)
	{
		mWaitForUpgrade = false;
		if (mCultivateInfo == null)
		{
			return;
		}
		if (cultivateId == mCultivateId)
		{
			if (mCultivateInfo.StateType == UECultivateInfo.CultivateState.Max)
			{
				RefreshStageInfo();
			}
			mAttrLst = mCultivateInfo.GetCultivateAttr();
			if (mAttrLst != null && AttrView != null)
			{
				AttrView.Init(mAttrLst.Count, AttrCellCreate);
				AttrView.UpdateView();
			}
			RefreshAttr();
			if (AttrView != null)
			{
				int cellCount = AttrView.GetCellCount();
				for (int i = 0; i < cellCount; i++)
				{
					DlgCommonCultivateAttrCell dlgCommonCultivateAttrCell = AttrView.GetCell(i) as DlgCommonCultivateAttrCell;
					if (dlgCommonCultivateAttrCell != null && dlgCommonCultivateAttrCell.IsOpen && i == attrIndex)
					{
						dlgCommonCultivateAttrCell.PlayEffect();
					}
				}
			}
		}
		RefreshConsumes();
	}
}
