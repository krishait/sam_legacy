using System.Collections.Generic;
using UEPlayerDef;
using UnityEngine;

public class DlgMarriageInfo : DlgPanel
{
	public DlgButton DivoceBtn;

	public DlgButton RevokeBtn;

	public DlgButton ConfirmBtn;

	public DlgButton ForceBtn;

	public UILabel SenderForceLabel;

	public UILabel ReceiverForceLabel;

	public UILabel HusbandNameLabel;

	public UILabel WifeNameLable;

	public UISprite HusbandIcon;

	public UISprite WifeIcon;

	public UILabel MarryNameLabel;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public DlgGridView SkillGridView;

	public UISprite MarryProgressSp;

	public UILabel MarryProLabel;

	public UISprite RingSp;

	public DlgButton HelpBtn;

	private UEHostPlayer mHostPlayer;

	private UEHostMarry mHostMarry;

	private UECounter mCounter;

	private int mMarryIndex;

	private UIDataMarriageInfo mCurMarriageInfo;

	public override void OnInit()
	{
		base.OnInit();
		if (DivoceBtn != null)
		{
			DivoceBtn.SetOnClickCallback(OnDivoceClick);
		}
		if (RevokeBtn != null)
		{
			RevokeBtn.SetOnClickCallback(OnRevokeClick);
		}
		if (ConfirmBtn != null)
		{
			ConfirmBtn.SetOnClickCallback(OnConfirmClick);
		}
		if (ForceBtn != null)
		{
			ForceBtn.SetOnClickCallback(OnForceClick);
		}
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(OnNextClick);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(OnHelpClick);
		}
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mHostPlayer = UEGlobal.GetHostPlayer();
		mHostMarry = UEGlobal.GetHostMerry();
		if (mHostMarry != null)
		{
			mMarryIndex = mHostMarry.GetCurMarryLv() - 1;
			RefreshMarryInfo();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshMarryState();
	}

	public void RefreshMarryInfo()
	{
		List<UIDataMarriageInfo> lstMarriageInfo = UIDataUtil.GetLstMarriageInfo();
		if (mHostMarry != null && mHostMarry.CoupleInfo != null && lstMarriageInfo != null && mMarryIndex >= 0 && mMarryIndex < lstMarriageInfo.Count)
		{
			mCurMarriageInfo = lstMarriageInfo[mMarryIndex];
			if (MarryNameLabel != null)
			{
				MarryNameLabel.text = mCurMarriageInfo.MarryName;
			}
			if (PreBtn != null)
			{
				PreBtn.Show(mMarryIndex > 0);
			}
			if (NextBtn != null)
			{
				NextBtn.Show(mMarryIndex < lstMarriageInfo.Count - 1);
			}
			int num = 0;
			if (!string.IsNullOrEmpty(mCurMarriageInfo.SKillName1))
			{
				num++;
			}
			if (!string.IsNullOrEmpty(mCurMarriageInfo.SKillName2))
			{
				num++;
			}
			if (!string.IsNullOrEmpty(mCurMarriageInfo.SKillName3))
			{
				num++;
			}
			if (!string.IsNullOrEmpty(mCurMarriageInfo.SKillName4))
			{
				num++;
			}
			if (SkillGridView != null)
			{
				SkillGridView.Init(num, SkillCellCreate);
				SkillGridView.UpdateView();
			}
			string empty = string.Empty;
			int num2 = 0;
			int num3 = 0;
			string empty2 = string.Empty;
			int num4 = 0;
			int num5 = 0;
			if (mHostMarry.CoupleInfo.husband_gender != mHostMarry.CoupleInfo.wife_gender && mHostMarry.CoupleInfo.husband_gender == 1)
			{
				empty = mHostMarry.CoupleInfo.wife_name.getString("UNICODE");
				num2 = mHostMarry.CoupleInfo.wife_prof;
				num3 = mHostMarry.CoupleInfo.wife_gender;
				empty2 = mHostMarry.CoupleInfo.husband_name.getString("UNICODE");
				num4 = mHostMarry.CoupleInfo.husband_prof;
				num5 = mHostMarry.CoupleInfo.husband_gender;
			}
			else
			{
				empty = mHostMarry.CoupleInfo.husband_name.getString("UNICODE");
				num2 = mHostMarry.CoupleInfo.husband_prof;
				num3 = mHostMarry.CoupleInfo.husband_gender;
				empty2 = mHostMarry.CoupleInfo.wife_name.getString("UNICODE");
				num4 = mHostMarry.CoupleInfo.wife_prof;
				num5 = mHostMarry.CoupleInfo.wife_gender;
			}
			if (HusbandNameLabel != null)
			{
				HusbandNameLabel.text = empty;
			}
			if (HusbandIcon != null)
			{
				UEUITools.SetSpriteName(HusbandIcon, UEPlayerUtil.GetHeadIcon(num2, num3));
			}
			if (WifeNameLable != null)
			{
				WifeNameLable.text = empty2;
			}
			if (WifeIcon != null)
			{
				UEUITools.SetSpriteName(WifeIcon, UEPlayerUtil.GetHeadIcon(num4, num5));
			}
		}
	}

