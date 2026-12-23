using System;
using System.Collections.Generic;
using GNET;
using UEEngine;

public class UEHostApocalypseMaze
{
	public enum MAP_GRID_TYPE
	{
		APOCALYPSE_MAZE_CANNOT_GO = -2,
		APOCALYPSE_MAZE_INVALID = -1,
		APOCALYPSE_MAZE_NORMAL = 0,
		APOCALYPSE_MAZE_START = 1,
		APOCALYPSE_MAZE_END = 2,
		APOCALYPSE_MAZE_BARRIER = 3,
		APOCALYPSE_MAZE_CAMP = 4,
		APOCALYPSE_MAZE_CHEST = 5,
		APOCALYPSE_MAZE_SHOP = 6,
		APOCALYPSE_MAZE_MYSTIC = 7,
		APOCALYPSE_MAZE_BOSS = 8
	}

	public enum MAP_WORLD_TYPE
	{
		MAP_WORLD_INVALID = -1,
		MAP_WORLD_DESERT = 0,
		MAP_WORLD_WOOD = 1,
		MAP_WORLD_ICEFIELD = 2,
		MAP_WORLD_GRASSLAND = 3,
		MAP_WORLD_ARCANE = 4,
		MAP_WORLD_PURGATORY = 5,
		MAP_WORLD_CITY = 6,
		MAP_WORLD_CHAOS = 7
	}

	public enum ConditionType
	{
		MYSTIC_INSTANCE = 0,
		MYSTIC_BUFF = 1,
		MYSTIC_DECLINE_HP = 2,
		MYSTIC_REPU = 3,
		MYSTIC_RECOVER_HP = 4,
		MYSTIC_DECLINE_PERCENT_HP = 5,
		MYSTIC_ADD_PERCENT_HP = 6
	}

	public enum MYSTIC_INSTANCE_PARAM
	{
		INSTANCE_ID = 0
	}

	public enum MYSTIC_BUFF_PARAM
	{
		BUFF_ID = 0,
		BUFF_AMOUNT = 1
	}

	public enum MYSTIC_DECLINE_HP_PARAM
	{
		HP_DECLINE_AMOUNT = 0
	}

	public enum MYSTIC_REPU_PARAM
	{
		REPU_AMOUNT = 0,
		BUFF_ID = 1,
		BUFF_AMOUNT = 2
	}

	public enum MYSTIC_RECOVER_HP_PARAM
	{
		BUFF_ID = 0,
		HP_RECOVER_AMOUNT = 1
	}

	public enum MYSTIC_PERCENT_ADD_HP_PARAM
	{
		BUFF_ID = 0,
		HP_RECOVER_PERCENT = 1
	}

	public enum MYSTIC_PERCENT_DECLINE_HP_PARAM
	{
		HP_RECOVER_PERCENT = 0
	}

	public class GridMoveInfo
	{
		public int xIndex;

		public int yIndex;

		public bool isPositionValid;

		public GridMoveInfo()
		{
			Reset();
		}

		public void Reset()
		{
			xIndex = -10;
			yIndex = -10;
			isPositionValid = false;
		}
	}

	public class MazeGridInfo
	{
		public MAP_WORLD_TYPE worldType = MAP_WORLD_TYPE.MAP_WORLD_INVALID;

		public MAP_GRID_TYPE gridType;

		public bool isPass;

		public int gridIndex;

		public int instanceId;

		public int specialEventTid;

		public MazeGridInfo()
		{
			Reset();
		}

		public void Reset()
		{
			worldType = MAP_WORLD_TYPE.MAP_WORLD_INVALID;
			gridType = MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID;
			isPass = false;
			gridIndex = 0;
			instanceId = 0;
			specialEventTid = 0;
		}
	}

	public class MazeBuffInfo
	{
		public int buffId;

		public int buffCount;

		public MazeBuffInfo()
		{
			Reset();
		}

		public void Reset()
		{
			buffId = 0;
			buffCount = 0;
		}
	}

	public class MazeFloorInfo
	{
		public int curGridIndex;

		public int curPlayerHp;

		public int ticket_buy_amount;

		public int curFloor;

		public bool isNeedToSelectFloor = true;

		public List<MazeBuffInfo> buffInfos = new List<MazeBuffInfo>();

		public List<MazeGridInfo> gridInfos = new List<MazeGridInfo>();

		public bool isBossFloor
		{
			get
			{
				return curFloor > 0 && curFloor % 5 == 0;
			}
		}

		public void Reset()
		{
			curGridIndex = 0;
			curPlayerHp = 0;
			isNeedToSelectFloor = true;
			curFloor = 0;
			curGridIndex = 0;
			gridInfos.Clear();
			buffInfos.Clear();
		}
	}

	public class MazeDropItemInfo
	{
		public int itemId;

		public int itemCount;

		public MazeDropItemInfo()
		{
			Reset();
		}

		public void Reset()
		{
			itemId = 0;
			itemCount = 0;
		}
	}

	private class MazeInstInfo
	{
		public int instID;

		public int gridIndex;

		public bool isEnterInst;

		public MazeInstInfo()
		{
			Reset();
		}

		public void Reset()
		{
			instID = -1;
			gridIndex = -1;
			isEnterInst = false;
		}
	}

	public const int MAZE_LAYER_START = 1;

	public const int MAZE_GRID_PER_ROW = 5;

	public const int MAZE_ROW_NUM = 5;

	public const int MAZE_BOSS_FLOOR_BASE = 5;

	public const int MAZE_BOSS_START_POSITION = 11;

	public const int MAZE_BOSS_END_POSITION = 12;

	private MazeFloorInfo mCurFloorInfo = new MazeFloorInfo();

	private List<MazeDropItemInfo> mDropItemInfo = new List<MazeDropItemInfo>();

	private GridMoveInfo[] mMoveGridInfos = new GridMoveInfo[5];

	private MazeInstInfo mMazeInstMoveInfo = new MazeInstInfo();

	public MazeFloorInfo curFloorInfo
	{
		get
		{
			return mCurFloorInfo;
		}
	}

