using System.Collections.Generic;
using UnityEngine;

public class DlgChatMail : DlgPanel
{
	public DlgScrollView ChatMailView;

	public DlgButton GetAllAttackBtn;

	public DlgButton SendMailBtn;

	public GameObject NoMailObj;

	private List<UEMailMan.MailInfo> mMails;

	private bool mIsWaitingToAutoDelete;

	private string mOriginalBtnText;

	public override void OnInit()
	{
		base.OnInit();
		ChatMailView.Init(0, null);
		if (GetAllAttackBtn != null)
		{
			GetAllAttackBtn.SetOnClickCallback(GetAllAttackBtnOnClick);
		}
		if (NoMailObj != null)
		{
			NoMailObj.SetActive(false);
		}
		if (SendMailBtn != null)
		{
			SendMailBtn.SetOnClickCallback(SendMailBtnOnClick);
		}
		if (ChatMailView != null)
		{
			ChatMailView.Init(0, OnCreateCell, OnSelectCell);
			ChatMailView.UpdateView();
		}
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().RequestMailList();
		}
	}

	private void SendMailBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMailEdit>();
	}

	private void GetAllAttackBtnOnClick()
	{
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan == null)
		{
			return;
		}
		if (mailMan.ContainsAttachUngetedMail())
		{
			if (UEGlobal.GetHostPackSet() != null && UEGlobal.GetHostPackSet().CheckPackRoom(1, 1, 1, true))
			{
				mailMan.RequestAllMailAttach();
			}
		}
		else
		{
			if (!HasDeletableMails())
			{
				return;
			}
			foreach (UEMailMan.MailInfo mMail in mMails)
			{
				if (!mMail.IsUnread() && !mMail.HasAttach())
				{
					mailMan.RequestDeleteMail(mMail.header.id);
				}
			}
		}
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		UEGlobal.GetUIMan().OpenDialog<DlgChatFriend>();
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateView();
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.ClearPropertyByType(UEMessageCenterMan.MessageType.Mail);
		}
	}

	public void UpdateView()
	{
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan == null)
		{
			return;
		}
		mailMan.SortMail();
		mMails = mailMan.GetMailList();
		if (mMails != null)
		{
			ChatMailView.Init(mMails.Count, OnCreateCell, OnSelectCell);
			ChatMailView.UpdateView();
		}
		if (GetAllAttackBtn != null)
		{
			UILabel componentInChildren = GetAllAttackBtn.GetComponentInChildren<UILabel>();
			if (componentInChildren != null && string.IsNullOrEmpty(mOriginalBtnText))
			{
				mOriginalBtnText = componentInChildren.text;
			}
			bool num = mailMan.ContainsAttachUngetedMail();
			bool flag = HasDeletableMails();
			if (num)
			{
				GetAllAttackBtn.SetEnable(true);
				if (componentInChildren != null)
				{
					componentInChildren.text = mOriginalBtnText;
				}
			}
			else if (flag)
			{
				GetAllAttackBtn.SetEnable(true);
				if (componentInChildren != null)
				{
					componentInChildren.text = GetBtnText("MAIL_CLEAR_READ_BTN", "Clear mail");
				}
			}
			else
			{
				GetAllAttackBtn.SetEnable(false);
				if (componentInChildren != null)
				{
					componentInChildren.text = GetBtnText("MAIL_NOTHING_TO_CLEAR_BTN", "Empty");
				}
			}
		}
		if (NoMailObj != null)
		{
			NoMailObj.SetActive(mMails == null || mMails.Count <= 0);
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatMailCell dlgChatMailCell = cell as DlgChatMailCell;
		if (dlgChatMailCell != null)
		{
			dlgChatMailCell.Init(mMails[index]);
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgChatMailCell dlgChatMailCell = cell as DlgChatMailCell;
		if (dlgChatMailCell != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgSystemMail>();
			if (UEGlobal.GetMailMan() != null)
			{
				UEGlobal.GetMailMan().RequestMailDetail(dlgChatMailCell.MailInfo.header.id);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMails = null;
	}

	private void DeleteAllReadAndEmptyMail()
	{
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan == null || mMails == null)
		{
			return;
		}
		foreach (UEMailMan.MailInfo mMail in mMails)
		{
			if (!mMail.IsUnread() && !mMail.HasAttach())
			{
				mailMan.RequestDeleteMail(mMail.header.id);
			}
		}
	}

	// Text from global_text; falls back to English if the key is missing in the current language.
	private static string GetBtnText(string key, string fallback)
	{
		string text = UEGlobal.GetString(key);
		if (string.IsNullOrEmpty(text) || text == key)
		{
			return fallback;
		}
		return text;
	}

	private bool HasDeletableMails()
	{
		if (mMails == null)
		{
			return false;
		}
		return mMails.Exists((UEMailMan.MailInfo m) => !m.IsUnread() && !m.HasAttach());
	}
}
