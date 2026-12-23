using System.Collections.Generic;
using UnityEngine;

public class DlgHundredTowerTime : DlgPanel
{
	public GameObject Bg_Node;

	public GameObject RecordMySelf_Node;

	public UILabel RecordTimeMySelf_Label;

	public GameObject RecordServer_Node;

	public UILabel RecordTimeServer_Label;

	public GameObject RecordNormal_Node;

	public GameObject award_Node;

	public UILabel awards_Label;

	public DlgGridView awards_Views;

	public DlgButton leave_Btn;

	public Color[] award_Colors;

	public Color[] award_ShadowColos;

	public Vector3[] gridViewLocalPosition;

	public int dropCount = 10;

	public int TweenGroup;

	public int displayTime = 3;

	private int recordTime;

	private uint startTime;

	private bool isCountingDown;

	private UEGSS2CInstanceGrade serverInfo;

	private DYNAMIC_INSTANCE_CONFIG conf;

	private List<DYNAMIC_INSTANCE_CONFIG.RewardItem> AwardItems = new List<DYNAMIC_INSTANCE_CONFIG.RewardItem>();

	private List<UEIvtrItem> dropItems = new List<UEIvtrItem>();

	private UEDungeon.DUNGEON_TOWER_MODE towerMode;

	public override void OnInit()
	{
		base.OnInit();
		if (RecordMySelf_Node != null)
		{
			RecordMySelf_Node.SetActive(false);
		}
		if (RecordServer_Node != null)
		{
			RecordServer_Node.SetActive(false);
		}
		if (Bg_Node != null)
		{
			Bg_Node.SetActive(false);
		}
		if (RecordNormal_Node != null)
		{
			RecordNormal_Node.SetActive(false);
		}
		if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
		if (leave_Btn != null)
		{
			leave_Btn.SetOnClickCallback(LeaveBtnOnClick);
			leave_Btn.gameObject.SetActive(false);
		}
		isCountingDown = false;
	}

	public void ShowVictory(UEDungeon.DUNGEON_TOWER_RESULT type, UEDungeon.DUNGEON_TOWER_MODE mode, List<UEIvtrItem> items, UEGSS2CInstanceGrade cmd)
	{
		serverInfo = cmd;
		recordTime = cmd.used_time;
		towerMode = mode;
		dropItems.Clear();
		dropItems.AddRange(items);
		conf = UEDataUtil.GetDungeonConfig(cmd.inst_id);
		if (conf != null)
		{
			displayTime = (int)conf.count_down_on_finish;
			switch (type)
			{
			case UEDungeon.DUNGEON_TOWER_RESULT.RefreshSelfRecord:
				ShowVictorySelf();
				break;
			case UEDungeon.DUNGEON_TOWER_RESULT.RefreshServerRecord:
				ShowVictoryServer();
				break;
			case UEDungeon.DUNGEON_TOWER_RESULT.Normal:
				ShowVictoryNormal();
				break;
			}
			startTime = UETimeUtil.GetMilliSecond();
			isCountingDown = true;
		}
	}

	private void ShowVictorySelf()
	{
		if (RecordMySelf_Node != null)
		{
			RecordMySelf_Node.SetActive(true);
		}
		if (Bg_Node != null)
		{
			Bg_Node.SetActive(true);
		}
		if (RecordNormal_Node != null)
		{
			RecordNormal_Node.SetActive(false);
		}
		if (RecordServer_Node != null)
		{
			RecordServer_Node.SetActive(false);
		}
		if (RecordTimeMySelf_Label != null)
		{
			RecordTimeMySelf_Label.text = UIUtility.TimeToString(recordTime);
		}
		if (serverInfo != null)
		{
			if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
			{
				if (serverInfo.is_first_3star == 1)
				{
					if (leave_Btn != null)
					{
						leave_Btn.gameObject.SetActive(false);
					}
					if (award_Node != null)
					{
						award_Node.gameObject.SetActive(true);
					}
					if (award_Colors != null && award_ShadowColos != null && awards_Label != null && award_Colors.Length >= 2 && award_ShadowColos.Length >= 2)
					{
						awards_Label.gradientBottom = award_Colors[0];
						awards_Label.effectColor = award_ShadowColos[0];
						awards_Label.text = UEGlobal.GetString("TOWER_FIRST_AWARD");
					}
					InitAward();
				}
				else if (award_Node != null)
				{
					award_Node.gameObject.SetActive(false);
				}
			}
			else if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
			{
				if (leave_Btn != null)
				{
					leave_Btn.gameObject.SetActive(true);
				}
				if (award_Node != null)
				{
					award_Node.gameObject.SetActive(true);
				}
				if (award_Colors != null && award_ShadowColos != null && awards_Label != null && award_Colors.Length >= 2 && award_ShadowColos.Length >= 2)
				{
					awards_Label.gradientBottom = award_Colors[0];
					awards_Label.effectColor = award_ShadowColos[0];
					awards_Label.text = string.Empty;
				}
				InitAward();
			}
		}
		else if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
		UEUITools.PlayTween(this, TweenGroup);
	}

