public class DlgServantPropertyCell : DlgServantCell
{
	public UILabel FightValue;

	public UILabel Attack;

	public UILabel Defence;

	public UILabel Hp;

	public override void Init(UEHostServant.ServantItem item, bool isLocked)
	{
		base.Init(item, isLocked);
		FightValue.gameObject.SetActive(item != null);
		Attack.gameObject.SetActive(item != null);
		Defence.gameObject.SetActive(item != null);
		Hp.gameObject.SetActive(item != null);
		LvLabel.gameObject.SetActive(item != null);
		if (item != null)
		{
			FightValue.text = item.GetShowFightPower().ToString();
			Attack.text = item.GetShowAttack().ToString();
			Defence.text = item.GetShowDefence().ToString();
			Hp.text = item.GetShowHP().ToString();
		}
	}
}
