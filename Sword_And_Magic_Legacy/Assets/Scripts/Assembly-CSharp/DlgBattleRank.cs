using System.Collections.Generic;
using UnityEngine;

public class DlgBattleRank : DlgPanel
{
	public GameObject Root;

	public UILabel NameLabel;

	public UILabel RankLabel;

	public UILabel KillLabel;

	public UILabel ScoreLabel;

	public GameObject MyFactionRoot;

	public GameObject EnemyFactionRoot;

	public DlgScrollView ScrollView;

	public UILabel Score_Static_Label;

	private UECounter mCounter;

	private UEDungeon.DUNGEON_TYPE mType;

	private List<UEGSS2CBattleResult.battle_info> mInfos = new List<UEGSS2CBattleResult.battle_info>();

	private UEBattleMan.BATTLE_FACTION mFaction;

	private UEPlayerTransformMan mPlayerTransMan;

	private List<UEPlayerTransformMan.PlayerScoreInfo> mPlayerTransformInfos;

	public override void OnInit()
	{
		base.OnInit();
		mPlayerTransMan = UEGlobal.GetPlayerTransformMan();
		mType = UEDungeon.DUNGEON_TYPE.ERROR;
		mCounter = new UECounter();
		mCounter.period = 10000u;
		mCounter.pause = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (Root != null)
		{
			Root.SetActive(false);
		}
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgBattleRankCell component = cell.GetComponent<DlgBattleRankCell>();
		if (mType == UEDungeon.DUNGEON_TYPE.BATTLE)
		{
			if (component != null)
			{
				component.SetInfo(mInfos[index], index);
			}
		}
		else if (mType == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM && component != null && mPlayerTransformInfos != null && mPlayerTransformInfos.Count > index)
		{
			component.SetInfo(mPlayerTransformInfos[index], index);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			return;
		}
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter.IncCounter(cnt))
		{
			if (mType == UEDungeon.DUNGEON_TYPE.BATTLE)
			{
				UEC2SCmd.GetBattleInfo();
			}
			else if (mType == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM)
			{
				RefreshInfoPlayerTransform();
			}
			mCounter.Reset();
		}
	}

	public void SetFaction(UEBattleMan.BATTLE_FACTION faction)
	{
		mFaction = faction;
	}

	public void RefreshInfo(UEGSS2CBattleResult result)
	{
		if (Root != null)
		{
			Root.SetActive(true);
		}
		mType = UEDungeon.DUNGEON_TYPE.BATTLE;
		bool flag = false;
		UEGSS2CBattleResult.battle_info battle_info = default(UEGSS2CBattleResult.battle_info);
		mInfos.Clear();
		for (int i = 0; i < result.info.Length; i++)
		{
			if (mFaction == (UEBattleMan.BATTLE_FACTION)result.info[i].battle_faction)
			{
				if (result.info[i].roleId == UEGlobal.GetHostPlayerID())
				{
					battle_info = result.info[i];
					flag = true;
				}
				mInfos.Add(result.info[i]);
			}
		}
		mInfos.Sort(Compare);
		if (NameLabel != null)
		{
			if (flag)
			{
				NameLabel.text = UEGlobal.GetString("BATTLE_MY_FACTION");
			}
			else
			{
				NameLabel.text = UEGlobal.GetString("BATTLE_ENEMY_FACTION");
			}
		}
		if (Score_Static_Label != null && !Score_Static_Label.gameObject.activeSelf)
		{
			Score_Static_Label.gameObject.SetActive(true);
		}
		if (ScoreLabel != null && !ScoreLabel.gameObject.activeSelf)
		{
			ScoreLabel.gameObject.SetActive(true);
		}
		if (MyFactionRoot != null)
		{
			MyFactionRoot.SetActive(flag);
		}
		if (EnemyFactionRoot != null)
		{
			EnemyFactionRoot.SetActive(!flag);
		}
		int num = 0;
		if (flag)
		{
			for (int j = 0; j < mInfos.Count; j++)
			{
				if (mInfos[j].roleId == UEGlobal.GetHostPlayerID())
				{
					num = j;
					break;
				}
			}
		}
		if (ScrollView != null)
		{
			ScrollView.Init(mInfos.Count, CellCreate);
			ScrollView.UpdateView(num);
		}
		if (flag)
		{
			if (RankLabel != null)
			{
				RankLabel.text = (num + 1).ToString();
			}
			if (KillLabel != null)
			{
				UILabel killLabel = KillLabel;
				int kill_player_num = battle_info.kill_player_num;
				killLabel.text = kill_player_num.ToString();
			}
			if (ScoreLabel != null)
			{
				ScoreLabel.text = battle_info.score.ToString();
			}
		}
	}

	private int Compare(UEGSS2CBattleResult.battle_info info1, UEGSS2CBattleResult.battle_info info2)
	{
		if (info1.score > info2.score)
		{
			return -1;
		}
		if (info1.score < info2.score)
		{
			return 1;
		}
		return 0;
	}

	public void RefreshInfoPlayerTransform()
	{
		if (mPlayerTransMan == null)
		{
			mPlayerTransMan = UEGlobal.GetPlayerTransformMan();
		}
		if (mPlayerTransMan == null)
		{
			return;
		}
		if (Root != null)
		{
			Root.SetActive(true);
		}
		mType = UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM;
		mPlayerTransformInfos = mPlayerTransMan.GetAllCurrentPlayerInfos();
		if (mPlayerTransformInfos != null)
		{
			mPlayerTransformInfos.Sort(CompareFunc);
		}
		if (NameLabel != null)
		{
			NameLabel.text = UEGlobal.GetString("PLAYER_TRANSFROM_SCORE_NAME");
		}
		if (Score_Static_Label != null && Score_Static_Label.gameObject.activeSelf)
		{
			Score_Static_Label.gameObject.SetActive(false);
		}
		if (ScoreLabel != null && ScoreLabel.gameObject.activeSelf)
		{
			ScoreLabel.gameObject.SetActive(false);
		}
		if (MyFactionRoot != null)
		{
			MyFactionRoot.SetActive(true);
		}
		if (EnemyFactionRoot != null)
		{
			EnemyFactionRoot.SetActive(false);
		}
		int num = -1;
		UEPlayerTransformMan.PlayerScoreInfo playerScoreInfo = null;
		if (mPlayerTransformInfos != null)
		{
			for (int i = 0; i < mPlayerTransformInfos.Count; i++)
			{
				if (mPlayerTransformInfos[i] != null && mPlayerTransformInfos[i].roleId == UEGlobal.GetHostPlayerID())
				{
					num = i;
					playerScoreInfo = mPlayerTransformInfos[i];
					break;
				}
			}
		}
		if (mPlayerTransformInfos != null)
		{
			if (ScrollView != null)
			{
				ScrollView.Init(mPlayerTransformInfos.Count, CellCreate);
				if (num >= 0)
				{
					ScrollView.UpdateView(num);
				}
				else
				{
					ScrollView.UpdateView();
				}
			}
		}
		else if (ScrollView != null)
		{
			ScrollView.Init(0, null);
			ScrollView.UpdateView();
		}
		if (RankLabel != null)
		{
			if (num >= 0)
			{
				RankLabel.text = (num + 1).ToString();
			}
			else
			{
				RankLabel.text = string.Empty;
			}
		}
		if (KillLabel != null)
		{
			if (num >= 0 && playerScoreInfo != null)
			{
				KillLabel.text = playerScoreInfo.kill_player_num.ToString();
			}
			else
			{
				KillLabel.text = string.Empty;
			}
		}
		if (ScoreLabel != null)
		{
			ScoreLabel.text = string.Empty;
		}
	}

	private int CompareFunc(UEPlayerTransformMan.PlayerScoreInfo info1, UEPlayerTransformMan.PlayerScoreInfo info2)
	{
		if (info1 == null && info2 == null)
		{
			return 0;
		}
		if (info1 == null && info2 != null)
		{
			return 1;
		}
		if (info1 != null && info2 == null)
		{
			return -1;
		}
		if (info1.rank > info2.rank && info1.rank >= 0 && info2.rank >= 0)
		{
			return 1;
		}
		if (info1.rank < info2.rank && info1.rank >= 0 && info2.rank >= 0)
		{
			return -1;
		}
		if (info1.score > info2.score)
		{
			return -1;
		}
		if (info1.score < info2.score)
		{
			return 1;
		}
		if (info1.kill_player_num > info2.kill_player_num)
		{
			return -1;
		}
		if (info1.kill_player_num < info2.kill_player_num)
		{
			return 1;
		}
		if (info1.death_num < info2.death_num)
		{
			return -1;
		}
		if (info1.death_num > info2.death_num)
		{
			return 1;
		}
		return 0;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mInfos.Clear();
		mInfos = null;
		mCounter = null;
	}
}
