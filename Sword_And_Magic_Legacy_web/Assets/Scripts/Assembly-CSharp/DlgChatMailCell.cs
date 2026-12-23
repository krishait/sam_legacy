using System;
using UnityEngine;

public class DlgChatMailCell : DlgScrollCell
{
	[Serializable]
	public class MailTypeFlag
	{
		public UEMailMan.MAIL_SENDER_TYPE SenderType;

		public GameObject Flag;
	}

	public UILabel MailTitle;

	public UILabel OutofDataTime;

	public GameObject AttachmentFlg;

	public GameObject ReadContainer;

	public GameObject UnreadContainer;

	public MailTypeFlag[] ReadTypeFlags;

	public MailTypeFlag[] UnreadTypeFlags;

	public UEMailMan.MailInfo MailInfo;

	public void Init(UEMailMan.MailInfo mailInfo)
	{
		MailInfo = mailInfo;
		if (mailInfo != null && mailInfo.header != null)
		{
			MailTitle.text = mailInfo.GetTitle();
			OutofDataTime.text = UEMailMan.GetMailLeftTimeString(mailInfo.header);
			if (AttachmentFlg != null)
			{
				AttachmentFlg.SetActive(mailInfo.HasAttach());
			}
			bool flag = mailInfo.IsUnread();
			if (ReadContainer != null)
			{
				ReadContainer.SetActive(!flag);
			}
			if (UnreadContainer != null)
			{
				UnreadContainer.SetActive(flag);
			}
			if (flag)
			{
				ShowMailType(UnreadTypeFlags);
			}
			else
			{
				ShowMailType(ReadTypeFlags);
			}
		}
	}

	private void ShowMailType(MailTypeFlag[] flags)
	{
		if (flags == null || MailInfo == null || MailInfo.header == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < flags.Length; i++)
		{
			if (flags[i] != null && flags[i].Flag != null)
			{
				flags[i].Flag.SetActive(false);
				if ((UEMailMan.MAIL_SENDER_TYPE)MailInfo.header.sender_type == flags[i].SenderType)
				{
					num = i;
				}
			}
		}
		if (num != -1)
		{
			flags[num].Flag.SetActive(true);
		}
	}
}
