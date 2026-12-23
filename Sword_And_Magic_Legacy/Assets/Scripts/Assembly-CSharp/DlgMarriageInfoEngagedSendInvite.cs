using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgMarriageInfoEngagedSendInvite : DlgPanel
{
	public DlgCheckBox LeagueCheck;

	public DlgCheckBox FriendCheck;

	public GameObject WeddingTypeBg0;

	public GameObject WeddingTypeBg1;

	public UILabel BrideProfLabel;

	public UILabel BrideLvLabel;

	public UILabel BrideNameLabel;

	public UILabel GroomProfLabel;

	public UILabel GroomLvLabel;

	public UILabel GroomNameLabel;

	public UIInput InputLabel;

	public GameObject SendFlag;

	public DlgEndlessCenterScrollView DayScrollView;

	public DlgEndlessCenterScrollView HourScrollView;

	public DlgEndlessCenterScrollView MinuteScrollView;

	public DlgButton SendBtn;

	public DlgButton ReSendBtn;

	public DlgButton NextBtn;

	public DlgButton PreBtn;

	public UILabel ReSendCostLabel;

	public GameObject InputCover;

	public GameObject DayCover;

	public GameObject HourCover;

	public GameObject MinCover;

	private UEHostMarry mHostMarry;

	private MARRIED_CONFIG mConfig;

	private DateTime mBaseDate;

	private bool mIsFirstSend;

	private List<string> mDayList = new List<string>();

	private const int MAX_SELECT_DAY = 20;

	public override void OnInit()
	{
		base.OnInit();
		if (SendBtn != null)
		{
			SendBtn.SetOnClickCallback(OnSendClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(OnCancelClick);
		}
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreClick);
		}
		if (ReSendBtn != null)
		{
			ReSendBtn.SetOnClickCallback(OnReSendClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		mConfig = UEDataUtil.GetMarryConfig();
		mHostMarry = UEGlobal.GetHostMerry();
		Refresh();
	}

	private void Refresh()
	{
		if (mConfig == null || mHostMarry == null || mHostMarry.CoupleInfo == null)
		{
			return;
		}
		if (WeddingTypeBg0 != null)
		{
			WeddingTypeBg0.SetActive(mHostMarry.CoupleInfo.wedding_index == 0);
		}
		if (WeddingTypeBg1 != null)
		{
			WeddingTypeBg1.SetActive(mHostMarry.CoupleInfo.wedding_index == 1);
		}
		if (GroomLvLabel != null)
		{
			GroomLvLabel.text = UEGlobal.GetString("LEVEL") + mHostMarry.CoupleInfo.husband_level;
		}
		if (GroomProfLabel != null)
		{
			GroomProfLabel.text = UEPlayerUtil.GetProfessionName(mHostMarry.CoupleInfo.husband_prof);
		}
		if (GroomNameLabel != null)
		{
			GroomNameLabel.text = mHostMarry.CoupleInfo.husband_name.getString("UNICODE");
		}
		if (BrideLvLabel != null)
		{
			BrideLvLabel.text = UEGlobal.GetString("LEVEL") + mHostMarry.CoupleInfo.wife_level;
		}
		if (BrideProfLabel != null)
		{
			BrideProfLabel.text = UEPlayerUtil.GetProfessionName(mHostMarry.CoupleInfo.wife_prof);
		}
		if (BrideNameLabel != null)
		{
			BrideNameLabel.text = mHostMarry.CoupleInfo.wife_name.getString("UNICODE");
		}
		if (mHostMarry.CoupleInfo.wedding_index >= 0 && mHostMarry.CoupleInfo.wedding_index < mConfig.weddings.Length)
		{
			MARRIED_CONFIG.wedding wedding = mConfig.weddings[mHostMarry.CoupleInfo.wedding_index];
			if (ReSendCostLabel != null)
			{
				ReSendCostLabel.text = wedding.invitation_cost.ToString();
			}
		}
		bool flag = false;
		if (mHostMarry.CoupleInfo.wife == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.wife_first == 0;
			if (!flag && mHostMarry.CoupleInfo.wife_time > 0)
			{
				mBaseDate = UETimeUtil.MakeTime((int)mHostMarry.CoupleInfo.wife_time);
			}
		}
		if (mHostMarry.CoupleInfo.husband == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.husband_first == 0;
			if (!flag && mHostMarry.CoupleInfo.husband_time > 0)
			{
				mBaseDate = UETimeUtil.MakeTime((int)mHostMarry.CoupleInfo.husband_time);
			}
		}
		if (flag)
		{
			mBaseDate = UEGlobal.GetGame().GetServLocalTime();
		}
		mIsFirstSend = flag;
		if (flag)
		{
			if (InputLabel != null)
			{
				InputLabel.value = GetDefaultMailContent();
			}
		}
		else if (InputLabel != null)
		{
			InputLabel.value = " ";
		}
		SetWeddingDay();
		ShowSendCover(!flag);
	}

	public void SetWeddingDay()
	{
		mDayList.Clear();
		for (int i = 0; i < 20; i++)
		{
			DateTime dateTime = mBaseDate.AddDays(i);
			string item = string.Format(UEGlobal.GetString("STRING_DATE_MONTH_DAY"), dateTime.Month, dateTime.Day);
			mDayList.Add(item);
		}
		if (DayScrollView != null)
		{
			DayScrollView.Init(mDayList.Count, DayCellCreate);
			DayScrollView.UpdateView(0);
		}
		if (HourScrollView != null)
		{
			HourScrollView.Init(24, HourCellCreate);
			HourScrollView.UpdateView(mBaseDate.Hour);
		}
		if (MinuteScrollView != null)
		{
			MinuteScrollView.Init(60, MinuteCellCreate);
			MinuteScrollView.UpdateView(mBaseDate.Minute);
		}
	}

	public void RefreshFirstState()
	{
		bool flag = false;
		if (mHostMarry.CoupleInfo.wife == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.wife_first == 0;
		}
		if (mHostMarry.CoupleInfo.husband == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.husband_first == 0;
		}
		if (flag != mIsFirstSend)
		{
			Refresh();
		}
	}

	private void ShowSendCover(bool reSend)
	{
		if (InputCover != null)
		{
			InputCover.SetActive(reSend);
		}
		if (DayCover != null)
		{
			DayCover.SetActive(reSend);
		}
		if (HourCover != null)
		{
			HourCover.SetActive(reSend);
		}
		if (MinCover != null)
		{
			MinCover.SetActive(reSend);
		}
		if (SendBtn != null)
		{
			SendBtn.Show(!reSend);
		}
		if (ReSendBtn != null)
		{
			ReSendBtn.Show(reSend);
		}
		if (SendFlag != null)
		{
			SendFlag.SetActive(reSend);
		}
	}

	private void DayCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mDayList[index];
		}
	}

	private void HourCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = string.Format(UEGlobal.GetString("STRING_TIME_HOUR_SHORT"), index);
		}
	}

	private void MinuteCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = string.Format(UEGlobal.GetString("STRING_TIME_MINUTE_SHORT"), index);
		}
	}

	private void OnSendClick()
	{
		if (mHostMarry == null || mHostMarry.CoupleInfo == null || mConfig == null)
		{
			return;
		}
		bool flag = false;
		if (mHostMarry.CoupleInfo.husband == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.husband_first == 0;
		}
		else if (mHostMarry.CoupleInfo.wife == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.wife_first == 0;
		}
		if (!flag)
		{
			if (mHostMarry.CoupleInfo.wedding_index < 0 || mHostMarry.CoupleInfo.wedding_index >= mConfig.weddings.Length)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_MAIL_ERRO_WEDDING"));
				return;
			}
			int invitation_cost = mConfig.weddings[mHostMarry.CoupleInfo.wedding_index].invitation_cost;
			string text = string.Format(UEGlobal.GetString("MARRY_RE_INVITE_COST"), invitation_cost);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("MARRY_INVITE_TITLE"), PopUpCall, invitation_cost);
		}
		else
		{
			SendMail();
		}
	}

	private void PopUpCall(DlgMsgBox.MB_BUTTON whichBtn, object cost, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)cost;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			long unbindcost = 0L;
			if (hostTreasure != null && hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				SendMail();
			}
		}
	}

	private void SendMail()
	{
		if (mHostMarry == null || mHostMarry.CoupleInfo == null || mConfig == null)
		{
			return;
		}
		if (mHostMarry.CoupleInfo.wedding_index < 0 || mHostMarry.CoupleInfo.wedding_index >= mConfig.weddings.Length)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_MAIL_ERRO_WEDDING"));
			return;
		}
		bool flag = false;
		if (mHostMarry.CoupleInfo.husband == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.husband_first == 0;
		}
		else if (mHostMarry.CoupleInfo.wife == UEGlobal.GetHostPlayerID())
		{
			flag = mHostMarry.CoupleInfo.wife_first == 0;
		}
		if (!flag)
		{
			int invitation_cost = mConfig.weddings[mHostMarry.CoupleInfo.wedding_index].invitation_cost;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			long unbindcost = 0L;
			if (hostTreasure != null && !hostTreasure.CheckCash(invitation_cost, ref unbindcost, true, true))
			{
				return;
			}
		}
		uint receiveFlag = 0u;
		if (LeagueCheck != null && FriendCheck != null)
		{
			if (!LeagueCheck.IsChecked() && !FriendCheck.IsChecked())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_MAIL_ERRO_RECEIVE"));
				return;
			}
			if (!LeagueCheck.IsChecked() && FriendCheck.IsChecked())
			{
				receiveFlag = 1u;
			}
			if (LeagueCheck.IsChecked() && !FriendCheck.IsChecked())
			{
				receiveFlag = 2u;
			}
		}
		int hour = mBaseDate.Hour;
		int minute = mBaseDate.Minute;
		DateTime dateTime = default(DateTime);
		if (DayScrollView != null)
		{
			dateTime = mBaseDate.AddDays(DayScrollView.CurSelectlIndex);
		}
		if (HourScrollView != null)
		{
			dateTime = dateTime.AddHours(HourScrollView.CurSelectlIndex - dateTime.Hour);
		}
		if (MinuteScrollView != null)
		{
			dateTime = dateTime.AddMinutes(MinuteScrollView.CurSelectlIndex - dateTime.Minute);
		}
		string text = string.Empty;
		if (InputLabel != null)
		{
			text = InputLabel.value;
		}
		string text2 = string.Format(UEGlobal.GetString("STRING_FORMAT_DATA"), dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute);
		string content = string.Format(UEGlobal.GetString("MARRY_INVITE"), text, mHostMarry.CoupleInfo.wife_name.getString("UNICODE"), mHostMarry.CoupleInfo.husband_name.getString("UNICODE"), text2);
		DateTime dateTime2 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long time = (long)(dateTime - dateTime2).TotalSeconds;
		string title = mHostMarry.CoupleInfo.wedding_index.ToString();
		UEC2SCmd.SendInvitation(receiveFlag, flag, mHostMarry.CoupleInfo.wedding_index, time, title, content);
		ShowSendCover(true);
	}

	private void OnCancelClick()
	{
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedOpen);
		}
	}

	private void OnPreClick()
	{
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedDress);
		}
	}

	private void OnReSendClick()
	{
		mBaseDate = UEGlobal.GetGame().GetServLocalTime();
		SetWeddingDay();
		ShowSendCover(false);
		if (InputLabel != null && InputLabel != null)
		{
			InputLabel.value = GetDefaultMailContent();
		}
	}

	private string GetDefaultMailContent()
	{
		if (mHostMarry != null && mConfig != null)
		{
			if (mHostMarry.CoupleInfo.wedding_index == 0)
			{
				return UEGlobal.GetDataMan().GetTextByID((uint)mConfig.weddings[0].invitation_str);
			}
			if (mHostMarry.CoupleInfo.wedding_index == 1)
			{
				return UEGlobal.GetDataMan().GetTextByID((uint)mConfig.weddings[1].invitation_str);
			}
		}
		return " ";
	}
}