	private void ShowVictoryServer()
	{
		if (RecordMySelf_Node != null)
		{
			RecordMySelf_Node.SetActive(false);
		}
		if (Bg_Node != null)
		{
			Bg_Node.SetActive(true);
		}
		if (RecordNormal_Node != null)
		{
			RecordNormal_Node.SetActive(false);
		}
		if (RecordServer_Node != null)
		{
			RecordServer_Node.SetActive(true);
		}
		if (RecordTimeServer_Label != null)
		{
			RecordTimeServer_Label.text = UIUtility.TimeToString(recordTime);
		}
		if (serverInfo != null)
		{
			if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
			{
				if (serverInfo.is_first_3star == 1)
				{
					if (leave_Btn != null)
					{
						leave_Btn.gameObject.SetActive(false);
					}
					if (award_Node != null)
					{
						award_Node.gameObject.SetActive(true);
					}
					if (award_Colors != null && award_ShadowColos != null && awards_Label != null && award_Colors.Length >= 2 && award_ShadowColos.Length >= 2)
					{
						awards_Label.gradientBottom = award_Colors[1];
						awards_Label.effectColor = award_ShadowColos[1];
						awards_Label.text = UEGlobal.GetString("TOWER_FIRST_AWARD");
					}
					InitAward();
				}
				else if (award_Node != null)
				{
					award_Node.gameObject.SetActive(false);
				}
			}
			else if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
			{
				if (leave_Btn != null)
				{
					leave_Btn.gameObject.SetActive(true);
				}
				if (award_Node != null)
				{
					award_Node.gameObject.SetActive(true);
				}
				if (award_Colors != null && award_ShadowColos != null && awards_Label != null && award_Colors.Length >= 2 && award_ShadowColos.Length >= 2)
				{
					awards_Label.gradientBottom = award_Colors[1];
					awards_Label.effectColor = award_ShadowColos[1];
					awards_Label.text = string.Empty;
				}
				InitAward();
			}
		}
		else if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
		UEUITools.PlayTween(this, TweenGroup);
	}

	private void ShowVictoryNormal()
	{
		if (RecordMySelf_Node != null)
		{
			RecordMySelf_Node.SetActive(false);
		}
		if (Bg_Node != null)
		{
			Bg_Node.SetActive(false);
		}
		if (RecordNormal_Node != null)
		{
			RecordNormal_Node.SetActive(true);
		}
		if (RecordServer_Node != null)
		{
			RecordServer_Node.SetActive(false);
		}
		if (serverInfo != null)
		{
			if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
			{
				if (award_Node != null)
				{
					award_Node.gameObject.SetActive(false);
				}
			}
			else if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
			{
				if (leave_Btn != null)
				{
					leave_Btn.gameObject.SetActive(true);
				}
				if (award_Node != null)
				{
					award_Node.gameObject.SetActive(true);
				}
				if (award_Colors != null && award_ShadowColos != null && awards_Label != null)
				{
					awards_Label.text = string.Empty;
				}
				InitAward();
			}
		}
		else if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
		UEUITools.PlayTween(this, TweenGroup);
	}

