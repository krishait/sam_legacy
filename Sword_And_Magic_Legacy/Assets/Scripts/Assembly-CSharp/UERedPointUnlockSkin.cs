using System.Collections.Generic;

public class UERedPointUnlockSkin : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.GetHostPlayer() != null && UEGlobal.IsLimited(lstRedPointLevel[0].skin_limit))
		{
			return false;
		}
		if (UEGlobal.GetUserSkin() != null)
		{
			return UEGlobal.GetUserSkin().CanUnlockSkin(UEHostUserSkin.SKINTYPE.SKIN);
		}
		return false;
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
			AddBtn(dialog3.GetSkinTab());
		}
		DlgSkinSecondTitle dialog4 = UEGlobal.GetUIMan().GetDialog<DlgSkinSecondTitle>();
		if (dialog4 != null)
		{
			AddBtn(dialog4.GetSkinTab());
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
