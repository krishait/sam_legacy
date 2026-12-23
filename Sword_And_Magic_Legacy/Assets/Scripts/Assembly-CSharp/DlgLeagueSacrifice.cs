using UnityEngine;

public class DlgLeagueSacrifice : DlgPanel
{
	public UILabel ResetTimeLabel;

	public DlgButton HelpBtn;

	public DlgButton SacrificeBtn;

	public DlgTabView AltarView;

	public DlgInventoryItem SacrificeAward;

	public DlgButton SacrificeAwardBtn;

	public DlgInventoryItem FinalAward;

	public DlgButton FinalBtn;

	private UEGSS2CSacrifiteData.AltarData[] mAltarInfos;

	private long mRefreshTime;

	private int mSelectIndex = -1;

	private UECounter mCount;

	private UESacrificeMan mSacrificeMan;

	public override void OnInit()
	{
		base.Init();
		mSacrificeMan = UEGlobal.GetSacrificeMan();
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Sacrifice, false);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpClickHandler);
		}
		if (SacrificeBtn != null)
		{
			SacrificeBtn.SetOnClickCallback(SacrificeClickHandler);
		}
		if (SacrificeAwardBtn != null)
		{
			SacrificeAwardBtn.SetOnClickCallback(SacrificeAwardClickHandler);
		}
		if (FinalBtn != null)
		{
			FinalBtn.SetOnClickCallback(AllAwardClickHandler);
		}
		if (mSacrificeMan != null && mSacrificeMan.AltarInfo == null)
		{
			UEC2SCmd.GetSacrificeData();
		}
		mCount = new UECounter();
		mCount.period = 1000u;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			UEIvtrItem item = ((UEGlobal.GetSacrificeMan() == null) ? null : UEGlobal.GetSacrificeMan().GetSacrificeAward((uint)specialIDConfig.extra_altar_award_task_id));
			if (FinalAward != null)
			{
				FinalAward.SetItem(item);
			}
		}
		RefreshInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!(AltarView != null))
		{
			return;
		}
		for (int i = 0; i < AltarView.GetCellCount(); i++)
		{
			DlgGridCell cell = AltarView.GetCell(i);
			if (cell != null)
			{
				DlgLeagueSacrificeCell component = cell.GetComponent<DlgLeagueSacrificeCell>();
				if (component != null)
				{
					component.RefreshHaveNum();
				}
			}
		}
	}

	public void RefreshInfo()
	{
		if (mSacrificeMan == null || mSacrificeMan.AltarInfo == null)
		{
			return;
		}
		mRefreshTime = mSacrificeMan.mRefreshTime;
		RefreshTime();
		mAltarInfos = mSacrificeMan.AltarInfo;
		if (mSelectIndex == -1)
		{
			for (int i = 0; i < mAltarInfos.Length; i++)
			{
				if (mAltarInfos[i].status == 0)
				{
					mSelectIndex = i;
					break;
				}
			}
			if (mSelectIndex == -1)
			{
				mSelectIndex = mAltarInfos.Length - 1;
			}
		}
		if (AltarView != null)
		{
			AltarView.Init(mAltarInfos.Length, AltarCellCreate, AltarCellSelect);
			AltarView.UpdateView(mSelectIndex);
		}
	}

	public void RefreshTime()
	{
		if (mRefreshTime == 0)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		int num = UEGlobal.GetGame().GetServGMTTime() - (int)mRefreshTime;
		int sacrifice_refresh_interval = specialIDConfig.sacrifice_refresh_interval;
		if (num < sacrifice_refresh_interval)
		{
			if (ResetTimeLabel != null)
			{
				ResetTimeLabel.text = UIUtility.TimeToString(sacrifice_refresh_interval - num);
			}
		}
		else
		{
			mRefreshTime = 0L;
		}
	}

	private void AltarCellCreate(DlgGridCell cell, int index)
	{
		DlgLeagueSacrificeCell component = cell.GetComponent<DlgLeagueSacrificeCell>();
		if (component != null)
		{
			component.Init(mAltarInfos[index]);
		}
	}

	private void AltarCellSelect(DlgGridCell cell, int index)
	{
		UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
		if (sacrificeMan == null)
		{
			return;
		}
		ALTAR_CONFIG altarConfigByIndex = sacrificeMan.GetAltarConfigByIndex(index);
		if (altarConfigByIndex != null)
		{
			mSelectIndex = index;
			UEIvtrItem sacrificeAward = sacrificeMan.GetSacrificeAward((uint)altarConfigByIndex.AwardTaskId);
			if (SacrificeAward != null)
			{
				SacrificeAward.SetItem(sacrificeAward);
			}
			RefreshBtn();
		}
	}

	private void RefreshBtn()
	{
		if (mAltarInfos != null && mSelectIndex >= 0 && mSelectIndex < mAltarInfos.Length)
		{
			bool flag = mAltarInfos[mSelectIndex].status != 0;
			if (SacrificeBtn != null)
			{
				SacrificeBtn.SetEnable(!flag, flag);
				SacrificeBtn.SetGray(flag);
			}
			if (HelpBtn != null)
			{
				HelpBtn.SetEnable(!flag);
				HelpBtn.SetGray(flag);
			}
		}
	}

	private void HelpClickHandler()
	{
		if (UEGlobal.IsLimited(58))
		{
			UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(58));
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(20);
			if (coolTime != null && coolTime.CurTime > 0)
			{
				int second = coolTime.CurTime / 1000;
				string arg = UIUtility.TimeToString(second);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("SACRIFICE_HELP_CD"), arg));
				return;
			}
		}
		UEC2SCmd.ReleaseSacrificeHelpInfo(mSelectIndex);
	}

	private void SacrificeClickHandler()
	{
		if (UEGlobal.GetDataMan() == null || mAltarInfos == null || (mSelectIndex < 0 && mSelectIndex >= mAltarInfos.Length) || mAltarInfos[mSelectIndex].status != 0)
		{
			return;
		}
		if (UEGlobal.IsLimited(58))
		{
			UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(58));
			return;
		}
		DATA_TYPE dt;
		SACRIFICE_CONFIG sACRIFICE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mAltarInfos[mSelectIndex].sacrificeCfgId, ID_SPACE.ID_SPACE_CONFIG, out dt) as SACRIFICE_CONFIG;
		if (sACRIFICE_CONFIG != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)sACRIFICE_CONFIG.info.ItemId) : 0);
			if (num < sACRIFICE_CONFIG.info.ItemCount)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_ERRO_NOTENOUGH_ITEM"));
				return;
			}
		}
		UEC2SCmd.Sacrifice(mSelectIndex);
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCount != null && mCount.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			RefreshTime();
		}
	}

	public void CompleteAltar(int index, long helper, UESacrificeMan.SacrificeState status)
	{
		if (AltarView == null || mAltarInfos == null || (index < 0 && index >= mAltarInfos.Length))
		{
			return;
		}
		mAltarInfos[index].helper = helper;
		mAltarInfos[index].status = (byte)status;
		RefreshBtn();
		for (int i = 0; i < AltarView.GetCellCount(); i++)
		{
			DlgGridCell cell = AltarView.GetCell(i);
			if (!(cell != null))
			{
				continue;
			}
			DlgLeagueSacrificeCell component = cell.GetComponent<DlgLeagueSacrificeCell>();
			if (component != null)
			{
				component.RefreshHaveNum();
				if (i == index)
				{
					component.CompleteSacrifice(helper, status);
				}
			}
		}
	}

	private void SacrificeAwardClickHandler()
	{
		if (SacrificeAward != null)
		{
			UIUtility.ShowIvtrItemHover(SacrificeAward.IvtrItem);
		}
	}

	private void AllAwardClickHandler()
	{
		if (FinalAward != null)
		{
			UIUtility.ShowIvtrItemHover(FinalAward.IvtrItem);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mAltarInfos = null;
	}
}
