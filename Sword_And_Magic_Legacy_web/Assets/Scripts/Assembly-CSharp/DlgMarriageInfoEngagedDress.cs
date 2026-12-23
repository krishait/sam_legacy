public class DlgMarriageInfoEngagedDress : DlgPanel
{
	public DlgButton NextBtn;

	public DlgButton PreBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(OnNextClick);
		}
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreClick);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			DlgSkinDemoPlayer dialog = UEGlobal.GetUIMan().GetDialog<DlgSkinDemoPlayer>();
			if (dialog != null)
			{
				dialog.Init((uint)marryConfig.marry_dressId);
				dialog.ChangeGender(hostPlayer.Gender);
			}
			DlgSkinFashion dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkinFashion>();
			if (dialog2 != null)
			{
				dialog2.Init((uint)marryConfig.marry_dressId);
			}
		}
	}

	public void RefreshSync()
	{
		DlgSkinFashion dialog = UEGlobal.GetUIMan().GetDialog<DlgSkinFashion>();
		if (dialog != null)
		{
			MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
			if (marryConfig != null)
			{
				dialog.Init((uint)marryConfig.marry_dressId);
			}
		}
	}

	private void OnNextClick()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		UEHostUserSkin userSkin = UEGlobal.GetUserSkin();
		if (marryConfig == null && userSkin == null)
		{
			return;
		}
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry == null || hostMerry.CoupleInfo == null || hostMerry.CoupleInfo.wedding_index < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_UNLOCK_DRESS"));
			return;
		}
		if (!userSkin.IsSkinUnlock((uint)marryConfig.marry_dressId))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_UNLOCK_DRESS"));
			return;
		}
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedSendInvite);
		}
	}

	private void OnPreClick()
	{
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedWeddingType);
		}
	}
}