	private void SkillCellCreate(DlgGridCell cell, int index)
	{
		string format = string.Empty;
		string spriteName = string.Empty;
		string text = string.Empty;
		if (index == 0)
		{
			format = mCurMarriageInfo.SKillName1;
			spriteName = mCurMarriageInfo.SkillIcon1;
			text = mCurMarriageInfo.SkillDesc1;
		}
		if (index == 1)
		{
			format = mCurMarriageInfo.SKillName2;
			spriteName = mCurMarriageInfo.SkillIcon2;
			text = mCurMarriageInfo.SkillDesc2;
		}
		if (index == 2)
		{
			format = mCurMarriageInfo.SKillName3;
			spriteName = mCurMarriageInfo.SkillIcon3;
			text = mCurMarriageInfo.SkillDesc3;
		}
		if (index == 3)
		{
			format = mCurMarriageInfo.SKillName4;
			spriteName = mCurMarriageInfo.SkillIcon4;
			text = mCurMarriageInfo.SkillDesc4;
		}
		format = string.Format(format, mMarryIndex + 1);
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = format;
		}
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
		if (cellComponent2 != null)
		{
			UEUITools.SetSpriteName(cellComponent2, spriteName);
		}
		UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
		if (cellComponent3 != null)
		{
			cellComponent3.text = text;
		}
	}

	public void RefreshMarryState()
	{
		if (mHostPlayer == null || mHostMarry == null)
		{
			return;
		}
		int curMarryLv = mHostMarry.GetCurMarryLv();
		int maxMarryLv = mHostMarry.GetMaxMarryLv();
		int curMarryRepu = mHostMarry.GetCurMarryRepu();
		int min = 0;
		int max = 0;
		mHostMarry.GetMarrySection(curMarryLv, ref min, ref max);
		if (MarryProLabel != null)
		{
			MarryProLabel.text = curMarryRepu + "/" + max;
		}
		if (MarryProgressSp != null && max != 0)
		{
			MarryProgressSp.fillAmount = (float)curMarryRepu / (float)max;
		}
		if (mHostPlayer.MarriageState == MARRIAGE_STATE.MARRIED)
		{
			if (DivoceBtn != null)
			{
				DivoceBtn.Show(true);
			}
			if (RevokeBtn != null)
			{
				RevokeBtn.Show(false);
			}
			if (ConfirmBtn != null)
			{
				ConfirmBtn.Show(false);
			}
			if (ForceBtn != null)
			{
				ForceBtn.Show(false);
			}
			if (ReceiverForceLabel != null)
			{
				ReceiverForceLabel.gameObject.SetActive(false);
			}
			if (SenderForceLabel != null)
			{
				SenderForceLabel.gameObject.SetActive(false);
			}
		}
		else if (mHostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE)
		{
			if (mHostMarry.CoupleInfo != null && mHostMarry.CoupleInfo.divorce_sponser == mHostPlayer.CID)
			{
				if (DivoceBtn != null)
				{
					DivoceBtn.Show(false);
				}
				if (RevokeBtn != null)
				{
					RevokeBtn.Show(true);
				}
				if (ConfirmBtn != null)
				{
					ConfirmBtn.Show(false);
				}
			}
			else
			{
				if (DivoceBtn != null)
				{
					DivoceBtn.Show(false);
				}
				if (RevokeBtn != null)
				{
					RevokeBtn.Show(false);
				}
				if (ConfirmBtn != null)
				{
					ConfirmBtn.Show(true);
				}
			}
			SetForceInfo();
		}
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null)
		{
			return;
		}
		int num = curMarryLv - 1;
		if (num >= 0 && num < marryConfig.stages.Length)
		{
			int ring_id = marryConfig.stages[num].ring_id;
			if (RingSp != null)
			{
				UEUITools.SetSpriteName(RingSp, UIUtility.GetIconName((uint)ring_id));
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null && mHostPlayer != null && mHostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter(cnt))
			{
				mCounter.Reset();
				SetForceInfo();
			}
		}
	}

	private void SetForceInfo()
	{
		if (mHostPlayer == null || mHostMarry == null || mHostMarry.CoupleInfo == null || mHostPlayer.MarriageState != MARRIAGE_STATE.INDIVORCE)
		{
			return;
		}
		bool flag = false;
		if (mHostMarry.CoupleInfo != null && mHostMarry.CoupleInfo.divorce_sponser == mHostPlayer.CID)
		{
			flag = true;
		}
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		int num = (int)mHostMarry.CoupleInfo.divorce_timeout - servGMTTime;
		string arg = UIUtility.TimeLengthToString(num);
		if (!flag)
		{
			if (ForceBtn != null)
			{
				ForceBtn.Show(false);
			}
			if (SenderForceLabel != null)
			{
				SenderForceLabel.gameObject.SetActive(false);
			}
			if (num < 0)
			{
				if (ReceiverForceLabel != null)
				{
					ReceiverForceLabel.gameObject.SetActive(false);
				}
			}
			else if (ReceiverForceLabel != null)
			{
				ReceiverForceLabel.gameObject.SetActive(true);
				ReceiverForceLabel.text = string.Format(UEGlobal.GetString("DIVORE_RECEIVE_TIME"), arg);
			}
			return;
		}
		if (ReceiverForceLabel != null)
		{
			ReceiverForceLabel.gameObject.SetActive(false);
		}
		if (num < 0)
		{
			if (ForceBtn != null)
			{
				ForceBtn.Show(true);
			}
			if (SenderForceLabel != null)
			{
				SenderForceLabel.gameObject.SetActive(false);
			}
			return;
		}
		if (ForceBtn != null)
		{
			ForceBtn.Show(false);
		}
		if (SenderForceLabel != null)
		{
			SenderForceLabel.gameObject.SetActive(true);
			SenderForceLabel.text = string.Format(UEGlobal.GetString("DIVORE_SENDER_TIME"), arg);
		}
	}

	private bool CheckDivoce()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.FSM != null && hostPlayer.FSM.curState != null && hostPlayer.FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
		{
			return false;
		}
		return true;
	}

	private void OnDivoceClick()
	{
		if (!CheckDivoce())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DIVORCE_ERRO_PARADE"));
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("DIVORCE_POPUP"), UEGlobal.GetString("DIVORCE"), DivorceHandler);
		}
	}

	private void DivorceHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.DivorceOper(0);
		}
	}

	private void OnRevokeClick()
	{
		UEC2SDlv.DivorceOper(1);
	}

	private void OnConfirmClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("DIVORE_COMFIRM"), UEGlobal.GetString("DIVORCE"), ConfirmHandler);
	}

	private void ConfirmHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.DivorceOper(2);
		}
	}

	private void OnForceClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("DIVORE_FROCE"), UEGlobal.GetString("DIVORCE"), ForceHandler);
	}

	private void ForceHandler(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.DivorceOper(2);
		}
	}

	private void OnPreClick()
	{
		if (mMarryIndex > 0)
		{
			mMarryIndex--;
			RefreshMarryInfo();
		}
	}

	private void OnNextClick()
	{
		List<UIDataMarriageInfo> lstMarriageInfo = UIDataUtil.GetLstMarriageInfo();
		if (lstMarriageInfo != null && mMarryIndex < lstMarriageInfo.Count - 1)
		{
			mMarryIndex++;
			RefreshMarryInfo();
		}
	}

	private void OnHelpClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoHelp>();
	}
}
