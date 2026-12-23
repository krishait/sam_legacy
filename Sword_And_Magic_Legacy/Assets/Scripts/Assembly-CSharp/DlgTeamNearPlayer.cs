using System.Collections.Generic;
using UnityEngine;

public class DlgTeamNearPlayer : DlgPanel
{
	public class Near_Info
	{
		public long RoleId;

		public string Name;

		public int Profession;

		public int Gender;

		public int Level;

		public Recommend_Type RecommendType;
	}

	public enum Recommend_Type
	{
		near_player = 0,
		near_team = 1,
		friend = 2,
		count = 3
	}

	public DlgScrollView MemberView;

	public DlgTabView TabView;

	public UILabel NoMemberLabel;

	public DlgButton BackBtn;

	public int MaxPlayerNum = 20;

	public uint RefreshTime = 10000u;

	private Recommend_Type curRecommendType;

	private List<Near_Info> memberList = new List<Near_Info>();

	private UECounter counter;

	public override void OnInit()
	{
		base.OnInit();
		UEC2SDlv.GetMailAndFriendData();
		counter = new UECounter();
		counter.period = RefreshTime;
		counter.pause = false;
		TabView.Init(3, TabCellCreate, TabCellSelect);
		TabView.UpdateView(0);
		if (BackBtn != null)
		{
			BackBtn.SetOnClickCallback(Close);
		}
	}

