public class UIDataHomeFurnitureSuit : UIDataBase
{
	public uint suitTid;

	protected override bool ReadData()
	{
		base.ReadData();
		suitTid = ReadUInt();
		return true;
	}
}
