public class UIDataWing : UIDataBase
{
	public string name;

	public uint tid;

	public float scale;

	public float yOffset;

	public string desc;

	public uint level;

	public int disPlayType;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		scale = ReadFloat();
		yOffset = ReadFloat();
		desc = ReadString();
		level = ReadUInt();
		disPlayType = ReadInt();
		return true;
	}
}
