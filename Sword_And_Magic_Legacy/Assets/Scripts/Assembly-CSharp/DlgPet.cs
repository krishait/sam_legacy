public class DlgPet : DlgPanel
{
	public override void OnInit()
	{
		base.OnInit();
		GetDialog<DlgMount>().Show();
	}
}
