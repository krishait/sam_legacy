public class DlgGuidNewSkillCtrl : DlgPanel
{
	public override void OnInit()
	{
		base.OnInit();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.EnterPrepareFighting();
		}
		GetDialog<DlgSkillPreview>().Show();
		GetDialog<DlgGuidNewSkill>().Show();
	}
}
