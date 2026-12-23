internal class DlgFightPointCell : DlgScrollCell
{
	public UILabel FightPointNameLabel;

	public UILabel FightPointValueLabel;

	public UILabel starDecLabel;

	public DlgGridView starsGirdView;

	private int starsNum;

	public void Init(UEFightPowerMan.FPType mFPType, float mFightValue)
	{
		UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();
		if (fightPowerMan != null)
		{
			starsNum = fightPowerMan.getStarNum(mFPType);
			string text = string.Empty;
			switch (mFPType)
			{
			case UEFightPowerMan.FPType.EQUIP:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_EQUIP");
				break;
			case UEFightPowerMan.FPType.GEM:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_GEM");
				break;
			case UEFightPowerMan.FPType.MOUNT:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_MOUNT");
				break;
			case UEFightPowerMan.FPType.SERVANT:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_SERVANT");
				break;
			case UEFightPowerMan.FPType.SKILL:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_SKILL");
				break;
			case UEFightPowerMan.FPType.WING:
				text = UEGlobal.GetString("FIGHT_POWER_HELPER_WING");
				break;
			}
			if (starsGirdView != null)
			{
				starsGirdView.Init(5, OnCreateStar);
				starsGirdView.UpdateView();
			}
			if (FightPointNameLabel != null)
			{
				FightPointNameLabel.text = text;
			}
			if (FightPointValueLabel != null)
			{
				FightPointValueLabel.text = fightPowerMan.getFightMyPower(mFPType).ToString();
			}
			if (starDecLabel != null)
			{
				starDecLabel.text = UEGlobal.GetString("FIGHT_POWER_HELPER_STAR_" + starsNum);
			}
		}
	}

	private void OnCreateStar(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		if (cellComponent != null)
		{
			if (index < starsNum)
			{
				cellComponent.gameObject.SetActive(true);
			}
			else
			{
				cellComponent.gameObject.SetActive(false);
			}
		}
	}
}
