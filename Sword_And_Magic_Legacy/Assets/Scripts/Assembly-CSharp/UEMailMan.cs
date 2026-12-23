using System;
using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;

public class UEMailMan
{
	public enum MAIL_SENDER_TYPE
	{
		PLAYER = 0,
		AUCTION = 1,
		GM = 2,
		SYS = 3,
		COUNT = 4
	}

	public struct AUCTION_MAIL_TITLE
	{
		public uint auctionId;

		public uint soldItemId;

		public uint count;

		public long time;

		public uint price;

		public Octets data;
	}

	public class MailInfo
	{
		public bool isGetDetail;

		public MailHeader header;

		public Mail detail;

		public string GetSenderName()
		{
			string result = null;
			if (header != null)
			{
				if (header.sender_type == 2 || header.sender_type == 0)
				{
					result = UEDataUtil.UnmarshalString(header.sender_name);
				}
				else if (header.sender_type == 3 || header.sender_type == 1)
				{
					if (IsMarryInvitation())
					{
						result = UEDataUtil.UnmarshalString(header.sender_name);
					}
					else
					{
						DATA_TYPE dt;
						SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData((uint)header.sender, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
						if (sYSTEM_MAIL_CONFIG != null)
						{
							result = UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG.sender_text_id);
						}
					}
				}
			}
			return result;
		}

		public ushort GetID()
		{
			if (header != null)
			{
				return header.id;
			}
			return 0;
		}

		public string GetTitle()
		{
			string result = null;
			if (header != null)
			{
				if (header.sender_type == 2 || header.sender_type == 0)
				{
					result = UEDataUtil.UnmarshalString(header.title);
				}
				else if (header.sender_type == 3 || header.sender_type == 1)
				{
					if (IsMarryInvitation())
					{
						result = UEGlobal.GetString("MARRY_INVITE_MAIL_TITLE");
					}
					else
					{
						DATA_TYPE dt;
						SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData((uint)header.sender, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
						if (sYSTEM_MAIL_CONFIG != null)
						{
							result = UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG.title_text_id);
						}
					}
				}
			}
			return result;
		}

