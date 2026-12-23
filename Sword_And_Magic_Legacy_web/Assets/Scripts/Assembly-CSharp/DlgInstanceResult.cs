using System.Collections.Generic;
using UnityEngine;

public class DlgInstanceResult : Dlg3DPanel
{
	public GameObject _first3Stars;

	public UILabel _rewardMoney;

	public UILabel _rewardExp;

	public GameObject _rewardRepu_Node;

	public UILabel _rewardRepu_Label;

	public UISprite _rewardRepu_Icon;

	public UILabel _firstRewardMoney;

	public UILabel _firstRewardCash;

	public UILabel _useTime;

	public UILabel _countDownTime;

	public DlgButton _Leavebtn;

	public DlgSimpleGridView _starGrid;

	public string _effectPath;

	public float _waitTime;

	public float _effectDelayTime1;

	public float _effectDelayTime2;

	public float _effectDelayTime3;

	public UIPlayTween _openPlayTween;

	public List<UEIvtrItem> CellData;

	public GameObject StarNode1;

	public GameObject StarNode2;

	public GameObject StarNode3;

	public GameObject VictoryStar;

	public GameObject FastStar;

	public GameObject InjuryStar;

	public UILabel FastTimeLabel;

	public UILabel InjuryNeedLabel;

	public UILabel InjuryLabel;

	public Transform HideEffectNode;

	public GameObject commonNode;

	public GameObject DPSRankNode;

	public DlgButton DPSButton;

	public DlgButton backButton;

	public DlgGridView _GridView;

	private const int MAXSTAR = 3;

	private UEGSS2CInstanceGrade result;

	private UECounter mDelayOpen;

	private UECounter mDelayStar1;

	private UECounter mDelayStar2;

	private UECounter mDelayStar3;

	private List<UEDungeon.BattleInfo> battleInfos;

	public DlgGridView Reward;

	public UILabel StarLevel;

	private List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item> AwardItems = new List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item>();

	public DlgInstanceResult()
	{
		CellData = new List<UEIvtrItem>();
	}

