using System.Collections.Generic;
using UnityEngine;

public class DlgArena3V3Result : DlgPanel
{
	public GameObject WinRoot;

	public GameObject LostRoot;

	public DlgGridView MemberView;

	public DlgGridView EnemyView;

	public GameObject MemberWinFlag;

	public GameObject MemberLostFlag;

	public GameObject EnemyWinFlag;

	public GameObject EnemyLostFlag;

	private List<UEGSS2CArenaResult.battle_info> mMemberInfos = new List<UEGSS2CArenaResult.battle_info>();

	private List<UEGSS2CArenaResult.battle_info> mEnemyInfos = new List<UEGSS2CArenaResult.battle_info>();

	private long mMemberTotalDamage;

	private long mEnemyTotalDamage;

	private bool selfWin;

	public void Init(UEGSS2CArenaResult result)
	{
		byte b = 0;
		for (int i = 0; i < result.info.Length; i++)
		{
			if (result.info[i].roleId == UEGlobal.GetHostPlayerID())
			{
				b = result.info[i].battle_faction;
				break;
			}
		}
		selfWin = b == (byte)result.win_faction;
		if (WinRoot != null)
		{
			WinRoot.SetActive(b == (byte)result.win_faction);
		}
		if (LostRoot != null)
		{
			LostRoot.SetActive(b != (byte)result.win_faction);
		}
		if (MemberWinFlag != null)
		{
			MemberWinFlag.SetActive(b == (byte)result.win_faction);
		}
		if (MemberLostFlag != null)
		{
			MemberLostFlag.SetActive(b != (byte)result.win_faction);
		}
		if (EnemyWinFlag != null)
		{
			EnemyWinFlag.SetActive(b != (byte)result.win_faction);
		}
		if (EnemyLostFlag != null)
		{
			EnemyLostFlag.SetActive(b == (byte)result.win_faction);
		}
		mMemberInfos.Clear();
		mEnemyInfos.Clear();
		mMemberTotalDamage = 0L;
		mEnemyTotalDamage = 0L;
		for (int j = 0; j < result.info.Length; j++)
		{
			if (b == result.info[j].battle_faction)
			{
				mMemberInfos.Add(result.info[j]);
				mMemberTotalDamage += result.info[j].damage;
			}
			else
			{
				mEnemyInfos.Add(result.info[j]);
				mEnemyTotalDamage += result.info[j].damage;
			}
		}
		mMemberInfos.Sort(DamageCompare);
		mEnemyInfos.Sort(DamageCompare);
		if (MemberView != null)
		{
			MemberView.Init(mMemberInfos.Count, MemberCellCreate);
			MemberView.UpdateView();
		}
		if (EnemyView != null)
		{
			EnemyView.Init(mEnemyInfos.Count, EnemyCellCreate);
			EnemyView.UpdateView();
		}
	}

	private int DamageCompare(UEGSS2CArenaResult.battle_info info1, UEGSS2CArenaResult.battle_info info2)
	{
		if (info1.damage > info2.damage)
		{
			return -1;
		}
		if (info1.damage < info2.damage)
		{
			return 1;
		}
		return 0;
	}

	private void MemberCellCreate(DlgGridCell cell, int index)
	{
		DlgArena3V3ResultCell component = cell.GetComponent<DlgArena3V3ResultCell>();
		if (component != null)
		{
			component.Init(mMemberInfos[index], index, mMemberTotalDamage, selfWin);
		}
	}

	private void EnemyCellCreate(DlgGridCell cell, int index)
	{
		DlgArena3V3ResultCell component = cell.GetComponent<DlgArena3V3ResultCell>();
		if (component != null)
		{
			component.Init(mEnemyInfos[index], index, mEnemyTotalDamage, !selfWin);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMemberInfos = null;
		mEnemyInfos = null;
	}
}