		public string GetContext()
		{
			string text = null;
			if (header != null)
			{
				if (header.sender_type == 2 || header.sender_type == 0)
				{
					text = UEDataUtil.UnmarshalString(detail.context);
				}
				else if (header.sender_type == 3)
				{
					if (IsMarryInvitation())
					{
						text = UEDataUtil.UnmarshalString(detail.context);
					}
					else if (header.title.size() == 0)
					{
						DATA_TYPE dt;
						SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData((uint)header.sender, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
						if (sYSTEM_MAIL_CONFIG != null)
						{
							text = UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG.content);
							text = UIUtility.ParseText(text);
						}
					}
					else
					{
						try
						{
							string text2 = UEDataUtil.UnmarshalString(detail.header.title);
							string[] array = text2.Split(',');
							if (array != null && array.Length > 0)
							{
								DATA_TYPE dt2;
								SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)detail.header.sender, ID_SPACE.ID_SPACE_CONFIG, out dt2) as SYSTEM_MAIL_CONFIG;
								string empty = string.Empty;
								if (sYSTEM_MAIL_CONFIG2 != null)
								{
									empty = UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG2.content);
									object[] array2 = new object[array.Length];
									try
									{
										for (int i = 0; i < array2.Length; i++)
										{
											array2[i] = array[i];
										}
										text = string.Format(empty, array2);
										text = UIUtility.ParseText(text);
									}
									catch (Exception ex)
									{
										UELogMan.LogError(ex.ToString() + "\ntempContext == " + text2 + ",args:" + CommonUtility.ConvertListToString(array2));
									}
								}
								else
								{
									UELogMan.LogError("tempContext == " + text2);
								}
							}
							else
							{
								UELogMan.LogError("tempContext == " + text2);
							}
						}
						catch (Exception ex2)
						{
							UELogMan.LogError(ex2.ToString() + "\n");
						}
					}
				}
				else if (header.sender_type == 1)
				{
					DATA_TYPE dt3;
					SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG3 = UEGlobal.GetDataMan().GetData((uint)header.sender, ID_SPACE.ID_SPACE_CONFIG, out dt3) as SYSTEM_MAIL_CONFIG;
					if (sYSTEM_MAIL_CONFIG3 != null)
					{
						AUCTION_MAIL_TITLE aUCTION_MAIL_TITLE = UnMarshAuctionTitle(header.title);
						string text3 = UETimeUtil.MakeTime((int)aUCTION_MAIL_TITLE.time, DateTimeKind.Local).ToString("yyyy/MM/dd HH:mm:ss");
						string text4 = string.Empty;
						DATA_TYPE dt4;
						DATA_ESSENCE dATA_ESSENCE = UEGlobal.GetGame().DataMan.GetData(aUCTION_MAIL_TITLE.soldItemId, ID_SPACE.ID_SPACE_ESSENCE, out dt4) as DATA_ESSENCE;
						if (dATA_ESSENCE != null)
						{
							text4 = dATA_ESSENCE.name;
						}
						text = string.Format(UEGlobal.GetDataMan().GetTextByID(sYSTEM_MAIL_CONFIG3.content), text4, aUCTION_MAIL_TITLE.count, text3, aUCTION_MAIL_TITLE.price * aUCTION_MAIL_TITLE.count);
					}
				}
			}
			return text;
		}

		public bool IsUnread()
		{
			return (header.attribute & MAIL_ATTRIBUTE.UNREAD) > 0;
		}

		public bool HasAttach()
		{
			if ((header.attribute & MAIL_ATTRIBUTE.ATTACH_MONEY) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_CASH) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_EXP) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_BIND_CASH) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_OBJ) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_REPUTATION) > 0)
			{
				return true;
			}
			return false;
		}

		public void ClearAttachState()
		{
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_MONEY);
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_CASH);
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_EXP);
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_OBJ);
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_BIND_CASH);
			header.attribute &= (byte)(~MAIL_ATTRIBUTE.ATTACH_REPUTATION);
		}

		public bool IsMarryInvitation()
		{
			if (header != null && header.sender == 8358)
			{
				return true;
			}
			return false;
		}
	}

	protected bool mIsInitList;

	protected bool mIsNewList;

	protected int mRemainTime;

	protected List<MailInfo> mMailList;

	protected int mNewMailNum;

	protected string mUnreadMsg = string.Empty;

	public UEMailMan()
	{
		mMailList = new List<MailInfo>();
		mIsInitList = false;
	}

	public List<MailInfo> GetMailList()
	{
		return mMailList;
	}

	public void SortMail()
	{
		mMailList.Sort(MailCompare);
	}

	private int MailCompare(MailInfo a, MailInfo b)
	{
		if (a == null && b == null)
		{
			return 0;
		}
		if (a == null)
		{
			return 1;
		}
		if (b == null)
		{
			return -1;
		}
		if (a.IsUnread() && !b.IsUnread())
		{
			return -1;
		}
		if (!a.IsUnread() && b.IsUnread())
		{
			return 1;
		}
		if (a.HasAttach() && !b.HasAttach())
		{
			return -1;
		}
		if (!a.HasAttach() && b.HasAttach())
		{
			return 1;
		}
		return (a.header.send_time <= b.header.send_time) ? 1 : (-1);
	}

	public static int GetMailLeftTime(MailHeader header)
	{
		if ((header.attribute & MAIL_ATTRIBUTE.UNREAD) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_MONEY) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_CASH) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_EXP) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_BIND_CASH) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_OBJ) > 0 || (header.attribute & MAIL_ATTRIBUTE.ATTACH_REPUTATION) > 0)
		{
			return 2592000 - (UEGlobal.GetGame().GetServGMTTime() - header.send_time);
		}
		return 259200 - (UEGlobal.GetGame().GetServGMTTime() - (int)header.receiver);
	}

	public static string GetMailLeftTimeString(MailHeader header)
	{
		int num = 2592000;
		int num2 = num + 86400;
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		int num3 = servGMTTime - (int)header.receiver;
		int mailLeftTime = GetMailLeftTime(header);
		if (num - num3 <= 0 && num2 - num3 > 0)
		{
			return UIUtility.TimeToString2(mailLeftTime);
		}
		if (num2 - num3 <= 0)
		{
			return UEGlobal.GetString("MAIL_ATTACH_EXPIRE");
		}
		return UIUtility.TimeToString2(mailLeftTime);
	}

	public void RequestMailList()
	{
		UEC2SCmd.GetMailList();
	}

	public void RequestMailDetail(ushort mailID)
	{
		UEC2SCmd.GetMail(mailID);
	}

	public void RequestMailAttach(ushort mailID)
	{
		UEC2SCmd.GetMailAttach(mailID);
	}

	public void RequestDeleteMail(ushort mailID)
	{
		UEC2SCmd.DeleteMail(mailID);
	}

	public void RequestAllMailAttach()
	{
		UEC2SCmd.GetAllMailAttach();
	}

	public void PlayerSendMail(long receiverID, string receiverName, string context, IVTR_TYPE packType, int slot, int itemCount)
	{
		UEC2SCmd.PlayerSendMail(receiverID, receiverName, context, packType, slot, itemCount);
	}

	public void SetRemainTime(int remainTime)
	{
		mRemainTime = remainTime + UEGlobal.GetGame().GetServGMTTime() + 10;
	}

	public bool IsNewMailList()
	{
		return mIsNewList;
	}

	public void SetNewMailList(bool bNew)
	{
		mIsNewList = bNew;
	}

	public int GetNewMailNum()
	{
		CheckNewMailNum();
		return mNewMailNum;
	}

	public void SetNewMailNum(int num)
	{
		mNewMailNum = num;
	}

	public string GetNewMailMsg()
	{
		return mUnreadMsg;
	}

	public void SetNewMailMsg(string msg)
	{
		mUnreadMsg = msg;
	}

	public void CheckNewMailNum()
	{
		mNewMailNum = 0;
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i].IsUnread())
			{
				mNewMailNum++;
			}
		}
	}

	public MailInfo GetMailInfo(ushort id)
	{
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i].header.id == id)
			{
				return mMailList[i];
			}
		}
		return null;
	}

	public void AddMailList(RpcDataVector<MailHeader> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			MailHeader mailHeader = list[i] as MailHeader;
			MailInfo mailInfo = GetMailInfo(mailHeader.id);
			if (mailInfo != null)
			{
				mailInfo.header = mailHeader;
				mailInfo.isGetDetail = false;
				continue;
			}
			MailInfo mailInfo2 = new MailInfo();
			mailInfo2.isGetDetail = false;
			mailInfo2.header = mailHeader;
			mMailList.Add(mailInfo2);
		}
		mIsInitList = true;
		mIsNewList = false;
		CheckNewMailNum();
		DlgChatMail dialog = UEGlobal.GetUIMan().GetDialog<DlgChatMail>();
		if (dialog != null)
		{
			dialog.UpdateView();
		}
		DlgChatFriend dialog2 = UEGlobal.GetUIMan().GetDialog<DlgChatFriend>();
		if (dialog2 != null)
		{
			dialog2.UpdateView();
		}
	}

	public bool ContainsAttachUngetedMail()
	{
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i] != null && mMailList[i].HasAttach())
			{
				return true;
			}
		}
		return false;
	}

	public int GetAttachUngetedMailNum()
	{
		int num = 0;
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i] != null && mMailList[i].HasAttach())
			{
				num++;
			}
		}
		return num;
	}

	public void AddMailDetail(Mail mail)
	{
		if ((mail.header.attribute & MAIL_ATTRIBUTE.UNREAD) > 0 && mNewMailNum > 0)
		{
			mNewMailNum--;
		}
		mail.header.attribute &= (byte)(~MAIL_ATTRIBUTE.UNREAD);
		MailInfo mailInfo = GetMailInfo(mail.header.id);
		if (mailInfo != null)
		{
			mailInfo.isGetDetail = true;
			mailInfo.detail = mail;
			mailInfo.header = mail.header;
		}
		else
		{
			mailInfo = new MailInfo();
			mailInfo.isGetDetail = true;
			mailInfo.header = mail.header;
			mailInfo.detail = mail;
			mMailList.Add(mailInfo);
		}
		CheckNewMailNum();
		DlgSystemMail dialog = UEGlobal.GetUIMan().GetDialog<DlgSystemMail>();
		if (dialog != null)
		{
			dialog.UpdateView(mailInfo);
		}
	}

	public void ClearMailAttach(ushort mailID)
	{
		MailInfo mailInfo = GetMailInfo(mailID);
		if (mailInfo != null)
		{
			mailInfo.ClearAttachState();
		}
	}

	public void DeleteMail(ushort id)
	{
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i] != null && mMailList[i].GetID() == id)
			{
				mMailList.Remove(mMailList[i]);
				return;
			}
		}
		CheckNewMailNum();
	}

	public bool GetMailAttachment(int mail_id)
	{
		return false;
	}

	public string EncodeString(string pattern, string svalue)
	{
		return null;
	}

	public string DecodeString(string pattern, string content)
	{
		return null;
	}

	public MailInfo GetNearMail(ushort id, bool isNext)
	{
		MailInfo mailInfo = null;
		int num = GetMailIndex(id);
		if (num == -1)
		{
			return null;
		}
		do
		{
			num = ((!isNext) ? (num - 1) : (num + 1));
			if (num < 0 || num >= mMailList.Count)
			{
				break;
			}
			mailInfo = GetMailInfo(mMailList[num].header.id);
		}
		while (mailInfo == null);
		return mailInfo;
	}

	public int GetMailIndex(ushort id)
	{
		for (int i = 0; i < mMailList.Count; i++)
		{
			if (mMailList[i].header.id == id)
			{
				return i;
			}
		}
		return -1;
	}

	public static AUCTION_MAIL_TITLE UnMarshAuctionTitle(Octets data)
	{
		AUCTION_MAIL_TITLE result = default(AUCTION_MAIL_TITLE);
		OctetsStream octetsStream = new OctetsStream(data);
		result.auctionId = octetsStream.unmarshal_uint();
		result.soldItemId = octetsStream.unmarshal_uint();
		result.count = octetsStream.unmarshal_uint();
		result.time = octetsStream.unmarshal_long();
		result.price = octetsStream.unmarshal_uint();
		result.data = octetsStream.unmarshal_Octets();
		return result;
	}

	public static List<UECommonAward> GetSystemMailAward(uint mailId)
	{
		List<UECommonAward> list = new List<UECommonAward>();
		DATA_TYPE dt;
		SYSTEM_MAIL_CONFIG sYSTEM_MAIL_CONFIG = UEGlobal.GetDataMan().GetData(mailId, ID_SPACE.ID_SPACE_CONFIG, out dt) as SYSTEM_MAIL_CONFIG;
		if (sYSTEM_MAIL_CONFIG != null)
		{
			for (int i = 0; i < sYSTEM_MAIL_CONFIG.items.Length; i++)
			{
				if (sYSTEM_MAIL_CONFIG.items[i].item_id != 0)
				{
					UECommonAward uECommonAward = new UECommonAward();
					uECommonAward.AwardType = AwardType.Item;
					uECommonAward.AwardId = (int)sYSTEM_MAIL_CONFIG.items[i].item_id;
					uECommonAward.AwardNum = sYSTEM_MAIL_CONFIG.items[i].item_count;
					list.Add(uECommonAward);
				}
			}
			if (sYSTEM_MAIL_CONFIG.base_exp > 0)
			{
				UECommonAward uECommonAward2 = new UECommonAward();
				uECommonAward2.AwardType = AwardType.Exp;
				int awardNum = 0;
				int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
				TASK_FIX_CONFIG tASK_FIX_CONFIG = UEGlobal.GetDataMan().GetData((uint)sYSTEM_MAIL_CONFIG.exp_ratio_cfg_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as TASK_FIX_CONFIG;
				if (tASK_FIX_CONFIG != null && hostPlayerLevel - 1 < tASK_FIX_CONFIG.task_factor.Length)
				{
					awardNum = (int)((float)sYSTEM_MAIL_CONFIG.base_exp * tASK_FIX_CONFIG.task_factor[hostPlayerLevel - 1]);
				}
				uECommonAward2.AwardNum = awardNum;
				list.Add(uECommonAward2);
			}
			if (sYSTEM_MAIL_CONFIG.money > 0)
			{
				UECommonAward uECommonAward3 = new UECommonAward();
				uECommonAward3.AwardType = AwardType.Money;
				uECommonAward3.AwardNum = sYSTEM_MAIL_CONFIG.money;
				list.Add(uECommonAward3);
			}
			if (sYSTEM_MAIL_CONFIG.bind_cash > 0)
			{
				UECommonAward uECommonAward4 = new UECommonAward();
				uECommonAward4.AwardType = AwardType.BindCash;
				uECommonAward4.AwardNum = sYSTEM_MAIL_CONFIG.bind_cash;
				list.Add(uECommonAward4);
			}
		}
		return list;
	}
}