	public void SetInfo(UEGSS2CInstanceGrade cmd)
	{
		result = cmd;
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(cmd.inst_id);
		if (dungeonConfig != null)
		{
			if (FastTimeLabel != null)
			{
				FastTimeLabel.text = GetResultNameString(dungeonConfig.eva_entry[0]);
			}
			if (InjuryNeedLabel != null)
			{
				InjuryNeedLabel.text = GetResultNameString(dungeonConfig.eva_entry[1]);
			}
			if (FastStar != null)
			{
				FastStar.SetActive(GetStarResult(dungeonConfig.eva_entry[0], cmd));
			}
			if (InjuryStar != null)
			{
				InjuryStar.SetActive(GetStarResult(dungeonConfig.eva_entry[1], cmd));
			}
		}
		if (InjuryLabel != null)
		{
			InjuryLabel.text = GetResultNameString(dungeonConfig.eva_entry[1]);
		}
		_rewardMoney.text = cmd.money.ToString();
		_rewardExp.text = cmd.exp.ToString();
		SetReputAward(dungeonConfig, cmd.grade - 1);
		if (_useTime != null)
		{
			_useTime.text = string.Format(UEGlobal.GetString("DUNGEON_VICTORY_TIME"), UIUtility.TimeToString(cmd.used_time));
		}
		if (VictoryStar != null)
		{
			if (cmd.grade > 0)
			{
				VictoryStar.SetActive(true);
			}
			else
			{
				VictoryStar.SetActive(false);
			}
		}
		_starGrid.Init();
		if (StarNode1 != null)
		{
			if (cmd.grade > 0)
			{
				StarNode1.SetActive(true);
			}
			else
			{
				StarNode1.SetActive(false);
			}
		}
		if (StarNode2 != null)
		{
			if (cmd.grade > 1)
			{
				StarNode2.SetActive(true);
			}
			else
			{
				StarNode2.SetActive(false);
			}
		}
		if (StarNode3 != null)
		{
			if (cmd.grade > 2)
			{
				StarNode3.SetActive(true);
			}
			else
			{
				StarNode3.SetActive(false);
			}
		}
		if (result.is_first_3star == 1)
		{
			_first3Stars.SetActive(true);
			if (_firstRewardMoney != null)
			{
				_firstRewardMoney.text = result.first_money.ToString();
			}
			if (_firstRewardCash != null)
			{
				_firstRewardCash.text = result.first_bind_cash.ToString();
			}
		}
		else
		{
			_first3Stars.SetActive(false);
		}
		SetInfernoAwardAmount(dungeonConfig, cmd.grade - 1);
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (index >= 2)
		{
			if (dlgDungeonPrizeCell._ivtrItem != null)
			{
				dlgDungeonPrizeCell._ivtrItem.gameObject.SetActive(true);
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(false);
				dlgDungeonPrizeCell._ivtrItem.SetItem(CellData[index - 2]);
			}
		}
		else if (index == 0)
		{
			dlgDungeonPrizeCell._ivtrItem.gameObject.SetActive(false);
			if (result.first_money > 0)
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(true);
				dlgDungeonPrizeCell._label.text = result.first_money.ToString();
				dlgDungeonPrizeCell._icon.spriteName = "common_ico_gold";
			}
			else
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(false);
			}
		}
		else if (index == 0)
		{
			dlgDungeonPrizeCell._ivtrItem.gameObject.SetActive(false);
			if (result.first_bind_cash > 0)
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(true);
				dlgDungeonPrizeCell._label.text = result.first_bind_cash.ToString();
				dlgDungeonPrizeCell._icon.spriteName = "common_ico_diamond_blue";
			}
			else
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(false);
			}
		}
	}

	private void OnSelectAwardCell(DlgGridCell cell, int index)
	{
		if (index >= 3)
		{
			DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
			if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null)
			{
				UIUtility.ShowIvtrItemHover(dlgDungeonPrizeCell._ivtrItem.IvtrItem);
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		_Leavebtn.SetOnClickCallback(LeaveBtnOnClick);
		mDelayOpen = new UECounter();
		mDelayStar1 = new UECounter();
		mDelayStar2 = new UECounter();
		mDelayStar3 = new UECounter();
		if (!string.IsNullOrEmpty(_effectPath) && HideEffectNode != null)
		{
			UEGlobal.AddUIEffect(_effectPath, HideEffectNode);
			HideEffectNode.gameObject.SetActive(false);
		}
		if (backButton != null)
		{
			backButton.SetOnClickCallback(BackBtnOnClick);
		}
		if (DPSButton != null)
		{
			DPSButton.SetOnClickCallback(DPSBtnOnClick);
		}
		if (_GridView != null)
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null && dungeon.battleInfos != null)
			{
				dungeon.SortBattleInfo();
				battleInfos = dungeon.battleInfos;
				_GridView.Init(dungeon.count, OnCreateScrollCell);
				_GridView.UpdateView();
			}
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgInstanceDPSRankCell dlgInstanceDPSRankCell = cell as DlgInstanceDPSRankCell;
		if (dlgInstanceDPSRankCell != null)
		{
			dlgInstanceDPSRankCell.Init(battleInfos[index], index, battleInfos.Count);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		base.Panel.alpha = 0f;
		if (mDelayOpen != null)
		{
			mDelayOpen.period = (uint)(_waitTime * 1000f);
			mDelayOpen.counter = 0u;
			mDelayOpen.pause = false;
		}
		if (mDelayStar1 != null)
		{
			mDelayStar1.period = (uint)(_effectDelayTime1 * 1000f);
			mDelayStar1.counter = 0u;
			mDelayStar1.pause = false;
		}
		if (mDelayStar2 != null)
		{
			mDelayStar2.period = (uint)(_effectDelayTime2 * 1000f);
			mDelayStar2.counter = 0u;
			mDelayStar2.pause = false;
		}
		if (mDelayStar3 != null)
		{
			mDelayStar3.period = (uint)(_effectDelayTime3 * 1000f);
			mDelayStar3.counter = 0u;
			mDelayStar3.pause = false;
		}
	}

	public static void LeaveBtnOnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.UNSelectTarget();
		}
		UEC2SCmd.CmdLeaveInstance();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			dungeon.EndDungeon();
		}
	}

	public void DPSBtnOnClick()
	{
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.battleInfos != null)
		{
			commonNode.SetActive(false);
			DPSRankNode.SetActive(true);
			DPSButton.Hide();
			backButton.Show();
		}
	}

	public void BackBtnOnClick()
	{
		commonNode.SetActive(true);
		DPSRankNode.SetActive(false);
		DPSButton.Show();
		backButton.Hide();
	}

	public void SetCounterInfo(string strInfo)
	{
		_countDownTime.text = strInfo;
	}

	protected override void Tick()
	{
		base.Tick();
		if (!UEPlayerUtil.IsHostInInstance())
		{
			Close();
			return;
		}
		if (mDelayOpen != null && mDelayOpen.IncCounter(UEGlobal.GetRealTickTime()))
		{
			base.Panel.alpha = 1f;
			if (_openPlayTween != null)
			{
				_openPlayTween.Play(true);
			}
			mDelayOpen.pause = true;
			mDelayOpen.Reset();
		}
		if (mDelayStar1 != null && !mDelayStar1.pause && mDelayStar1.IncCounter(UEGlobal.GetRealTickTime()))
		{
			if (0 < result.grade)
			{
				Transform transform = _starGrid.GetCell(0).transform.Find("EffectNode");
				if (!string.IsNullOrEmpty(_effectPath) && transform != null)
				{
					UEGlobal.AddUIEffect(_effectPath, transform);
				}
			}
			mDelayStar1.pause = true;
			mDelayStar1.Reset();
		}
		if (mDelayStar2 != null && !mDelayStar2.pause && mDelayStar2.IncCounter(UEGlobal.GetRealTickTime()))
		{
			if (1 < result.grade)
			{
				Transform transform2 = _starGrid.GetCell(1).transform.Find("EffectNode");
				if (!string.IsNullOrEmpty(_effectPath) && transform2 != null)
				{
					UEGlobal.AddUIEffect(_effectPath, transform2);
				}
			}
			mDelayStar2.pause = true;
			mDelayStar2.Reset();
		}
		if (mDelayStar3 == null || mDelayStar3.pause || !mDelayStar3.IncCounter(UEGlobal.GetRealTickTime()))
		{
			return;
		}
		if (2 < result.grade)
		{
			Transform transform3 = _starGrid.GetCell(2).transform.Find("EffectNode");
			if (!string.IsNullOrEmpty(_effectPath) && transform3 != null)
			{
				UEGlobal.AddUIEffect(_effectPath, transform3);
			}
		}
		mDelayStar3.pause = true;
		mDelayStar3.Reset();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		CellData = null;
		battleInfos = null;
	}

	private string GetResultNameString(DYNAMIC_INSTANCE_CONFIG.EvaEntry inputEntry)
	{
		if (inputEntry == null)
		{
			return null;
		}
		string empty = string.Empty;
		switch ((DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType)inputEntry.eva_type)
		{
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_DYING_TIMES:
			return string.Format(UEGlobal.GetString("DUNGEON_INJURY_TIME"), UEGlobal.GetDungeon().DyingTimes);
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_HURT:
			return string.Format(UEGlobal.GetString("DAMAGE_RATIO_LIMIT"), inputEntry.eva_param);
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT:
			return string.Format(UEGlobal.GetString("DUNGEON_FAST_TIME"), UIUtility.TimeToString(inputEntry.eva_param));
		default:
			return string.Empty;
		}
	}

	private bool GetStarResult(DYNAMIC_INSTANCE_CONFIG.EvaEntry inputEntry, UEGSS2CInstanceGrade cmd)
	{
		if (inputEntry == null || cmd == null)
		{
			return false;
		}
		switch ((DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType)inputEntry.eva_type)
		{
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_DYING_TIMES:
		{
			int dyingTimes = (int)UEGlobal.GetDungeon().DyingTimes;
			if (dyingTimes < inputEntry.eva_param && cmd.grade > 0)
			{
				return true;
			}
			break;
		}
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_HURT:
		{
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null)
			{
				int realDamageRatio = dungeon.RealDamageRatio;
				if (realDamageRatio >= inputEntry.eva_param && cmd.grade > 0)
				{
					return true;
				}
			}
			break;
		}
		case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT:
			if (cmd.used_time <= inputEntry.eva_param && cmd.grade > 0)
			{
				return true;
			}
			break;
		default:
			return false;
		}
		return false;
	}

	private void SetInfernoAwardAmount(DYNAMIC_INSTANCE_CONFIG config, int level)
	{
		if (config == null || level < 0 || level >= 3)
		{
			if (Reward != null)
			{
				Reward.gameObject.SetActive(false);
			}
			return;
		}
		if (StarLevel != null && StarLevel.enabled)
		{
			StarLevel.gameObject.SetActive(false);
		}
		AwardItems.Clear();
		AdjustCellPivot();
		for (int i = 0; i < config.instance_evaluate[level].evaItems.Length; i++)
		{
			if (config.instance_evaluate[level].evaItems[i].eva_item_count != 0 && config.instance_evaluate[level].evaItems[i].eva_item_tid != 0)
			{
				AwardItems.Add(config.instance_evaluate[level].evaItems[i]);
			}
		}
		if (AwardItems.Count != 0)
		{
			if (Reward != null)
			{
				Reward.gameObject.SetActive(true);
				Reward.Clear();
				Reward.Init(AwardItems.Count, CreateStarPrize, SelectStarPrize);
				Reward.UpdateView();
				AdjustToCenter(AwardItems.Count);
			}
		}
		else if (Reward != null)
		{
			Reward.gameObject.SetActive(false);
		}
	}

	private void SetReputAward(DYNAMIC_INSTANCE_CONFIG config, int level)
	{
		if (config == null || level < 0 || level >= 3 || config.instance_evaluate == null || config.instance_evaluate.Length <= level)
		{
			if (_rewardRepu_Node != null)
			{
				_rewardRepu_Node.gameObject.SetActive(false);
			}
			return;
		}
		if (config.instance_evaluate[level].repuAmount <= 0 || config.instance_evaluate[level].repuId == 0)
		{
			if (_rewardRepu_Node != null)
			{
				_rewardRepu_Node.gameObject.SetActive(false);
			}
			return;
		}
		REPUTATION_CONFIG reputationConfig = UEDataUtil.GetReputationConfig();
		if (reputationConfig != null && reputationConfig.reputation_data != null && reputationConfig.reputation_data.Length > config.instance_evaluate[level].repuId)
		{
			if (_rewardRepu_Node != null)
			{
				_rewardRepu_Node.gameObject.SetActive(true);
			}
			if (_rewardRepu_Icon != null)
			{
				uint repu_icon = reputationConfig.reputation_data[config.instance_evaluate[level].repuId].repu_icon;
				UEUITools.SetSpriteName(_rewardRepu_Icon, UIUtility.GetIconName(repu_icon));
			}
			if (_rewardRepu_Label != null)
			{
				_rewardRepu_Label.text = config.instance_evaluate[level].repuAmount.ToString();
			}
		}
	}

	private void CreateStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null && AwardItems[index].eva_item_tid != 0 && AwardItems.Count > index)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)AwardItems[index].eva_item_tid, 0u, AwardItems[index].eva_item_count);
			dlgDungeonPrizeCell._ivtrItem.SetItem(item);
		}
	}

	private void SelectStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null)
		{
			UIUtility.ShowIvtrItemHover(dlgDungeonPrizeCell._ivtrItem.IvtrItem);
		}
	}

	private void AdjustCellPivot()
	{
		if (Reward != null && Reward._sourceCellObj != null)
		{
			UIWidget component = Reward._sourceCellObj.GetComponent<UIWidget>();
			if (component != null && component.pivot != UIWidget.Pivot.Center)
			{
				component.pivot = UIWidget.Pivot.Center;
			}
		}
	}

	private void AdjustToCenter(int cellcount)
	{
		if (!(Reward == null) && cellcount > 0 && Reward != null && Reward._sourceCellObj != null)
		{
			UIWidget component = Reward._sourceCellObj.GetComponent<UIWidget>();
			if (component != null)
			{
				float x = Reward._cellSize.x;
				int num = Mathf.Min(Reward._uiGridBase.maxPerLine, cellcount);
				float num2 = 0f;
				num2 = ((num < 2 || !(x > 0f)) ? 0f : ((float)(num - 1) * x / 2f));
				Reward.gameObject.transform.localPosition = new Vector3(0f - num2, Reward.gameObject.transform.localPosition.y, Reward.gameObject.transform.localPosition.z);
			}
		}
	}
}
