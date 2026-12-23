using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;

public class DlgArenaOffLine : DlgPanel
{
	public class ArenaOffLineParam
	{
		public long roleID;

		public string name;

		public string leagueName = string.Empty;

		public byte prof;

		public int rank;

		public byte lv;

		public int fightPower;

		public int gender;

		public int rewardCount;
	}

	public DlgButton _returnBtn;

	public UILabel _hostRank;

	public UILabel _maxRank;

	public UILabel _fightPower;

	public UILabel _leftChallengeTimesLabel;

	public DlgButton _buyMoreChallengeTimesBtn;

	public DlgButton _prizeInfoBtn;

	public DlgButton _rankListBtn;

	public DlgButton _fightRecordBtn;

	public DlgButton _refreshBtn;

	public DlgButton HelpBtn;

	public UILabel _awardDiamond;

	public UILabel _awardToken;

	public UISprite _hostIcon;

	public DlgSimpleGridView _simpleGridView;

	private int _leftChallengeTimes;

	private int _cashChallengeTimes;

	private int _totalChallengeTimes;

	private List<ArenaOffLineParam> _playerList = new List<ArenaOffLineParam>();

	private GetPvpTopSpec_Re _data;

	public static ArenaOffLineParam _lastChoosedEnemyInfo;

	public override void OnInit()
	{
		base.OnInit();
		ResetContent();
		RefreshUIData();
		if (_returnBtn != null)
		{
			_returnBtn.SetOnClickCallback(BackToArena);
		}
		_refreshBtn.SetOnClickCallback(RefreshUIData);
		_prizeInfoBtn.SetOnClickCallback(OnClickAwardInfoBtn);
		_fightRecordBtn.SetOnClickCallback(OnClickCombatLogBtn);
		_rankListBtn.SetOnClickCallback(OnClickRankListBtn);
		_buyMoreChallengeTimesBtn.SetOnClickCallback(PopChargeCountMsgBox);
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && _hostIcon != null)
		{
			UEUITools.SetSpriteName(_hostIcon, UEPlayerUtil.GetHeadIcon(hostPlayer.Profession, hostPlayer.Gender));
		}
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArenaAwardDesc>();
	}

	private void BackToArena()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgArenaMain>();
		Close();
	}

	private void OnClickRankListBtn()
	{
		DlgRanksMain dlgRanksMain = UEGlobal.GetUIMan().OpenDialog<DlgRanksMain>();
		if (dlgRanksMain != null)
		{
			DlgRanksList dialog = UEGlobal.GetUIMan().GetDialog<DlgRanksList>();
			if (dialog != null)
			{
				dialog.SelectRank(DlgRanksList.RankType.PLYAER_OFFLINE_ARENA_RANK);
			}
		}
	}

	private void OnClickAwardInfoBtn()
	{
		if (_data != null)
		{
			DlgArenaAwardInfo dlgArenaAwardInfo = UEGlobal.GetUIMan().OpenDialog<DlgArenaAwardInfo>();
			if (dlgArenaAwardInfo != null)
			{
				dlgArenaAwardInfo.Init(_data.selfrank);
			}
		}
	}

	private void OnClickCombatLogBtn()
	{
		DlgArenaCombatLog dlgArenaCombatLog = UEGlobal.GetUIMan().OpenDialog<DlgArenaCombatLog>();
	}

	public void OnCreatePlayerCell(DlgGridCell item, int index)
	{
		if (_playerList == null)
		{
			item.Hide();
		}
		else if (index < _playerList.Count)
		{
			item.Show();
			DlgArenaEnemyCell componentInChildren = item.GetComponentInChildren<DlgArenaEnemyCell>();
			if (componentInChildren != null)
			{
				componentInChildren.Init(_playerList[index], SendChallengeOfflinePlayer);
			}
		}
		else
		{
			item.Hide();
		}
	}

	private void RefreshUIData()
	{
		UEC2SCmd.CmdQueryPvpLadderData();
	}

	public void ResetContent()
	{
		_hostRank.text = string.Empty;
		_maxRank.text = string.Empty;
		_fightPower.text = string.Empty;
		_leftChallengeTimesLabel.text = string.Empty;
		_awardDiamond.text = "0";
		_awardToken.text = "0";
		_simpleGridView.gameObject.SetActive(false);
	}

	public void RefreshChallengeTimes(int leftTimes, int cashTimes, int totalTimes)
	{
		_leftChallengeTimes = leftTimes;
		_cashChallengeTimes = cashTimes;
		_totalChallengeTimes = totalTimes;
		_leftChallengeTimesLabel.text = _leftChallengeTimes.ToString();
	}

	public void RefreshChallengePlayers(GetPvpTopSpec_Re newData)
	{
		if (newData == null)
		{
			return;
		}
		_data = newData;
		_playerList.Clear();
		_hostRank.text = newData.selfrank.ToString();
		_maxRank.text = newData.high_rank.ToString();
		PVPLADDER_CONFIG pVPLadderConfig = UEDataUtil.GetPVPLadderConfig();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			_fightPower.text = hostPlayer.FightPower.ToString();
		}
		if (newData.items != null && newData.items.Count > 0)
		{
			for (int i = 0; i < newData.items.Count; i++)
			{
				TopItem topItem = newData.items[i] as TopItem;
				if (topItem == null)
				{
					continue;
				}
				PvpLadderBrief pvpLadderBrief = new PvpLadderBrief();
				OctetsStream octetsStream = OctetsStream.wrap(topItem.extdata);
				if (octetsStream == null)
				{
					continue;
				}
				pvpLadderBrief.unmarshal(octetsStream);
				ArenaOffLineParam arenaOffLineParam = new ArenaOffLineParam();
				arenaOffLineParam.roleID = topItem.roleid;
				if (UENetDef.IsNPCID(arenaOffLineParam.roleID))
				{
					arenaOffLineParam.name = string.Empty;
					DATA_TYPE dt;
					MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)topItem.roleid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
					if (mONSTER_CONFIG != null)
					{
						arenaOffLineParam.name = mONSTER_CONFIG.name;
					}
				}
				else
				{
					arenaOffLineParam.name = UEDataUtil.UnmarshalString(topItem.name);
					arenaOffLineParam.leagueName = UEDataUtil.UnmarshalString(pvpLadderBrief.league_name);
				}
				arenaOffLineParam.prof = topItem.prof;
				if (i < newData.poslist.Count)
				{
					arenaOffLineParam.rank = (int)newData.poslist[i];
				}
				else
				{
					UELogMan.LogError("offline arena data does not match!");
				}
				arenaOffLineParam.lv = pvpLadderBrief.level;
				arenaOffLineParam.fightPower = (int)pvpLadderBrief.fight_value;
				arenaOffLineParam.gender = pvpLadderBrief.gender;
				if (pVPLadderConfig != null)
				{
					arenaOffLineParam.rewardCount = pVPLadderConfig.GetNewHighRankAward(newData.high_rank, arenaOffLineParam.rank);
				}
				_playerList.Add(arenaOffLineParam);
			}
		}
		SortPlayerList();
		_simpleGridView.gameObject.SetActive(true);
		_simpleGridView.Init(OnCreatePlayerCell);
		_simpleGridView.UpdateView();
		if (pVPLadderConfig == null)
		{
			return;
		}
		int curIndex = pVPLadderConfig.GetCurIndex(_data.selfrank);
		if (curIndex >= 0)
		{
			if (_awardDiamond != null)
			{
				_awardDiamond.text = pVPLadderConfig.dataArray[curIndex].daily_award_cash.ToString();
			}
			if (_awardToken != null)
			{
				_awardToken.text = pVPLadderConfig.dataArray[curIndex].daily_award_token.ToString();
			}
		}
	}

	private void SortPlayerList()
	{
		if (_playerList == null)
		{
			return;
		}
		for (int i = 0; i < _playerList.Count - 1; i++)
		{
			for (int j = 0; j < _playerList.Count - 1 - i; j++)
			{
				if (_playerList[j].rank > _playerList[j + 1].rank)
				{
					ArenaOffLineParam value = _playerList[j];
					_playerList[j] = _playerList[j + 1];
					_playerList[j + 1] = value;
				}
			}
		}
	}

	private void SendChallengeOfflinePlayer(long roleID, int rank)
	{
		if (_leftChallengeTimes < 1)
		{
			PopChargeCountMsgBox();
			return;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_OFFLINE_REGISTER_ERRO_INDUNGEON"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CURRENT_PLACE_REGISTER_FORBID"));
			return;
		}
		if (_playerList != null)
		{
			for (int i = 0; i < _playerList.Count; i++)
			{
				if (_playerList[i].roleID == roleID)
				{
					_lastChoosedEnemyInfo = _playerList[i];
				}
			}
		}
		UEC2SCmd.CmdCreateInstance(1447u, roleID, rank);
	}

	private void PopChargeCountMsgBox()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		DATA_TYPE dt;
		DUNGEON_TIMES_PRICE_CONFIG dUNGEON_TIMES_PRICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)specialIDConfig.buy_pvpladder_cash_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DUNGEON_TIMES_PRICE_CONFIG;
		if (dUNGEON_TIMES_PRICE_CONFIG != null)
		{
			int num = ((_cashChallengeTimes + 1 > dUNGEON_TIMES_PRICE_CONFIG.price_conf.Length) ? (dUNGEON_TIMES_PRICE_CONFIG.price_conf.Length - 1) : _cashChallengeTimes);
			string text = string.Format(UEGlobal.GetString("ARENA_OFFLINE_CHARGE_COUNT_NOTICE"), dUNGEON_TIMES_PRICE_CONFIG.price_conf[num].ToString());
			int num2 = dUNGEON_TIMES_PRICE_CONFIG.price_conf[num];
			long unbindcost = 0L;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckCash(num2, ref unbindcost, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("ARENA_OFFLINE_CHARGE_COUNT_TITLE"), DelegateConfirmBuyCallBack, num2);
			}
		}
	}

	private void DelegateConfirmBuyCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK && info1 != null)
		{
			int num = (int)info1;
			long unbindcost = 0L;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				UEC2SCmd.CmdPlayerChargePvpladderCount();
			}
		}
	}
}