	public List<MazeDropItemInfo> dropItemInfo
	{
		get
		{
			return mDropItemInfo;
		}
	}

	public bool Init()
	{
		mCurFloorInfo.Reset();
		mMazeInstMoveInfo.Reset();
		for (int i = 0; i < mMoveGridInfos.Length; i++)
		{
			mMoveGridInfos[i] = new GridMoveInfo();
		}
		ResetDropItems();
		return true;
	}

	public void ResetDropItems()
	{
		mDropItemInfo.Clear();
	}

	public bool IsCanEnterApocalypseMaze(bool isShowNotify = false)
	{
		APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
		if (apocalypseMazeConfig != null)
		{
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (hostPlayerLevel > 0 && hostPlayerLevel >= apocalypseMazeConfig.apocalypse_maze_open_level)
			{
				return true;
			}
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(string.Format("APOCAL_LEVEL_NOT_ENOUGHT", apocalypseMazeConfig.apocalypse_maze_open_level));
			}
		}
		return false;
	}

	public bool IsNeedToSelectLayer()
	{
		if (mCurFloorInfo != null)
		{
			return mCurFloorInfo.isNeedToSelectFloor;
		}
		return false;
	}

	public int GetHostMaxFloor()
	{
		if (IsCanEnterApocalypseMaze())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			int num = 47;
			if (hostPlayer != null && num >= 0 && num < hostPlayer.Reputation.Length)
			{
				int num2 = hostPlayer.Reputation[num];
				if (num2 <= 0)
				{
					return 0;
				}
				return num2;
			}
		}
		return 0;
	}

	public int GetHostPassMaxFloor()
	{
		if (IsCanEnterApocalypseMaze())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			int num = 47;
			if (hostPlayer != null && num >= 0 && num < hostPlayer.Reputation.Length)
			{
				int num2 = hostPlayer.Reputation[num] - 1;
				if (num2 <= 0)
				{
					return 0;
				}
				return num2;
			}
		}
		return 0;
	}

	public int GetHostMazeMoney()
	{
		if (IsCanEnterApocalypseMaze())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			int num = 46;
			if (hostPlayer != null && num >= 0 && num < hostPlayer.Reputation.Length)
			{
				return hostPlayer.Reputation[num];
			}
		}
		return 0;
	}

	public MazeBuffInfo[] GetHostMazeBuffInfo()
	{
		if (mCurFloorInfo != null && mCurFloorInfo.buffInfos != null)
		{
			List<MazeBuffInfo> list = new List<MazeBuffInfo>();
			int i = 0;
			for (int count = mCurFloorInfo.buffInfos.Count; i < count; i++)
			{
				MazeBuffInfo mazeBuffInfo = mCurFloorInfo.buffInfos[i];
				if (mazeBuffInfo != null && mazeBuffInfo.buffCount > 0 && mazeBuffInfo.buffId > 0)
				{
					list.Add(mazeBuffInfo);
				}
			}
			return list.ToArray();
		}
		return null;
	}

	public List<int> GetCanGoFloors(int overOffset = 0)
	{
		APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
		if (IsCanEnterApocalypseMaze() && apocalypseMazeConfig != null)
		{
			List<int> list = new List<int>();
			int change_layer_maze = apocalypseMazeConfig.change_layer_maze;
			if (change_layer_maze < 0)
			{
				return null;
			}
			int hostMaxFloor = GetHostMaxFloor();
			int num = hostMaxFloor - change_layer_maze;
			int num2 = 1;
			if (hostMaxFloor < 1)
			{
				list.Add(1);
				if (overOffset >= 1)
				{
					for (int i = 1; i <= overOffset; i++)
					{
						num2 = 1 + i * 5;
						list.Add(num2);
					}
				}
			}
			else
			{
				if (num < 1)
				{
					num = 1;
				}
				int num3 = (((num - 1) % 5 != 0) ? ((num - 1) / 5 + 1) : ((num - 1) / 5));
				int num4 = (hostMaxFloor - 1) / 5;
				if (num4 < num3)
				{
					return null;
				}
				num2 = 1 + num3 * 5;
				int num5 = num3;
				while (num5 <= num4)
				{
					list.Add(num2);
					num5++;
					num2 += 5;
				}
				if (overOffset >= 1)
				{
					int num6 = num4 + 1;
					int num7 = num4 + overOffset;
					for (int j = num6; j <= num7; j++)
					{
						num2 = 1 + j * 5;
						list.Add(num2);
					}
				}
			}
			return list;
		}
		return null;
	}

	public List<UEIvtrItem> GetCurFloorAwardItem()
	{
		if (mCurFloorInfo != null)
		{
			int serverStage = UEGlobal.GetServerStage();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			int tid = 0;
			APOCALYPSE_MONSTER_CONFIG aPOCALYPSE_MONSTER_CONFIG = null;
			uint num = 0u;
			MONSTER_CONFIG mONSTER_CONFIG = null;
			try
			{
				APOCALYPSE_EPOCH_CONFIG apocalypseEpochConfig = UEDataUtil.GetApocalypseEpochConfig();
				if (apocalypseEpochConfig == null)
				{
					return null;
				}
				int num2 = -1;
				for (int i = 0; i < apocalypseEpochConfig.level_interval.GetLength(0); i++)
				{
					if (i < apocalypseEpochConfig.level_interval_num && apocalypseEpochConfig.level_interval[i, 0] <= hostPlayerLevel && hostPlayerLevel <= apocalypseEpochConfig.level_interval[i, 1])
					{
						num2 = i;
						break;
					}
				}
				if (num2 >= 0 && num2 < 5 && apocalypseEpochConfig.epoch_monster_config_id != null && apocalypseEpochConfig.epoch_monster_config_id.GetLength(0) > serverStage && serverStage >= 0)
				{
					int length = apocalypseEpochConfig.epoch_monster_config_id.GetLength(1);
					if (num2 < length)
					{
						tid = apocalypseEpochConfig.epoch_monster_config_id[serverStage, num2];
					}
				}
				aPOCALYPSE_MONSTER_CONFIG = UEDataUtil.GetApocalypseMonstConfig((uint)tid);
				if (aPOCALYPSE_MONSTER_CONFIG != null)
				{
					int num3 = mCurFloorInfo.curFloor - 1;
					if (aPOCALYPSE_MONSTER_CONFIG.monsterInfos != null && aPOCALYPSE_MONSTER_CONFIG.monsterInfos.Length > num3 && num3 >= 0 && aPOCALYPSE_MONSTER_CONFIG.monsterInfos[num3] != null)
					{
						num = aPOCALYPSE_MONSTER_CONFIG.monsterInfos[num3].BOSS_prop_standard_id;
					}
				}
				if (num != 0)
				{
					DATA_TYPE dt;
					mONSTER_CONFIG = UEGlobal.GetDataMan().GetData(num, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("GetCurFloorAwardItem Error. Info: " + ex.Message);
				aPOCALYPSE_MONSTER_CONFIG = null;
				return null;
			}
			List<UEIvtrItem> list = new List<UEIvtrItem>();
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			try
			{
				if (mONSTER_CONFIG != null)
				{
					if (mONSTER_CONFIG.id_drop_table != null)
					{
						DROPTABLE_CONFIG dROPTABLE_CONFIG = null;
						for (int j = 0; j < mONSTER_CONFIG.id_drop_table.Length; j++)
						{
							int num4 = mONSTER_CONFIG.id_drop_table[j];
							if (j >= 3 || num4 <= 0)
							{
								break;
							}
							DATA_TYPE dt2;
							dROPTABLE_CONFIG = UEGlobal.GetDataMan().GetData((uint)num4, ID_SPACE.ID_SPACE_CONFIG, out dt2) as DROPTABLE_CONFIG;
							if (dROPTABLE_CONFIG == null)
							{
								continue;
							}
							if (dROPTABLE_CONFIG.special_items != null)
							{
								for (int k = 0; k < dROPTABLE_CONFIG.special_items.Length; k++)
								{
									if (dROPTABLE_CONFIG.special_items[k].item_id != 0 && dROPTABLE_CONFIG.special_items[k].item_num > 0 && dROPTABLE_CONFIG.special_items[k].probability > 0f && !dictionary.ContainsKey((int)dROPTABLE_CONFIG.special_items[k].item_id))
									{
										dictionary.Add((int)dROPTABLE_CONFIG.special_items[k].item_id, true);
										UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(dROPTABLE_CONFIG.special_items[k].item_id, 0u, 1);
										if (uEIvtrItem != null)
										{
											list.Add(uEIvtrItem);
										}
									}
								}
							}
							int num5 = -1;
							if (UEGlobal.GetHostPlayer() != null)
							{
								num5 = UEGlobal.GetHostPlayer().Profession;
							}
							if (dROPTABLE_CONFIG.drop_items == null || num5 <= 0)
							{
								continue;
							}
							for (int l = 0; l < dROPTABLE_CONFIG.drop_items.Length; l++)
							{
								if (dROPTABLE_CONFIG.drop_items[l].item_id != 0 && dROPTABLE_CONFIG.drop_items[l].item_num > 0 && dROPTABLE_CONFIG.drop_items[l].probability > 0f && (dROPTABLE_CONFIG.drop_items[l].prof == 0 || dROPTABLE_CONFIG.drop_items[l].prof == num5) && !dictionary.ContainsKey((int)dROPTABLE_CONFIG.drop_items[l].item_id))
								{
									dictionary.Add((int)dROPTABLE_CONFIG.drop_items[l].item_id, true);
									UEIvtrItem uEIvtrItem2 = UEIvtrItem.CreateItem(dROPTABLE_CONFIG.drop_items[l].item_id, 0u, 1);
									if (uEIvtrItem2 != null)
									{
										list.Add(uEIvtrItem2);
									}
								}
							}
						}
					}
					return list;
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public string GetLayerName(int layer, bool includeSection = false)
	{
		if (layer < 1)
		{
			return null;
		}
		int num = layer - 1;
		int num2 = num / 5 + 1;
		int num3 = num % 5 + 1;
		string text = null;
		if (includeSection)
		{
			return string.Format(UEGlobal.GetString("APCOAL_LAYER_NAME2"), num2, num3);
		}
		return string.Format(UEGlobal.GetString("APCOAL_LAYER_NAME1"), num2);
	}

	public void OnBackToGlobalWorld()
	{
		CheckUIState(true);
	}

	private void GetCoordinateByPositionIndex(int positionIndex, out int xIndex, out int yIndex)
	{
		xIndex = -10;
		yIndex = -10;
		if (positionIndex >= 0)
		{
			int num = positionIndex + 1;
			xIndex = positionIndex % 5;
			yIndex = ((num % 5 != 0) ? (num / 5 + 1) : (num / 5)) - 1;
		}
	}

	private int GetPositionIndexByCoordinate(int xIndex, int yIndex)
	{
		int num = -1;
		if (5 > xIndex && xIndex >= 0 && 5 > yIndex && yIndex >= 0)
		{
			num = yIndex * 5 + xIndex;
			if (num < 0 || num > 24)
			{
				num = -1;
			}
		}
		return num;
	}

	public bool IsPositionCanMove(int positionIndex)
	{
		if (mCurFloorInfo == null)
		{
			return false;
		}
		int xIndex;
		int yIndex;
		GetCoordinateByPositionIndex(mCurFloorInfo.curGridIndex, out xIndex, out yIndex);
		int xIndex2;
		int yIndex2;
		GetCoordinateByPositionIndex(positionIndex, out xIndex2, out yIndex2);
		if (xIndex2 >= 5 || xIndex2 < 0 || yIndex2 >= 5 || yIndex2 < 0)
		{
			return false;
		}
		if (mCurFloorInfo.curGridIndex == positionIndex)
		{
			return false;
		}
		if (mCurFloorInfo.gridInfos.Count > positionIndex && positionIndex >= 0)
		{
			if ((mCurFloorInfo.gridInfos[positionIndex] != null && mCurFloorInfo.gridInfos[positionIndex].gridType == MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID) || mCurFloorInfo.gridInfos[positionIndex].gridType == MAP_GRID_TYPE.APOCALYPSE_MAZE_CANNOT_GO)
			{
				return false;
			}
			if (mCurFloorInfo.gridInfos[positionIndex] != null && mCurFloorInfo.gridInfos[positionIndex].isPass)
			{
				return true;
			}
		}
		int num = xIndex2 - xIndex;
		int num2 = yIndex2 - yIndex;
		if (num * num + num2 * num2 > 1)
		{
			return false;
		}
		return true;
	}

	public GridMoveInfo[] GetMoveGridInfos(int positionIndex)
	{
		int xIndex = 0;
		int yIndex = 0;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < mMoveGridInfos.Length; i++)
		{
			mMoveGridInfos[i].Reset();
		}
		GetCoordinateByPositionIndex(positionIndex, out xIndex, out yIndex);
		mMoveGridInfos[0].xIndex = xIndex;
		mMoveGridInfos[0].yIndex = yIndex;
		mMoveGridInfos[0].isPositionValid = mCurFloorInfo != null && mCurFloorInfo.gridInfos != null && mCurFloorInfo.gridInfos.Count > positionIndex && positionIndex >= 0 && 5 > xIndex && xIndex >= 0 && 5 > yIndex && yIndex >= 0;
		if (mMoveGridInfos[0].isPositionValid)
		{
			num = xIndex - 1;
			num2 = yIndex;
			mMoveGridInfos[1].xIndex = num;
			mMoveGridInfos[1].yIndex = num2;
			mMoveGridInfos[1].isPositionValid = 5 > num && num >= 0 && 5 > num2 && num2 >= 0 && IsPositionCanMove(GetPositionIndexByCoordinate(num, num2));
			num = xIndex;
			num2 = yIndex - 1;
			mMoveGridInfos[2].xIndex = num;
			mMoveGridInfos[2].yIndex = num2;
			mMoveGridInfos[2].isPositionValid = 5 > num && num >= 0 && 5 > num2 && num2 >= 0 && IsPositionCanMove(GetPositionIndexByCoordinate(num, num2));
			num = xIndex + 1;
			num2 = yIndex;
			mMoveGridInfos[3].xIndex = num;
			mMoveGridInfos[3].yIndex = num2;
			mMoveGridInfos[3].isPositionValid = 5 > num && num >= 0 && 5 > num2 && num2 >= 0 && IsPositionCanMove(GetPositionIndexByCoordinate(num, num2));
			num = xIndex;
			num2 = yIndex + 1;
			mMoveGridInfos[4].xIndex = num;
			mMoveGridInfos[4].yIndex = num2;
			mMoveGridInfos[4].isPositionValid = 5 > num && num >= 0 && 5 > num2 && num2 >= 0 && IsPositionCanMove(GetPositionIndexByCoordinate(num, num2));
		}
		return mMoveGridInfos;
	}

	public bool IsCanMoveState(bool isShowNotify = true)
	{
		if (curFloorInfo != null)
		{
			if (curFloorInfo.curPlayerHp > 0)
			{
				return true;
			}
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("APOCAL_HP_ZERO"));
			}
			return false;
		}
		if (isShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("APOCAL_SYSTEM_ERROR"));
		}
		return false;
	}

	public bool IsInPlayerCurrentPosition(int positionIndex)
	{
		if (mCurFloorInfo == null)
		{
			return false;
		}
		if (mCurFloorInfo.curGridIndex == positionIndex)
		{
			return true;
		}
		return false;
	}

	public void OnGsCmdApocalypseMazeInfo(UEGSS2CApocalypseMazeInfo cmd)
	{
		if (cmd != null)
		{
			mCurFloorInfo.Reset();
			mCurFloorInfo.curPlayerHp = cmd.instance_cur_hp;
			mCurFloorInfo.curGridIndex = cmd.instance_cur_grid;
			mCurFloorInfo.curFloor = cmd.instance_cur_layer;
			mCurFloorInfo.isNeedToSelectFloor = cmd.instance_refresh != 0;
			mCurFloorInfo.ticket_buy_amount = cmd.instance_ticket_buy_count;
			if (cmd.instance_refresh != 0)
			{
			}
			if (cmd.grid_data != null)
			{
				int i = 0;
				for (int num = cmd.grid_data.Length; i < num; i++)
				{
					UEGSS2CApocalypseMazeInfo.grid_info grid_info = cmd.grid_data[i];
					MazeGridInfo mazeGridInfo = new MazeGridInfo();
					mazeGridInfo.gridIndex = i;
					if (grid_info != null)
					{
						mazeGridInfo.isPass = grid_info.is_pass != 0;
						mazeGridInfo.gridType = (MAP_GRID_TYPE)grid_info.grid_type;
						mazeGridInfo.worldType = (MAP_WORLD_TYPE)grid_info.map_type;
						mazeGridInfo.instanceId = grid_info.instance_id;
						mazeGridInfo.specialEventTid = grid_info.instance_id;
					}
					mCurFloorInfo.gridInfos.Add(mazeGridInfo);
				}
			}
			if (cmd.buff_data != null)
			{
				int j = 0;
				for (int num2 = cmd.buff_data.Length; j < num2; j++)
				{
					UEGSS2CApocalypseMazeInfo.buff_info buff_info = cmd.buff_data[j];
					MazeBuffInfo mazeBuffInfo = new MazeBuffInfo();
					if (buff_info != null)
					{
						mazeBuffInfo.buffId = buff_info.buff_id;
						mazeBuffInfo.buffCount = buff_info.buff_count;
					}
					mCurFloorInfo.buffInfos.Add(mazeBuffInfo);
				}
			}
		}
		BossFloorProcess();
	}

	public void OnGsCmdApocalypseMazeDropItemRe(UEGSS2CApocalypseMazeDrop cmd)
	{
		if (cmd != null && cmd.drop_id > 0 && cmd.drop_num > 0)
		{
			MazeDropItemInfo mazeDropItemInfo = new MazeDropItemInfo();
			mazeDropItemInfo.itemId = cmd.drop_id;
			mazeDropItemInfo.itemCount = cmd.drop_num;
			mDropItemInfo.Add(mazeDropItemInfo);
		}
	}

	public void OnGsCmdApocalypseMazeOpRe(UEGSS2CApocalypseMazeRe cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.retcode == 0)
		{
			switch ((UEGSS2CApocalypseMazeRe.EventResultType)cmd.eventType)
			{
			case UEGSS2CApocalypseMazeRe.EventResultType.RE_BUY_TICKET:
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("APOCAL_BUY_TICKET_SUC"));
				DlgApocalypseFloorSelection dialog = UIManager.Instance.GetDialog<DlgApocalypseFloorSelection>();
				if (dialog != null)
				{
					dialog.RefreshTicketInfo();
				}
				break;
			}
			case UEGSS2CApocalypseMazeRe.EventResultType.RE_MOVE_POSITION:
				if (mMazeInstMoveInfo == null)
				{
					break;
				}
				if (mMazeInstMoveInfo.isEnterInst)
				{
					int gridIndex2 = mMazeInstMoveInfo.gridIndex;
					if (mCurFloorInfo != null && mCurFloorInfo.gridInfos.Count > gridIndex2 && gridIndex2 >= 0 && mCurFloorInfo.gridInfos[gridIndex2] != null)
					{
						MazeGridInfo mazeGridInfo2 = mCurFloorInfo.gridInfos[gridIndex2];
						if (mazeGridInfo2 != null && mCurFloorInfo != null)
						{
							EnterInstance(mMazeInstMoveInfo.instID, true);
							mMazeInstMoveInfo.Reset();
						}
					}
				}
				else
				{
					CheckUIState();
				}
				break;
			case UEGSS2CApocalypseMazeRe.EventResultType.RE_USE_TICKET:
				UEGlobal.ShowNotify(UEGlobal.GetString("APOCAL_USE_TICKET_SUC"));
				break;
			case UEGSS2CApocalypseMazeRe.EventResultType.RE_CHOOSE_LAYER:
				CheckUIState();
				break;
			case UEGSS2CApocalypseMazeRe.EventResultType.RE_SPECIAL_BARRIER_CHOOSE:
				if (mMazeInstMoveInfo == null)
				{
					break;
				}
				if (mMazeInstMoveInfo.isEnterInst)
				{
					int gridIndex = mMazeInstMoveInfo.gridIndex;
					if (mCurFloorInfo != null && mCurFloorInfo.gridInfos.Count > gridIndex && gridIndex >= 0 && mCurFloorInfo.gridInfos[gridIndex] != null)
					{
						MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[gridIndex];
						if (mazeGridInfo != null && mCurFloorInfo != null)
						{
							EnterInstance(mMazeInstMoveInfo.instID, true);
							mMazeInstMoveInfo.Reset();
						}
					}
				}
				else
				{
					CheckUIState();
				}
				break;
			}
		}
		else
		{
			UEGlobal.NotifyGSError((GS_ERROR)cmd.retcode);
		}
	}

	public void ShowMazeResult(bool isWin, int instId)
	{
		if (isWin)
		{
			DlgApocalypseMazeResult dlgApocalypseMazeResult = UEGlobal.GetUIMan().OpenDialog<DlgApocalypseMazeResult>();
			if (!(dlgApocalypseMazeResult != null))
			{
				return;
			}
			List<UEIvtrItem> list = new List<UEIvtrItem>();
			if (mDropItemInfo != null)
			{
				for (int i = 0; i < mDropItemInfo.Count; i++)
				{
					if (mDropItemInfo[i] != null && mDropItemInfo[i].itemId > 0 && mDropItemInfo[i].itemCount > 0)
					{
						UEIvtrItem item = UEIvtrItem.CreateItem((uint)mDropItemInfo[i].itemId, 0u, mDropItemInfo[i].itemCount);
						list.Add(item);
					}
				}
			}
			dlgApocalypseMazeResult.ShowResult(true, list, instId);
			ResetDropItems();
			return;
		}
		DlgApocalypseMazeResult dlgApocalypseMazeResult2 = UEGlobal.GetUIMan().OpenDialog<DlgApocalypseMazeResult>();
		if (!(dlgApocalypseMazeResult2 != null))
		{
			return;
		}
		List<UEIvtrItem> list2 = new List<UEIvtrItem>();
		if (mDropItemInfo != null)
		{
			for (int j = 0; j < mDropItemInfo.Count; j++)
			{
				if (mDropItemInfo[j] != null && mDropItemInfo[j].itemId > 0 && mDropItemInfo[j].itemCount > 0)
				{
					UEIvtrItem item2 = UEIvtrItem.CreateItem((uint)mDropItemInfo[j].itemId, 0u, mDropItemInfo[j].itemCount);
					list2.Add(item2);
				}
			}
		}
		dlgApocalypseMazeResult2.ShowResult(false, list2, instId);
		ResetDropItems();
	}

	public void BossFloorProcess()
	{
		if (mCurFloorInfo == null || mCurFloorInfo.gridInfos == null || !mCurFloorInfo.isBossFloor)
		{
			return;
		}
		int i = 0;
		for (int count = mCurFloorInfo.gridInfos.Count; i < count; i++)
		{
			if (mCurFloorInfo.gridInfos[i] != null && (i != 11 || mCurFloorInfo.gridInfos[i].gridType != MAP_GRID_TYPE.APOCALYPSE_MAZE_START) && (i != 12 || mCurFloorInfo.gridInfos[i].gridType != MAP_GRID_TYPE.APOCALYPSE_MAZE_BOSS))
			{
				mCurFloorInfo.gridInfos[i].gridType = MAP_GRID_TYPE.APOCALYPSE_MAZE_CANNOT_GO;
				mCurFloorInfo.gridInfos[i].instanceId = 0;
				mCurFloorInfo.gridInfos[i].specialEventTid = 0;
				mCurFloorInfo.gridInfos[i].isPass = false;
			}
		}
	}

	public void SelectMazeLayer(int layer, bool isShowNotify = false)
	{
		if (layer < 1)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify("APOCAL_FLOOR_SELECT_WRONG");
			}
			return;
		}
		APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
		UEIvtrItem uEIvtrItem = null;
		if (apocalypseMazeConfig == null)
		{
			return;
		}
		uEIvtrItem = UEDataUtil.GetIvrtInfo(apocalypseMazeConfig.cost_item_id);
		int num = 0;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			num = hostPackSet.GetItemNum(apocalypseMazeConfig.cost_item_id);
		}
		if (num <= 0)
		{
			if (isShowNotify)
			{
				string arg = string.Empty;
				if (uEIvtrItem != null)
				{
					arg = uEIvtrItem.Name;
				}
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("APOCAL_ITEM_NOT_ENGOUTH"), arg));
			}
		}
		else
		{
			if (uEIvtrItem == null)
			{
				return;
			}
			List<int> canGoFloors = GetCanGoFloors();
			if (canGoFloors == null || canGoFloors.Count <= 0)
			{
				if (isShowNotify)
				{
					UEGlobal.ShowNotify("APOCAL_FLOOR_SELECT_WRONG");
				}
				return;
			}
			for (int i = 0; i < canGoFloors.Count; i++)
			{
				if (canGoFloors[i] == layer)
				{
					string arg2 = string.Empty;
					string layerName = GetLayerName(layer);
					if (uEIvtrItem != null)
					{
						arg2 = uEIvtrItem.Name;
					}
					if (isShowNotify)
					{
						string text = string.Format(UEGlobal.GetString("APOCAL_FLOOR_ASK"), arg2, layerName);
						UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, PopUpSelectLayerCall, layer);
					}
					else
					{
						UEC2SCmd.ApcoalypseChooseLayer(layer);
					}
					return;
				}
			}
			if (isShowNotify)
			{
				UEGlobal.ShowNotify("APOCAL_FLOOR_SELECT_WRONG");
			}
		}
	}

	private void PopUpSelectLayerCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			if (num >= 0)
			{
				UEC2SCmd.ApcoalypseChooseLayer(num);
			}
		}
	}

	public void BuyTicket(bool isShowNotify = false)
	{
		APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
		if (apocalypseMazeConfig == null || mCurFloorInfo == null)
		{
			return;
		}
		UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(apocalypseMazeConfig.cost_item_id);
		int ticket_buy_amount = mCurFloorInfo.ticket_buy_amount;
		int cost_item_buy_limit = apocalypseMazeConfig.cost_item_buy_limit;
		if (ticket_buy_amount >= cost_item_buy_limit && isShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("APOCAL_COST_ITEM_BUY_LIMIT"));
		}
		else
		{
			if (apocalypseMazeConfig.cash_buy_price == null || apocalypseMazeConfig.cash_buy_price.Length <= 0)
			{
				return;
			}
			int num = ticket_buy_amount;
			if (num < 0)
			{
				num = 0;
			}
			if (num >= apocalypseMazeConfig.cash_buy_price.Length)
			{
				num = apocalypseMazeConfig.cash_buy_price.Length - 1;
			}
			int num2 = 0;
			if (apocalypseMazeConfig.cash_buy_price != null && apocalypseMazeConfig.cash_buy_price.Length > num && num >= 0)
			{
				num2 = apocalypseMazeConfig.cash_buy_price[num];
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return;
			}
			long unbindcost = 0L;
			if (!hostTreasure.CheckCash(num2, ref unbindcost, false, isShowNotify))
			{
				return;
			}
			if (isShowNotify)
			{
				if (num2 <= 0)
				{
					UEC2SCmd.ApcoalypseBuyTicket(1, (int)apocalypseMazeConfig.cost_item_id);
					return;
				}
				string empty = string.Empty;
				string arg = string.Empty;
				if (ivrtInfo != null)
				{
					arg = ivrtInfo.Name;
				}
				empty = string.Format(UEGlobal.GetString("APOCAL_COST_ITEM_BUY_CASH"), num2, arg);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, string.Empty, PopUpCall);
			}
			else
			{
				UEC2SCmd.ApcoalypseBuyTicket(1, (int)apocalypseMazeConfig.cost_item_id);
			}
		}
	}

	private void PopUpCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
			if (apocalypseMazeConfig != null)
			{
				UEC2SCmd.ApcoalypseBuyTicket(1, (int)apocalypseMazeConfig.cost_item_id);
			}
		}
	}

	public void UseTicket(bool isShowNotify = false)
	{
		APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
		if (apocalypseMazeConfig == null)
		{
			return;
		}
		UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(apocalypseMazeConfig.cost_item_id);
		int num = 0;
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			num = hostPackSet.GetItemNum(apocalypseMazeConfig.cost_item_id);
		}
		if (num > 0)
		{
			if (isShowNotify)
			{
				string arg = string.Empty;
				if (ivrtInfo != null)
				{
					arg = ivrtInfo.Name;
				}
				string text = string.Format(UEGlobal.GetString("APOCAL_USE_ITEM"), arg);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, PopUpUseTicketCall);
			}
			else
			{
				UEC2SCmd.ApcoalypseUseTicket((int)apocalypseMazeConfig.cost_item_id);
			}
		}
		else if (isShowNotify)
		{
			string arg2 = string.Empty;
			if (ivrtInfo != null)
			{
				arg2 = ivrtInfo.Name;
			}
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("APOCAL_ITEM_NOT_ENGOUTH"), arg2));
		}
	}

	private void PopUpUseTicketCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
			if (apocalypseMazeConfig != null)
			{
				UEC2SCmd.ApcoalypseUseTicket((int)apocalypseMazeConfig.cost_item_id);
			}
		}
	}

	private void EnterInstance(int instId, bool isShowNotify = false)
	{
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (UEGlobal.GetHostPlayer() != null && dungeon != null && instId >= 0 && dungeon.CheckDungeonEnterState(instId, isShowNotify) && dungeon.CheckRegister((uint)instId, isShowNotify) == UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK && dungeon.CheckDungeonEnterState(instId, isShowNotify))
		{
			if (mMazeInstMoveInfo != null && mMazeInstMoveInfo.isEnterInst)
			{
				UELogMan.LogError("EnterInstance GridIndex = " + mMazeInstMoveInfo.gridIndex + " InstID: " + mMazeInstMoveInfo.instID);
			}
			UEC2SCmd.CmdCreateInstance((uint)instId, 0L, 0L);
			ResetDropItems();
		}
	}

	private void PopUpEnterInstCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			int num2 = (int)info2;
			if (num >= 0)
			{
				MoveToInstPosition(num);
			}
		}
	}

	public void MovePosition(int gridIndex, bool isShowNotify = false)
	{
		if (mCurFloorInfo != null && mCurFloorInfo.gridInfos.Count > gridIndex && gridIndex >= 0 && mCurFloorInfo.gridInfos[gridIndex] != null)
		{
			MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[gridIndex];
			if (mazeGridInfo != null && mazeGridInfo.isPass)
			{
				UEC2SCmd.ApcoalypseMovePosition(gridIndex);
			}
		}
	}

	private void MoveToInstPosition(int gridIndex, bool isShowNotify = false)
	{
		if (mCurFloorInfo != null && mCurFloorInfo.gridInfos.Count > gridIndex && gridIndex >= 0 && mCurFloorInfo.gridInfos[gridIndex] != null)
		{
			MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[gridIndex];
			if (mazeGridInfo != null)
			{
				mMazeInstMoveInfo.Reset();
				mMazeInstMoveInfo.instID = mazeGridInfo.instanceId;
				mMazeInstMoveInfo.gridIndex = gridIndex;
				mMazeInstMoveInfo.isEnterInst = true;
				UEC2SCmd.ApcoalypseMovePosition(gridIndex);
			}
		}
	}

	public void SpecialGridChoose(int gridIndex, int chooseIndex, bool isShowNotify = false)
	{
		if (mCurFloorInfo == null || mCurFloorInfo.gridInfos.Count <= gridIndex || gridIndex < 0 || mCurFloorInfo.gridInfos[gridIndex] == null)
		{
			return;
		}
		MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[gridIndex];
		if (mazeGridInfo == null || !IsPositionCanMove(gridIndex) || mCurFloorInfo.curGridIndex == gridIndex)
		{
			return;
		}
		switch (mazeGridInfo.gridType)
		{
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_MYSTIC:
		{
			int specialEventTid2 = mazeGridInfo.specialEventTid;
			APOCALYPSE_MYSTIC_CONFIG apocalypseMysticConfig2 = UEDataUtil.GetApocalypseMysticConfig((uint)specialEventTid2);
			if (apocalypseMysticConfig2 != null && apocalypseMysticConfig2.conditions != null && apocalypseMysticConfig2.used_condition_num > chooseIndex && chooseIndex >= 0 && apocalypseMysticConfig2.conditions.Length > chooseIndex && apocalypseMysticConfig2.conditions[chooseIndex] != null)
			{
				if (apocalypseMysticConfig2.conditions[chooseIndex].condition == 0 && apocalypseMysticConfig2.conditions[chooseIndex].parameters != null && apocalypseMysticConfig2.conditions[chooseIndex].parameters.Length > 0)
				{
					mMazeInstMoveInfo.Reset();
					mMazeInstMoveInfo.instID = apocalypseMysticConfig2.conditions[chooseIndex].parameters[0];
					mMazeInstMoveInfo.gridIndex = gridIndex;
					mMazeInstMoveInfo.isEnterInst = true;
				}
				UEC2SCmd.ApcoalypseSpecialBarrierChoose(gridIndex, chooseIndex, apocalypseMysticConfig2.conditions[chooseIndex].condition, mazeGridInfo.specialEventTid);
			}
			break;
		}
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_BARRIER:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CAMP:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_SHOP:
		{
			int specialEventTid = mazeGridInfo.specialEventTid;
			APOCALYPSE_MYSTIC_CONFIG apocalypseMysticConfig = UEDataUtil.GetApocalypseMysticConfig((uint)specialEventTid);
			if (apocalypseMysticConfig != null && apocalypseMysticConfig.conditions != null && apocalypseMysticConfig.used_condition_num > chooseIndex && chooseIndex >= 0 && apocalypseMysticConfig.conditions.Length > chooseIndex && apocalypseMysticConfig.conditions[chooseIndex] != null)
			{
				UEC2SCmd.ApcoalypseSpecialBarrierChoose(gridIndex, chooseIndex, apocalypseMysticConfig.conditions[chooseIndex].condition, mazeGridInfo.specialEventTid);
			}
			break;
		}
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CHEST:
			break;
		}
	}

	public void ChooseLayer()
	{
		UIManager.Instance.OpenDialog<DlgApocalypseFloorSelection>();
	}

	private void CheckUIState(bool isForce = false)
	{
		bool flag = IsNeedToSelectLayer();
		DlgApocalypseMaze dialog = UIManager.Instance.GetDialog<DlgApocalypseMaze>();
		DlgApocalypseFloorSelection dialog2 = UIManager.Instance.GetDialog<DlgApocalypseFloorSelection>();
		DlgApocalypseSpecialEvent dialog3 = UIManager.Instance.GetDialog<DlgApocalypseSpecialEvent>();
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null || UEPlayerUtil.IsDungeonInstanceId(curWorld.InstanceID) || UEPlayerUtil.IsSpecialMapNeedToClearPlatformInfoOnJumpTo(curWorld.InstanceID) || UEPlayerUtil.IsHostInInstance() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			if (dialog3 != null)
			{
				dialog3.Close();
			}
			if (dialog != null)
			{
				dialog.Close();
			}
			if (dialog2 != null)
			{
				dialog2.Close();
			}
		}
		else if (flag)
		{
			if (dialog != null || dialog3 != null)
			{
				if (dialog3 != null)
				{
					dialog3.Close();
				}
				if (dialog != null)
				{
					dialog.Close();
				}
				if (!(dialog2 != null))
				{
					UIManager.Instance.OpenDialog<DlgApocalypseFloorSelection>();
				}
			}
			else if (dialog2 != null && !dialog2.IsShow())
			{
				dialog2.Show();
			}
			else if (isForce)
			{
				UIManager.Instance.OpenDialog<DlgApocalypseFloorSelection>();
			}
		}
		else if (dialog2 != null || dialog3 != null)
		{
			if (dialog2 != null)
			{
				dialog2.Close();
			}
			if (dialog3 != null)
			{
				dialog3.Close();
			}
			if (dialog != null)
			{
				if (!dialog.IsShow())
				{
					dialog.Show();
				}
				dialog.CheckMazeState();
			}
			else
			{
				UIManager.Instance.OpenDialog<DlgApocalypseMaze>();
			}
		}
		else if (dialog != null)
		{
			if (!dialog.IsShow())
			{
				dialog.Show();
			}
			dialog.CheckMazeState();
		}
		else if (isForce)
		{
			UIManager.Instance.OpenDialog<DlgApocalypseMaze>();
		}
	}

	public void EnterGrid(int gridIndex, bool isShowNotify = false)
	{
		if (mCurFloorInfo == null || mCurFloorInfo.gridInfos.Count <= gridIndex || gridIndex < 0 || mCurFloorInfo.gridInfos[gridIndex] == null)
		{
			return;
		}
		MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[gridIndex];
		if (mazeGridInfo == null || !IsCanMoveState() || !IsPositionCanMove(gridIndex) || mCurFloorInfo.curGridIndex == gridIndex)
		{
			return;
		}
		switch (mazeGridInfo.gridType)
		{
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_BARRIER:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CAMP:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_SHOP:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_MYSTIC:
		{
			DlgApocalypseSpecialEvent dlgApocalypseSpecialEvent = UIManager.Instance.OpenDialog<DlgApocalypseSpecialEvent>();
			if (dlgApocalypseSpecialEvent != null)
			{
				dlgApocalypseSpecialEvent.InitSpeicalEvent(mazeGridInfo);
			}
			break;
		}
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_END:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CHEST:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_BOSS:
			if (isShowNotify)
			{
				string speicalGridTypeName = GetSpeicalGridTypeName(mazeGridInfo.gridType);
				string text2 = string.Format(UEGlobal.GetString("APOCAL_INSTANCE_ENTER"), speicalGridTypeName);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text2, string.Empty, PopUpEnterInstCall, mazeGridInfo.gridIndex, mazeGridInfo.instanceId);
			}
			else
			{
				MoveToInstPosition(gridIndex);
			}
			break;
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_NORMAL:
			if (isShowNotify)
			{
				string mapWorldTypeName = GetMapWorldTypeName(mazeGridInfo.worldType);
				string text = string.Format(UEGlobal.GetString("APOCAL_INSTANCE_ENTER"), mapWorldTypeName);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, PopUpEnterInstCall, mazeGridInfo.gridIndex, mazeGridInfo.instanceId);
			}
			else
			{
				MoveToInstPosition(gridIndex);
			}
			break;
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_START:
			break;
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID:
			break;
		}
	}

	public string GetHostSelfIconPath()
	{
		return "Maze_icon_DangQian";
	}

	public string GetMoveMarkIconPath()
	{
		return "Maze_CellBg_CanGet";
	}

	public string GetGridPassIconPath()
	{
		return "Maze_icon_TongGuo";
	}

	public string GetSpecialGridIconPath(MAP_GRID_TYPE specialType, int eventConfigId)
	{
		switch (specialType)
		{
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_NORMAL:
			return string.Empty;
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_BARRIER:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CAMP:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_SHOP:
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_MYSTIC:
			return GetSpecialEventIconPath(specialType, eventConfigId);
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_CHEST:
			return "Maze_icon_BaoXiang";
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_BOSS:
			return "Maze_icon_BOSS";
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_END:
			return "Maze_icon_JingYing";
		case MAP_GRID_TYPE.APOCALYPSE_MAZE_START:
			return "Maze_icon_ChuSheng";
		default:
			return string.Empty;
		}
	}

	public string GetSpecialEventIconPath(MAP_GRID_TYPE specialType, int eventConfigId)
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			APOCALYPSE_MYSTIC_CONFIG aPOCALYPSE_MYSTIC_CONFIG = dataMan.GetData((uint)eventConfigId, ID_SPACE.ID_SPACE_CONFIG, out dt) as APOCALYPSE_MYSTIC_CONFIG;
			if (aPOCALYPSE_MYSTIC_CONFIG != null)
			{
				return UIUtility.GetIconName(aPOCALYPSE_MYSTIC_CONFIG.specialgrid_iconpath_id);
			}
		}
		return string.Empty;
	}

	public string GetMapWorldIconPath(MAP_WORLD_TYPE worldType)
	{
		switch (worldType)
		{
		case MAP_WORLD_TYPE.MAP_WORLD_ARCANE:
			return "Maze_terrain_MiFa";
		case MAP_WORLD_TYPE.MAP_WORLD_CHAOS:
			return "Maze_terrain_HunDun";
		case MAP_WORLD_TYPE.MAP_WORLD_CITY:
			return "Maze_terrain_ChengShi";
		case MAP_WORLD_TYPE.MAP_WORLD_DESERT:
			return "Maze_terrain_ShaMo";
		case MAP_WORLD_TYPE.MAP_WORLD_GRASSLAND:
			return "Maze_terrain_CaoYuan";
		case MAP_WORLD_TYPE.MAP_WORLD_ICEFIELD:
			return "Maze_terrain_BingYuan";
		case MAP_WORLD_TYPE.MAP_WORLD_PURGATORY:
			return "Maze_terrain_DiYu";
		case MAP_WORLD_TYPE.MAP_WORLD_WOOD:
			return "Maze_terrain_SenLin";
		case MAP_WORLD_TYPE.MAP_WORLD_INVALID:
			return string.Empty;
		default:
			return string.Empty;
		}
	}

	public string GetMapWorldTypeName(MAP_WORLD_TYPE worldType)
	{
		return UEGlobal.GetString("APOCAL_" + worldType);
	}

	public string GetSpeicalGridTypeName(MAP_GRID_TYPE gridType)
	{
		return UEGlobal.GetString(gridType.ToString());
	}
}
