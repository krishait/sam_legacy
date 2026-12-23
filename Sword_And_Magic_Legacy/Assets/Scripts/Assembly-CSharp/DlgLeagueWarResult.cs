public class DlgLeagueWarResult : DlgPanel
{
	public UILabel LeagueName;

	public UILabel Exp;

	public UILabel Score;

	public UILabel Kp;

	public DlgButton ExistBtn;

	private UEGSS2CLeagueFreeWarResult mCmd;

	public override void OnInit()
	{
		base.OnInit();
		if (ExistBtn != null)
		{
			ExistBtn.SetOnClickCallback(Close);
		}
	}

	public void SetResult(UEGSS2CLeagueFreeWarResult cmd)
	{
		mCmd = cmd;
		if (mCmd != null)
		{
			if (Exp != null)
			{
				Exp.text = mCmd.exp.ToString();
			}
			if (Score != null)
			{
				Score.text = mCmd.score.ToString();
			}
			if (Kp != null)
			{
				Kp.text = mCmd.kp.ToString();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (LeagueName != null && mCmd != null && UEGlobal.GetLeagueMan() != null)
		{
			LeagueName.text = UEGlobal.GetLeagueMan().GetLeagueName(mCmd.winner);
		}
	}
}
