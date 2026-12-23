public class UIDataSkin : UIDataBase
{
	public string name;

	public uint tid;

	public uint level;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		level = ReadUInt();
		return true;
	}
}
