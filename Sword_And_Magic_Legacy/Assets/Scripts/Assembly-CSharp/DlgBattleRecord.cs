public class DlgBattleRecord : DlgChild
{
	public UILabel KillLable;

	public UILabel DeathLabel;

	public UILabel PointLabel;

	public UISlider AttackProgress;

	public UILabel AttackLabel;

	public UISlider DefenceProgress;

	public UILabel DefenceLabel;

	public UILabel AttackKillLable;

	public UILabel DefenceKillLabel;

	public DlgButton AttackButton;

	public DlgButton DefenceButton;

	public override void OnInit()
	{
		base.OnInit();
		UpdateInfo();
		if (AttackButton != null)
		{
			AttackButton.SetOnClickCallback(AttackClickHandler);
		}
		if (DefenceButton != null)
		{
			DefenceButton.SetOnClickCallback(DefenceClickHandler);
		}
	}

	private void AttackClickHandler()
	{
		DlgBattleRank dlgBattleRank = UEGlobal.GetUIMan().OpenDialog<DlgBattleRank>();
		if (dlgBattleRank != null)
		{
			dlgBattleRank.SetFaction(UEBattleMan.BATTLE_FACTION.ATTACK);
		}
		UEC2SCmd.GetBattleInfo();
	}

	private void DefenceClickHandler()
	{
		DlgBattleRank dlgBattleRank = UEGlobal.GetUIMan().OpenDialog<DlgBattleRank>();
		if (dlgBattleRank != null)
		{
			dlgBattleRank.SetFaction(UEBattleMan.BATTLE_FACTION.DEFENCE);
		}
		UEC2SCmd.GetBattleInfo();
	}

	public void UpdateInfo()
	{
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan != null)
		{
			if (KillLable != null)
			{
				KillLable.text = battleMan.Kill_player_num.ToString();
			}
			if (DeathLabel != null)
			{
				DeathLabel.text = battleMan.Death_num.ToString();
			}
			if (PointLabel != null)
			{
				PointLabel.text = battleMan.Score.ToString();
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			BATTLE_FIELD_CONFIG battleFieldConfig = battleMan.GetBattleFieldConfig(6899u);
			if (battleFieldConfig != null)
			{
				num = battleFieldConfig.win_score;
			}
			num2 = ((battleMan.AttackerScore <= num) ? battleMan.AttackerScore : num);
			num3 = ((battleMan.DefencerScore <= num) ? battleMan.DefencerScore : num);
			if (AttackLabel != null)
			{
				AttackLabel.text = num2 + "/" + num;
			}
			if (AttackProgress != null)
			{
				AttackProgress.value = (float)num2 / (float)num;
			}
			if (DefenceLabel != null)
			{
				DefenceLabel.text = num3 + "/" + num;
			}
			if (DefenceProgress != null)
			{
				DefenceProgress.value = (float)num3 / (float)num;
			}
			if (AttackKillLable != null)
			{
				AttackKillLable.text = battleMan.AttackerKillPlayerNum.ToString();
			}
			if (DefenceKillLabel != null)
			{
				DefenceKillLabel.text = battleMan.DefencerKillPlayerNum.ToString();
			}
		}
	}
}
