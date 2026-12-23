using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;
using UnityEngine;

public class DlgSystemMail : DlgPanel
{
	private enum ResType
	{
		Money = 0,
		Exp = 1,
		BindCash = 2,
		Cash = 3,
		Reputation = 4
	}

	public UILabel TitleLabel;

	public DlgScrollTextView ContentLabel;

	public UILabel SenderLabel;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public DlgButton GetAttachBtn;

	public DlgButton DeleteBtn;

	public DlgButton ReplyBtn;

	public DlgButton BlackBtn;

	public DlgContainer AttachRoot;

	public DlgGridView ResGridView;

	public DlgGridView ItemGridView;

	public GameObject[] SendMarkObjs;

	public GameObject[] TitleMarkObjs;

	public GameObject MarryInfoRoot;

	public GameObject NormalInfoRoot;

	public GameObject MarryBgRoot;

	public GameObject MarryBgLow;

	public GameObject MarryBgHight;

	public GameObject NormalBgRoot;

	public DlgButton MarryBtn;

	private UEMailMan.MailInfo mMailInfo;

	private Dictionary<ResType, long> mResList = new Dictionary<ResType, long>();

	public override void OnInit()
	{
		base.OnInit();
		GetAttachBtn.SetOnClickCallback(GetAttachBtnOnClick);
		DeleteBtn.SetOnClickCallback(DeleteBtnOnClick);
		PreBtn.SetOnClickCallback(PreviousBtnOnClick);
		NextBtn.SetOnClickCallback(NextBtnOnClick);
		if (MarryBtn != null)
		{
			MarryBtn.SetOnClickCallback(OnMarryClick);
		}
		if (ReplyBtn != null)
		{
			ReplyBtn.SetOnClickCallback(ReplyBtnOnClick);
		}
		if (BlackBtn != null)
		{
			BlackBtn.SetOnClickCallback(BlackBtnOnClick);
		}
		UpdateView(null);
	}

