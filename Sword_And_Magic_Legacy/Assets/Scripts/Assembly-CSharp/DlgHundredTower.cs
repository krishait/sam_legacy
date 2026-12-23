using System.Collections.Generic;
using UnityEngine;

public class DlgHundredTower : DlgPanel
{
	public class TowerPageDetailInfo
	{
		public int layer;

		public int self_time;

		public long short_roleid;

		public int short_time;

		public string owner_name;

		public byte owner_prof;

		public byte owner_gender;

		public bool isValid;

		public void SetInfo(UEGSS2CTowerLayerRe cmd)
		{
			if (cmd != null)
			{
				layer = cmd.layer - 1;
				if (layer <= 0)
				{
					layer = 0;
				}
				self_time = cmd.self_time;
				short_roleid = cmd.short_roleid;
				short_time = cmd.short_time;
				owner_name = cmd.owner_name;
				owner_prof = cmd.short_prof;
				owner_gender = cmd.short_gender;
				isValid = true;
			}
		}

		public void Reset()
		{
			isValid = false;
			layer = 0;
			self_time = 0;
			short_roleid = 0L;
			owner_name = string.Empty;
		}
	}

	public class TowerPageGeneralInfo
	{
		public DYNAMIC_INSTANCE_CONFIG dungeonConf;

		public int hostPassTime;

		public bool isPass;

		public bool isCanEnter;

		public string bgPath;

		public UEDungeon.DUNGEON_TOWER_MODE towerMode;
	}

	public DlgButton enterTower_Btn;

	public DlgFoldingScrollView mFoldingScroll;

	public DlgButton prePage_Btn;

	public DlgButton nextPage_Btn;

	public UILabel pageInfo_Label;

	public DlgButton modeChange_btn;

	public UILabel mode_Label;

	public DlgCheckBox modeChange_CheckBox;

	public GameObject changeTime_Node;

	public UILabel challengeTime_Label;

	public DlgButton challengeTime_Btn;

	public DlgButton help_Btn;

	public UISprite challengeModeSwap_icon;

	public DlgButton challengeModeSwap_Item_Btn;

	public Color[] selectColors;

	private UEDungeon mDungeonData;

	private List<UIDataHundredTowerMap> dungeonBgConf;

	private TOWER_CONFIG[] mTowerConfig = new TOWER_CONFIG[2];

	private int[] mHostMostLayer = new int[2];

	private int[] towerDungeonNum = new int[2];

	private Dictionary<UEDungeon.DUNGEON_TOWER_MODE, DYNAMIC_INSTANCE_CONFIG[]> configs = new Dictionary<UEDungeon.DUNGEON_TOWER_MODE, DYNAMIC_INSTANCE_CONFIG[]>();

	private VIP_CONFIG vipInfo;

	private int displayNum = -1;

	private int disPlayLimit = 5;

	private int[] towerLayerMax = new int[2];

	private bool isInitSuccess;

	private const int CELL_PER_PAGE = 20;

	private int selectedLayer = -1;

	private int selectedCellIndex = -1;

	private bool isCellSelected;

	private int maxPage = 1;

	private int curPage = 1;

	private UEDungeon.DUNGEON_TOWER_MODE displayMode;

	private List<DYNAMIC_INSTANCE_CONFIG> displayedConfigs = new List<DYNAMIC_INSTANCE_CONFIG>();

	private TowerPageDetailInfo pageDetailInfo = new TowerPageDetailInfo();

	private UEGSS2CTowerRe serverData;

	public override void OnInit()
	{
		base.OnInit();
		InitUIConfig();
		InitPanelEmpty();
		if (InitData())
		{
			RefreshData(UEDungeon.DUNGEON_TOWER_MODE.Normal, true);
			RefreshPanel();
		}
	}

