public class UIDataGeneralLimit : UIDataBase
{
	public string name;

	public int limitLv;

	public int limitTask;

	public int limitAdventureLevel;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		limitLv = ReadInt();
		limitTask = ReadInt();
		limitAdventureLevel = ReadInt();
		return true;
	}
}
