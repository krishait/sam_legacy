using UnityEngine;

public class DlgLeagueDonation : DlgPanel
{
	public UILabel TimesLabel;

	public const uint TASKID1 = 736u;

	public const uint TASKID2 = 884u;

	public const uint TASKID3 = 885u;

	public const uint MONEY1 = 5000u;

	public const uint MONEY2 = 100u;

	public const uint MONEY3 = 998u;

	public DlgButton PrimaryBtn;

	public DlgButton MiddleBtn;

	public DlgButton HighBtn;

	public GameObject OverObj1;

	public GameObject OverObj2;

	public GameObject OverObj3;

	private bool mClickNext = true;

	public override void OnInit()
	{
		base.OnInit();
		if (PrimaryBtn != null)
		{
			PrimaryBtn.SetOnClickCallback(OnClickPrimaryBtn);
		}
		if (MiddleBtn != null)
		{
			MiddleBtn.SetOnClickCallback(OnClickMiddleBtn);
		}
		if (HighBtn != null)
		{
			HighBtn.SetOnClickCallback(OnClickHighBtn);
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null && hostTaskMan.IsTaskComplete(736u))
		{
			TimesLabel.text = UEGlobal.GetString("LEAGUE_DONATION_TIMES");
			if (PrimaryBtn != null)
			{
				PrimaryBtn.gameObject.SetActive(false);
			}
			if (MiddleBtn != null)
			{
				MiddleBtn.gameObject.SetActive(false);
			}
			if (HighBtn != null)
			{
				HighBtn.gameObject.SetActive(false);
			}
			if (OverObj1 != null)
			{
				OverObj1.SetActive(true);
			}
			if (OverObj2 != null)
			{
				OverObj2.SetActive(true);
			}
			if (OverObj3 != null)
			{
				OverObj3.SetActive(true);
			}
		}
	}

	public void OnClickPrimaryBtn()
	{
		if (!UEGlobal.GetHostTaskMan().CheckCanReceiveTaskMannually(736u, true) || !mClickNext)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		if (hostTaskMan.IsTaskComplete(736u))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DONATION_FINISHED"));
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null && !hostTreasure.CheckMoney(5000L))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_MONEY1_LACK"));
			return;
		}
		string text = string.Format(UEGlobal.GetString("LEAGUE_DONATION_CONFIRM_MONEY"), 5000u);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
		{
			if (witchbth == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.UEGSC2STaskNotify(4, (uint)info1);
				mClickNext = false;
				UELeague hostLeague = UEGlobal.GetHostLeague();
				if (hostLeague != null)
				{
					UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.DONATION, hostLeague.GetId(), hostLeague.GetLevel());
				}
			}
		}, 736u);
	}

	public void OnClickMiddleBtn()
	{
		if (!UEGlobal.GetHostTaskMan().CheckCanReceiveTaskMannually(884u, true) || !mClickNext)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		if (hostTaskMan.IsTaskComplete(884u))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DONATION_FINISHED"));
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(100L, ref unbindcost, true, true))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_MONEY2_LACK"));
			return;
		}
		string text = string.Format(UEGlobal.GetString("LEAGUE_DONATION_CONFIRM_CASH"), 100u);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
		{
			if (witchbth == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.UEGSC2STaskNotify(4, (uint)info1);
				mClickNext = false;
				UELeague hostLeague = UEGlobal.GetHostLeague();
				if (hostLeague != null)
				{
					UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.DONATION, hostLeague.GetId(), hostLeague.GetLevel());
				}
			}
		}, 884u);
	}

	public void OnClickHighBtn()
	{
		if (!UEGlobal.GetHostTaskMan().CheckCanReceiveTaskMannually(885u, true) || !mClickNext)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (hostTaskMan.IsTaskComplete(885u))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DONATION_FINISHED"));
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(998L, ref unbindcost, true, true))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_MONEY2_LACK"));
			return;
		}
		string text = string.Format(UEGlobal.GetString("LEAGUE_DONATION_CONFIRM_CASH"), 998u);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
		{
			if (witchbth == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.UEGSC2STaskNotify(4, (uint)info1);
				mClickNext = false;
				UELeague hostLeague = UEGlobal.GetHostLeague();
				if (hostLeague != null)
				{
					UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.DONATION, hostLeague.GetId(), hostLeague.GetLevel());
				}
			}
		}, 885u);
	}

	public override void OnClose()
	{
		base.OnClose();
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueMain>();
	}

	public void RefreshTimes()
	{
		if (TimesLabel != null)
		{
			TimesLabel.text = UEGlobal.GetString("LEAGUE_DONATION_TIMES");
		}
		mClickNext = true;
		if (PrimaryBtn != null && MiddleBtn != null && HighBtn != null)
		{
			PrimaryBtn.gameObject.SetActive(false);
			MiddleBtn.gameObject.SetActive(false);
			HighBtn.gameObject.SetActive(false);
		}
		if (OverObj1 != null && OverObj2 != null && OverObj3 != null)
		{
			OverObj1.SetActive(true);
			OverObj2.SetActive(true);
			OverObj3.SetActive(true);
		}
	}
}
