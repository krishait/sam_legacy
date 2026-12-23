using System.Collections.Generic;
using UnityEngine;

public class DlgBattleResult : DlgPanel
{
	public GameObject WinRoot;

	public GameObject LoseRoot;

	public GameObject BattleWin_Labels;

	public GameObject PlayerTransformWin_Labels;

	public GameObject BattleTitle_Node;

	public GameObject PlayerTransofrmTitle_Node;

	public DlgScrollView MemberView;

	public UILabel CountDownLabel;

	public DlgButton LeaveBtn;

	private List<UEPlayerTransformMan.PlayerScoreInfo> mScoreInfos;

	private List<UEGSS2CBattleResult.battle_info> mMemberInfos = new List<UEGSS2CBattleResult.battle_info>();

	private List<UEGSS2CBattleResult.battle_info> mEnemyInfos = new List<UEGSS2CBattleResult.battle_info>();

	public void Init(UEGSS2CBattleResult result)
	{
		SetGeneralDisplayMode(UEDungeon.DUNGEON_TYPE.BATTLE);
		byte b = 0;
		for (int i = 0; i < result.info.Length; i++)
		{
			if (result.info[i].roleId == UEGlobal.GetHostPlayerID())
			{
				b = result.info[i].battle_faction;
				break;
			}
		}
		if (WinRoot != null)
		{
			WinRoot.SetActive(b == (byte)result.win_faction);
		}
		if (LoseRoot != null)
		{
			LoseRoot.SetActive(b != (byte)result.win_faction);
		}
		if (LeaveBtn != null)
		{
			LeaveBtn.SetOnClickCallback(LeaveBtnOnClick);
		}
		mMemberInfos.Clear();
		mEnemyInfos.Clear();
		for (int j = 0; j < result.info.Length; j++)
		{
			if (b == result.info[j].battle_faction)
			{
				mMemberInfos.Add(result.info[j]);
			}
			else
			{
				mEnemyInfos.Add(result.info[j]);
			}
		}
		mMemberInfos.Sort(Compare);
		if (MemberView != null)
		{
			MemberView.Init(mMemberInfos.Count, MemberCellCreate);
			MemberView.UpdateView();
		}
		if (CountDownLabel != null)
		{
			CountDownLabel.text = string.Empty;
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
		if (info1.score == info2.score)
		{
			if (info1.rank > info2.rank)
			{
				return 1;
			}
			if (info1.rank < info2.rank)
			{
				return -1;
			}
		}
		return 0;
	}

	private void MemberCellCreate(DlgGridCell cell, int index)
	{
		DlgBattleResultCell component = cell.GetComponent<DlgBattleResultCell>();
		if (component != null)
		{
			component.Init(mMemberInfos[index], index);
		}
	}

	public void InitPlayerTransform()
	{
		SetGeneralDisplayMode(UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM);
		if (WinRoot != null)
		{
			WinRoot.SetActive(true);
		}
		if (LoseRoot != null)
		{
			LoseRoot.SetActive(false);
		}
		if (LeaveBtn != null)
		{
			LeaveBtn.SetOnClickCallback(LeaveBtnOnClick);
		}
		if (CountDownLabel != null)
		{
			CountDownLabel.text = string.Empty;
		}
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan == null)
		{
			return;
		}
		mScoreInfos = playerTransformMan.GetAllCurrentPlayerInfos();
		if (mScoreInfos == null)
		{
			if (MemberView != null)
			{
				MemberView.Init(0, null);
				MemberView.UpdateView();
			}
			return;
		}
		mScoreInfos.Sort(PlayerTransformCompare);
		if (MemberView != null)
		{
			MemberView.Init(mScoreInfos.Count, PlayerTransformCellCreate);
			MemberView.UpdateView();
		}
	}

	private int PlayerTransformCompare(UEPlayerTransformMan.PlayerScoreInfo info1, UEPlayerTransformMan.PlayerScoreInfo info2)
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

	private void PlayerTransformCellCreate(DlgGridCell cell, int index)
	{
		DlgBattleResultCell component = cell.GetComponent<DlgBattleResultCell>();
		if (component != null && mScoreInfos != null && mScoreInfos.Count > index)
		{
			component.InitPlayerTransform(mScoreInfos[index], index);
		}
	}

	private void SetGeneralDisplayMode(UEDungeon.DUNGEON_TYPE type)
	{
		switch (type)
		{
		case UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM:
			if (BattleWin_Labels != null)
			{
				BattleWin_Labels.gameObject.SetActive(false);
			}
			if (PlayerTransformWin_Labels != null)
			{
				PlayerTransformWin_Labels.gameObject.SetActive(true);
			}
			if (BattleTitle_Node != null)
			{
				BattleTitle_Node.gameObject.SetActive(false);
			}
			if (PlayerTransofrmTitle_Node != null)
			{
				PlayerTransofrmTitle_Node.gameObject.SetActive(true);
			}
			break;
		case UEDungeon.DUNGEON_TYPE.BATTLE:
			if (BattleWin_Labels != null)
			{
				BattleWin_Labels.gameObject.SetActive(true);
			}
			if (PlayerTransformWin_Labels != null)
			{
				PlayerTransformWin_Labels.gameObject.SetActive(false);
			}
			if (BattleTitle_Node != null)
			{
				BattleTitle_Node.gameObject.SetActive(true);
			}
			if (PlayerTransofrmTitle_Node != null)
			{
				PlayerTransofrmTitle_Node.gameObject.SetActive(false);
			}
			break;
		}
	}

	public void SetCounterInfo(string strInfo)
	{
		if (CountDownLabel != null)
		{
			CountDownLabel.text = strInfo;
		}
	}

	private void LeaveBtnOnClick()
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

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMemberInfos.Clear();
		mMemberInfos = null;
		mEnemyInfos.Clear();
		mEnemyInfos = null;
		if (mScoreInfos != null)
		{
			mScoreInfos.Clear();
			mScoreInfos = null;
		}
	}
}
