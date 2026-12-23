using System.Collections.Generic;

public class UEMessageCenterMan
{
	public enum InviteType
	{
		None = 0,
		FriendInvite = 1,
		TeamInvite = 2,
		TeamInviteSuggest = 3,
		TeamApply = 4,
		LeagueInvite = 5,
		DuelInvite = 6,
		MultiInvite = 7,
		MultiReQuest = 8
	}

	public class InviteInfo
	{
		public long Roleid;

		public int Profession;

		public string Name;

		public int Level;

		public string Desc;

		public InviteType InvType;

		public int time;

		public object obj;
	}

	public struct UEMessageProperty
	{
		public int sid;

		public string Str;

		public MessageType Type;

		public MessageDelegate CallBack;

		public object obj;

		public void clear()
		{
			sid = -1;
			Str = string.Empty;
			Type = MessageType.None;
			CallBack = null;
			obj = null;
		}

		public bool isNull()
		{
			return sid == -1;
		}
	}

	public enum MessageType
	{
		None = -1,
		Invite = 0,
		LevelUp = 1,
		Task = 2,
		Mail = 3,
		TeamMatch = 4
	}

	public delegate void MessageDelegate(bool b, object obj);

	public List<UEMessageProperty> InvitePropertyList = new List<UEMessageProperty>();

	public List<UEMessageProperty> PropertyList = new List<UEMessageProperty>();

	private static int mPropertyID;

	public void AddMessage(string str, MessageType type, MessageDelegate callBack = null, object obj = null)
	{
		UEMessageProperty uEMessageProperty = new UEMessageProperty
		{
			sid = mPropertyID++,
			Str = str,
			Type = type,
			CallBack = callBack,
			obj = obj
		};
		bool flag = false;
		if (type == MessageType.Invite)
		{
			InviteInfo inviteInfo = obj as InviteInfo;
			if (inviteInfo != null && UEGlobal.IsInBlackList(inviteInfo.Roleid))
			{
				return;
			}
			InvitePropertyList.Add(uEMessageProperty);
			if (ContainType(MessageType.Invite))
			{
				return;
			}
			if (InvitePropertyList.Count > 2)
			{
				DlgInviteMessage dialog = UEGlobal.GetUIMan().GetDialog<DlgInviteMessage>();
				if (dialog != null)
				{
					dialog.AddMessage(uEMessageProperty);
				}
				else
				{
					AddMessageBall(uEMessageProperty);
				}
			}
			else
			{
				DlgInviteMessage dlgInviteMessage = UEGlobal.GetUIMan().OpenDialog<DlgInviteMessage>();
				if (dlgInviteMessage != null)
				{
					dlgInviteMessage.AddMessage(uEMessageProperty);
				}
			}
		}
		else
		{
			AddMessageBall(uEMessageProperty);
		}
	}

	public void AddMessageBall(UEMessageProperty property)
	{
		if (!ContainType(property.Type))
		{
			PropertyList.Add(property);
			DlgMessageCenter dlgMessageCenter = UEGlobal.GetUIMan().OpenDialog<DlgMessageCenter>();
			if (dlgMessageCenter != null)
			{
				dlgMessageCenter.AddMessage(property);
			}
		}
	}

	public bool ContainType(MessageType msgType)
	{
		for (int i = 0; i < PropertyList.Count; i++)
		{
			if (msgType == PropertyList[i].Type)
			{
				return true;
			}
		}
		return false;
	}

	private void RemoveProperty(UEMessageProperty property)
	{
		if (property.Type == MessageType.Invite)
		{
			for (int i = 0; i < InvitePropertyList.Count; i++)
			{
				if (InvitePropertyList[i].sid == property.sid)
				{
					InvitePropertyList.RemoveAt(i);
					break;
				}
			}
			if (InvitePropertyList.Count != 0)
			{
				return;
			}
			for (int j = 0; j < PropertyList.Count; j++)
			{
				if (PropertyList[j].Type == MessageType.Invite)
				{
					PropertyList.RemoveAt(j);
					break;
				}
			}
			return;
		}
		for (int k = 0; k < PropertyList.Count; k++)
		{
			if (PropertyList[k].sid == property.sid)
			{
				PropertyList.RemoveAt(k);
				break;
			}
		}
	}

	public bool HaveInviteProperty(int sid)
	{
		for (int i = 0; i < InvitePropertyList.Count; i++)
		{
			if (InvitePropertyList[i].sid == sid)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearPropertyByType(MessageType type)
	{
		if (type == MessageType.Invite)
		{
			InvitePropertyList.Clear();
		}
		for (int i = 0; i < PropertyList.Count; i++)
		{
			if (PropertyList[i].Type == type)
			{
				PropertyList.RemoveAt(i);
				break;
			}
		}
		DlgMessageCenter dialog = UEGlobal.GetUIMan().GetDialog<DlgMessageCenter>();
		if (dialog != null)
		{
			dialog.UpdataMessage();
		}
	}

	public void ClickProperty(UEMessageProperty property, bool isAgree = true)
	{
		if (property.CallBack != null)
		{
			property.CallBack(isAgree, property.obj);
		}
		RemoveProperty(property);
	}

	public bool HaveRepeatInvite(string str, long inviterId)
	{
		bool result = false;
		for (int i = 0; i < InvitePropertyList.Count; i++)
		{
			if (InvitePropertyList[i].Str == str)
			{
				InviteInfo inviteInfo = InvitePropertyList[i].obj as InviteInfo;
				if (inviteInfo != null && inviterId == inviteInfo.Roleid)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public void Tick(uint detailTime)
	{
		if (InvitePropertyList.Count == 0)
		{
			return;
		}
		int time = UETimeUtil.GetTime();
		for (int i = 0; i < InvitePropertyList.Count; i++)
		{
			InviteInfo inviteInfo = InvitePropertyList[i].obj as InviteInfo;
			if (inviteInfo != null)
			{
				int num = time - inviteInfo.time;
				if (num > 30)
				{
					RemoveProperty(InvitePropertyList[i]);
				}
			}
		}
		if (InvitePropertyList.Count == 0)
		{
			UEGlobal.GetUIMan().CloseDialog<DlgMessageCenterList>();
			DlgMessageCenter dialog = UEGlobal.GetUIMan().GetDialog<DlgMessageCenter>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.UpdataMessage();
			}
		}
		else
		{
			DlgMessageCenterList dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMessageCenterList>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.UpdataInfo();
			}
		}
	}
}
