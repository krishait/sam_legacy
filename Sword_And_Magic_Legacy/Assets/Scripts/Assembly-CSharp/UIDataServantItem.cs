public class UIDataServantItem : UIDataBase
{
	public string name;

	public uint tid;

	public string desc;

	public float yOffset;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		desc = ReadStringByID();
		yOffset = ReadFloat();
		return true;
	}
}
