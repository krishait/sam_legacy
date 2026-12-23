public class UIDataHomeFurniture : UIDataBase
{
	public int SpecialType;

	public int DetailType;

	public uint DataID;

	public bool isDefault;

	protected override bool ReadData()
	{
		base.ReadData();
		SpecialType = ReadInt();
		DetailType = ReadInt();
		DataID = ReadUInt();
		isDefault = ((ReadUInt() != 0) ? true : false);
		return true;
	}
}
