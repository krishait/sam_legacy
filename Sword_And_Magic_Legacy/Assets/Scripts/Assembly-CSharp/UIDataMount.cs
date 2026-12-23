public class UIDataMount : UIDataBase
{
	public string name;

	public uint tid;

	public float scale;

	public float yOffset;

	public string desc;

	public string unlockDes1;

	public string unlockDes2;

	public string unlockDes3;

	public int disPlayType;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		scale = ReadFloat();
		yOffset = ReadFloat();
		desc = ReadStringByID();
		unlockDes1 = ReadStringByID();
		unlockDes2 = ReadStringByID();
		unlockDes3 = ReadStringByID();
		disPlayType = ReadInt();
		return true;
	}
}