	private void InitUIConfig()
	{
		if (prePage_Btn != null)
		{
			prePage_Btn.SetOnClickCallback(OnPreBtnClick);
		}
		if (nextPage_Btn != null)
		{
			nextPage_Btn.SetOnClickCallback(OnNextBtnClick);
		}
		if (help_Btn != null)
		{
			help_Btn.SetOnClickCallback(OnHelpBtnClick);
		}
		if (enterTower_Btn != null)
		{
			enterTower_Btn.SetOnClickCallback(OnEnterTowerBtnClick);
		}
		if (challengeTime_Btn != null)
		{
			challengeTime_Btn.SetOnClickCallback(OnBuyTicketBtnClick);
		}
		if (modeChange_btn != null)
		{
			modeChange_btn.SetOnClickCallback(OnModeChangeBtnClick);
		}
		if (modeChange_CheckBox != null)
		{
			modeChange_CheckBox.SetOnCheckCallback(ModeChangeOnCheck);
		}
		if (challengeModeSwap_icon != null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(specialIDConfig.wipeout_cost_item, 0u, 1);
				if (uEIvtrItem != null)
				{
					UEUITools.SetSpriteName(challengeModeSwap_icon, uEIvtrItem.GetIconName());
				}
			}
		}
		if (modeChange_CheckBox != null)
		{
			modeChange_CheckBox.SetChecked(false, false);
		}
		if (challengeModeSwap_Item_Btn != null)
		{
			challengeModeSwap_Item_Btn.SetOnClickCallback(OnChallengeModeSwapItemBtnClick);
		}
	}

	private void InitPanelEmpty()
	{
		if (mFoldingScroll != null)
		{
			mFoldingScroll.Init(0, null);
			mFoldingScroll.UpdateView();
		}
		if (pageInfo_Label != null)
		{
			pageInfo_Label.text = string.Empty;
		}
		if (mode_Label != null)
		{
			mode_Label.text = string.Empty;
		}
		if (changeTime_Node != null)
		{
			changeTime_Node.SetActive(false);
		}
		if (challengeTime_Label != null)
		{
			challengeTime_Label.text = string.Empty;
		}
		if (challengeTime_Btn != null)
		{
			challengeTime_Btn.Show(false);
		}
		if (prePage_Btn != null)
		{
			prePage_Btn.SetEnable(false);
		}
		if (nextPage_Btn != null)
		{
			nextPage_Btn.SetEnable(false);
		}
		if (modeChange_CheckBox != null)
		{
			modeChange_CheckBox.Show(false);
		}
		if (enterTower_Btn != null)
		{
			enterTower_Btn.Show(false);
		}
	}

	private bool InitData()
	{
		isInitSuccess = false;
		mDungeonData = UEGlobal.GetDungeon();
		if (mDungeonData == null)
		{
			return false;
		}
		vipInfo = UEDataUtil.GetVipConfig();
		if (vipInfo == null)
		{
			return false;
		}
		dungeonBgConf = UIDataUtil.GetLstHundredTowerMap();
		if (dungeonBgConf == null)
		{
			return false;
		}
		towerLayerMax[0] = mDungeonData.GetHundredTowerMaxLayer();
		towerLayerMax[1] = mDungeonData.GetHundredTowerMaxLayer(UEDungeon.DUNGEON_TOWER_MODE.Challenge);
		for (int i = 0; i < towerLayerMax.Length; i++)
		{
			if (towerLayerMax[i] <= 0)
			{
				return false;
			}
		}
		int num = 2;
		if (mTowerConfig == null || mTowerConfig.Length < 2)
		{
			return false;
		}
		mTowerConfig[0] = UEDataUtil.GetTowerConfig();
		mTowerConfig[1] = UEDataUtil.GetTowerChallengeConfig();
		for (int j = 0; j < 2; j++)
		{
			if (mTowerConfig[j] == null || mTowerConfig[j].layerInfos == null)
			{
				return false;
			}
		}
		for (int k = 0; k < num; k++)
		{
			mHostMostLayer[k] = mDungeonData.GetHostPlayerTowerMostLayer((UEDungeon.DUNGEON_TOWER_MODE)k);
		}
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			disPlayLimit = UEGlobal.GetClientSpecialConf().TowerDisPlayLimit;
		}
		else
		{
			disPlayLimit = 5;
		}
		if (mHostMostLayer[0] <= -1)
		{
			displayNum = disPlayLimit;
		}
		else if (mHostMostLayer[0] >= towerLayerMax[0] - 1)
		{
			displayNum = towerLayerMax[0];
		}
		else
		{
			displayNum = mHostMostLayer[0] + 1 + disPlayLimit;
		}
		if (displayNum <= 0)
		{
			return false;
		}
		for (int l = 0; l < num; l++)
		{
			towerDungeonNum[l] = ((displayNum >= towerLayerMax[l]) ? towerLayerMax[l] : displayNum);
			if (towerDungeonNum[l] <= 0)
			{
				return false;
			}
		}
		DYNAMIC_INSTANCE_CONFIG[] array = null;
		int num2 = 0;
		for (int m = 0; m < num; m++)
		{
			num2 = towerDungeonNum[m];
			array = new DYNAMIC_INSTANCE_CONFIG[num2];
			if (mTowerConfig[m] != null && mTowerConfig[m].layerInfos != null && mTowerConfig[m].layerInfos.Length >= num2)
			{
				for (int n = 0; n < num2; n++)
				{
					if (mTowerConfig[m].layerInfos[n] != null && mTowerConfig[m].layerInfos[n].inst_tid > 0)
					{
						DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)mTowerConfig[m].layerInfos[n].inst_tid);
						if (dungeonConfig == null)
						{
							return false;
						}
						array[n] = dungeonConfig;
						continue;
					}
					return false;
				}
				configs[(UEDungeon.DUNGEON_TOWER_MODE)m] = array;
				continue;
			}
			return false;
		}
		isInitSuccess = true;
		return true;
	}

	private bool RefreshData(UEDungeon.DUNGEON_TOWER_MODE mode = UEDungeon.DUNGEON_TOWER_MODE.Normal, bool isForce = false)
	{
		if (mode <= UEDungeon.DUNGEON_TOWER_MODE.Invalid || mode >= UEDungeon.DUNGEON_TOWER_MODE.Count)
		{
			return false;
		}
		if (mode == displayMode && !isForce)
		{
			return true;
		}
		displayMode = mode;
		if (mHostMostLayer == null || mHostMostLayer.Length < 2)
		{
			return false;
		}
		int num = 1;
		if (selectedLayer <= -1)
		{
			if (mHostMostLayer[(int)mode] <= -1)
			{
				num = 1;
				selectedLayer = 0;
			}
			else if (mHostMostLayer[(int)mode] >= towerLayerMax[(int)mode] - 1)
			{
				num = towerLayerMax[(int)mode];
				selectedLayer = towerLayerMax[(int)mode] - 1;
			}
			else
			{
				switch (mode)
				{
				case UEDungeon.DUNGEON_TOWER_MODE.Normal:
					num = mHostMostLayer[0] + 2;
					selectedLayer = mHostMostLayer[0] + 1;
					break;
				case UEDungeon.DUNGEON_TOWER_MODE.Challenge:
					if (mHostMostLayer[0] <= -1)
					{
						num = 1;
						selectedLayer = 0;
					}
					else
					{
						num = mHostMostLayer[0] + 1;
						selectedLayer = mHostMostLayer[0];
					}
					break;
				}
			}
		}
		else
		{
			if (selectedLayer >= towerDungeonNum[(int)mode])
			{
				selectedLayer = towerDungeonNum[(int)mode] - 1;
			}
			if (selectedLayer < 0)
			{
				selectedLayer = 0;
			}
			num = selectedLayer + 1;
		}
		serverData = mDungeonData.GetTowerServerData(displayMode);
		pageDetailInfo.Reset();
		if (towerDungeonNum[(int)mode] % 20 > 0)
		{
			maxPage = towerDungeonNum[(int)mode] / 20 + 1;
		}
		else
		{
			maxPage = towerDungeonNum[(int)mode] / 20;
		}
		if (maxPage <= 0)
		{
			return false;
		}
		if (num % 20 > 0)
		{
			curPage = num / 20 + 1;
		}
		else
		{
			curPage = num / 20;
		}
		if (curPage <= 1)
		{
			curPage = 1;
		}
		if (mHostMostLayer[(int)mode] <= -1)
		{
			curPage = 1;
		}
		if (curPage >= maxPage)
		{
			curPage = maxPage;
		}
		if (curPage <= 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
		}
		else if (prePage_Btn != null)
		{
			prePage_Btn.SetEnable(true);
		}
		if (curPage == maxPage)
		{
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
		}
		else if (nextPage_Btn != null)
		{
			nextPage_Btn.SetEnable(true);
		}
		return true;
	}

	private void RefreshPanel()
	{
		if (displayMode <= UEDungeon.DUNGEON_TOWER_MODE.Invalid || displayMode >= UEDungeon.DUNGEON_TOWER_MODE.Count)
		{
			InitPanelEmpty();
			return;
		}
		if (displayedConfigs == null || false || curPage <= 0 || configs == null || !isInitSuccess || configs[displayMode] == null || configs[displayMode].Length <= 0)
		{
			InitPanelEmpty();
			return;
		}
		int num = 20 * (curPage - 1);
		int num2 = ((num + 20 <= configs[displayMode].Length) ? (num + 20) : configs[displayMode].Length);
		displayedConfigs.Clear();
		for (int i = num; i < num2; i++)
		{
			if (i < configs[displayMode].Length)
			{
				displayedConfigs.Add(configs[displayMode][i]);
				if (configs[displayMode][i] == null)
				{
					InitPanelEmpty();
					return;
				}
			}
		}
		if (displayedConfigs.Count <= 0)
		{
			InitPanelEmpty();
			return;
		}
		SwitchPanelWhenChangeMode(displayMode);
		if (mFoldingScroll != null)
		{
			List<DlgGridCell> cellList = mFoldingScroll.GetCellList();
			if (cellList == null || displayedConfigs.Count != cellList.Count)
			{
				mFoldingScroll.Init(displayedConfigs.Count, OnCreateTowerCell, OnSelectTowerCell);
				if (isCellSelected)
				{
					if (selectedCellIndex >= 0 && selectedCellIndex < displayedConfigs.Count)
					{
						mFoldingScroll.UpdateView();
						mFoldingScroll.SelectAndScrollToCell(selectedCellIndex);
						selectedLayer = GetRealIndex(selectedCellIndex);
					}
					else if (selectedLayer >= 0)
					{
						selectedCellIndex = GetIndex(selectedLayer);
						if (selectedCellIndex <= -1)
						{
							mFoldingScroll.UpdateView();
							selectedLayer = -1;
							selectedCellIndex = -1;
							isCellSelected = false;
						}
						else
						{
							mFoldingScroll.UpdateView();
							mFoldingScroll.SelectAndScrollToCell(selectedCellIndex);
						}
					}
					else
					{
						mFoldingScroll.UpdateView();
						selectedLayer = -1;
						selectedCellIndex = -1;
						isCellSelected = false;
					}
				}
				else if (selectedCellIndex >= 0 && selectedCellIndex < displayedConfigs.Count)
				{
					mFoldingScroll.UpdateView();
					mFoldingScroll.ScrollToCell(selectedCellIndex);
					selectedLayer = GetRealIndex(selectedCellIndex);
				}
				else if (selectedLayer >= 0)
				{
					selectedCellIndex = GetIndex(selectedLayer);
					if (selectedCellIndex <= -1)
					{
						mFoldingScroll.UpdateView();
						selectedLayer = -1;
						selectedCellIndex = -1;
						isCellSelected = false;
					}
					else
					{
						mFoldingScroll.UpdateView();
						mFoldingScroll.SelectAndScrollToCell(selectedCellIndex);
					}
				}
				else
				{
					mFoldingScroll.UpdateView();
					selectedLayer = -1;
					selectedCellIndex = -1;
					isCellSelected = false;
				}
			}
			else if (cellList.Count == displayedConfigs.Count)
			{
				DlgGridCell selectedCell = mFoldingScroll.GetSelectedCell();
				DlgHundredTowerCell dlgHundredTowerCell = selectedCell as DlgHundredTowerCell;
				if (cellList != null)
				{
					for (int j = 0; j < cellList.Count; j++)
					{
						OnCreateTowerCell(cellList[j], j);
					}
				}
				selectedLayer = GetRealIndex(selectedCellIndex);
				if (isCellSelected && dlgHundredTowerCell != null && !dlgHundredTowerCell.IsFolding && selectedLayer >= 0)
				{
					UEC2SCmd.GetTowerLayerInfo(selectedLayer, (byte)displayMode);
				}
			}
		}
		if (pageInfo_Label != null)
		{
			pageInfo_Label.text = curPage + "/" + maxPage;
		}
		if (modeChange_CheckBox != null)
		{
			modeChange_CheckBox.Show(true);
		}
		if (enterTower_Btn != null)
		{
			enterTower_Btn.Show(true);
		}
	}

	private void SwitchPanelWhenChangeMode(UEDungeon.DUNGEON_TOWER_MODE mode = UEDungeon.DUNGEON_TOWER_MODE.Normal)
	{
		switch (mode)
		{
		case UEDungeon.DUNGEON_TOWER_MODE.Challenge:
			if (mode_Label != null)
			{
				mode_Label.text = UEGlobal.GetString("TOWER_MODE_CHALLENGE");
			}
			break;
		case UEDungeon.DUNGEON_TOWER_MODE.Normal:
			if (mode_Label != null)
			{
				mode_Label.text = UEGlobal.GetString("TOWER_MODE_NORMAL");
			}
			break;
		}
		RefreshChallengePanel();
		RefreshCellSelectColor(mode);
	}

	private void RefreshChallengePanel()
	{
		if (displayMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			if (serverData != null && mTowerConfig != null && mTowerConfig.Length > 1)
			{
				if (changeTime_Node != null)
				{
					changeTime_Node.SetActive(true);
				}
				if (challengeTime_Label != null)
				{
					challengeTime_Label.text = string.Format(UEGlobal.GetString("TOWER_CHALLENGE_TIME"), serverData.challenge_resist_time, mTowerConfig[(int)displayMode].default_free_num);
				}
				if (challengeTime_Btn != null)
				{
					if (serverData.challenge_resist_time > 0)
					{
						challengeTime_Btn.Show(false);
					}
					else
					{
						challengeTime_Btn.Show(true);
					}
				}
			}
			else
			{
				if (changeTime_Node != null)
				{
					changeTime_Node.SetActive(false);
				}
				if (challengeTime_Label != null)
				{
					challengeTime_Label.text = string.Empty;
				}
				if (challengeTime_Btn != null)
				{
					challengeTime_Btn.Show(false);
				}
			}
		}
		else
		{
			if (changeTime_Node != null)
			{
				changeTime_Node.SetActive(false);
			}
			if (challengeTime_Label != null)
			{
				challengeTime_Label.text = string.Empty;
			}
			if (challengeTime_Btn != null)
			{
				challengeTime_Btn.Show(false);
			}
		}
	}

	private void RefreshCellSelectColor(UEDungeon.DUNGEON_TOWER_MODE mode = UEDungeon.DUNGEON_TOWER_MODE.Normal)
	{
		if (!(mFoldingScroll != null) || selectColors == null || selectColors.Length < 2 || mode < UEDungeon.DUNGEON_TOWER_MODE.Normal || mode >= UEDungeon.DUNGEON_TOWER_MODE.Count)
		{
			return;
		}
		Color selectedColor = selectColors[(int)mode];
		GameObject sourceCellObj = mFoldingScroll._sourceCellObj;
		DlgHundredTowerCell component = sourceCellObj.GetComponent<DlgHundredTowerCell>();
		if (component != null)
		{
			component.SetSelectedColor(selectedColor);
		}
		List<DlgGridCell> cellList = mFoldingScroll.GetCellList();
		DlgGridCell dlgGridCell = null;
		DlgHundredTowerCell dlgHundredTowerCell = null;
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			dlgGridCell = cellList[i];
			dlgHundredTowerCell = dlgGridCell as DlgHundredTowerCell;
			if (dlgHundredTowerCell != null)
			{
				dlgHundredTowerCell.SetSelectedColor(selectedColor);
			}
		}
	}

	public void OnBuyTowerTicketRe(UEGSS2CBuyTowerChallengeTimeRe cmd)
	{
		if (cmd.retcode == 0)
		{
			RefreshChallengePanel();
		}
	}

	public void OnDataRecieve(UEGSS2CTowerLayerRe cmd)
	{
		if (isInfoValid(cmd))
		{
			pageDetailInfo.SetInfo(cmd);
			int towerDetailInfo = cmd.layer - 1;
			SetTowerDetailInfo(towerDetailInfo);
		}
	}

	private bool isInfoValid(UEGSS2CTowerLayerRe cmd)
	{
		if (cmd == null)
		{
			return false;
		}
		if (cmd.layer <= 0)
		{
			return false;
		}
		int num = cmd.layer - 1;
		if (num != selectedLayer)
		{
			return false;
		}
		if (cmd.mode != (byte)displayMode)
		{
			return false;
		}
		return true;
	}

	private void SetTowerDetailInfo(int layer)
	{
		if (displayedConfigs == null || displayedConfigs.Count <= 0 || mFoldingScroll == null)
		{
			return;
		}
		int num = 20 * (curPage - 1);
		int num2 = layer - num;
		if (num2 < displayedConfigs.Count && num2 >= 0)
		{
			List<DlgGridCell> cellList = mFoldingScroll.GetCellList();
			DlgGridCell selectedCell = mFoldingScroll.GetSelectedCell();
			DlgHundredTowerCell dlgHundredTowerCell = selectedCell as DlgHundredTowerCell;
			if (num2 < cellList.Count && !(dlgHundredTowerCell == null) && num2 == dlgHundredTowerCell.Index)
			{
				dlgHundredTowerCell.SetDetailData(pageDetailInfo);
			}
		}
	}

	private void OnEnterTowerBtnClick()
	{
		if (mFoldingScroll == null)
		{
			return;
		}
		DlgGridCell selectedCell = mFoldingScroll.GetSelectedCell();
		DlgHundredTowerCell dlgHundredTowerCell = selectedCell as DlgHundredTowerCell;
		if (dlgHundredTowerCell != null && !dlgHundredTowerCell.IsFolding)
		{
			int index = dlgHundredTowerCell.Index;
			int realIndex = GetRealIndex(index);
			if (IsCanEnterTower(realIndex))
			{
				DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = displayedConfigs[index];
				mDungeonData.ResetTowerRecordInfo();
				mDungeonData.RecordTowerInfo(realIndex, displayMode);
				UEC2SCmd.CmdCreateInstance(dYNAMIC_INSTANCE_CONFIG.id, 0L, 0L);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_NOTSELECT_LAYER"));
		}
	}

	private void OnModeChangeBtnClick()
	{
		if (displayMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer == null)
				{
					return;
				}
				if (hostPlayer.Level < specialIDConfig.tower_challenge_min_level)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TOWER_CHALLENGE_LEVEL_LIMIT"), specialIDConfig.tower_challenge_min_level));
					return;
				}
			}
			RefreshData(UEDungeon.DUNGEON_TOWER_MODE.Challenge);
		}
		else if (displayMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			RefreshData();
		}
		RefreshPanel();
	}

	private void OnHelpBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgHundredTowerHelp>();
	}

	private void OnBuyTicketBtnClick()
	{
		CheckBuyChallengeTicket();
	}

	private void CheckBuyChallengeTicket(bool isShowNotify = true)
	{
		if (displayMode != UEDungeon.DUNGEON_TOWER_MODE.Challenge || serverData == null || mTowerConfig == null || mTowerConfig.Length <= 0 || mTowerConfig.Length <= (int)displayMode)
		{
			return;
		}
		int hostVipLevel = UEGlobal.GetHostVipLevel();
		if (vipInfo == null || vipInfo.level_conf == null || hostVipLevel < 0 || hostVipLevel >= vipInfo.level_conf.Length)
		{
			return;
		}
		int max_challenge_tower_buy_time = vipInfo.level_conf[hostVipLevel].max_challenge_tower_buy_time;
		if (serverData.challenge_resist_time == 0 && serverData.challenge_buy_limit >= max_challenge_tower_buy_time)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_CHALLENGE_LIMIT"));
			}
		}
		else if (serverData.challenge_resist_time == 0 && serverData.challenge_buy_limit >= 0 && serverData.challenge_buy_limit < max_challenge_tower_buy_time)
		{
			int itemTotalNum = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum((uint)mTowerConfig[(int)displayMode].item_tid);
			DATA_TYPE dt;
			DATA_ESSENCE dATA_ESSENCE = (COMMON_MATERIAL_ESSENCE)UEGlobal.GetDataMan().GetData((uint)mTowerConfig[(int)displayMode].item_tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
			if (dATA_ESSENCE == null)
			{
				return;
			}
			string arg = dATA_ESSENCE.name;
			if (itemTotalNum <= 0)
			{
				if (serverData.challenge_buy_limit < 0 || mTowerConfig[(int)displayMode].cash_cost == null || mTowerConfig[(int)displayMode].cash_cost.Length <= serverData.challenge_buy_limit)
				{
					if (isShowNotify)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_CHALLENGE_LIMIT"));
					}
					return;
				}
				int num = mTowerConfig[(int)displayMode].cash_cost[serverData.challenge_buy_limit];
				if (num >= 0)
				{
					UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
					long unbindcost = 0L;
					if (isShowNotify)
					{
						UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("TOWER_CHALLENGE_BUY_CASH"), num), string.Empty, CallbackBuyTicket, (byte)1, num);
					}
					else if (hostTreasure.CheckCash(num, ref unbindcost, true, true))
					{
						UEC2SCmd.BuyTowerChallengeTime(1);
					}
				}
			}
			else if (isShowNotify)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("TOWER_CHALLENGE_BUY_ITEM"), arg), string.Empty, CallbackBuyTicket, (byte)0);
			}
			else
			{
				UEC2SCmd.BuyTowerChallengeTime(0);
			}
		}
		else if (serverData.challenge_resist_time <= 0)
		{
		}
	}

	private void CallbackBuyTicket(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		byte b = (byte)info1;
		int num = -1;
		if (info2 != null)
		{
			num = (int)info2;
		}
		if (b == 1 && num >= 0)
		{
			long unbindcost = 0L;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				UEC2SCmd.BuyTowerChallengeTime(b);
			}
		}
		else if (b == 0)
		{
			UEC2SCmd.BuyTowerChallengeTime(b);
		}
		else
		{
			UEC2SCmd.BuyTowerChallengeTime(b);
		}
	}

	private void OnPreBtnClick()
	{
		if (maxPage <= 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			return;
		}
		if (curPage == 2)
		{
			curPage--;
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
		}
		else
		{
			if (curPage == 1)
			{
				return;
			}
			curPage--;
		}
		if (curPage == maxPage - 1 && nextPage_Btn != null)
		{
			nextPage_Btn.SetEnable(true);
		}
		RefreshPanel();
	}

	private void OnNextBtnClick()
	{
		int num = 0;
		if (maxPage <= 1)
		{
			if (prePage_Btn != null)
			{
				prePage_Btn.SetEnable(false);
			}
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			return;
		}
		if (curPage == maxPage - 1)
		{
			curPage++;
			if (nextPage_Btn != null)
			{
				nextPage_Btn.SetEnable(false);
			}
			num = 20 * (curPage - 1);
		}
		else
		{
			if (curPage == maxPage)
			{
				return;
			}
			curPage++;
			num = 20 * (curPage - 1);
		}
		if (curPage == 2 && prePage_Btn != null)
		{
			prePage_Btn.SetEnable(true);
		}
		RefreshPanel();
	}

	private void OnCreateTowerCell(DlgGridCell cell, int index)
	{
		DlgHundredTowerCell dlgHundredTowerCell = cell as DlgHundredTowerCell;
		if (dlgHundredTowerCell == null || displayedConfigs == null)
		{
			return;
		}
		int realIndex = GetRealIndex(index);
		int layerPassTime = GetLayerPassTime(realIndex, displayMode);
		if (index >= 0 && index < displayedConfigs.Count && displayedConfigs[index] != null)
		{
			TowerPageGeneralInfo towerPageGeneralInfo = new TowerPageGeneralInfo();
			towerPageGeneralInfo.dungeonConf = displayedConfigs[index];
			towerPageGeneralInfo.hostPassTime = layerPassTime;
			if (layerPassTime <= 0)
			{
				towerPageGeneralInfo.isPass = false;
			}
			else
			{
				towerPageGeneralInfo.isPass = true;
			}
			towerPageGeneralInfo.towerMode = displayMode;
			towerPageGeneralInfo.isCanEnter = IsCanRegisterTower(realIndex);
			towerPageGeneralInfo.bgPath = GetDungeonBgPath(displayedConfigs[index].id_instance);
			dlgHundredTowerCell.InitData(towerPageGeneralInfo);
		}
	}

	private void OnSelectTowerCell(DlgGridCell cell, int index)
	{
		DlgHundredTowerCell dlgHundredTowerCell = cell as DlgHundredTowerCell;
		if (dlgHundredTowerCell != null)
		{
			if (!dlgHundredTowerCell.IsFolding)
			{
				int layer = (selectedLayer = GetRealIndex(index));
				selectedCellIndex = dlgHundredTowerCell.Index;
				isCellSelected = true;
				UEC2SCmd.GetTowerLayerInfo(layer, (byte)displayMode);
			}
			else if (mFoldingScroll != null)
			{
				mFoldingScroll.UnSelectCell(index);
				isCellSelected = false;
			}
		}
	}

	private bool IsCanEnterTower(int layer, bool isShowNotify = true)
	{
		if (mFoldingScroll == null)
		{
			return false;
		}
		int num = 20 * (curPage - 1);
		int num2 = layer - num;
		if (num2 >= displayedConfigs.Count || num2 < 0)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = displayedConfigs[num2];
		if (hostPlayer == null || mDungeonData == null || dYNAMIC_INSTANCE_CONFIG == null)
		{
			return false;
		}
		if (hostPlayer.Team != null)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_TEAM_REGISTER_FORBID"));
			}
			return false;
		}
		if (mDungeonData.CheckRegister(dYNAMIC_INSTANCE_CONFIG.id, isShowNotify) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		if (!mDungeonData.CheckDungeonEnterState((int)dYNAMIC_INSTANCE_CONFIG.id, isShowNotify))
		{
			return false;
		}
		if (hostPlayer.FightPower < dYNAMIC_INSTANCE_CONFIG.min_fight_value && isShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_FIGHTPOWER_NOTENOUGH"));
			return false;
		}
		if (displayMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			if (serverData == null)
			{
				return false;
			}
			if (mTowerConfig == null || mTowerConfig.Length <= 0 || mTowerConfig.Length <= (int)displayMode)
			{
				return false;
			}
			int hostVipLevel = UEGlobal.GetHostVipLevel();
			if (vipInfo == null || vipInfo.level_conf == null || hostVipLevel < 0 || hostVipLevel >= vipInfo.level_conf.Length)
			{
				return false;
			}
			if (serverData.challenge_resist_time == 0)
			{
				if (isShowNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_CHALLENGE_NO_COUNT"));
				}
				return false;
			}
		}
		if (UEGlobal.isAnyTeamDungeonRegistered())
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("IN_TEAM_PLAY_SINGGLE_HINT"), string.Empty, CallbackEnterDungeon, dYNAMIC_INSTANCE_CONFIG, layer, isShowNotify);
			return false;
		}
		return true;
	}

	private void CallbackEnterDungeon(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = (DYNAMIC_INSTANCE_CONFIG)info1;
			int layer = (int)info2;
			bool showNotify = (bool)info3;
			if (mDungeonData.CheckRegister(dYNAMIC_INSTANCE_CONFIG.id, showNotify) == UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK && mDungeonData.CheckDungeonEnterState((int)dYNAMIC_INSTANCE_CONFIG.id, showNotify))
			{
				mDungeonData.ResetTowerRecordInfo();
				mDungeonData.RecordTowerInfo(layer, displayMode);
				UEC2SCmd.CmdCreateInstance(dYNAMIC_INSTANCE_CONFIG.id, 0L, 0L);
			}
		}
	}

	private bool IsCanRegisterTower(int layer)
	{
		if (mFoldingScroll == null)
		{
			return false;
		}
		int num = 20 * (curPage - 1);
		int num2 = layer - num;
		if (num2 >= displayedConfigs.Count || num2 < 0)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = displayedConfigs[num2];
		if (hostPlayer == null || mDungeonData == null || dYNAMIC_INSTANCE_CONFIG == null)
		{
			return false;
		}
		if (isCanRegister(dYNAMIC_INSTANCE_CONFIG.id) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		if (hostPlayer.FightPower < dYNAMIC_INSTANCE_CONFIG.min_fight_value)
		{
			return false;
		}
		return true;
	}

	private int GetLayerPassTime(int layer, UEDungeon.DUNGEON_TOWER_MODE mode = UEDungeon.DUNGEON_TOWER_MODE.Normal)
	{
		if (mode <= UEDungeon.DUNGEON_TOWER_MODE.Invalid || mode >= UEDungeon.DUNGEON_TOWER_MODE.Count)
		{
			return 0;
		}
		if (mDungeonData == null)
		{
			return 0;
		}
		if (mHostMostLayer == null || mHostMostLayer.Length <= (int)mode)
		{
			return 0;
		}
		if (layer < 0 || layer > mHostMostLayer[(int)mode])
		{
			return 0;
		}
		return mDungeonData.GetHostPlayerTowerLayerPassTime(layer, mode);
	}

	private int GetRealIndex(int cellIndex)
	{
		if (curPage <= 0 || cellIndex < 0 || ((cellIndex > 20) ? true : false))
		{
			return -1;
		}
		return 20 * (curPage - 1) + cellIndex;
	}

	private int GetIndex(int layerIndex)
	{
		if (configs == null || configs[displayMode] == null || displayedConfigs == null || configs[displayMode].Length <= 0)
		{
			return -1;
		}
		if (curPage <= 0 || layerIndex < 0)
		{
			return -1;
		}
		if (layerIndex >= configs[displayMode].Length)
		{
			return -1;
		}
		int num = 20 * (curPage - 1);
		int num2 = layerIndex - num;
		if (num2 >= 0 && num2 < displayedConfigs.Count)
		{
			return num2;
		}
		return -1;
	}

	private string GetDungeonBgPath(int mapId)
	{
		if (dungeonBgConf != null)
		{
			for (int i = 0; i < dungeonBgConf.Count; i++)
			{
				if (dungeonBgConf[i] != null && mapId == dungeonBgConf[i].mapId)
				{
					return dungeonBgConf[i].bgPath;
				}
			}
		}
		return null;
	}

	private UEDungeon.DUNGEON_REGISTE_RESULT isCanRegister(uint dungeonId)
	{
		if (mDungeonData == null)
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.OTHER;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(dungeonId);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (dungeonConfig == null || hostPlayer == null)
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.OTHER;
		}
		if (!mDungeonData.CheckDungeonOpen(dungeonConfig, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.NO_OPEN;
		}
		if (!mDungeonData.CheckDungeonInOpenTime(dungeonConfig, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.NOT_INT_OPEN_TIME;
		}
		if (!mDungeonData.CheckDungeonLv(dungeonConfig, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.ERRO_LV;
		}
		if (!mDungeonData.CheckDungeonTicket(dungeonConfig, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.TICKET_NOT_ENOUGH;
		}
		if (!mDungeonData.CheckDungeonVital(dungeonConfig, false, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.VITAL_NOT_ENOUGH;
		}
		if (!mDungeonData.CheckDungeonCount(dungeonConfig.id, false))
		{
			return UEDungeon.DUNGEON_REGISTE_RESULT.DAILY_COUNTER_NOT_ENOUGH;
		}
		return UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK;
	}

	private void ModeChangeOnCheck(bool isCheck)
	{
		if (isCheck)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer == null)
				{
					return;
				}
				if (hostPlayer.Level < specialIDConfig.tower_challenge_min_level)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("TOWER_CHALLENGE_LEVEL_LIMIT"), specialIDConfig.tower_challenge_min_level));
					if (modeChange_CheckBox != null)
					{
						modeChange_CheckBox.SetChecked(false, false);
					}
					return;
				}
			}
			RefreshData(UEDungeon.DUNGEON_TOWER_MODE.Challenge);
		}
		else
		{
			RefreshData();
		}
		RefreshPanel();
	}

	public void ChallengeModeSwap(DYNAMIC_INSTANCE_CONFIG config)
	{
		if (config == null)
		{
			return;
		}
		int hostVipLevel = UEGlobal.GetHostVipLevel();
		if (vipInfo == null || vipInfo.level_conf == null || hostVipLevel < 0 || hostVipLevel >= vipInfo.level_conf.Length)
		{
			return;
		}
		int max_challenge_tower_buy_time = vipInfo.level_conf[hostVipLevel].max_challenge_tower_buy_time;
		if (serverData != null && serverData.challenge_resist_time <= 0)
		{
			if (serverData.challenge_buy_limit >= max_challenge_tower_buy_time)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_CHALLENGE_NO_COUNT"));
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("TOWER_SWAP_LIMIT"), string.Empty, CallbackBuyTicketFromSwap);
			}
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (hostTreasure == null || config == null || dungeon == null || hostPlayer == null || specialIDConfig == null)
		{
			return;
		}
		COPY_WIPEOUT_CONFIG dungeonWipeoutConfig = UEDataUtil.GetDungeonWipeoutConfig(config.copy_wipeout_id);
		if (dungeonWipeoutConfig == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NO_CORRECT_WIPEOUT_ID"));
			return;
		}
		if (dungeonWipeoutConfig.require_level > hostPlayer.Level)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("NOT_ENOUGH_LEVEL_DETAIL"), dungeonWipeoutConfig.require_level));
			return;
		}
		int starByInstanceID = dungeon.GetStarByInstanceID((int)config.id);
		if (starByInstanceID < 3)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_STAR"));
		}
		else
		{
			if (!dungeon.CheckDungeonVital(config.id, true) || !dungeon.CheckDungeonTicket(config.id, true))
			{
				return;
			}
			if (UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK) != null && specialIDConfig.wipeout_cost_item_num > UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(specialIDConfig.wipeout_cost_item))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("BUY_TICKET"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackTicket);
				return;
			}
			UEDungeon.DungeonCounter dailyCounter = dungeon.GetDailyCounter(config.id);
			if (dailyCounter != null && dailyCounter.dailyCounter >= dailyCounter.dailyMaxCounter)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_LAYER_UPLIMIT"));
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(dungeonWipeoutConfig.require_normal_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_NORMAL"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailNormal);
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(0, 0, dungeonWipeoutConfig.require_servant_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_SERVANT"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailServant);
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(0, dungeonWipeoutConfig.require_equip_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_EQUIP"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailEquip);
			}
			else if (UEGlobal.GetHostPackSet() != null && UEGlobal.GetHostPackSet().CheckPackRoom(dungeonWipeoutConfig.require_normal_slot_num, dungeonWipeoutConfig.require_equip_slot_num, dungeonWipeoutConfig.require_servant_slot_num, true))
			{
				UEC2SCmd.CmdWipeOut(config.copy_wipeout_id, 1);
			}
		}
	}

	private void CallbackBuyTicketFromSwap(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			CheckBuyChallengeTicket();
		}
	}

	public void CallbackTicket(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null && specialIDConfig.wipeout_cost_item != 0)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(specialIDConfig.wipeout_cost_item);
			}
		}
	}

	public void CallbackWipeoutFailNormal(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (dlgInventory != null)
			{
				dlgInventory._tabView.UpdateView(2);
			}
		}
	}

	public void CallbackWipeoutFailServant(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (dlgInventory != null)
			{
				dlgInventory._tabView.UpdateView(1);
			}
		}
	}

	public void CallbackWipeoutFailEquip(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
		if (dlgEquipMain != null)
		{
			dlgEquipMain._gridViewTab.UpdateView(2);
			DlgEquipForge dlgEquipForge = UEGlobal.GetUIMan().OpenDialog<DlgEquipForge>();
			if (dlgEquipForge != null)
			{
				dlgEquipForge._tab.UpdateView(1);
			}
		}
	}

	public void OnCmdTowerReCallBack()
	{
		if (!InitData())
		{
			InitPanelEmpty();
			return;
		}
		RefreshData(displayMode, true);
		RefreshPanel();
	}

	private void OnChallengeModeSwapItemBtnClick()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			UIUtility.ShowIvtrItemHover(specialIDConfig.wipeout_cost_item);
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		uint num = uint.Parse(str);
		if (modeChange_CheckBox != null)
		{
			switch (num)
			{
			case 0u:
				modeChange_CheckBox.SetChecked(false);
				break;
			case 1u:
				modeChange_CheckBox.SetChecked(true);
				break;
			}
		}
	}
}
