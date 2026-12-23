public class UIDataMilitaryTitle : UIDataBase
{
	public string name;

	public int level;

	public uint configId;

	public string iconPath;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		level = ReadInt();
		configId = ReadUInt();
		iconPath = ReadString();
		return true;
	}
}
