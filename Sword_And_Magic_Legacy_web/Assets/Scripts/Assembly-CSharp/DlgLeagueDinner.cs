public class DlgLeagueDinner : DlgLeagueActivityBase
{
	public UILabel Level;

	public UILabel CostCash;

	public DlgButton DonateBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (DonateBtn != null)
		{
			DonateBtn.SetOnClickCallback(DonateBtnOnClick);
		}
	}

	private void DonateBtnOnClick()
	{
		UEC2SCmd.LeagueDinnerDonate();
	}

	public override void Refresh()
	{
		base.Refresh();
		UELeagueDinner uELeagueDinner = mLeagueActivity as UELeagueDinner;
		if (uELeagueDinner != null)
		{
			if (Level != null)
			{
				Level.text = UIUtility.GetLevelText(uELeagueDinner.GetDinnerLevel());
			}
			if (CostCash != null)
			{
				CostCash.text = uELeagueDinner.GetDonateCost().ToString();
			}
		}
	}
}
