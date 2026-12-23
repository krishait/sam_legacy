public class DlgLeaguePowerRightCell : DlgGridCell
{
	public DlgCheckBox CheckBox;

	private CasteRight mCasteRight;

	public override void OnInit()
	{
		base.OnInit();
		if (CheckBox != null)
		{
			CheckBox.SetOnCheckCallback(OnChecked);
		}
	}

	private void OnChecked(bool isChecked)
	{
		if (UEGlobal.GetHostPlayer() != null && mCasteRight != null)
		{
			LEAGUE_CASTES leagueCaste = UEGlobal.GetHostPlayer().LeagueCaste;
			if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_PRIVILEGE))
			{
				string casteName = UELeagueUtils.GetCasteName(UELeagueDef.LEAGUE_RIGTH_DICT[6, 3]);
				CheckBox.SetChecked(!isChecked, false);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_POWER_CASTE_LOWER_PRIVILEGE"), casteName));
			}
			else if (leagueCaste <= mCasteRight.Caste)
			{
				CheckBox.SetChecked(!isChecked, false);
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_POWER_CASTE_OP_ILLEGAL"));
			}
			else if (isChecked && mCasteRight.IsLowerThanMin())
			{
				CheckBox.SetChecked(!isChecked, false);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_POWER_CASTE_LOWER_BOND"), UELeagueUtils.GetCasteName((int)mCasteRight.GetMinCaste())));
			}
			else if (isChecked && mCasteRight.IsHigherThanMax())
			{
				CheckBox.SetChecked(!isChecked, false);
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_POWER_CASTE_UPPER_BOND"), UELeagueUtils.GetCasteName((int)mCasteRight.GetMaxCaste())));
			}
			else
			{
				mCasteRight.SetModifiedRight(isChecked);
			}
		}
	}

	public void SetRight(CasteRight casteRight)
	{
		mCasteRight = casteRight;
		if (!(CheckBox != null) || mCasteRight == null)
		{
			return;
		}
		CheckBox.SetChecked(mCasteRight.HasRight(LeagueRightType.Saved), false);
		if (mCasteRight.GetLeagueRight().CanEdit())
		{
			if (!mCasteRight.HasRight(LeagueRightType.Limit))
			{
				CheckBox.Show(false);
			}
			else
			{
				CheckBox.SetEnable(true);
			}
		}
		else if (!mCasteRight.GetLeagueRight().IsEditable())
		{
			CheckBox.SetEnable(false);
		}
		else if (!mCasteRight.HasRight(LeagueRightType.Limit))
		{
			CheckBox.Show(false);
		}
		else
		{
			CheckBox.SetEnable(true);
		}
	}
}
