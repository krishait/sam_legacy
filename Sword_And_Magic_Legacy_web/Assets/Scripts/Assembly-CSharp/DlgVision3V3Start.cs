using UnityEngine;

public class DlgVision3V3Start : DlgPanel
{
	public GameObject Wating;

	public GameObject Starting;

	public UILabel TimeLabel;

	public UILabel[] MemberNames;

	public UISprite[] MemberIcons;

	public UILabel[] EnemyNames;

	public UISprite[] EnemyIcons;

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	private bool isSetPlayerInfo;

	private int mCountDownTime;

	private int mPlayTime = 2;

	public override void OnInit()
	{
		base.OnInit();
		if (Wating != null)
		{
			Wating.SetActive(true);
		}
		if (Starting != null)
		{
			Starting.SetActive(false);
		}
		if (TimeLabel != null)
		{
			TimeLabel.gameObject.SetActive(false);
		}
		mConfig = UEDataUtil.GetDungeonConfig(9681u);
		isSetPlayerInfo = false;
	}

	public void UpdataInfo(UEGSS2CBloodArenaStart startcmd, int cutDown)
	{
		mCountDownTime = cutDown;
		SetInfo(startcmd);
		isSetPlayerInfo = true;
	}

	private void SetInfo(UEGSS2CBloodArenaStart Info)
	{
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan == null || MemberIcons == null || MemberNames == null || Info == null || EnemyIcons == null || EnemyNames == null || Info.playerinfo == null || Info.npcinfo == null)
		{
			return;
		}
		for (int i = 0; i < MemberNames.Length; i++)
		{
			if (i < Info.playerinfo.Length)
			{
				string serverNameByPlayerID = UEGlobal.GetServerNameByPlayerID(Info.playerinfo[i].roleid);
				if (MemberNames[i] != null)
				{
					if (!string.IsNullOrEmpty(serverNameByPlayerID))
					{
						MemberNames[i].gameObject.SetActive(true);
						MemberNames[i].text = string.Format(UEGlobal.GetString("BLOOD_MEMBER_NAME"), serverNameByPlayerID, Info.playerinfo[i].name);
					}
					else
					{
						MemberNames[i].gameObject.SetActive(true);
						MemberNames[i].text = Info.playerinfo[i].name;
					}
				}
				if (i < MemberIcons.Length && MemberIcons[i] != null)
				{
					MemberIcons[i].gameObject.SetActive(true);
					UEUITools.SetSpriteName(MemberIcons[i], UEPlayerUtil.GetHeadIcon(Info.playerinfo[i].prof, Info.playerinfo[i].gender));
				}
			}
			else
			{
				if (MemberNames[i] != null)
				{
					MemberNames[i].gameObject.SetActive(false);
				}
				if (i < MemberIcons.Length && MemberIcons[i] != null)
				{
					MemberIcons[i].gameObject.SetActive(false);
				}
			}
		}
		UEGSS2CBloodArenaStart.Npc_Blood_Info[] npcinfo = Info.npcinfo;
		for (int j = 0; j < npcinfo.Length; j++)
		{
			for (int num = npcinfo.Length - 1; num >= j + 1; num--)
			{
				if (npcinfo[num - 1].fight_value < npcinfo[num].fight_value)
				{
					UEGSS2CBloodArenaStart.Npc_Blood_Info npc_Blood_Info = npcinfo[num];
					npcinfo[num] = npcinfo[num - 1];
					npcinfo[num - 1] = npc_Blood_Info;
				}
			}
		}
		BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
		PVPLADDER_CONFIG pVPLadderConfig = UEDataUtil.GetPVPLadderConfig();
		if (pVPLadderConfig == null || bloodArenaConfig == null)
		{
			return;
		}
		int[] pl_NPC_tid = bloodArenaConfig.pl_NPC_tid;
		int[] blood_NPC_tid = bloodArenaConfig.blood_NPC_tid;
		if (pl_NPC_tid == null || blood_NPC_tid == null)
		{
			return;
		}
		int[] array = new int[npcinfo.Length];
		int[] array2 = new int[npcinfo.Length];
		string[] array3 = new string[npcinfo.Length];
		for (int k = 0; k < npcinfo.Length; k++)
		{
			if (npcinfo[k].isplayer)
			{
				array[k] = npcinfo[k].prof;
				array2[k] = npcinfo[k].gender;
				DATA_TYPE dt;
				MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)npcinfo[k].roleid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
				if (mONSTER_CONFIG != null)
				{
					array3[k] = mONSTER_CONFIG.name;
				}
				continue;
			}
			int tid = 0;
			for (int l = 0; l < pl_NPC_tid.Length; l++)
			{
				if (pl_NPC_tid[l] == (int)npcinfo[k].roleid && l >= 0 && l < blood_NPC_tid.Length)
				{
					tid = blood_NPC_tid[l];
				}
			}
			DATA_TYPE dt2;
			MONSTER_CONFIG mONSTER_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)tid, ID_SPACE.ID_SPACE_CONFIG, out dt2) as MONSTER_CONFIG;
			if (mONSTER_CONFIG2 != null)
			{
				array3[k] = mONSTER_CONFIG2.name;
			}
			for (int m = 0; m < pVPLadderConfig.dataArray.Length; m++)
			{
				if (pVPLadderConfig.dataArray[m].shadow_id == (int)npcinfo[k].roleid)
				{
					array2[k] = pVPLadderConfig.dataArray[m].gender;
					array[k] = pVPLadderConfig.dataArray[m].prof;
					break;
				}
			}
		}
		for (int n = 0; n < EnemyNames.Length; n++)
		{
			if (n < Info.npcinfo.Length)
			{
				if (EnemyNames[n] != null)
				{
					EnemyNames[n].gameObject.SetActive(true);
					EnemyNames[n].text = array3[n];
				}
				if (n < EnemyIcons.Length && EnemyIcons[n] != null)
				{
					EnemyIcons[n].gameObject.SetActive(true);
					UEUITools.SetSpriteName(EnemyIcons[n], UEPlayerUtil.GetHeadIcon(array[n], array2[n]));
				}
			}
			else
			{
				if (EnemyNames[n] != null)
				{
					EnemyNames[n].gameObject.SetActive(false);
				}
				if (n < EnemyIcons.Length && EnemyIcons[n] != null)
				{
					EnemyIcons[n].gameObject.SetActive(false);
				}
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null)
		{
			return;
		}
		if (mConfig == null)
		{
			mConfig = UEDataUtil.GetDungeonConfig(9681u);
		}
		if (mConfig == null)
		{
			return;
		}
		int num = (int)dungeon.CountDownTime - (int)dungeon.UsedTime;
		if (num <= mConfig.last_seconds)
		{
			Close();
		}
		else
		{
			if (!isSetPlayerInfo)
			{
				return;
			}
			if (num <= mConfig.last_seconds + mPlayTime)
			{
				if (Wating != null)
				{
					Wating.SetActive(false);
				}
				if (Starting != null)
				{
					Starting.SetActive(true);
				}
				if (TimeLabel != null)
				{
					TimeLabel.gameObject.SetActive(false);
				}
			}
			else if (num <= mConfig.last_seconds + mCountDownTime)
			{
				if (Wating != null)
				{
					Wating.SetActive(false);
				}
				if (Starting != null)
				{
					Starting.SetActive(false);
				}
				if (TimeLabel != null)
				{
					TimeLabel.gameObject.SetActive(true);
					TimeLabel.text = (num - mConfig.last_seconds - mPlayTime).ToString();
				}
			}
		}
	}
}
