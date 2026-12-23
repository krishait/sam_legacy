public class UIDataCompose : UIDataBase
{
	public string name;

	public int lv;

	public string warriorEquips;

	public string demonEquips;

	public string mageEquips;

	public string dangerEquips;

	public string archerEquips;

	public string duelistEquips;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		lv = ReadInt();
		warriorEquips = ReadString();
		demonEquips = ReadString();
		mageEquips = ReadString();
		dangerEquips = ReadString();
		archerEquips = ReadString();
		duelistEquips = ReadString();
		return true;
	}
}
