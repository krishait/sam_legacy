using System;
using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class UELeagueUtils
{
	private static List<LeagueRight> msRightSetting;

	public static string GetCasteName(int caste)
	{
		switch (caste)
		{
		case 0:
			return UEGlobal.GetString("LEAGUE_CASTE_RESERVE");
		case 1:
			return UEGlobal.GetString("LEAGUE_CASTE_MEMBER");
		case 2:
			return UEGlobal.GetString("LEAGUE_CASTE_ELITE");
		case 3:
			return UEGlobal.GetString("LEAGUE_CASTE_LAWMAN");
		case 4:
			return UEGlobal.GetString("LEAGUE_CASTE_VICECHAIRMAN");
		case 5:
			return UEGlobal.GetString("LEAGUE_CASTE_CHAIRMAN");
		default:
			return string.Empty;
		}
	}

	public static void ClearPlayerLeague(UEPlayer player)
	{
		if (player != null)
		{
			player.SetLeague(null);
			player.LeagueCaste = LEAGUE_CASTES.CASTE_RESERVE;
			if (player.CID == UEGlobal.GetHostPlayerID() && UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().FireHostLeagueUpdateEvent();
			}
			if (UEGlobal.GetHostLeague() != null && UEGlobal.GetHostLeague().GetDetail() != null)
			{
				UEGlobal.GetHostLeague().GetDetail().RemoveMember(player.CID);
			}
		}
	}

	public static string FormatLeagueMessage(LeagueMessageInfo message, bool bTime = false)
	{
		string text = null;
		string text2 = UEDataUtil.UnmarshalString(message.role_name);
		string arg = UEDataUtil.UnmarshalString(message.affect_name);
		OctetsStream octetsStream = new OctetsStream(message.data);
		int v = 0;
		octetsStream.unmarshal(ref v);
		string text3 = string.Empty;
		if (bTime)
		{
			DateTime servDateTime = UEGlobal.GetGame().GetServDateTime(v);
			text3 = string.Format(UEGlobal.GetString("LEAGUE_RECORD_TIME"), servDateTime.Year, servDateTime.Month, servDateTime.Day, servDateTime.Hour, servDateTime.Minute, servDateTime.Second);
		}
		switch ((LEAGUE_MESSAGE_CATEGORY)message.category)
		{
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_JOINED_BY_REQUEST:
			text = string.Format(UEGlobal.GetString("LEAGUE_JOINED_BY_REQUEST"), text2, arg);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_JOINED_BY_INVITATION:
			text = string.Format(UEGlobal.GetString("LEAGUE_JOINED_BY_INVITATION"), text2, arg);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_DISMISS_START:
			text = string.Format(UEGlobal.GetString("LEAGUE_DISMISS_START"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_DISMISS_WARNING:
			text = string.Format(UEGlobal.GetString("LEAGUE_DISMISS_WARNING"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_DISMISSED:
			text = string.Format(UEGlobal.GetString("LEAGUE_DISMISSED"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_MEMBER_QUIT:
			text = string.Format(UEGlobal.GetString("LEAGUE_MEMBER_QUIT"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_MEMBER_EXPELED:
			text = string.Format(UEGlobal.GetString("LEAGUE_MEMBER_EXPELED"), text2, arg);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_ANNOUNCEMENT:
		{
			Octets octets = octetsStream.unmarshal_Octets();
			string input = octets.getString("UNICODE");
			input = UEGlobal.FilterBadWords(input);
			text = string.Format(UEGlobal.GetString("LEAGUE_ANNOUNCEMENT"), text2, input);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RECOVERED:
			text = string.Format(UEGlobal.GetString("LEAGUE_RECOVERED"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CHAIRMAN_DIVERTED:
			text = string.Format(UEGlobal.GetString("LEAGUE_MSG_CHAIRMAN_DIVERTED"), text2, arg);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CASTE_CHANGED:
		{
			byte v3 = 0;
			byte v4 = 0;
			octetsStream.unmarshal(ref v3);
			octetsStream.unmarshal(ref v4);
			string casteName3 = GetCasteName(v4);
			text = ((v3 >= v4) ? string.Format(UEGlobal.GetString("LEAGUE_MEMBER_CASTE_DOWN"), text2, arg, casteName3) : string.Format(UEGlobal.GetString("LEAGUE_MEMBER_CASTE_UP"), text2, arg, casteName3));
			DlgLeagueMember dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueMember>();
			if (dialog != null)
			{
				dialog.OnCasteChanged(message.affect_id, v4);
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CASTENAME_CHANGED:
			text = string.Format(UEGlobal.GetString("LEAGUE_CASTE_NAME_CHANGED"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CASTEPRIVILEGE_CHANGED:
			text = string.Format(UEGlobal.GetString("LEAGUE_CASTE_PRIVILEGE_CHANGED"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RECRUITMENT_ANNOUNCEMENT:
			text = string.Format(UEGlobal.GetString("LEAGUE_RECRUITMENT_ANNOUNCEMENT"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_CHAIRMAN_DEMISED:
			text = string.Format(UEGlobal.GetString("LEAGUE_CHAIRMAN_DEMISED"), text2, arg);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RECYCLE:
			text = string.Format(UEGlobal.GetString("LEAGUE_RECYCLE"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_ACHIEVEMENT:
			text = string.Format(UEGlobal.GetString("LEAGUE_GOT_ACHIEVE"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_WILL_RECYCLE:
			text = string.Format(UEGlobal.GetString("LEAGUE_WILL_RECYCLE"));
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RESIGN:
			text = string.Format(UEGlobal.GetString("LEAGUE_RESIGN"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_LEVELUP:
		{
			ushort num2 = octetsStream.unmarshal_ushort();
			text = string.Format(UEGlobal.GetString("LEAGUE_LEVELUP"), num2);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_RENAME:
		{
			Octets octets2 = octetsStream.unmarshal_Octets();
			string input2 = octets2.getString("UNICODE");
			input2 = UEGlobal.FilterBadWords(input2);
			text = string.Format(UEGlobal.GetString("LEAGUE_RENAME"), text2, input2);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_SET_ACTIVITY:
		{
			if (octetsStream == null || message.data.size() <= 0)
			{
				return null;
			}
			UELeagueActivityMan.LeagueActivityType leagueActivityType = (UELeagueActivityMan.LeagueActivityType)octetsStream.unmarshal_byte();
			int line = octetsStream.unmarshal_int();
			int num = (int)octetsStream.unmarshal_uint();
			Vector3 vector = new Vector3
			{
				x = octetsStream.unmarshal_float(),
				y = octetsStream.unmarshal_float(),
				z = octetsStream.unmarshal_float()
			};
			string str = null;
			switch (leagueActivityType)
			{
			case UELeagueActivityMan.LeagueActivityType.War:
			{
				InstanceInfo instanceInfo = UEGlobal.GetInsanceConf().GetInstanceInfo(num);
				if (instanceInfo != null)
				{
					vector = instanceInfo.leagueWarPoint;
				}
				str = "CHAT_LEAGUE_WAR_SET_TARGET";
				break;
			}
			case UELeagueActivityMan.LeagueActivityType.Dinner:
				str = "CHAT_LEAGUE_DINNER_START";
				break;
			}
			byte b = octetsStream.unmarshal_byte();
			byte caste = octetsStream.unmarshal_byte();
			string casteName2 = GetCasteName(caste);
			UELinkCoordBase uELinkCoordBase = UELinkCoordBase.CreateLinkItem(UEEditItemType.AnnounceCoord, vector, num, line);
			text = string.Format(UEGlobal.GetString(str), casteName2, text2, uELinkCoordBase.GetText());
			if (UEGlobal.GetLeagueActivityMan() != null)
			{
				UEGlobal.GetLeagueActivityMan().OnGetLeagueActivityRe(leagueActivityType, b > 0, line, num, vector);
			}
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_AUTO_CASTE_CHANGED:
		{
			int v2 = 0;
			octetsStream.unmarshal(ref v2);
			string casteName = GetCasteName(v2);
			text = string.Format(UEGlobal.GetString("LEAGUE_AUTO_CASTE_CHANGED"), text2, casteName);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_AUTO_JOIN:
			text = string.Format(UEGlobal.GetString("LEAGUE_AUTO_JOIN"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_ADD_CAMP:
		{
			byte camp = octetsStream.unmarshal_byte();
			string campName = UECampBattleMan.GetCampName((UECampBattleMan.CAMP_ENUM)camp);
			text = string.Format(UEGlobal.GetString("LEAGUE_ADD_CAMP_RECORD"), text2, campName);
			break;
		}
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_IMPEACH_SUCCES:
			text = string.Format(UEGlobal.GetString("LEAGUE_ACCUS_SUCCESS_RECORD"), text2);
			break;
		case LEAGUE_MESSAGE_CATEGORY.LEAGUE_MSG_IMPEACH_START:
			text = string.Format(UEGlobal.GetString("LEAGUE_ACCUS_START_RECORD"), text2);
			break;
		}
		if (bTime)
		{
			return text3 + text;
		}
		return text;
	}

	public static int GetCasteMaxNum(int level, LEAGUE_CASTES caste)
	{
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig != null && level > 0 && level <= leagueConfig.league_level_ups.Length)
		{
			LEAGUE_CONFIG.league_level_up league_level_up = leagueConfig.league_level_ups[level - 1];
			if (league_level_up != null)
			{
				switch (caste)
				{
				case LEAGUE_CASTES.CASTE_CHAIRMAN:
					return 1;
				case LEAGUE_CASTES.CASTE_VICECHAIRMAN:
					return (int)league_level_up.caste_4_num;
				case LEAGUE_CASTES.CASTE_LAWMAN:
					return (int)league_level_up.caste_3_num;
				case LEAGUE_CASTES.CASTE_ELITE:
					return (int)league_level_up.caste_2_num;
				case LEAGUE_CASTES.CASTE_MEMBER:
					return (int)(league_level_up.member_num - 1 - league_level_up.caste_2_num - league_level_up.caste_3_num - league_level_up.caste_4_num);
				case LEAGUE_CASTES.CASTE_RESERVE:
					return (int)league_level_up.reserve_num;
				}
			}
		}
		return -1;
	}

	public static List<LeagueRight> GetRightSetting()
	{
		if (msRightSetting != null && msRightSetting.Count > 0)
		{
			return msRightSetting;
		}
		msRightSetting = new List<LeagueRight>();
		for (int i = 0; i < 21; i++)
		{
			LeagueRight item = new LeagueRight((LEAGUE_RIGHTS)i);
			msRightSetting.Add(item);
		}
		return msRightSetting;
	}

	public static bool DoHostHaveRight(LEAGUE_RIGHTS right)
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			return DoHaveRight(right, UEGlobal.GetHostPlayer().LeagueCaste);
		}
		return false;
	}

	public static bool DoHaveRight(LEAGUE_RIGHTS right, LEAGUE_CASTES caste)
	{
		LeagueRight right2 = GetRight(right);
		if (right2 != null)
		{
			return right2.IsCasteHasRight(LeagueRightType.Saved, caste);
		}
		return false;
	}

	public static LeagueRight GetRight(LEAGUE_RIGHTS privilege)
	{
		List<LeagueRight> rightSetting = GetRightSetting();
		if (rightSetting != null)
		{
			for (int i = 0; i < rightSetting.Count; i++)
			{
				if (rightSetting[i].GetPrivilege() == privilege)
				{
					return rightSetting[i];
				}
			}
		}
		return null;
	}

	public static int GetAllRightMask(LeagueRightType type, LEAGUE_CASTES caste)
	{
		int num = 0;
		List<LeagueRight> rightSetting = GetRightSetting();
		for (int i = 0; i < rightSetting.Count; i++)
		{
			num += rightSetting[i].GetRightMask(type, caste);
		}
		return num;
	}

	public static bool IsRightModified()
	{
		List<LeagueRight> rightSetting = GetRightSetting();
		for (int i = 0; i < rightSetting.Count; i++)
		{
			if (rightSetting[i].IsModified())
			{
				return true;
			}
		}
		return false;
	}

	public static int GetLeagueMaxLevel()
	{
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEGlobal.GetClientSpecialConf().LeagueMaxLevel;
		}
		return -1;
	}
}
