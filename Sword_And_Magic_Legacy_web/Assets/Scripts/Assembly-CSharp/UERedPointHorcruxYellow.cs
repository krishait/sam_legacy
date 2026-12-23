using System.Collections.Generic;

public class UERedPointHorcruxYellow : UERedPointBase
{
	private UEHostHorcrux horMan;

	private List<UIDataHorcrux> conList;

	public override bool CanShow()
	{
		if (horMan == null)
		{
			horMan = UEGlobal.GetHostHorcruxMan();
		}
		if (horMan == null)
		{
			return false;
		}
		if (conList == null)
		{
			conList = UIDataUtil.GetLstHorcrux();
		}
		if (conList == null)
		{
			return false;
		}
		for (int i = 0; i < conList.Count; i++)
		{
			UnlockHorInfo unlockHorInfoById = horMan.GetUnlockHorInfoById(conList[i].tid);
			if (unlockHorInfoById != null)
			{
				continue;
			}
			List<UnLockCondition> unlockCondition = horMan.GetUnlockCondition(conList[i].tid);
			bool flag = true;
			for (int j = 0; j < unlockCondition.Count; j++)
			{
				if (!unlockCondition[j].CanActive())
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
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
			AddBtn(dialog2._minionButton);
		}
		DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(3));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
