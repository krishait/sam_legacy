public class UIDataLevelInterval : UIDataBase
{
	public string name;

	public int lowLevel;

	public int topLevel;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		lowLevel = ReadInt();
		topLevel = ReadInt();
		return true;
	}
}
