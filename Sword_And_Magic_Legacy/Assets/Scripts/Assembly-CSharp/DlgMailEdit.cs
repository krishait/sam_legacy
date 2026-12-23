using UnityEngine;

public class DlgMailEdit : DlgPanel
{
	private const int MAX_ATTACH_NUM = 1;

	public UIInput ReciverNameInput;

	public UIInput MailContentInput;

	public DlgButton SendBtn;

	public DlgButton AddAttachBtn;

	public DlgButton ItemBtn;

	public UILabel MoneyLabel;

	private DlgInventoryItem mDlgItem;

	private UEIvtrItem mItem;

	private long mPlayerID = -1L;

	private IVTR_TYPE mPackType;

	private int mSlot;

	private int mCount;

	public override void OnInit()
	{
		base.OnInit();
		if (SendBtn != null)
		{
			SendBtn.SetOnClickCallback(SendBtnOnClick);
		}
		if (UEDistrictConf.IsMailSupportAddonAndMoney())
		{
			if (AddAttachBtn != null)
			{
				AddAttachBtn.SetOnClickCallback(AddAttachBtnOnClick);
			}
			if (ItemBtn != null)
			{
				ItemBtn.SetOnClickCallback(ItemBtnOnClick);
				mDlgItem = ItemBtn.GetComponent<DlgInventoryItem>();
				ItemBtn.Show(false);
			}
		}
		else
		{
			if (AddAttachBtn != null)
			{
				AddAttachBtn.gameObject.SetActive(false);
			}
			if (ItemBtn != null)
			{
				ItemBtn.gameObject.SetActive(false);
			}
			mDlgItem = null;
		}
		if (MoneyLabel != null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				MoneyLabel.text = GetSendMailCostMoney().ToString();
			}
		}
	}

	private int GetSendMailCostMoney()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			return specialIDConfig.send_mail_cost_money;
		}
		return -1;
	}

	protected override void Tick()
	{
		base.Tick();
		if (SendBtn != null && ReciverNameInput != null)
		{
			SendBtn.SetEnable(!string.IsNullOrEmpty(ReciverNameInput.value));
		}
		if (UEGlobal.GetHostTreasure() != null)
		{
			bool flag = UEGlobal.GetHostTreasure().CheckMoney(GetSendMailCostMoney());
			if (SendBtn != null)
			{
				SendBtn.SetGray(!flag);
			}
			if (MoneyLabel != null)
			{
				MoneyLabel.color = ((!flag) ? Color.red : Color.white);
			}
		}
	}

	private void SendBtnOnClick()
	{
		if (!(ReciverNameInput != null) || !(MailContentInput != null) || UEGlobal.GetMailMan() == null || UEGlobal.GetHostTreasure() == null || !UEGlobal.GetHostTreasure().CheckMoney(GetSendMailCostMoney(), true))
		{
			return;
		}
		string text = UEGlobal.FilterBadWords(MailContentInput.value);
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && !string.IsNullOrEmpty(text) && text.Length > clientSpecialConf.MaxMailContent)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_CONTEXT_TOO_LONG"));
			return;
		}
		UEFriendMan.FRIEND fRIEND = ((UEGlobal.GetFriendMan() == null) ? null : UEGlobal.GetFriendMan().GetFriendByID(mPlayerID));
		if ((fRIEND == null || !fRIEND.isTwoWay) && !string.IsNullOrEmpty(text) && clientSpecialConf != null && clientSpecialConf.NoneFriendMaxMailContent > 0 && text.Length > clientSpecialConf.NoneFriendMaxMailContent)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_CONTEXT_TOO_LONG"));
		}
		else
		{
			UEGlobal.GetMailMan().PlayerSendMail(mPlayerID, ReciverNameInput.value, text, mPackType, mSlot, mCount);
		}
	}

	private void AddAttachBtnOnClick()
	{
		if (UEDistrictConf.IsMailSupportAddonAndMoney())
		{
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (dlgInventory != null)
			{
				dlgInventory.SelectFrom = DlgInventory.SelectItemFrom.SendMail;
			}
		}
	}

	private void ItemBtnOnClick()
	{
		if (mItem != null)
		{
			UIUtility.ShowIvtrItemHover(mItem);
		}
	}

	public void SetReceiver(long playerID, string playerName)
	{
		mPlayerID = playerID;
		if (ReciverNameInput != null)
		{
			ReciverNameInput.value = playerName;
		}
	}

	public bool AddIvtrItemInfo(UEIvtrItem item, int slot, IVTR_TYPE ivrtType)
	{
		if (!UEDistrictConf.IsMailSupportAddonAndMoney())
		{
			return false;
		}
		if (item == null)
		{
			return false;
		}
		if (item.IsBind())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_ITEM_BIND"));
			return false;
		}
		if (!item.CanBeMailed())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MAIL_ITEM_NOTALLOW"));
			return false;
		}
		mItem = item;
		mPackType = ivrtType;
		mSlot = slot;
		if (item.Count > 1)
		{
			DlgItemCountSet dlgItemCountSet = UEGlobal.GetUIMan().OpenDialog<DlgItemCountSet>();
			if (dlgItemCountSet != null)
			{
				dlgItemCountSet.InitData(item, item.Count);
			}
		}
		else
		{
			SetItemCount(item.Count);
		}
		return true;
	}

	public void SetItemCount(int count)
	{
		if (ItemBtn != null)
		{
			ItemBtn.Show(true);
		}
		if (mDlgItem != null)
		{
			mDlgItem.SetItem(mItem, count);
		}
		mCount = count;
	}
}