	private void GetAttachBtnOnClick()
	{
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().RequestMailAttach(mMailInfo.header.id);
		}
	}

	private void DeleteBtnOnClick()
	{
		Close();
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().RequestDeleteMail(mMailInfo.header.id);
		}
	}

	public void UpdateView(UEMailMan.MailInfo mailInfo)
	{
		mMailInfo = mailInfo;
		if (mMailInfo == null)
		{
			TitleLabel.text = string.Empty;
			if (SenderLabel != null)
			{
				SenderLabel.text = string.Empty;
			}
			ResGridView.Init(0, OnCreateResCell);
			ResGridView.UpdateView();
			ItemGridView.Init(0, OnCreateItemCell, OnSelectItemCell);
			ItemGridView.UpdateView();
			if (GetAttachBtn != null)
			{
				GetAttachBtn.Show(false);
			}
			if (DeleteBtn != null)
			{
				DeleteBtn.Show(false);
			}
			if (ReplyBtn != null)
			{
				ReplyBtn.Show(false);
			}
			ShowSenderMark(-1);
			return;
		}
		TitleLabel.text = mailInfo.GetTitle();
		if (ContentLabel != null)
		{
			ContentLabel.SetText(mailInfo.GetContext());
		}
		if (SenderLabel != null)
		{
			SenderLabel.text = mailInfo.GetSenderName();
		}
		mResList.Clear();
		if (mailInfo.detail.attach_money > 0)
		{
			mResList.Add(ResType.Money, mailInfo.detail.attach_money);
		}
		if (mailInfo.detail.attach_exp > 0)
		{
			if ((mailInfo.header.attribute & MAIL_ATTRIBUTE.ATTACH_REPUTATION) > 0)
			{
				mResList.Add(ResType.Reputation, mailInfo.detail.attach_exp);
			}
			else if ((mailInfo.header.attribute & MAIL_ATTRIBUTE.ATTACH_EXP) > 0)
			{
				mResList.Add(ResType.Exp, mailInfo.detail.attach_exp);
			}
		}
		if (mailInfo.detail.attach_bind_cash > 0)
		{
			mResList.Add(ResType.BindCash, mailInfo.detail.attach_bind_cash);
		}
		if (mailInfo.detail.attach_cash > 0)
		{
			mResList.Add(ResType.Cash, mailInfo.detail.attach_cash);
		}
		ResGridView.Init(mResList.Count, OnCreateResCell);
		ResGridView.UpdateView();
		ItemGridView.Init(mailInfo.detail.attach_objs.Count, OnCreateItemCell, OnSelectItemCell);
		ItemGridView.UpdateView();
		if (GetAttachBtn != null)
		{
			GetAttachBtn.Show(mailInfo.HasAttach());
		}
		if (DeleteBtn != null)
		{
			DeleteBtn.Show(!mailInfo.HasAttach());
		}
		if (ReplyBtn != null)
		{
			ReplyBtn.Show(mailInfo.header.sender_type == 0);
		}
		ShowSenderMark(mailInfo.header.sender_type);
	}

	private void ShowSenderMark(int senderType)
	{
		bool flag = mMailInfo != null && mMailInfo.IsMarryInvitation();
		if (MarryInfoRoot != null)
		{
			MarryInfoRoot.SetActive(flag);
		}
		if (NormalInfoRoot != null)
		{
			NormalInfoRoot.SetActive(!flag);
		}
		if (MarryBgRoot != null)
		{
			MarryBgRoot.SetActive(flag);
		}
		if (NormalBgRoot != null)
		{
			NormalBgRoot.SetActive(!flag);
		}
		if (flag && mMailInfo != null && mMailInfo.header != null)
		{
			string s = UEDataUtil.UnmarshalString(mMailInfo.header.title);
			int result = 0;
			int.TryParse(s, out result);
			if (MarryBgLow != null)
			{
				MarryBgLow.SetActive(result == 0);
			}
			if (MarryBgHight != null)
			{
				MarryBgHight.SetActive(result == 1);
			}
		}
		if (SendMarkObjs != null)
		{
			for (int i = 0; i < SendMarkObjs.Length; i++)
			{
				if (SendMarkObjs[i] != null)
				{
					SendMarkObjs[i].SetActive(false);
				}
				int num = senderType;
				if (flag)
				{
					num = 4;
				}
				if (num >= 0 && num < SendMarkObjs.Length && SendMarkObjs[num] != null)
				{
					SendMarkObjs[num].SetActive(true);
				}
			}
		}
		if (TitleMarkObjs == null)
		{
			return;
		}
		for (int j = 0; j < TitleMarkObjs.Length; j++)
		{
			if (TitleMarkObjs[j] != null)
			{
				TitleMarkObjs[j].SetActive(false);
			}
			int num2 = senderType;
			if (flag)
			{
				num2 = 4;
			}
			if (num2 >= 0 && num2 < TitleMarkObjs.Length && TitleMarkObjs[num2] != null)
			{
				TitleMarkObjs[num2].SetActive(true);
			}
		}
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		RoleItem roleItem = mMailInfo.detail.attach_objs[index] as RoleItem;
		UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)roleItem.id, (uint)roleItem.expire_date, roleItem.total_count, roleItem.data.buffer);
		if (roleItem != null && uEIvtrItem != null)
		{
			if ((roleItem.proctype & 0x10) != 0)
			{
				uEIvtrItem.SetBind(true);
			}
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (component != null)
			{
				component.SetItem(uEIvtrItem);
			}
		}
	}

	private void OnSelectItemCell(DlgGridCell cell, int index)
	{
		RoleItem roleItem = mMailInfo.detail.attach_objs[index] as RoleItem;
		UEIvtrItem ivtrItem = UEIvtrItem.CreateItem((uint)roleItem.id, (uint)roleItem.expire_date, roleItem.total_count, roleItem.data.buffer);
		UIUtility.ShowIvtrItemHover(ivtrItem);
	}

	private void OnCreateResCell(DlgGridCell cell, int index)
	{
		List<ResType> list = new List<ResType>(mResList.Keys);
		ResType resType = list[index];
		long value;
		mResList.TryGetValue(resType, out value);
		string spriteName = string.Empty;
		switch (resType)
		{
		case ResType.Money:
			spriteName = "common_ico_gold";
			break;
		case ResType.Exp:
			spriteName = "common_RewardEXP_ico";
			break;
		case ResType.BindCash:
			spriteName = "common_ico_diamond_blue";
			break;
		case ResType.Cash:
			spriteName = "common_ico_diamond_gold";
			break;
		case ResType.Reputation:
			switch ((int)(value >> 32))
			{
			case 58:
				spriteName = UIShareRes.icon_reputation;
				break;
			case 60:
				spriteName = UIShareRes.icon_reputation;
				break;
			case 61:
				spriteName = UIShareRes.icon_reputation;
				break;
			case 62:
				spriteName = UIShareRes.icon_reputation;
				break;
			}
			break;
		}
		UILabel cellComponent = cell.GetCellComponent<UILabel>(1);
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(0);
		if (cellComponent != null)
		{
			if (resType == ResType.Reputation)
			{
				cellComponent.text = (value & 0xFFFF).ToString();
			}
			else
			{
				cellComponent.text = value.ToString();
			}
		}
		if (cellComponent2 != null)
		{
			UEUITools.SetSpriteName(cellComponent2, spriteName);
		}
	}

	private void PreviousBtnOnClick()
	{
		ChooseNearMail(false);
	}

	private void NextBtnOnClick()
	{
		ChooseNearMail(true);
	}

	private void ReplyBtnOnClick()
	{
		DlgMailEdit dlgMailEdit = UEGlobal.GetUIMan().OpenDialog<DlgMailEdit>();
		if (dlgMailEdit != null)
		{
			dlgMailEdit.SetReceiver(mMailInfo.header.sender, mMailInfo.GetSenderName());
		}
	}

	private void BlackBtnOnClick()
	{
		if (mMailInfo == null || mMailInfo.header == null)
		{
			return;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("MAIL_BLACK"), string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
		{
			if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				Close();
				UEC2SCmd.BlockPlayerMail(mMailInfo.header.sender);
			}
		});
	}

	private void ChooseNearMail(bool isNext)
	{
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan == null)
		{
			return;
		}
		UEMailMan.MailInfo nearMail = mailMan.GetNearMail(mMailInfo.header.id, isNext);
		if (nearMail != null)
		{
			if (nearMail.isGetDetail)
			{
				UpdateView(nearMail);
			}
			else
			{
				mailMan.RequestMailDetail(nearMail.header.id);
			}
		}
	}

	protected override void BackButtonOnClick()
	{
		base.BackButtonOnClick();
		UEGlobal.GetUIMan().OpenDialog<DlgChatMail>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mResList = null;
	}

	private void OnMarryClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostPlayer != null && hostMerry != null)
		{
			Vector3 pos = default(Vector3);
			int mapId = 0;
			hostMerry.GetMarryStarPos(ref mapId, ref pos);
			hostPlayer.NavToPos(pos, mapId);
		}
	}
}
