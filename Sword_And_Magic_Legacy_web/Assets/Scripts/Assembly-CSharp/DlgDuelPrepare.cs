public class DlgDuelPrepare : DlgPanel
{
	private float DUEL_PREPARE_SECOND = 3f;

	public UILabel HostName;

	public UILabel EnemyName;

	public UISprite HostProfIcon;

	public UISprite EnemyProfIcon;

	public UILabel LabLeftTime;

	public override void OnInit()
	{
		base.OnInit();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (HostName != null)
			{
				HostName.text = hostPlayer.Name;
			}
			if (HostProfIcon != null)
			{
				UEUITools.SetSpriteName(HostProfIcon, UEPlayerUtil.GetHeadIcon(hostPlayer.Profession, hostPlayer.Gender));
			}
			UEPlayer player = UEGlobal.GetPlayer(hostPlayer.DuelInfo.DuelTarget);
			if (player != null)
			{
				if (EnemyName != null)
				{
					EnemyName.text = player.Name;
				}
				if (EnemyProfIcon != null)
				{
					UEUITools.SetSpriteName(EnemyProfIcon, UEPlayerUtil.GetHeadIcon(player.Profession, player.Gender));
				}
			}
		}
		Invoke("Close", DUEL_PREPARE_SECOND);
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.DuelInfo.DuelState == UEPlayer.DUEL_INFO.DUEL_STATE.STATE_PREPARE && LabLeftTime != null)
		{
			int num = (int)((float)hostPlayer.DuelInfo.DuelTimeCnt * 0.001f);
			LabLeftTime.text = num.ToString();
		}
	}
}
