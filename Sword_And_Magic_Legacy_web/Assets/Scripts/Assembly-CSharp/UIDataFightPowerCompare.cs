public class UIDataFightPowerCompare : UIDataBase
{
	public int fightPowerType;

	public string name;

	public int type;

	public int fromIndex;

	protected override bool ReadData()
	{
		base.ReadData();
		fightPowerType = ReadInt();
		name = ReadStringByID();
		type = ReadInt();
		fromIndex = ReadInt();
		return true;
	}
}
