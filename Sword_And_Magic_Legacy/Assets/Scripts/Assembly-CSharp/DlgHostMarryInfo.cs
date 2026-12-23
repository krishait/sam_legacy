using UEPlayerDef;
using UnityEngine;

public class DlgHostMarryInfo : DlgChild
{
	public GameObject SingleNode;

	public GameObject UnSingleNode;

	public GameObject EngagedNode;

	public GameObject EngagedRemoveFlag;

	public GameObject EngagedNormalFlag;

	public GameObject MarriedNode;

	public GameObject MarriedRemoveFlag;

	public UILabel SpouseNameLabel;

	public UISprite SpouseIcon;

	public UILabel WedTypeLabel;

	public DlgButton MarryStateBtn;

	public UISprite MarryLvSp;

	public DlgButton CoupleGoBtn;

	public UILabel CoolDownLabel;

	private bool mNoSpouseInfo;

	private bool mNoSpouseName;

	private UEHostPlayer mHostPlayer;

	private UEHostMarry mHostMarry;

	private UECounter mCounter;

	public override void OnInit()
	{
		base.OnInit();
		mHostPlayer = UEGlobal.GetHostPlayer();
		mHostMarry = UEGlobal.GetHostMerry();
		if (MarryStateBtn != null)
		{
			MarryStateBtn.SetOnClickCallback(OnMarryStateClick);
		}
		if (CoupleGoBtn != null)
		{
			CoupleGoBtn.SetOnClickCallback(OnCoupleGoClick);
		}
		mNoSpouseInfo = true;
		mNoSpouseName = true;
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshUI();
		TrySetSpouseIcon();
		TrySetSpouseName();
		CheckGoToCouple();
	}

	public void RefreshUI()
	{
		if (mHostPlayer != null && mHostMarry != null)
		{
			if (SingleNode != null)
			{
				SingleNode.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.SINGLE);
			}
			if (UnSingleNode != null)
			{
				UnSingleNode.SetActive(mHostPlayer.MarriageState != MARRIAGE_STATE.SINGLE);
			}
			if (EngagedNode != null)
			{
				EngagedNode.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT || mHostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED);
			}
			if (EngagedRemoveFlag != null)
			{
				EngagedRemoveFlag.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED);
			}
			if (EngagedNormalFlag != null)
			{
				EngagedNormalFlag.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT);
			}
			if (MarriedRemoveFlag != null)
			{
				MarriedRemoveFlag.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE);
			}
			if (MarriedNode != null)
			{
				MarriedNode.SetActive(mHostPlayer.MarriageState == MARRIAGE_STATE.MARRIED || mHostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE);
			}
			if (WedTypeLabel != null)
			{
				WedTypeLabel.text = mHostMarry.GetHostWedTypeName();
			}
			MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
			int curMarryLv = mHostMarry.GetCurMarryLv();
			int num = curMarryLv - 1;
			if (marryConfig != null && num >= 0 && num < marryConfig.stages.Length && MarryLvSp != null)
			{
				UEUITools.SetSpriteName(MarryLvSp, UIUtility.GetIconName((uint)marryConfig.stages[num].ring_id));
			}
		}
	}

	private void LvCellCreate(DlgGridCell cell, int index)
	{
	}

	private void OnMarryStateClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry != null && !hostMerry.CanDoMarryOp())
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.MarriageState == MARRIAGE_STATE.SINGLE)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoSingle>();
			}
			else if (hostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT || hostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoEngagedMain>();
			}
			else if (hostPlayer.MarriageState == MARRIAGE_STATE.MARRIED || hostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfo>();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mNoSpouseInfo)
		{
			TrySetSpouseIcon();
		}
		if (mNoSpouseName)
		{
			TrySetSpouseName();
		}
		if (mCounter != null && mCounter.IncCounter(UEGlobal.GetGame().RealTickTime))
		{
			mCounter.Reset();
			CheckGoToCouple();
		}
	}

	private void CheckGoToCouple()
	{
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return;
		}
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(21);
		if (coolTime == null || coolTime.CurTime > 0)
		{
			if (CoolDownLabel != null)
			{
				int second = coolTime.CurTime / 1000;
				CoolDownLabel.gameObject.SetActive(true);
				CoolDownLabel.text = UIUtility.TimeToString(second);
			}
		}
		else if (CoolDownLabel != null)
		{
			CoolDownLabel.gameObject.SetActive(false);
		}
	}

	private void TrySetSpouseIcon()
	{
		if (mHostPlayer == null || mHostPlayer.MarriageState == MARRIAGE_STATE.SINGLE)
		{
			return;
		}
		UEPlayerInfoCache playerInfoCache = UEGlobal.GetPlayerInfoCache();
		if (playerInfoCache == null)
		{
			return;
		}
		UEPlayerInfo playerInfo = playerInfoCache.GetPlayerInfo(mHostPlayer.SpouseId);
		if (playerInfo == null)
		{
			if (UEGlobal.GetSession() != null)
			{
				UEGlobal.GetSession().RequestPlayerBriefInfo(mHostPlayer.SpouseId);
			}
			return;
		}
		if (SpouseIcon != null)
		{
			UEUITools.SetSpriteName(SpouseIcon, UEPlayerUtil.GetHeadIcon(playerInfo.prof, playerInfo.gender));
		}
		mNoSpouseInfo = false;
	}

	private void TrySetSpouseName()
	{
		if (mHostPlayer == null)
		{
			mHostPlayer = UEGlobal.GetHostPlayer();
		}
		if (mHostPlayer == null || mHostPlayer.MarriageState == MARRIAGE_STATE.SINGLE)
		{
			return;
		}
		string playerName = UEGlobal.GetPlayerName(mHostPlayer.SpouseId, true);
		if (!string.IsNullOrEmpty(playerName))
		{
			if (SpouseNameLabel != null)
			{
				SpouseNameLabel.text = playerName;
			}
			mNoSpouseName = false;
		}
	}

	private void OnCoupleGoClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return;
		}
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(21);
		if (coolTime == null || coolTime.CurTime > 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_COUPLE_GOTO_COOLDOWN"));
			return;
		}
		if ((mHostPlayer != null && mHostPlayer.BindMode == BIND_MODE.BIND_HUG) || mHostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_COUPLE_TRANFER"));
			return;
		}
		if (mHostPlayer.IsInParade())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_PARADE_FORBIT"));
			return;
		}
		if (mHostPlayer.IsPathMoving())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COUPLE_GO_ERRO_PATHMOVE"));
			return;
		}
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		UEGlobal.GetUIMan().CloseDialog<DlgHostMain>();
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		if (progerssMan != null)
		{
			progerssMan.Show(UEProgressMan.DlgProgressType.CoupleTrans, 0f, hostMerry.GetCurMarryTransProgressSec(), true, true, () =>
			{
				UEC2SCmd.GOTOCouple();
			});
		}
	}
}
