public class UIDataLeaguePower : UIDataBase
{
	public string name;

	public int chairman;

	public int vice_chairman;

	public int law_man;

	public int elite;

	public int member;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		chairman = ReadInt();
		vice_chairman = ReadInt();
		law_man = ReadInt();
		elite = ReadInt();
		member = ReadInt();
		return true;
	}
}
