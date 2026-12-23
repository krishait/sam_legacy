public class UIDataChaosWar : UIDataBase
{
	public int param;

	public int ArenaId;

	public float x;

	public float y;

	public float z;

	public float length;

	public float width;

	protected override bool ReadData()
	{
		base.ReadData();
		param = ReadInt();
		ArenaId = ReadInt();
		x = ReadFloat();
		y = ReadFloat();
		z = ReadFloat();
		length = ReadFloat();
		width = ReadFloat();
		return true;
	}
}
