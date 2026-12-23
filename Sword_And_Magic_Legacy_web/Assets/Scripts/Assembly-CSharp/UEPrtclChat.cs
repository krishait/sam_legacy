using System;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class UEPrtclChat
{
	private static int On_Protocol_ChatMessage(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		ChatMessage chatMessage = (ChatMessage)protocol;
		return HandleChatMsg(chatMessage.msg, chatMessage.channel, chatMessage.src_roleid, chatMessage.emotion, chatMessage.data, chatMessage.src_vip, null);
	}

	private static int On_Protocol_WorldChat(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		WorldChat worldChat = (WorldChat)protocol;
		return HandleChatMsg(worldChat.msg, worldChat.channel, worldChat.roleid, worldChat.emotion, worldChat.data, worldChat.src_vip, worldChat.name);
	}

	private static UEIvtrItem GenerateIvtrInfoFromOctets(Octets octets, out int chatSkinID)
	{
		OctetsStreamLE octetsStreamLE = UEDataUtil.ConvertOctetsToLE(octets);
		chatSkinID = 0;
		if (octetsStreamLE == null || octets.size() <= 0)
		{
			return null;
		}
		ChatEquipItemS2C chatEquipItemS2C = new ChatEquipItemS2C();
		chatEquipItemS2C.Unmarshal(octetsStreamLE);
		UEIvtrItem uEIvtrItem = null;
		if ((chatEquipItemS2C.cmd_id & 1) != 0)
		{
			uEIvtrItem = UEIvtrItem.CreateItem((uint)chatEquipItemS2C.theEquip.type, (uint)chatEquipItemS2C.theEquip.expire_date, 1);
			if (uEIvtrItem != null)
			{
				uEIvtrItem.SetItemInfo(chatEquipItemS2C.theEquip.content);
				uEIvtrItem.BindState = chatEquipItemS2C.theEquip.state;
				uEIvtrItem.UpdateInfoMD5();
			}
		}
		if ((chatEquipItemS2C.cmd_id & 2) != 0)
		{
			chatSkinID = chatEquipItemS2C.theChatSkinID.skin_id;
		}
		return uEIvtrItem;
	}

	private static int HandleChatMsg(Octets msgOct, byte channel, long src_roleid, byte emotion, Octets data, byte vip, Octets nameOct)
	{
		if (HandleSpecialChatSrc(msgOct, channel, src_roleid, emotion, data))
		{
			return 0;
		}
		string msg = UEDataUtil.UnmarshalString(msgOct);
		if (src_roleid == 0)
		{
			msg = ReplaceKeyAndParams(msg);
			UEGlobal.AddChatMessage(msg, (UENetDef.ChatChannel)channel, src_roleid, null, 0, emotion, null, -1L, vip);
			return 0;
		}
		if (UENetDef.IsNPCID(src_roleid))
		{
			ShowNPCChat(msg, src_roleid, (UENetDef.ChatChannel)channel);
		}
		else if (UENetDef.IsPlayerID(src_roleid))
		{
			string text = UEGlobal.GetPlayerName(src_roleid, false);
			if (string.IsNullOrEmpty(text) && nameOct != null && nameOct.size() > 0)
			{
				text = UEDataUtil.UnmarshalString(nameOct);
			}
			if (string.IsNullOrEmpty(text))
			{
				UEGlobal.GetSession().RequestPlayerBriefInfo(src_roleid);
				return 2;
			}
			int chatSkinID;
			UEIvtrItem item = GenerateIvtrInfoFromOctets(data, out chatSkinID);
			UEGlobal.AddChatMessage(msg, (UENetDef.ChatChannel)channel, src_roleid, text, 0, emotion, item, -1L, vip, chatSkinID);
		}
		return 0;
	}

	private static bool HandleSpecialChatSrc(Octets msgOct, byte channel, long src_roleid, byte emotion, Octets data)
	{
		if (src_roleid < 0 || src_roleid >= 16)
		{
			return false;
		}
		CHAT_SRC_TYPE cHAT_SRC_TYPE = (CHAT_SRC_TYPE)src_roleid;
		switch (cHAT_SRC_TYPE)
		{
		case CHAT_SRC_TYPE.MSG_RENAME:
		{
			OctetsStreamLE octetsStreamLE4 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE4 == null || data.size() <= 0)
			{
				return true;
			}
			long cid = octetsStreamLE4.unmarshal_long();
			short num6 = octetsStreamLE4.unmarshal_short();
			Octets os = new Octets(octetsStreamLE4.unmarshal_bytes());
			string playerName = UEDataUtil.UnmarshalString(os);
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerName(cid, playerName, true);
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_GM_BROADCAST:
		{
			OctetsStreamLE octetsStreamLE10 = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE10 == null || msgOct.size() <= 0)
			{
				return true;
			}
			string msg4 = UEDataUtil.UnmarshalString(msgOct);
			UEGlobal.AddChatMessage(msg4, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_LUCKY_DRAW:
		{
			OctetsStreamLE octetsStreamLE15 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE15 == null || data.size() <= 0)
			{
				return true;
			}
			int idtext = octetsStreamLE15.unmarshal_int();
			uint tid4 = (uint)octetsStreamLE15.unmarshal_int();
			UELottery.ResultType resultType = (UELottery.ResultType)octetsStreamLE15.unmarshal_int();
			UEIvtrItem uEIvtrItem3 = null;
			if (resultType != UELottery.ResultType.IvtrItem && resultType != UELottery.ResultType.Servant)
			{
				break;
			}
			string text14 = octetsStreamLE15.unmarshal_String("Unicode");
			string textByID = UEGlobal.GetDataMan().GetTextByID((uint)idtext);
			string arg6 = null;
			switch (resultType)
			{
			case UELottery.ResultType.IvtrItem:
			{
				uint expire2 = octetsStreamLE15.unmarshal_uint();
				ushort num21 = octetsStreamLE15.unmarshal_ushort();
				byte[] array3 = new byte[num21];
				for (int k = 0; k < array3.Length; k++)
				{
					array3[k] = octetsStreamLE15.unmarshal_byte();
				}
				uEIvtrItem3 = UEIvtrItem.CreateItem(tid4, expire2, 1, array3);
				UELinkIvtrItem uELinkIvtrItem3 = UELinkIvtrItem.CreateLinkItem(uEIvtrItem3);
				arg6 = ((uELinkIvtrItem3 == null) ? string.Empty : uELinkIvtrItem3.GetText());
				break;
			}
			case UELottery.ResultType.Servant:
			{
				DATA_TYPE dt5;
				DATA_BASE data2 = UEGlobal.GetDataMan().GetData(tid4, ID_SPACE.ID_SPACE_CONFIG, out dt5);
				if (dt5 == DATA_TYPE.DT_SERVANT_CONFIG)
				{
					UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(tid4));
					if (servantItem == null)
					{
						servantItem = UEHostServant.ServantItem.CreateServantItem(tid4);
					}
					if (servantItem != null)
					{
						arg6 = servantItem.GetName();
					}
				}
				break;
			}
			}
			bool flag = true;
			DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
			if (dialog != null && dialog.IsShow())
			{
				string hostPlayerName = UEGlobal.GetHostPlayerName();
				if (hostPlayerName.Equals(text14))
				{
					flag = false;
				}
			}
			string msg7 = string.Format(textByID, text14, arg6);
			if (flag)
			{
				UEGlobal.AddChatMessage(msg7, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, uEIvtrItem3, -1L);
			}
			else if (UEGlobal.GetLottery() != null)
			{
				UELottery.LotteryResultChatInfo lotteryResultChatInfo = new UELottery.LotteryResultChatInfo();
				lotteryResultChatInfo.Msg = msg7;
				lotteryResultChatInfo.Item = uEIvtrItem3;
				UEGlobal.GetLottery().ResultChatInfos.Add(lotteryResultChatInfo);
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_TASK:
		{
			OctetsStreamLE octetsStreamLE6 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE6 == null || data.size() <= 0)
			{
				return true;
			}
			long num8 = octetsStreamLE6.unmarshal_long();
			Octets os2 = octetsStreamLE6.unmarshal_Octets();
			string text3 = UEDataUtil.UnmarshalString(os2);
			uint num9 = octetsStreamLE6.unmarshal_uint();
			int textID = octetsStreamLE6.unmarshal_int();
			byte channel2 = octetsStreamLE6.unmarshal_byte();
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			string msg2 = text3 + taskMan.GetTaskDesStringByID((uint)textID);
			UEGlobal.AddChatMessage(msg2, (UENetDef.ChatChannel)channel2, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_LEAGUE_MEMBER_DEATH:
		{
			OctetsStreamLE octetsStreamLE13 = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE13 == null || msgOct.size() <= 0)
			{
				return true;
			}
			int num20 = octetsStreamLE13.unmarshal_int();
			int instantId2 = octetsStreamLE13.unmarshal_int();
			Vector3 moveDest2 = new Vector3
			{
				x = octetsStreamLE13.unmarshal_float(),
				y = octetsStreamLE13.unmarshal_float(),
				z = octetsStreamLE13.unmarshal_float()
			};
			byte caste2 = octetsStreamLE13.unmarshal_byte();
			string casteName2 = UELeagueUtils.GetCasteName(caste2);
			string text13 = octetsStreamLE13.unmarshal_String("Unicode");
			UELinkCoordBase uELinkCoordBase2 = UELinkCoordBase.CreateLinkItem(UEEditItemType.AnnounceCoord, moveDest2, instantId2, num20);
			string msg6 = string.Format(UEGlobal.GetString("CHAT_LEAGUE_DEATH_MSG"), casteName2, text13, num20, uELinkCoordBase2.GetText());
			UEGlobal.AddChatMessage(msg6, UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_RECEIVE_FLOWER:
		{
			OctetsStreamLE octetsStreamLE8 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE8 == null || data.size() <= 0)
			{
				return true;
			}
			string arg4 = octetsStreamLE8.unmarshal_String("Unicode");
			string arg5 = octetsStreamLE8.unmarshal_String("Unicode");
			int num13 = octetsStreamLE8.unmarshal_int();
			string msg3 = string.Format(UEGlobal.GetString("CHAT_SEND_FLOWER_BROADCAST"), arg4, arg5, num13);
			UEGlobal.AddChatMessage(msg3, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			if (num13 > UEDataUtil.GetSpecialIDConfig().send_flowers[2])
			{
				DlgFlowerReceive dlgFlowerReceive = UEGlobal.GetUIMan().OpenDialog<DlgFlowerReceive>();
				if (dlgFlowerReceive != null)
				{
					dlgFlowerReceive.ShowTip(false);
					dlgFlowerReceive.PlayEffect(num13);
				}
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_INSTANCE_OPEN_REQ:
		{
			OctetsStreamLE octetsStreamLE14 = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE14 == null || octetsStreamLE14.size() <= 0)
			{
				return true;
			}
			NET_ERROR error = (NET_ERROR)octetsStreamLE14.unmarshal_int();
			long roleid = octetsStreamLE14.unmarshal_long();
			int param = octetsStreamLE14.unmarshal_int();
			int param2 = octetsStreamLE14.unmarshal_int();
			if (UEGlobal.GetHostPlayer() != null)
			{
				UEGlobal.GetHostPlayer().HandleTeamDungeonError(error, roleid, param, param2);
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_TEAM_LOOT:
		{
			OctetsStreamLE octetsStreamLE2 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE2 == null || octetsStreamLE2.size() <= 0)
			{
				return true;
			}
			long num = octetsStreamLE2.unmarshal_long();
			int num2 = octetsStreamLE2.unmarshal_int();
			uint tid = octetsStreamLE2.unmarshal_uint();
			uint expire = octetsStreamLE2.unmarshal_uint();
			uint num3 = octetsStreamLE2.unmarshal_uint();
			ushort num4 = octetsStreamLE2.unmarshal_ushort();
			byte[] array = new byte[num4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = octetsStreamLE2.unmarshal_byte();
			}
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(tid, expire, 1, array);
			UELinkIvtrItem uELinkIvtrItem = UELinkIvtrItem.CreateLinkItem(uEIvtrItem);
			string text = ((uELinkIvtrItem == null) ? string.Empty : uELinkIvtrItem.GetText());
			string text2 = null;
			text2 = ((num != UEGlobal.GetHostPlayerID()) ? string.Format(UEGlobal.GetString("CHAT_TEAM_MEMBER_LOOT"), UEGlobal.GetPlayerName(num, true), num2, text) : string.Format(UEGlobal.GetString("CHAT_SELF_MEMBER_LOOT"), num2, text));
			UEGlobal.AddChatMessage(text2, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, uEIvtrItem, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_LEAGUE_BOSS_ACTIVITY_START:
		{
			OctetsStreamLE octetsStreamLE12 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE12 == null || octetsStreamLE12.size() <= 0)
			{
				return true;
			}
			string text10 = octetsStreamLE12.unmarshal_String("Unicode");
			string text11 = octetsStreamLE12.unmarshal_String("Unicode");
			byte caste = octetsStreamLE12.unmarshal_byte();
			int line = octetsStreamLE12.unmarshal_int();
			int instantId = (int)octetsStreamLE12.unmarshal_uint();
			Vector3 moveDest = new Vector3
			{
				x = octetsStreamLE12.unmarshal_float(),
				y = octetsStreamLE12.unmarshal_float(),
				z = octetsStreamLE12.unmarshal_float()
			};
			uint tid3 = octetsStreamLE12.unmarshal_uint();
			string text12 = string.Empty;
			DATA_TYPE dt4;
			MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData(tid3, ID_SPACE.ID_SPACE_CONFIG, out dt4) as MONSTER_CONFIG;
			if (mONSTER_CONFIG != null)
			{
				text12 = mONSTER_CONFIG.name;
			}
			string casteName = UELeagueUtils.GetCasteName(caste);
			UELinkCoordBase uELinkCoordBase = UELinkCoordBase.CreateLinkItem(UEEditItemType.AnnounceCoord, moveDest, instantId, line);
			string msg5 = string.Format(UEGlobal.GetString("CHAT_LEAGUE_BOSS_START"), text10, casteName, text11, uELinkCoordBase.GetText(), text12);
			UEGlobal.AddChatMessage(msg5, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_LEAGUE_HELP_SACRIFICE:
		{
			OctetsStreamLE octetsStreamLE7 = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE7 == null || msgOct.size() <= 0)
			{
				return true;
			}
			long num10 = octetsStreamLE7.unmarshal_long();
			int altarId = octetsStreamLE7.unmarshal_int();
			int num11 = octetsStreamLE7.unmarshal_int();
			long num12 = octetsStreamLE7.unmarshal_long();
			string text4 = octetsStreamLE7.unmarshal_String("Unicode");
			int altarToken = octetsStreamLE7.unmarshal_int();
			UESacrificeHelp uESacrificeHelp = UEEditItemBase.CreateItem(UEEditItemType.Sacrifice) as UESacrificeHelp;
			uESacrificeHelp.RoleId = num10;
			if (UEGlobal.GetPlayerInfoCache() != null)
			{
				UEGlobal.GetPlayerInfoCache().CachePlayerName(num10, text4, true);
			}
			uESacrificeHelp.SacrificeId = num11;
			uESacrificeHelp.AltarId = altarId;
			uESacrificeHelp.AltarToken = altarToken;
			if (UEGlobal.GetDataMan() != null)
			{
				DATA_TYPE dt;
				SACRIFICE_CONFIG sACRIFICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)num11, ID_SPACE.ID_SPACE_CONFIG, out dt) as SACRIFICE_CONFIG;
				if (sACRIFICE_CONFIG != null)
				{
					UEIvtrItem uEIvtrItem2 = UEIvtrItem.CreateItem((uint)sACRIFICE_CONFIG.info.ItemId, 0u, sACRIFICE_CONFIG.info.ItemCount);
					if (uEIvtrItem2 != null)
					{
						uESacrificeHelp.Name = string.Format(UEGlobal.GetString("SACRIFICE_RELEASE_HELP"), text4, sACRIFICE_CONFIG.info.ItemCount, uEIvtrItem2.Name);
						uESacrificeHelp.CreateContent();
						UEGlobal.AddChatMessage(uESacrificeHelp.GetText(), UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
					}
				}
			}
			if (num10 == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_RELEASE_HELP_OK"));
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_LEAGUE_HELP_SACRIFICE_RE:
		{
			OctetsStreamLE octetsStreamLE11 = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE11 == null || msgOct.size() <= 0)
			{
				return true;
			}
			long num17 = octetsStreamLE11.unmarshal_long();
			int num18 = octetsStreamLE11.unmarshal_int();
			int tid2 = octetsStreamLE11.unmarshal_int();
			long num19 = octetsStreamLE11.unmarshal_long();
			string text8 = octetsStreamLE11.unmarshal_String("Unicode");
			string text9 = octetsStreamLE11.unmarshal_String("Unicode");
			UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
			DATA_TYPE dt3;
			SACRIFICE_CONFIG sACRIFICE_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)tid2, ID_SPACE.ID_SPACE_CONFIG, out dt3) as SACRIFICE_CONFIG;
			if (sACRIFICE_CONFIG2 != null)
			{
				string itemName = UEDataUtil.GetItemName((uint)sACRIFICE_CONFIG2.info.ItemId);
				int itemCount = sACRIFICE_CONFIG2.info.ItemCount;
				if (!string.IsNullOrEmpty(itemName) && itemCount > 0)
				{
					UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("SACRIFICE_RE_IN_LEAGUE_CHANNEL"), text8, text9, itemName, itemCount), UENetDef.ChatChannel.LEAGUE, -1L, null, 0, 0, null, -1L);
				}
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_HOME_NEW_WORLD_OPEN:
		{
			OctetsStreamLE octetsStreamLE3 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE3 == null || data.size() <= 0)
			{
				return true;
			}
			int num5 = octetsStreamLE3.unmarshal_int();
			string arg = null;
			UEHomeNewWorldOpenMsg uEHomeNewWorldOpenMsg = UEHomeNewWorldOpenMsg.CreateLinkItem(UEEditItemType.HomeNewWorld, num5);
			if (uEHomeNewWorldOpenMsg == null)
			{
				break;
			}
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			if (insanceConf != null)
			{
				InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(num5);
				if (instanceInfo != null)
				{
					arg = instanceInfo.Name;
				}
			}
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("HOME_NEWWOLRD_BROAD"), arg, uEHomeNewWorldOpenMsg.GetText()), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_HOME_BUY_HOUSE:
		{
			OctetsStreamLE octetsStreamLE9 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE9 == null || data.size() <= 0)
			{
				return true;
			}
			string text5 = octetsStreamLE9.unmarshal_String("Unicode");
			int num14 = octetsStreamLE9.unmarshal_int();
			int num15 = octetsStreamLE9.unmarshal_int();
			int num16 = octetsStreamLE9.unmarshal_int();
			string text6 = null;
			UEInstance insanceConf2 = UEGlobal.GetInsanceConf();
			if (insanceConf2 != null)
			{
				InstanceInfo instanceInfo2 = insanceConf2.GetInstanceInfo(num15);
				if (instanceInfo2 != null)
				{
					text6 = instanceInfo2.Name;
				}
			}
			UEHomeHouseBuyMsg uEHomeHouseBuyMsg = UEHomeHouseBuyMsg.CreateLinkItem(UEEditItemType.HomeHouseBuy, num15, num16);
			if (uEHomeHouseBuyMsg != null)
			{
				string text7 = null;
				DATA_TYPE dt2;
				HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)num16, ID_SPACE.ID_SPACE_CONFIG, out dt2) as HOME_CONFIG;
				if (hOME_CONFIG != null)
				{
					text7 = UEGlobal.GetDataMan().GetTextByID((uint)hOME_CONFIG.house_id_name);
				}
				UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("HOME_HOUSEBUY_BROAD"), text5, num14, text6, text7, uEHomeHouseBuyMsg.GetText()), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			}
			break;
		}
		case CHAT_SRC_TYPE.MSG_HOME_INDOOR_UPDATE:
		{
			OctetsStreamLE octetsStreamLE16 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE16 == null || data.size() <= 0)
			{
				return true;
			}
			int worldId = octetsStreamLE16.unmarshal_int();
			int landmarktid = octetsStreamLE16.unmarshal_int();
			int num22 = octetsStreamLE16.unmarshal_int();
			string arg7 = octetsStreamLE16.unmarshal_String("Unicode");
			string arg8 = null;
			UEIndoorUpdateMsg uEIndoorUpdateMsg = UEIndoorUpdateMsg.CreateLinkItem(UEEditItemType.IndoorUpdate, worldId, landmarktid, num22);
			if (uEIndoorUpdateMsg != null)
			{
				DATA_TYPE dt6;
				INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)num22, ID_SPACE.ID_SPACE_CONFIG, out dt6) as INDOOR_CONFIG;
				arg8 = ((iNDOOR_CONFIG == null) ? string.Empty : UEGlobal.GetString("HOME_TYPE_" + iNDOOR_CONFIG.home_type));
			}
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("HOME_INDOOR_UPDATE_BROAD"), arg7, arg8, uEIndoorUpdateMsg.GetText()), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			break;
		}
		case CHAT_SRC_TYPE.MSG_SERVANT_EQUIP_UPGRADE:
		{
			OctetsStreamLE octetsStreamLE5 = UEDataUtil.ConvertOctetsToLE(data);
			if (octetsStreamLE5 == null || data.size() <= 0)
			{
				return true;
			}
			string arg2 = octetsStreamLE5.unmarshal_String("Unicode");
			uint num7 = octetsStreamLE5.unmarshal_uint();
			byte[] array2 = new byte[octetsStreamLE5.remain()];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = octetsStreamLE5.unmarshal_byte();
			}
			UEIvtrServantEquip uEIvtrServantEquip = null;
			string arg3 = string.Empty;
			if (num7 != 0)
			{
				uEIvtrServantEquip = UEIvtrItem.CreateItem(num7, 0u, 1, array2) as UEIvtrServantEquip;
				UELinkIvtrItem uELinkIvtrItem2 = UELinkIvtrItem.CreateLinkItem(uEIvtrServantEquip);
				arg3 = ((uELinkIvtrItem2 == null) ? string.Empty : uELinkIvtrItem2.GetText());
			}
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("CHAT_UPGRADE_SERVANT_EQUIP_BROADCAST"), arg2, arg3, uEIvtrServantEquip.ReinforceLv), UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, uEIvtrServantEquip, -1L);
			break;
		}
		default:
		{
			OctetsStreamLE octetsStreamLE = UEDataUtil.ConvertOctetsToLE(msgOct);
			if (octetsStreamLE == null || msgOct.size() <= 0)
			{
				return true;
			}
			string msg = UEDataUtil.UnmarshalString(msgOct);
			msg = ReplaceKeyAndParams(msg);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, null, -1L);
			UELogMan.LogError("Unhandle Special Chat Src, type == " + cHAT_SRC_TYPE);
			break;
		}
		}
		return true;
	}

	private static bool IsChatShowBubble(ref string str)
	{
		bool flag = str.StartsWith("@bubble");
		if (flag)
		{
			str = str.Substring(7);
		}
		return flag;
	}

	private static bool IsChatReferToTextID(string str, ref int id)
	{
		bool flag = str.StartsWith("@");
		if (flag)
		{
			str = str.Substring(1);
			if (!int.TryParse(str, out id))
			{
				id = -1;
			}
		}
		return flag;
	}

	public static bool IsChatReferToTalkID(string str, ref int id, ref string dialogMsg)
	{
		bool flag = str.StartsWith("$dialog");
		if (flag)
		{
			str = str.Substring(7);
			int num = str.IndexOfAny(new char[1] { ',' }, 0);
			string empty = string.Empty;
			if (num >= 0)
			{
				empty = str.Substring(0, num);
				dialogMsg = str.Substring(num + 1);
			}
			else
			{
				empty = str;
			}
			if (!int.TryParse(empty, out id))
			{
				id = -1;
			}
		}
		return flag;
	}

	public static void ShowNPCChat(string msg, long roleId, UENetDef.ChatChannel channel)
	{
		msg = ReplaceKeyAndParams(msg);
		bool flag = IsChatShowBubble(ref msg);
		int id = -1;
		int id2 = -1;
		string text = "original";
		bool flag2 = false;
		string dialogMsg = string.Empty;
		if (IsChatReferToTextID(msg, ref id2))
		{
			text = UEGlobal.GetDataMan().GetTalkTextByID((uint)id2);
			flag2 = IsChatReferToTalkID(text, ref id, ref dialogMsg);
		}
		else
		{
			flag2 = IsChatReferToTalkID(msg, ref id, ref dialogMsg);
			if (!flag2)
			{
				text = UIUtility.ParseText(msg);
			}
		}
		if (flag2)
		{
			UEDialogMan dialogMan = UEGlobal.GetDialogMan();
			dialogMan.ShowTalk((uint)id, UETalkType.NONE, dialogMsg);
			return;
		}
		if (flag)
		{
			UEObject obj = UEGlobal.GetObj(roleId);
			if (obj != null)
			{
				obj.PopInfo(text);
			}
		}
		UEGlobal.AddChatMessage(text, channel, -1L, null, 0, 0, null, -1L);
	}

	public static string ReplaceKeyAndParams(string msg)
	{
		try
		{
			if (UEGlobal.GetClientSpecialConf() != null)
			{
				string luaTableKeyMark = UEGlobal.GetClientSpecialConf().LuaTableKeyMark;
				string luaTableParamMark = UEGlobal.GetClientSpecialConf().LuaTableParamMark;
				int num = msg.IndexOf(luaTableKeyMark);
				if (num >= 0)
				{
					string text = msg.Substring(0, num);
					string text2 = msg.Substring(num + luaTableKeyMark.Length);
					string[] array = text2.Split(new string[1] { luaTableParamMark }, StringSplitOptions.RemoveEmptyEntries);
					if (array != null && array.Length > 0)
					{
						string str = array[0];
						string text3 = UEGlobal.GetLuaTableString(str);
						if (array.Length > 1)
						{
							object[] array2 = new object[array.Length - 1];
							for (int i = 0; i < array2.Length; i++)
							{
								array2[i] = array[i + 1];
							}
							text3 = string.Format(text3, array2);
						}
						return text + text3;
					}
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError(msg + " ReplaceKeyAndParams Error !\n" + ex.ToString());
		}
		return msg;
	}

	private static int On_Protocol_GetMessage_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetMessage_Re getMessage_Re = (GetMessage_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getMessage_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (getMessage_Re.messages != null && UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().ClearFriendMsg(getMessage_Re.opposite_roleid);
			for (int i = 0; i < getMessage_Re.messages.Count; i++)
			{
				MessageInfo messageInfo = getMessage_Re.messages[i] as MessageInfo;
				if (messageInfo != null)
				{
					string msg = UEDataUtil.UnmarshalString(messageInfo.msg);
					int chatSkinID;
					UEIvtrItem item = GenerateIvtrInfoFromOctets(messageInfo.data, out chatSkinID);
					UEGlobal.AddFriendChatMessage(msg, (MsgOrientation)messageInfo.orientation, messageInfo.roleid, true, messageInfo.emotion, item, messageInfo.timestamp, messageInfo.src_vip, chatSkinID);
				}
			}
			UEGlobal.GetChatMan().RebuildFriendChatContent(getMessage_Re.opposite_roleid);
		}
		return 0;
	}

	private static int On_Protocol_GetNewMessage_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		GetNewMessage_Re getNewMessage_Re = (GetNewMessage_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)getNewMessage_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		if (getNewMessage_Re.messages != null)
		{
			for (int i = 0; i < getNewMessage_Re.messages.Count; i++)
			{
				MessageInfo messageInfo = getNewMessage_Re.messages[i] as MessageInfo;
				if (messageInfo != null)
				{
					AddChatMessageData(messageInfo.msg, messageInfo.data, messageInfo.roleid, (MsgOrientation)messageInfo.orientation, messageInfo.emotion, messageInfo.timestamp, messageInfo.src_vip);
					UEFriendMan friendMan = UEGlobal.GetFriendMan();
					if (friendMan != null)
					{
						MessageInfo messageInfo2 = new MessageInfo();
						messageInfo2.msg = null;
						messageInfo2.roleid = messageInfo.roleid;
						RpcDataVector<MessageInfo> rpcDataVector = new RpcDataVector<MessageInfo>();
						rpcDataVector.Add(messageInfo2);
						friendMan.ResetFriendsNewMsgs(rpcDataVector);
					}
				}
			}
			UEGlobal.GetChatMan().RebuildFriendChatContent(getNewMessage_Re.opposite_roleid);
		}
		return 0;
	}

	private static ChatMsg AddChatMessageData(Octets msg, Octets data, long friendRoleId, MsgOrientation orientation, byte emotion, long time = -1L, int vip = 0)
	{
		string msg2 = UEDataUtil.UnmarshalString(msg);
		int chatSkinID;
		UEIvtrItem item = GenerateIvtrInfoFromOctets(data, out chatSkinID);
		return UEGlobal.AddFriendChatMessage(msg2, orientation, friendRoleId, false, emotion, item, time, vip, chatSkinID);
	}

	private static int On_Protocol_NotifyNewMessage(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		NotifyNewMessage notifyNewMessage = (NotifyNewMessage)protocol;
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			if (chatMan.IsChattingWithFriend(notifyNewMessage.opposite_roleid))
			{
				UEC2SDlv.GetNewMessage(notifyNewMessage.opposite_roleid);
			}
			else
			{
				chatMan.AddSavedFriendNewMsg(notifyNewMessage.opposite_roleid);
				DlgChatFriend dialog = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
				if (dialog != null)
				{
					UEC2SDlv.GetMailAndFriendData();
				}
			}
		}
		return 0;
	}

	private static int On_Protocol_PrivateChat(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		PrivateChat privateChat = (PrivateChat)protocol;
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan != null)
		{
			ChatMsg chatMsg = AddChatMessageData(privateChat.msg, privateChat.data, privateChat.src_roleid, MsgOrientation.IN, privateChat.emotion, -1L, privateChat.src_vip);
			if (chatMsg != null && string.IsNullOrEmpty(chatMsg.playerName))
			{
				chatMsg.playerID = privateChat.src_roleid;
				chatMsg.playerName = UEDataUtil.UnmarshalString(privateChat.src_name);
			}
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				if (chatMan.IsChattingWithFriend(privateChat.src_roleid))
				{
					friendMan.AddRecentlyChatFriend(privateChat.src_roleid);
					chatMan.RebuildFriendChatContent(privateChat.src_roleid);
				}
				else
				{
					chatMan.AddCachedNewMsg(privateChat.src_roleid, UEDataUtil.UnmarshalString(privateChat.msg));
				}
			}
		}
		return 0;
	}

	private static int On_Protocol_WorldChatReport_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		WorldChatReport_Re worldChatReport_Re = (WorldChatReport_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)worldChatReport_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		UEC2SDlv.GetBlackList();
		UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_REPORT_SUCCESS"));
		return 0;
	}

	private static int On_Protocol_PublicChat_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return 1;
		}
		PublicChat_Re publicChat_Re = (PublicChat_Re)protocol;
		NET_ERROR retcode = (NET_ERROR)publicChat_Re.retcode;
		if (retcode != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(retcode);
			return 0;
		}
		return 0;
	}

	public static void RegisterPrtclChat(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(113, new HandlerStub(On_Protocol_ChatMessage, 2));
			handler.RegisterHandler(112, new HandlerStub(On_Protocol_WorldChat, 2));
			handler.RegisterHandler(436, new HandlerStub(On_Protocol_GetMessage_Re, 2));
			handler.RegisterHandler(438, new HandlerStub(On_Protocol_GetNewMessage_Re, 2));
			handler.RegisterHandler(439, new HandlerStub(On_Protocol_NotifyNewMessage, 2));
			handler.RegisterHandler(111, new HandlerStub(On_Protocol_PrivateChat, 2));
			handler.RegisterHandler(119, new HandlerStub(On_Protocol_WorldChatReport_Re, 2));
			handler.RegisterHandler(117, new HandlerStub(On_Protocol_PublicChat_Re, 2));
		}
	}
}