	private void InitAward()
	{
		if (conf == null)
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = conf;
		if (dYNAMIC_INSTANCE_CONFIG != null)
		{
			AwardItems.Clear();
			if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_item != null)
			{
				for (int i = 0; i < dYNAMIC_INSTANCE_CONFIG.first_3star_reward_item.Length; i++)
				{
					if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_item[i].count != 0 && dYNAMIC_INSTANCE_CONFIG.first_3star_reward_item[i].tid != 0)
					{
						AwardItems.Add(dYNAMIC_INSTANCE_CONFIG.first_3star_reward_item[i]);
					}
				}
			}
		}
		if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_bind_cash > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem.tid = uint.MaxValue;
			rewardItem.count = dYNAMIC_INSTANCE_CONFIG.first_3star_reward_bind_cash;
			AwardItems.Add(rewardItem);
		}
		if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_bind_money > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem2 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem2.tid = 4294967294u;
			rewardItem2.count = dYNAMIC_INSTANCE_CONFIG.first_3star_reward_bind_money;
			AwardItems.Add(rewardItem2);
		}
		if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_exp > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem3 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem3.tid = 4294967293u;
			rewardItem3.count = dYNAMIC_INSTANCE_CONFIG.first_3star_reward_exp;
			AwardItems.Add(rewardItem3);
		}
		if (dYNAMIC_INSTANCE_CONFIG.first_3star_reward_repu_tid > 0 && dYNAMIC_INSTANCE_CONFIG.first_3star_reward_repu_amount > 0 && dYNAMIC_INSTANCE_CONFIG.first_3star_reward_repu_display_item_id > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem4 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem4.tid = (uint)dYNAMIC_INSTANCE_CONFIG.first_3star_reward_repu_display_item_id;
			rewardItem4.count = dYNAMIC_INSTANCE_CONFIG.first_3star_reward_repu_amount;
			AwardItems.Add(rewardItem4);
		}
		UpdateGridViewLocalPosition();
		if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
		{
			if (awards_Views != null)
			{
				if (AwardItems != null && AwardItems.Count > 0)
				{
					awards_Views.gameObject.SetActive(true);
					awards_Views.Clear();
					awards_Views.Init(AwardItems.Count, CreateOneStarPrize);
					awards_Views.UpdateView();
				}
				else
				{
					awards_Views.gameObject.SetActive(false);
				}
			}
		}
		else
		{
			if (towerMode != UEDungeon.DUNGEON_TOWER_MODE.Challenge)
			{
				return;
			}
			if (dropItems != null && dropItems.Count > 0)
			{
				int num = 0;
				num = ((dropItems.Count <= dropCount) ? dropItems.Count : dropCount);
				if (awards_Views != null)
				{
					awards_Views.gameObject.SetActive(true);
					awards_Views.Clear();
					awards_Views.Init(num, CreateOneStarPrize, SelectOnStarPrice);
					awards_Views.UpdateView();
				}
			}
			else if (awards_Views != null)
			{
				awards_Views.gameObject.SetActive(false);
			}
		}
	}

	private void CreateOneStarPrize(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null)
		{
			if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
			{
				dlgTowerAwardCell.SetData(AwardItems[index].tid, AwardItems[index].count, false);
			}
			else if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge && dropItems != null && dropItems.Count > index && index >= 0)
			{
				dlgTowerAwardCell.SetData(dropItems[index].Tid, dropItems[index].Count, false);
			}
		}
	}

	private void SelectOnStarPrice(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null && towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge && dropItems != null && dropItems.Count > index && index >= 0)
		{
			UIUtility.ShowIvtrItemHover(dropItems[index]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (isCountingDown)
		{
			float num = (UETimeUtil.GetMilliSecond() - startTime) / 1000;
			if (num >= (float)displayTime)
			{
				FinishAction();
			}
		}
	}

	private void FinishAction()
	{
		isCountingDown = false;
		startTime = 0u;
		Close();
	}

	private void UpdateGridViewLocalPosition()
	{
		if (awards_Views == null)
		{
			return;
		}
		if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Normal)
		{
			awards_Views._isCenterAlign = false;
			if (gridViewLocalPosition != null && gridViewLocalPosition.Length > 0)
			{
				awards_Views.transform.localPosition = gridViewLocalPosition[0];
			}
			else
			{
				awards_Views.transform.localPosition = Vector3.zero;
			}
		}
		else if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			awards_Views._isCenterAlign = true;
			if (gridViewLocalPosition != null && gridViewLocalPosition.Length > 1)
			{
				awards_Views.transform.localPosition = gridViewLocalPosition[1];
			}
			else
			{
				awards_Views.transform.localPosition = Vector3.zero;
			}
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
}
