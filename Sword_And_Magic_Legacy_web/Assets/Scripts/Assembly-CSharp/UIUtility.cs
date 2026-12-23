using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIUtility
{
	public enum TextType
	{
		HOST_NAME = 0,
		TEXT_ID = 1,
		MOUNT_ID = 2,
		WING_ID = 3,
		SPOUSE_NAME = 4,
		TITLE_COUPLES_NAME = 5
	}

	public const uint UPDATE_TIME_PEROID = 1000u;

	private static Dictionary<uint, string> msIconNameCache = new Dictionary<uint, string>();

	private static string[] EQUIP_DEFAULT = new string[10] { "equip_WuQi_ico_default", "equip_MaoZi_ico_default", "equip_HuJian_ico_default", "equip_HuWan_ico_default", "equip_ShangYi_ico_default", "equip_KuZi_ico_default", "equip_XieZi_ico_default", "equip_XiangLian_ico_default", "equip_JieZhi_ico_default", "equip_JieZhi_ico_default" };

	public static string TimeToString(int second)
	{
		if (second < 0)
		{
			return string.Empty;
		}
		int num = second / 3600;
		int num2 = second % 3600 / 60;
		int num3 = second % 3600 % 60;
		if (num > 0)
		{
			return string.Format(UEGlobal.GetString("STRING_TIME_HMS_TIME"), num, num2, num3);
		}
		return string.Format(UEGlobal.GetString("STRING_TIME_MS_TIME"), num2, num3);
	}

	public static string TimeToStringHM(int second)
	{
		if (second < 0)
		{
			return string.Empty;
		}
		int num = second / 3600;
		int num2 = second % 3600 / 60;
		return string.Format(UEGlobal.GetString("STRING_TIME_HM_TIME"), num, num2);
	}

	public static string TimeToStringDays(int seconds, bool shortformat = true)
	{
		string empty = string.Empty;
		if (seconds <= 0)
		{
			return empty;
		}
		if (seconds > 86400)
		{
			int num = seconds / 86400;
			return string.Format(UEGlobal.GetString("STRING_TIME_DAY"), num);
		}
		if (seconds > 3600)
		{
			int num2 = seconds / 3600;
			return string.Format(UEGlobal.GetString("STRING_TIME_HOUR"), num2);
		}
		if (seconds > 60)
		{
			int num3 = seconds / 60;
			if (shortformat)
			{
				return string.Format(UEGlobal.GetString("STRING_TIME_MINUTE_SHORT"), num3);
			}
			return string.Format(UEGlobal.GetString("STRING_TIME_MINUTE"), num3);
		}
		return string.Format(UEGlobal.GetString("STRING_TIME_SECOND"), seconds);
	}

	public static string TimeToString2(int seconds, bool shortformat = true)
	{
		string empty = string.Empty;
		if (seconds <= 0)
		{
			return empty;
		}
		if (seconds > 31536000)
		{
			int num = seconds / 946080000;
			return string.Format(UEGlobal.GetString("STRING_TIME_YEAR"), num);
		}
		if (seconds > 2592000)
		{
			int num2 = seconds / 2592000;
			return string.Format(UEGlobal.GetString("STRING_TIME_MONTH"), num2);
		}
		if (seconds > 86400)
		{
			int num3 = seconds / 86400;
			return string.Format(UEGlobal.GetString("STRING_TIME_DAY"), num3);
		}
		if (seconds > 3600)
		{
			int num4 = seconds / 3600;
			return string.Format(UEGlobal.GetString("STRING_TIME_HOUR"), num4);
		}
		if (seconds > 60)
		{
			int num5 = seconds / 60;
			if (shortformat)
			{
				return string.Format(UEGlobal.GetString("STRING_TIME_MINUTE_SHORT"), num5);
			}
			return string.Format(UEGlobal.GetString("STRING_TIME_MINUTE"), num5);
		}
		return string.Format(UEGlobal.GetString("STRING_TIME_SECOND"), seconds);
	}

	public static string TimeLengthToString(int seconds)
	{
		string empty = string.Empty;
		if (seconds <= 0)
		{
			return empty;
		}
		if (seconds > 86400)
		{
			int num = seconds / 86400;
			int num2 = seconds % 86400 / 3600;
			return string.Format(UEGlobal.GetString("STRING_TIME_DAY_HOUR"), num, num2);
		}
		if (seconds > 3600)
		{
			int num3 = seconds / 3600;
			int num4 = seconds % 3600 / 60;
			return string.Format(UEGlobal.GetString("STRING_TIME_HOUR_MINUTE"), num3, num4);
		}
		if (seconds > 60)
		{
			int num5 = seconds / 60;
			int num6 = seconds % 60;
			return string.Format(UEGlobal.GetString("STRING_TIME_MIN_SEC"), num5, num6);
		}
		return string.Format(UEGlobal.GetString("STRING_TIME_SECOND"), seconds);
	}

	public static string FormatCounterTime(int time, int warnningThreshold = 30)
	{
		string text;
		if (time >= 86400)
		{
			int num = time / 86400;
			int num2 = (time % 86400 - 1) / 3600;
			text = string.Format(UEGlobal.GetString("STRING_TIME_DAY"), num);
			if (num2 > 0)
			{
				string text2 = string.Format(UEGlobal.GetString("STRING_TIME_HOUR"), num2);
				text += text2;
			}
		}
		else if (time >= 3600)
		{
			int num3 = time / 3600;
			int num4 = (time % 3600 - 1) / 60;
			text = string.Format(UEGlobal.GetString("STRING_TIME_HOUR"), num3);
			if (num4 > 0)
			{
				string text3 = string.Format(UEGlobal.GetString("STRING_TIME_MINUTE_SHORT"), num4);
				text += text3;
			}
		}
		else if (time >= 60)
		{
			int num5 = time / 60;
			int num6 = time % 60;
			text = string.Format(UEGlobal.GetString("STRING_TIME_MINUTE_SHORT"), num5);
			if (num6 > 0)
			{
				string text4 = string.Format(UEGlobal.GetString("STRING_TIME_SECOND"), num6);
				text += text4;
			}
		}
		else
		{
			text = string.Format(UEGlobal.GetString("STRING_TIME_SECOND"), time);
		}
		if (warnningThreshold > 0 && time < warnningThreshold)
		{
			text = "[ff0000]" + text;
		}
		return text;
	}

	public static void ShowOrHideMainUI(bool isShow)
	{
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.NEWBIE)
		{
			ShowNewDungeonUI();
			return;
		}
		if (isShow)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgMain>();
			UEGlobal.GetUIMan().OpenDialog<DlgTargetMain>();
			if (!UEPlayerUtil.IsHostInInstance() || UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.NEWBIE)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgJoystick>();
				UEGlobal.GetUIMan().OpenDialog<DlgTeamMate>();
				UEGlobal.GetUIMan().OpenDialog<DlgMessageCenter>();
			}
			DlgHostPlayerBuff dialog = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
			if (null != dialog)
			{
				dialog.Show();
			}
			DlgElsePlayerBuff dialog2 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
			if (null != dialog2)
			{
				dialog2.Show();
			}
			DlgHostPlayerBuff dialog3 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
			if (dialog3 != null)
			{
				dialog3.Show();
			}
			DlgElsePlayerBuff dialog4 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
			if (dialog4 != null)
			{
				dialog4.Show();
			}
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
			{
				UEGlobal.GetUIMan().OpenDialog<DlgCampSituation>();
			}
			UEWelfareUtil.PopDlgWelfarePackage();
			return;
		}
		UEGlobal.GetUIMan().HideDialog<DlgMain>();
		UEGlobal.GetUIMan().HideDialog<DlgTargetMain>();
		UEGlobal.GetUIMan().HideDialog<DlgJoystick>();
		UEGlobal.GetUIMan().HideDialog<DlgTeamMate>();
		UEGlobal.GetUIMan().HideDialog<DlgMessageCenter>();
		DlgLevelUp dialog5 = UEGlobal.GetUIMan().GetDialog<DlgLevelUp>();
		if (dialog5 != null && dialog5.IsShow())
		{
			UEGlobal.GetUIMan().HideDialog<DlgLevelUp>();
		}
		DlgHostPlayerBuff dialog6 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
		if (dialog6 != null)
		{
			dialog6.Hide();
		}
		DlgElsePlayerBuff dialog7 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
		if (dialog7 != null)
		{
			dialog7.Hide();
		}
		DlgHostPlayerBuff dialog8 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
		if (null != dialog8)
		{
			dialog8.Hide();
		}
		DlgElsePlayerBuff dialog9 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
		if (null != dialog9)
		{
			dialog9.Hide();
		}
		DlgCampSituation dialog10 = UEGlobal.GetUIMan().GetDialog<DlgCampSituation>();
		if (null != dialog10)
		{
			dialog10.Hide();
		}
	}

	private static void ShowNewDungeonUI()
	{
		if (CheckNewDungenonState())
		{
			SDKMan.GetInstance().LineSequentialEvent("TUTORIAL_S", "INFLOW_SEQUENTIAL");
			DlgCameraMove dialog = UEGlobal.GetUIMan().GetDialog<DlgCameraMove>();
			if (dialog != null && dialog.IsShow())
			{
				UEGlobal.GetUIMan().HideDialog<DlgMain>();
				UEGlobal.GetUIMan().HideDialog<DlgJoystick>();
			}
			else
			{
				UEHostUser hostUser = UEGlobal.GetHostUser();
				hostUser.HelpHintMan.OnHelpEvent(7, 0);
			}
		}
	}

	private static bool CheckNewDungenonState()
	{
		DlgSceneOpen dialog = UEGlobal.GetUIMan().GetDialog<DlgSceneOpen>();
		if ((bool)dialog && !dialog.CanShowMainUI())
		{
			return false;
		}
		return true;
	}

	public static UEIvtrEquip GetDestEquip(UEIvtrItem sourceItem)
	{
		UEIvtrEquip uEIvtrEquip = null;
		if (sourceItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIP)
		{
			UEIvtrEquip uEIvtrEquip2 = sourceItem as UEIvtrEquip;
			UEInventory hostEquipment = UEGlobal.GetHostEquipment();
			if (hostEquipment != null)
			{
				bool flag = false;
				for (int i = 0; i < hostEquipment.GetSize(); i++)
				{
					if (i < 8)
					{
						uEIvtrEquip = (UEIvtrEquip)hostEquipment.GetItem(i);
						if (uEIvtrEquip2 != null && uEIvtrEquip != null && (uEIvtrEquip2.EquipMask & uEIvtrEquip.EquipMask) != 0)
						{
							flag = true;
							break;
						}
					}
					else if (i == 8)
					{
						int num = 0;
						int num2 = 0;
						UEIvtrEquip uEIvtrEquip3 = (UEIvtrEquip)hostEquipment.GetItem(8);
						UEIvtrEquip uEIvtrEquip4 = (UEIvtrEquip)hostEquipment.GetItem(9);
						if (uEIvtrEquip3 != null && uEIvtrEquip4 != null)
						{
							num = uEIvtrEquip3.GetFinalFightPower(false);
							num2 = uEIvtrEquip4.GetFinalFightPower(false);
							uEIvtrEquip = ((num > num2) ? uEIvtrEquip4 : uEIvtrEquip3);
						}
						else if (uEIvtrEquip3 != null && uEIvtrEquip4 == null)
						{
							uEIvtrEquip = uEIvtrEquip4;
						}
						else if (uEIvtrEquip3 == null && uEIvtrEquip4 != null)
						{
							uEIvtrEquip = uEIvtrEquip3;
						}
						if (uEIvtrEquip2 != null && uEIvtrEquip != null && (uEIvtrEquip2.EquipMask & uEIvtrEquip.EquipMask) != 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					return uEIvtrEquip;
				}
			}
		}
		return null;
	}

	public static List<UEIvtrEquip> GetEquipsBySlot(EQUIPMENT_SLOT equipSlot)
	{
		List<UEIvtrEquip> list = new List<UEIvtrEquip>();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrEquip uEIvtrEquip = hostPack.GetItem(i) as UEIvtrEquip;
			if (uEIvtrEquip != null && uEIvtrEquip.CanEquippedToSlot(equipSlot))
			{
				list.Add(uEIvtrEquip);
			}
		}
		return list;
	}

	public static int GetEquipIndexByPackIndex(int packIndex, EQUIPMENT_SLOT equipSlot)
	{
		List<UEIvtrEquip> list = new List<UEIvtrEquip>();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (packIndex < hostPack.GetSize())
		{
			for (int i = 0; i <= packIndex; i++)
			{
				UEIvtrEquip uEIvtrEquip = hostPack.GetItem(i) as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.CanEquippedToSlot(equipSlot))
				{
					list.Add(uEIvtrEquip);
				}
			}
		}
		if (list.Count > 0)
		{
			return list.Count - 1;
		}
		return -1;
	}

	public static int GetPackIndexByEquipIndex(int equipIndex, EQUIPMENT_SLOT equipSlot)
	{
		List<UEIvtrEquip> equipsBySlot = GetEquipsBySlot(equipSlot);
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (equipIndex < equipsBySlot.Count)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < hostPack.GetSize(); i++)
			{
				UEIvtrEquip uEIvtrEquip = hostPack.GetItem(i) as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.CanEquippedToSlot(equipSlot))
				{
					num++;
					num2 = i;
					if (num - 1 == equipIndex)
					{
						return num2;
					}
				}
			}
		}
		return -1;
	}

	public static void CheckBetterEquip()
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null)
		{
			return;
		}
		List<uint> allItemsByType = hostPack.GetAllItemsByType(DATA_TYPE.DT_EQUIPMENT_ESSENCE);
		for (int i = 0; i < allItemsByType.Count; i++)
		{
			UEIvtrItem item = hostPack.GetItem((int)allItemsByType[i]);
			if (IsEquipBetter(item as UEIvtrEquip) && UEGlobal.GetQuickActionMan() != null)
			{
				UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.NEW_EQUIP, (int)allItemsByType[i]);
			}
		}
	}

	public static bool IsEquipBetter(UEIvtrEquip curEquip)
	{
		if (curEquip == null || UEGlobal.GetHostPlayer().CanUseEquipment(curEquip) != UEIvtrEquip.EQUIP_STATE.OK)
		{
			return false;
		}
		UEIvtrEquip destEquip = GetDestEquip(curEquip);
		if (destEquip == null)
		{
			return true;
		}
		if (curEquip.GetFinalFightPower(true) > destEquip.GetFinalFightPower(false) && curEquip.GetSlotNum() >= destEquip.GetSlotNum())
		{
			return true;
		}
		return false;
	}

	public static string ParseText(string str)
	{
		string str2 = str;
		ParseText(ref str2, "$<host_name", ">", TextType.HOST_NAME);
		ParseText(ref str2, "$<text_id", ">", TextType.TEXT_ID);
		ParseText(ref str2, "$<mount_id", ">", TextType.MOUNT_ID);
		ParseText(ref str2, "$<wing_id", ">", TextType.WING_ID);
		ParseText(ref str2, "$<spouse_name", ">", TextType.SPOUSE_NAME);
		return str2;
	}

	public static bool ParseText(ref string str, string begin, string end, TextType type)
	{
		int startIndex = 0;
		int num = -1;
		int num2 = -1;
		do
		{
			num = str.IndexOf(begin, startIndex);
			if (num >= 0)
			{
				num2 = str.IndexOf(end, num);
			}
			if (num >= 0 && num2 > num)
			{
				string text = str.Substring(num, num2 - num + end.Length);
				string text2 = string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					int num3 = text.IndexOf('(');
					if (num3 >= 0)
					{
						int num4 = text.IndexOf(')', num3);
						text2 = text.Substring(num3 + 1, num4 - num3 - 1);
					}
				}
				string[] array = text2.Split(',');
				string text3 = string.Empty;
				switch (type)
				{
				case TextType.TEXT_ID:
				case TextType.MOUNT_ID:
				case TextType.WING_ID:
				{
					uint result = 0u;
					if (array != null && array.Length > 0)
					{
						uint.TryParse(array[0], out result);
					}
					if (result == 0)
					{
						break;
					}
					switch (type)
					{
					case TextType.TEXT_ID:
						if (UEGlobal.GetDataMan() != null)
						{
							text3 = UEGlobal.GetDataMan().GetTextByID(result);
						}
						break;
					case TextType.MOUNT_ID:
						text3 = GetMountName(result);
						break;
					case TextType.WING_ID:
						text3 = GetWingName(result);
						break;
					}
					break;
				}
				case TextType.HOST_NAME:
					text3 = UEGlobal.GetHostPlayerName();
					break;
				case TextType.SPOUSE_NAME:
				{
					UEHostMarry hostMerry = UEGlobal.GetHostMerry();
					text3 = ((hostMerry == null) ? string.Empty : hostMerry.GetSpouseName());
					break;
				}
				case TextType.TITLE_COUPLES_NAME:
					text3 = "{0}";
					break;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					str = str.Replace(text, text3);
					startIndex = num + text3.Length;
				}
				else
				{
					startIndex = num + text.Length;
				}
			}
			else
			{
				num = -1;
			}
		}
		while (num >= 0);
		return true;
	}

	public static void AppendDebugID(UILabel label, long ID)
	{
		if (UEGlobal.GetConfig().DebugSet.showID)
		{
			label.text = string.Format("[ {0} ]", ID) + label.text;
		}
	}

	public static void AppendDebugMaxHP(UILabel label, int curHP, int maxHP)
	{
		if (UEGlobal.GetConfig().DebugSet.showHP)
		{
			label.text += string.Format("[{0}/{1}]", curHP, maxHP);
		}
	}

	public static string GetIconName(uint iconPathID)
	{
		string value;
		if (!msIconNameCache.TryGetValue(iconPathID, out value))
		{
			string pathByID = UEGlobal.GetGame().DataMan.GetPathByID(iconPathID);
			value = CommonUtility.GetFileName(pathByID);
			if (string.IsNullOrEmpty(value))
			{
				UELogMan.LogError(string.Format("iconName is empty !, mIconFile == {0}, filePath == {1}", iconPathID, pathByID));
			}
			msIconNameCache.Add(iconPathID, value);
		}
		return value;
	}

	public static string GetSpNameById(uint iconPathID)
	{
		string pathByID = UEGlobal.GetGame().DataMan.GetPathByID(iconPathID);
		string fileName = CommonUtility.GetFileName(pathByID);
		if (string.IsNullOrEmpty(fileName))
		{
			UELogMan.LogError(string.Format("iconName is empty !, mIconFile == {0}, filePath == {1}", iconPathID, pathByID));
		}
		return fileName;
	}

	public static void ShowIvtrItemHover(uint tid, DlgEquipHover.From from = DlgEquipHover.From.Other)
	{
		UEIvtrItem uEIvtrItem = null;
		if (from == DlgEquipHover.From.Other)
		{
			uEIvtrItem = UEIvtrItem.CreateItem(tid, 0u, 1);
			if (uEIvtrItem != null)
			{
				uEIvtrItem.GetDetailDataFromLocal();
			}
		}
		else
		{
			uEIvtrItem = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetItem(tid));
		}
		if (uEIvtrItem != null)
		{
			ShowIvtrItemHover(uEIvtrItem, from);
		}
	}

	public static void ShowIvtrItemHover(UEIvtrItem ivtrItem, DlgEquipHover.From from = DlgEquipHover.From.Other, EQUIPMENT_SLOT slot = EQUIPMENT_SLOT.INVALID, int packIndex = -1)
	{
		if (ivtrItem == null)
		{
			return;
		}
		if (packIndex >= 0 && from == DlgEquipHover.From.DlgEquip)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
			if (hostPack != null && hostPack.GetItem(packIndex) != ivtrItem)
			{
				return;
			}
		}
		if (ivtrItem.IsEquipment())
		{
			if ((from == DlgEquipHover.From.EquipPack || from == DlgEquipHover.From.DlgEquip) && slot == EQUIPMENT_SLOT.INVALID)
			{
				UEIvtrEquip uEIvtrEquip = ivtrItem as UEIvtrEquip;
				if (uEIvtrEquip != null)
				{
					slot = uEIvtrEquip.GetEquipSlot();
				}
			}
			DlgEquipHover dlgEquipHover = UEGlobal.GetUIMan().OpenDialog<DlgEquipHover>();
			if (dlgEquipHover != null)
			{
				dlgEquipHover.Init(ivtrItem as UEIvtrEquip, from, slot, packIndex);
			}
		}
		else if (ivtrItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
		{
			UEIvtrEquipSoul soul = ivtrItem as UEIvtrEquipSoul;
			DlgEquipSoulHover dlgEquipSoulHover = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoulHover>();
			if (dlgEquipSoulHover != null)
			{
				if (from == DlgEquipHover.From.Other)
				{
					dlgEquipSoulHover.Init(soul, DlgEquipSoulHover.From.Other, packIndex);
				}
				else
				{
					dlgEquipSoulHover.Init(soul, DlgEquipSoulHover.From.ItemPack, packIndex);
				}
			}
		}
		else if (ivtrItem.ClassID == IVTR_ITEMCLASS.ICID_MILITARY_MEDAL)
		{
			UEIvtrMedal uEIvtrMedal = ivtrItem as UEIvtrMedal;
			if (!uEIvtrMedal.isExperience)
			{
				DlgMedalHover dlgMedalHover = UEGlobal.GetUIMan().OpenDialog<DlgMedalHover>();
				if (dlgMedalHover != null)
				{
					if (from == DlgEquipHover.From.Other)
					{
						dlgMedalHover.Init(uEIvtrMedal, DlgMedalHover.From.Other, packIndex);
					}
					else
					{
						dlgMedalHover.Init(uEIvtrMedal, DlgMedalHover.From.ItemPack, packIndex);
					}
				}
			}
			else
			{
				DlgItemHover dlgItemHover = UEGlobal.GetUIMan().OpenDialog<DlgItemHover>();
				if (from == DlgEquipHover.From.Other)
				{
					dlgItemHover.Init(ivtrItem, DlgItemHover.From.Other, packIndex);
				}
				else
				{
					dlgItemHover.Init(ivtrItem, DlgItemHover.From.ItemPack, packIndex);
				}
			}
		}
		else if (ivtrItem.ClassID == IVTR_ITEMCLASS.ICID_SERVANT_EQUIP)
		{
			UEIvtrServantEquip uEIvtrServantEquip = ivtrItem as UEIvtrServantEquip;
			if (!uEIvtrServantEquip.IsPiece)
			{
				DlgServantEquipHover dlgServantEquipHover = UEGlobal.GetUIMan().OpenDialog<DlgServantEquipHover>();
				if (dlgServantEquipHover != null)
				{
					if (from == DlgEquipHover.From.Other)
					{
						dlgServantEquipHover.Init(uEIvtrServantEquip, DlgServantEquipHover.From.Other, packIndex);
					}
					else
					{
						dlgServantEquipHover.Init(uEIvtrServantEquip, DlgServantEquipHover.From.ItemPack, packIndex);
					}
				}
			}
			else
			{
				DlgItemHover dlgItemHover2 = UEGlobal.GetUIMan().OpenDialog<DlgItemHover>();
				if (from == DlgEquipHover.From.Other)
				{
					dlgItemHover2.Init(ivtrItem, DlgItemHover.From.Other, packIndex);
				}
				else
				{
					dlgItemHover2.Init(ivtrItem, DlgItemHover.From.ItemPack, packIndex);
				}
			}
		}
		else
		{
			DlgItemHover dlgItemHover3 = UEGlobal.GetUIMan().OpenDialog<DlgItemHover>();
			if (from == DlgEquipHover.From.Other)
			{
				dlgItemHover3.Init(ivtrItem, DlgItemHover.From.Other, packIndex);
			}
			else
			{
				dlgItemHover3.Init(ivtrItem, DlgItemHover.From.ItemPack, packIndex);
			}
		}
	}

	public static void ShowServantItemHover(UEHostServant.ServantItem item)
	{
		DlgServantInfo dlgServantInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantInfo>();
		if (dlgServantInfo != null)
		{
			dlgServantInfo.UpdateView(item);
		}
	}

	public static string GetLevelText(int lv)
	{
		if (lv == 0)
		{
			return UEGlobal.GetString("RUNE_SKILL_LEVELZERO");
		}
		return "Lv." + lv;
	}

	public static string GetExpText(int exp)
	{
		return "EXP+" + exp;
	}

	public static Color GetLevelTextColor(long level)
	{
		return (!CheckPlayerLevel(level, false)) ? Color.red : Color.green;
	}

	public static string GetProgressText(long cur, long max)
	{
		return cur + "/" + max;
	}

	public static bool CheckPlayerLevel(long level, bool showNotify = true)
	{
		if (UEGlobal.GetPlayerLevel() < level)
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_LEVEL"));
			}
			return false;
		}
		return true;
	}

	public static void ShowCommonBuy(uint tid)
	{
		UELogMan.LogError("ShowCommonBuy..." + tid);
	}

	public static Texture LoadDungeonSprite(string spriteName)
	{
		return UEEngineRoot.ResMgr.GetAsset("Interface&Atlas&Textures&Source_Dungeon&" + spriteName) as Texture;
	}

	public static void SetLabelRed(UILabel label, bool isRed)
	{
		label.color = ((!isRed) ? Color.white : Color.red);
	}

	public static string FormatVipText(string vipStr)
	{
		string result = vipStr;
		for (int i = 0; i < 22; i++)
		{
			if (vipStr.Contains(i.ToString()))
			{
				result = vipStr.Replace(i.ToString(), UEGlobal.GetString(string.Format("VIP_{0}_NEW", i)));
			}
		}
		return result;
	}

	public static string GetMountName(uint id)
	{
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		for (int i = 0; i < lstMount.Count; i++)
		{
			if (id == lstMount[i].tid)
			{
				return lstMount[i].name;
			}
		}
		return string.Empty;
	}

	public static string GetWingName(uint id)
	{
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int i = 0; i < lstWing.Count; i++)
		{
			if (id == lstWing[i].tid)
			{
				return lstWing[i].name;
			}
		}
		return string.Empty;
	}

	public static string GetEquipDefaultIcon(uint equipMask)
	{
		string result = string.Empty;
		for (EQUIPMENT_SLOT eQUIPMENT_SLOT = EQUIPMENT_SLOT.WEAPON; eQUIPMENT_SLOT < EQUIPMENT_SLOT.COUNT; eQUIPMENT_SLOT++)
		{
			if ((equipMask & (1 << (int)eQUIPMENT_SLOT)) != 0)
			{
				result = EQUIP_DEFAULT[(int)eQUIPMENT_SLOT];
				break;
			}
		}
		return result;
	}
}
