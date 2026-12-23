using System;

public class DlgArena3V3Ticket : DlgPanel
{
	public DlgButton MoneyTicketBtn;

	public UILabel MoneyLabel;

	public DlgButton MoneyItemBtn;

	public DlgButton CashTicketBtn;

	public UILabel CashLabel;

	public DlgButton CashItemBtn;

	private ARENA_CONFIG mConfig;

	public override void OnInit()
	{
		base.OnInit();
		if (MoneyTicketBtn != null)
		{
			MoneyTicketBtn.SetOnClickCallback(MoneyTicketHandler);
		}
		if (MoneyItemBtn != null)
		{
			MoneyItemBtn.SetOnClickCallback(MoneyItemHandler);
		}
		if (CashTicketBtn != null)
		{
			CashTicketBtn.SetOnClickCallback(CashTicketHandler);
		}
		if (CashItemBtn != null)
		{
			CashItemBtn.SetOnClickCallback(CashItemHandler);
		}
		mConfig = UEDataUtil.GetArenaConfig();
		if (mConfig == null)
		{
			return;
		}
		if (MoneyLabel != null)
		{
			MoneyLabel.text = mConfig.money_ticket_price.ToString();
		}
		if (CashLabel != null)
		{
			CashLabel.text = mConfig.cash_ticket_price.ToString();
		}
		int num = 0;
		int num2 = 0;
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			num = hostPack.GetItemTotalNum((uint)mConfig.money_ticket_tid);
			num2 = hostPack.GetItemTotalNum((uint)mConfig.cash_ticket_tid);
		}
		if (num > 0)
		{
			if (MoneyItemBtn != null)
			{
				MoneyItemBtn.Show(true);
			}
			if (MoneyTicketBtn != null)
			{
				MoneyTicketBtn.Show(false);
			}
		}
		else
		{
			if (MoneyItemBtn != null)
			{
				MoneyItemBtn.Show(false);
			}
			if (MoneyTicketBtn != null)
			{
				MoneyTicketBtn.Show(true);
			}
		}
		if (num2 > 0)
		{
			if (CashItemBtn != null)
			{
				CashItemBtn.Show(true);
			}
			if (CashTicketBtn != null)
			{
				CashTicketBtn.Show(false);
			}
		}
		else
		{
			if (CashItemBtn != null)
			{
				CashItemBtn.Show(false);
			}
			if (CashTicketBtn != null)
			{
				CashTicketBtn.Show(true);
			}
		}
	}

	private void MoneyTicketHandler()
	{
		if (UEGlobal.GetArenaMan() == null || UEGlobal.GetArenaMan().ArenaTimeOpen())
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (mConfig != null && hostTreasure != null && hostTreasure.CheckMoney(mConfig.money_ticket_price, true))
			{
				string tittle = UEGlobal.GetString("ARENA_TICKET_TITLE");
				string empty = string.Empty;
				DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
				UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
				empty = ((clientSpecialConf == null || !UEGlobal.GetArenaMan().isAreanEnd(servLocalTime.AddSeconds(clientSpecialConf.Arean3v3HintTime))) ? string.Format(UEGlobal.GetString("ARENA_BUY_MONEY_TICKET"), mConfig.money_ticket_price) : string.Format(UEGlobal.GetString("ARENA_BUY_MONEY_TICKET_END"), mConfig.money_ticket_price));
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, tittle, BuyMoneyTicket);
			}
		}
	}

	private void BuyMoneyTicket(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.Arena3V3PayTicket(UEArenaMan.TICKET_TYPE.MONEY);
		}
	}

	private void MoneyItemHandler()
	{
		if (UEGlobal.GetArenaMan() == null || UEGlobal.GetArenaMan().ArenaTimeOpen())
		{
			UEC2SCmd.Arena3V3PayTicket(UEArenaMan.TICKET_TYPE.MONEY_ITEM);
		}
	}

	private void CashTicketHandler()
	{
		if (UEGlobal.GetArenaMan() != null && !UEGlobal.GetArenaMan().ArenaTimeOpen())
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (mConfig != null && hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(mConfig.cash_ticket_price, ref unbindcost, true, true))
			{
				string tittle = UEGlobal.GetString("ARENA_TICKET_TITLE");
				string empty = string.Empty;
				DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
				UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
				empty = ((clientSpecialConf == null || !UEGlobal.GetArenaMan().isAreanEnd(servLocalTime.AddSeconds(clientSpecialConf.Arean3v3HintTime))) ? string.Format(UEGlobal.GetString("ARENA_BUY_CASH_TICKET"), mConfig.cash_ticket_price) : string.Format(UEGlobal.GetString("ARENA_BUY_CASH_TICKET_END"), mConfig.cash_ticket_price));
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, tittle, BuyCashTicket, unbindcost, mConfig.cash_ticket_price - unbindcost);
			}
		}
	}

	private void BuyCashTicket(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.Arena3V3PayTicket(UEArenaMan.TICKET_TYPE.CASH);
		}
	}

	private void CashItemHandler()
	{
		if (UEGlobal.GetArenaMan() == null || UEGlobal.GetArenaMan().ArenaTimeOpen())
		{
			UEC2SCmd.Arena3V3PayTicket(UEArenaMan.TICKET_TYPE.CASH_ITEM);
		}
	}
}