	private void TabCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (!(cellComponent != null))
		{
			return;
		}
		switch (index)
		{
		case 0:
			cellComponent.text = UEGlobal.GetString("RECOMMEND_NEAR_PLAYER");
			break;
		case 1:
			cellComponent.text = UEGlobal.GetString("RECOMMEND_NEAR_TEAM");
			break;
		case 2:
		{
			cellComponent.text = UEGlobal.GetString("RECOMMEND_FRIEND");
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
			{
				cell.SetEnable(false);
				cell.SetGray(true);
			}
			break;
		}
		}
	}

	private void TabCellSelect(DlgGridCell cell, int index)
	{
		curRecommendType = (Recommend_Type)index;
		RefreshData();
		if (counter != null)
		{
			counter.Reset();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (counter != null && counter.IncCounter(cnt))
		{
			RefreshData();
			counter.Reset();
		}
	}

	private void RefreshData()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		memberList.Clear();
		switch (curRecommendType)
		{
		case Recommend_Type.near_player:
		{
			List<UEElsePlayer> mapNotFriendPlayer2 = GetMapNotFriendPlayer();
			mapNotFriendPlayer2.Sort(ComparePlayer);
			for (int k = 0; k < mapNotFriendPlayer2.Count; k++)
			{
				if (memberList.Count >= MaxPlayerNum)
				{
					break;
				}
				if ((hostPlayer.Team == null || !hostPlayer.Team.IsContainMember(mapNotFriendPlayer2[k].CID)) && mapNotFriendPlayer2[k] != null && mapNotFriendPlayer2[k].TeamState == UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_NONE)
				{
					Near_Info near_Info3 = new Near_Info();
					near_Info3.RoleId = mapNotFriendPlayer2[k].CID;
					near_Info3.Name = mapNotFriendPlayer2[k].Name;
					near_Info3.Level = mapNotFriendPlayer2[k].Level;
					near_Info3.Gender = mapNotFriendPlayer2[k].Gender;
					near_Info3.Profession = mapNotFriendPlayer2[k].Profession;
					near_Info3.RecommendType = curRecommendType;
					memberList.Add(near_Info3);
				}
			}
			break;
		}
		case Recommend_Type.near_team:
		{
			List<UEElsePlayer> mapNotFriendPlayer = GetMapNotFriendPlayer();
			mapNotFriendPlayer.Sort(ComparePlayer);
			for (int j = 0; j < mapNotFriendPlayer.Count; j++)
			{
				if (memberList.Count >= MaxPlayerNum)
				{
					break;
				}
				if (mapNotFriendPlayer[j] != null && mapNotFriendPlayer[j].TeamState == UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_LEADER && (hostPlayer.Team == null || hostPlayer.Team.GetLeaderId() != mapNotFriendPlayer[j].CID))
				{
					Near_Info near_Info2 = new Near_Info();
					near_Info2.RoleId = mapNotFriendPlayer[j].CID;
					near_Info2.Name = mapNotFriendPlayer[j].Name;
					near_Info2.Level = mapNotFriendPlayer[j].Level;
					near_Info2.Gender = mapNotFriendPlayer[j].Gender;
					near_Info2.Profession = mapNotFriendPlayer[j].Profession;
					near_Info2.RecommendType = curRecommendType;
					memberList.Add(near_Info2);
				}
			}
			break;
		}
		case Recommend_Type.friend:
		{
			UEFriendMan friendMan = UEGlobal.GetFriendMan();
			if (friendMan == null)
			{
				break;
			}
			List<UEFriendMan.FRIEND> friendList = friendMan.GetFriendList();
			for (int i = 0; i < friendList.Count; i++)
			{
				if (memberList.Count >= MaxPlayerNum)
				{
					break;
				}
				if (friendList[i].isOnLine && (hostPlayer.Team == null || !hostPlayer.Team.IsContainMember(friendList[i].id)))
				{
					Near_Info near_Info = new Near_Info();
					near_Info.RoleId = friendList[i].id;
					near_Info.Name = friendList[i].GetName();
					near_Info.Level = friendList[i].level;
					near_Info.Gender = friendList[i].gender;
					near_Info.Profession = friendList[i].profession;
					near_Info.RecommendType = curRecommendType;
					memberList.Add(near_Info);
				}
			}
			break;
		}
		}
		if (memberList.Count == 0)
		{
			if (MemberView != null)
			{
				MemberView.gameObject.SetActive(false);
			}
			if (NoMemberLabel != null)
			{
				NoMemberLabel.gameObject.SetActive(true);
				switch (curRecommendType)
				{
				case Recommend_Type.near_player:
					NoMemberLabel.text = UEGlobal.GetString("NO_NEAR_PLAYER");
					break;
				case Recommend_Type.near_team:
					NoMemberLabel.text = UEGlobal.GetString("NO_NEAR_TEAM");
					break;
				case Recommend_Type.friend:
					NoMemberLabel.text = UEGlobal.GetString("NO_NEAR_FRIEND");
					break;
				}
			}
		}
		else
		{
			if (MemberView != null)
			{
				MemberView.gameObject.SetActive(true);
				MemberView.Init(memberList.Count, CreateMemberCell);
				MemberView.UpdateView();
			}
			if (NoMemberLabel != null)
			{
				NoMemberLabel.gameObject.SetActive(false);
			}
		}
	}

	private int CompareInfo(Near_Info info1, Near_Info info2)
	{
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(info1.RoleId);
		UEElsePlayer elsePlayer2 = UEGlobal.GetElsePlayer(info2.RoleId);
		if (elsePlayer == null && elsePlayer2 == null)
		{
			return 0;
		}
		if (elsePlayer == null && elsePlayer2 != null)
		{
			return 1;
		}
		if (elsePlayer != null && elsePlayer2 == null)
		{
			return -1;
		}
		if (elsePlayer != null && elsePlayer2 != null)
		{
			return ComparePlayer(elsePlayer, elsePlayer2);
		}
		return 0;
	}

	private int ComparePlayer(UEElsePlayer player1, UEElsePlayer player2)
	{
		if (player1.DistToHost > player2.DistToHost)
		{
			return 1;
		}
		if (player1.DistToHost < player2.DistToHost)
		{
			return -1;
		}
		return 0;
	}

	private void CreateMemberCell(DlgGridCell cell, int index)
	{
		DlgTeamNearPlayerCell dlgTeamNearPlayerCell = cell as DlgTeamNearPlayerCell;
		dlgTeamNearPlayerCell.setData(memberList[index], 0);
	}

	private List<UEElsePlayer> GetMapNotFriendPlayer()
	{
		bool flag = false;
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
		{
			flag = true;
		}
		List<UEElsePlayer> list = new List<UEElsePlayer>();
		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && playerMan != null && friendMan != null)
		{
			List<UEElsePlayer> mapPlayer = playerMan.GetMapPlayer();
			for (int i = 0; i < mapPlayer.Count; i++)
			{
				if (mapPlayer[i].Level > 1 && !friendMan.isFriend(mapPlayer[i].CID) && (!flag || (hostPlayer.EnemyCampMask & mapPlayer[i].CampMask) == 0))
				{
					list.Add(mapPlayer[i]);
				}
			}
		}
		return list;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		memberList = null;
	}
}
