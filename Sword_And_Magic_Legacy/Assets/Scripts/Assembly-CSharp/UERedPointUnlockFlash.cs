using System.Collections.Generic;

public class UERedPointUnlockFlash : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].flash_limit))
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.MaxActiveEffectLvl >= hostPlayer.MaxEffectLvl)
		{
			return false;
		}
		return true;
	}

	protected override void SetRedPointBtns()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			AddBtn(dialog._openMainButtons);
		}
		DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog2 != null)
		{
			AddBtn(dialog2.ButtonSkin);
		}
		DlgSkinMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgSkinMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3.GetFlashTab());
		}
		DlgFlashSecondTitle dialog4 = UEGlobal.GetUIMan().GetDialog<DlgFlashSecondTitle>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetFlashTab());
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
