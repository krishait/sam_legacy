using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgExchangeItem : DlgChild
{
	private enum COST_TYPE
	{
		MONEY = 0,
		BINDCASH = 1,
		CASH = 2,
		ITEM = 3,
		REPU = 4,
		EXP = 5
	}

	private struct CostData
	{
		public COST_TYPE type;

		public uint itemId;

		public int count;
	}

	public DlgButton InventoryBtn;

	public DlgInventoryItem InventoryItem;

	public UILabel ExChangeNumLabel;

	public DlgGridView CostView;

	public GameObject SatisfyBg;

	public GameObject NoSatisfyBg;

	public GameObject SelectIco;

	public DlgButton UnExchangeBtn;

	public DlgButton ExchangeBtn;

	public DlgButton GoBtn;

	private ITEM_EXCHANGE_CONFIG mConfig;

	private UIDataExchange mShopData;

	private List<CostData> CostList = new List<CostData>();

	public void SetData(UIDataExchange shopData, ITEM_EXCHANGE_CONFIG config)
	{
		if (ExchangeBtn != null)
		{
			ExchangeBtn.SetOnClickCallback(ExchangeClickHandler);
		}
		if (UnExchangeBtn != null)
		{
			UnExchangeBtn.SetOnClickCallback(ExchangeClickHandler);
		}
		if (InventoryBtn != null)
		{
			InventoryBtn.SetOnClickCallback(InventoryClickHandler);
		}
		if (GoBtn != null)
		{
			GoBtn.SetOnClickCallback(GoBtnClickHandler);
		}
		mShopData = shopData;
		mConfig = config;
		CostList.Clear();
		if (config.cost_money > 0)
		{
			CostData item = new CostData
			{
				type = COST_TYPE.MONEY,
				count = config.cost_money
			};
			CostList.Add(item);
		}
		if (config.cost_bindcash > 0)
		{
			CostData item2 = new CostData
			{
				type = COST_TYPE.BINDCASH,
				count = config.cost_bindcash
			};
			CostList.Add(item2);
		}
		if (config.cost_cash > 0)
		{
			CostData item3 = new CostData
			{
				type = COST_TYPE.CASH,
				count = config.cost_cash
			};
			CostList.Add(item3);
		}
		if (config.cost_repu_value > 0)
		{
			CostData item4 = new CostData
			{
				type = COST_TYPE.REPU,
				count = config.cost_repu_value
			};
			CostList.Add(item4);
		}
		if (config.cost_store_exp > 0)
		{
			CostData item5 = new CostData
			{
				type = COST_TYPE.EXP,
				count = config.cost_store_exp
			};
			CostList.Add(item5);
		}
		for (int i = 0; i < config.cost_items.Length; i++)
		{
			if (config.cost_items[i].id != 0 && config.cost_items[i].count > 0)
			{
				CostData item6 = new CostData
				{
					type = COST_TYPE.ITEM,
					itemId = config.cost_items[i].id,
					count = config.cost_items[i].count
				};
				CostList.Add(item6);
			}
		}
		if (SelectIco != null)
		{
			SelectIco.SetActive(false);
		}
		UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(config.item_id, 0u, config.item_count);
		if (uEIvtrItem != null)
		{
			uEIvtrItem.SetBind(config.is_bind == 1);
			if (InventoryItem != null)
			{
				InventoryItem.SetItem(uEIvtrItem);
			}
		}
		if (CostView != null)
		{
			CostView.Init(CostList.Count, CostViewCreate, CostViewSelect);
			CostView.UpdateView();
		}
		RefreshBtn();
	}

	public void Refresh()
	{
		RefreshBtn();
		if (CostView != null)
		{
			for (int i = 0; i < CostView.GetCellCount(); i++)
			{
				RefreshCostLabel(CostView.GetCell(i), i);
			}
		}
	}

	private void RefreshBtn()
	{
		if (ExChangeNumLabel != null)
		{
			uint num = mConfig.is_limited;
			if (mConfig != null && UEGlobal.GetCoolTimeMan() != null && UEGlobal.GetCoolTimeMan().LongCoolDownMap != null && UEGlobal.GetCoolTimeMan().LongCoolDownMap.ContainsKey((int)mConfig.id))
			{
				num = ((mConfig.is_limited >= UEGlobal.GetCoolTimeMan().LongCoolDownMap[(int)mConfig.id].Exchange_Count) ? (mConfig.is_limited - UEGlobal.GetCoolTimeMan().LongCoolDownMap[(int)mConfig.id].Exchange_Count) : 0u);
			}
			if (mConfig != null)
			{
				if (mConfig.reset_type == 0)
				{
					ExChangeNumLabel.text = string.Format(UEGlobal.GetString("EXCHANGE_NUM_FORVER"), num);
				}
				else if (mConfig.reset_type == 1)
				{
					ExChangeNumLabel.text = string.Format(UEGlobal.GetString("EXCHANGE_NUM"), num);
				}
				else if (mConfig.reset_type == 2)
				{
					ExChangeNumLabel.text = string.Format(UEGlobal.GetString("EXCHANGE_NUM_WEEK"), num);
				}
				else if (mConfig.reset_type == 3)
				{
					ExChangeNumLabel.text = string.Format(UEGlobal.GetString("EXCHANGE_NUM_MONTH"), num);
				}
			}
		}
		bool flag = CheckCondition(false);
		bool flag2 = CheckTask(false);
		if (flag && flag2)
		{
			if (ExchangeBtn != null)
			{
				ExchangeBtn.Show(true);
			}
			if (UnExchangeBtn != null)
			{
				UnExchangeBtn.Show(false);
			}
			if (SatisfyBg != null)
			{
				SatisfyBg.SetActive(true);
			}
			if (NoSatisfyBg != null)
			{
				NoSatisfyBg.SetActive(false);
			}
			if (GoBtn != null)
			{
				GoBtn.Show(false);
			}
			return;
		}
		if (ExchangeBtn != null)
		{
			ExchangeBtn.Show(false);
		}
		if (SatisfyBg != null)
		{
			SatisfyBg.SetActive(false);
		}
		if (NoSatisfyBg != null)
		{
			NoSatisfyBg.SetActive(true);
		}
		if (flag)
		{
			if (UnExchangeBtn != null)
			{
				UnExchangeBtn.Show(false);
			}
			if (GoBtn != null)
			{
				GoBtn.Show(true);
			}
		}
		else
		{
			if (UnExchangeBtn != null)
			{
				UnExchangeBtn.Show(true);
			}
			if (GoBtn != null)
			{
				GoBtn.Show(false);
			}
		}
	}

	private void CostViewCreate(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
		UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
		CostData costData = CostList[index];
		if (cellComponent3 != null)
		{
			cellComponent3.text = costData.count.ToString();
		}
		switch (costData.type)
		{
		case COST_TYPE.CASH:
			if (cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, "Item_Diamond_Gold");
			}
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color32(234, 138, 9, byte.MaxValue);
			}
			break;
		case COST_TYPE.BINDCASH:
			if (cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, "Item_Diamond_Blue");
			}
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color32(170, 85, byte.MaxValue, byte.MaxValue);
			}
			break;
		case COST_TYPE.MONEY:
			if (cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, "Gold");
			}
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color32(54, 140, 253, byte.MaxValue);
			}
			break;
		case COST_TYPE.ITEM:
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(costData.itemId, 0u, costData.count);
			if (uEIvtrItem != null && cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, uEIvtrItem.GetIconName());
			}
			if (uEIvtrItem != null && cellComponent2 != null)
			{
				cellComponent2.color = UEUtility.GetQualityColor32(uEIvtrItem.Quality);
			}
			break;
		}
		case COST_TYPE.REPU:
			if (cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, UIShareRes.icon_league_contri);
			}
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color32(54, 140, 253, byte.MaxValue);
			}
			break;
		case COST_TYPE.EXP:
			if (cellComponent != null)
			{
				UEUITools.SetSpriteName(cellComponent, "Item_Full_Exp");
			}
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color32(54, 140, 253, byte.MaxValue);
			}
			break;
		}
		RefreshCostLabel(cell, index);
	}

	private void CostViewSelect(DlgGridCell cell, int index)
	{
		CostData costData = CostList[index];
		if (costData.type == COST_TYPE.ITEM)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(costData.itemId, 0u, costData.count);
			if (uEIvtrItem != null)
			{
				UIUtility.ShowIvtrItemHover(uEIvtrItem);
			}
		}
	}

	private void RefreshCostLabel(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(2);
		if (!(cellComponent != null) || index >= CostList.Count)
		{
			return;
		}
		if (CostList[index].type == COST_TYPE.BINDCASH || CostList[index].type == COST_TYPE.MONEY || CostList[index].type == COST_TYPE.CASH)
		{
			cellComponent.text = CostList[index].count.ToString();
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return;
			}
			if (CostList[index].type == COST_TYPE.BINDCASH)
			{
				long unbindcost = 0L;
				if (hostTreasure.CheckCash(CostList[index].count, ref unbindcost))
				{
					cellComponent.color = Color.green;
				}
				else
				{
					cellComponent.color = Color.red;
				}
			}
			if (CostList[index].type == COST_TYPE.CASH)
			{
				long unbindcost2 = 0L;
				if (hostTreasure.CheckCash(CostList[index].count, ref unbindcost2, false))
				{
					cellComponent.color = Color.green;
				}
				else
				{
					cellComponent.color = Color.red;
				}
			}
			if (CostList[index].type == COST_TYPE.MONEY)
			{
				if (hostTreasure.CheckMoney(CostList[index].count))
				{
					cellComponent.color = Color.green;
				}
				else
				{
					cellComponent.color = Color.red;
				}
			}
		}
		else if (CostList[index].type == COST_TYPE.EXP)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (hostPlayer.StoreExp < CostList[index].count)
				{
					cellComponent.color = Color.red;
				}
				else
				{
					cellComponent.color = Color.green;
				}
				cellComponent.text = hostPlayer.StoreExp + "/" + CostList[index].count.ToString();
			}
		}
		else if (CostList[index].type == COST_TYPE.ITEM)
		{
			int num = 0;
			num = GetItemCountInPack(CostList[index].itemId);
			if (num < CostList[index].count)
			{
				cellComponent.color = Color.red;
			}
			else
			{
				cellComponent.color = Color.green;
			}
			cellComponent.text = num.ToString() + "/" + CostList[index].count;
		}
	}

	private void ExchangeClickHandler()
	{
		if (!CheckExchange(true) || mConfig == null)
		{
			return;
		}
		UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(mConfig.item_id);
		if (ivrtInfo != null)
		{
			if (mConfig.confirm_again)
			{
				string text = string.Format(UEGlobal.GetString("EXCHANGE_CONFIRM_AGAIN"), ivrtInfo.GetNameWithColor(), mConfig.item_count);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, ExchangeConfirm, GetStoreID(), (int)mConfig.id);
			}
			else
			{
				UEC2SCmd.Exchange(GetStoreID(), (int)mConfig.id);
			}
		}
	}

	private void ExchangeConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int storeTid = (int)info1;
			int itemTid = (int)info2;
			UEC2SCmd.Exchange(storeTid, itemTid);
		}
	}

	protected virtual int GetStoreID()
	{
		if (mShopData != null)
		{
			return mShopData.shop_tid;
		}
		return 0;
	}

	private void InventoryClickHandler()
	{
		if (mConfig != null)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(mConfig.item_id, 0u, mConfig.item_count);
			if (uEIvtrItem != null)
			{
				uEIvtrItem.SetBind(mConfig.is_bind == 1);
				UIUtility.ShowIvtrItemHover(uEIvtrItem);
			}
		}
	}

	private void GoBtnClickHandler()
	{
		if (mShopData == null || mShopData.limitTaskId == 0 || string.IsNullOrEmpty(mShopData.taskPos))
		{
			return;
		}
		string[] array = mShopData.taskPos.Split('|');
		if (array.Length == 4)
		{
			int result = 0;
			int.TryParse(array[0], out result);
			float result2 = 0f;
			float.TryParse(array[1], out result2);
			float result3 = 0f;
			float.TryParse(array[2], out result3);
			float result4 = 0f;
			float.TryParse(array[3], out result4);
			Vector3 destPos = new Vector3(result2, result3, result4);
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.NavToPos(destPos, result);
			}
		}
		UEGlobal.GetUIMan().CloseAllDialogBut(UIDataUtil.GetDlgsSavedOnBtnClose());
	}

	private bool CheckExchange(bool showNotify)
	{
		if (!CheckCondition(showNotify))
		{
			return false;
		}
		return CheckTask(showNotify);
	}

	private bool CheckCondition(bool showNotify)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (hostPlayer == null || coolTimeMan == null || mConfig == null)
		{
			return false;
		}
		if (coolTimeMan.LongCoolDownMap != null && coolTimeMan.LongCoolDownMap.ContainsKey((int)mConfig.id))
		{
			UEHostCoolTime.LongCoolDown longCoolDown = coolTimeMan.LongCoolDownMap[(int)mConfig.id];
			if (mConfig.item_count > 0 && longCoolDown.Exchange_Count >= mConfig.is_limited)
			{
				if (showNotify && mConfig != null)
				{
					if (mConfig.reset_type == 0)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_FORVER"));
					}
					else if (mConfig.reset_type == 1)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_TODAY"));
					}
					else if (mConfig.reset_type == 2)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_WEEK"));
					}
					else if (mConfig.reset_type == 3)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_MONTH"));
					}
				}
				return false;
			}
		}
		if (mConfig.require_player_level_min > hostPlayer.Level)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EXCHANGE_ERRO_LEVEL"), mConfig.require_player_level_min));
			}
			return false;
		}
		if (mConfig.require_player_level_max < hostPlayer.Level)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EXCHANGE_ERRO_LEVEL_HIGH"), mConfig.require_player_level_min));
			}
			return false;
		}
		if (mConfig.require_fight_power > hostPlayer.FightPower)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EXCHANGE_ERRO_POWER"), mConfig.require_fight_power));
			}
			return false;
		}
		if (UEGlobal.GetHostTreasure() != null && !UEGlobal.GetHostTreasure().CheckMoney(mConfig.cost_money, showNotify))
		{
			return false;
		}
		long unbindcost = 0L;
		if (UEGlobal.GetHostTreasure() != null && !UEGlobal.GetHostTreasure().CheckCash(mConfig.cost_bindcash, ref unbindcost, true, showNotify))
		{
			return false;
		}
		if (UEGlobal.GetHostTreasure() != null && !UEGlobal.GetHostTreasure().CheckCash(mConfig.cost_cash, ref unbindcost, false, showNotify))
		{
			return false;
		}
		for (int i = 0; i < mConfig.cost_items.Length; i++)
		{
			if (mConfig.cost_items[i].id != 0 && mConfig.cost_items[i].count > GetItemCountInPack(mConfig.cost_items[i].id))
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_ITEM"));
				}
				return false;
			}
		}
		if (mConfig != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetReputaionByIndex((UEHostDef.ReputationIndex)mConfig.cost_repu) < mConfig.cost_repu_value)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_REPU"));
			}
			return false;
		}
		if (mConfig.unlock_need_league_lvl > 0 && (hostPlayer.GetLeague() == null || mConfig.unlock_need_league_lvl > hostPlayer.GetLeague().GetLevel()))
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_ERRO_LEAGUE"));
			}
			return false;
		}
		if (hostPlayer.StoreExp < mConfig.cost_store_exp)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EXCHANGE_STORE_EXP"));
			}
			return false;
		}
		if (mConfig.tower_layer > 0 && !UEGlobal.GetDungeon().CheckPassTowerLayer(mConfig.tower_layer - 1))
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EXCHANGE_NOT_PASS_TOWER_LAYER"), mConfig.tower_layer));
			}
			return false;
		}
		if (mConfig.require_repu != 0 && mConfig.require_repu_value > 0)
		{
			REPUTATION_CONFIG reputationConfig = UEDataUtil.GetReputationConfig();
			if (reputationConfig == null)
			{
				UELogMan.LogError("CanNot Get RepuTation_Config when Exchange Item Check!!!!");
				return false;
			}
			uint require_repu = mConfig.require_repu;
			int require_repu_value = mConfig.require_repu_value;
			if (hostPlayer.Reputation == null || hostPlayer.Reputation.Length <= require_repu || reputationConfig.reputation_data == null || reputationConfig.reputation_data.Length <= require_repu || require_repu < 0)
			{
				UELogMan.LogError("CanNot Get RepuTation_Config when Exchange Item Check!!!!");
				return false;
			}
			if (hostPlayer.Reputation[require_repu] < require_repu_value)
			{
				if (showNotify)
				{
					if (require_repu == 47)
					{
						UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
						if (apocalypseMazeMan == null)
						{
							return false;
						}
						string layerName = apocalypseMazeMan.GetLayerName(require_repu_value, true);
						UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("REPU_EXCHANGE_APOCALYPSE_MAZE_NOT_ENOUGH"), layerName));
					}
					else
					{
						string textByID = UEGlobal.GetDataMan().GetTextByID(reputationConfig.reputation_data[require_repu].repu_name_id);
						UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("REPU_EXCHANGE_NOT_ENOUGH"), textByID, require_repu_value));
					}
				}
				return false;
			}
		}
		if (!CheckDailyLimit(showNotify))
		{
			return false;
		}
		return true;
	}

	private bool CheckDailyLimit(bool showNotify)
	{
		UEHostUser hostUser = UEGlobal.GetHostUser();
		DataMan dataMan = UEGlobal.GetDataMan();
		if (mConfig == null || hostUser == null || dataMan == null)
		{
			return false;
		}
		UEDailyExchangeLimitMan exchangeLimitMan = hostUser.ExchangeLimitMan;
		if (exchangeLimitMan != null)
		{
			int result = 0;
			for (int i = 0; i < mConfig.cost_items.Length; i++)
			{
				if (exchangeLimitMan.GetItemRestTimes(mConfig.cost_items[i].id, out result) && result < mConfig.cost_items[i].count)
				{
					if (showNotify)
					{
						DATA_TYPE dt;
						DATA_ESSENCE dATA_ESSENCE = dataMan.GetData(mConfig.cost_items[i].id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as DATA_ESSENCE;
						UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EXCHANGE_ERRO_REACHDAILYLIMIT"), dATA_ESSENCE.name));
					}
					return false;
				}
			}
			return true;
		}
		UELogMan.LogError("Can Not Find UEDailyExchangeLimitMan");
		return false;
	}

	private bool CheckTask(bool showNotify)
	{
		if (mShopData == null)
		{
			return true;
		}
		if (mShopData.limitTaskId != 0)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID((uint)mShopData.limitTaskId);
				if (activeTaskByID == null)
				{
					if (showNotify)
					{
						UEGlobal.ShowNotify(mShopData.taskErro);
					}
					return false;
				}
			}
		}
		return true;
	}

	private int GetItemCountInPack(uint tid)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		int itemTotalNum = hostPack.GetItemTotalNum(tid);
		hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		itemTotalNum += hostPack.GetItemTotalNum(tid);
		hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_MINION_PACK);
		return itemTotalNum + hostPack.GetItemTotalNum(tid);
	}

	public void SelectCell()
	{
		if (SelectIco != null)
		{
			SelectIco.SetActive(true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		CostList = null;
	}
}
