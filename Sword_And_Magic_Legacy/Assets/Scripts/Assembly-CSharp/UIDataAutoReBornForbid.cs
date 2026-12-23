public class UIDataAutoReBornForbid : UIDataBase
{
	public int InstanceId;

	public float x;

	public float y;

	public float z;

	public float Distance;

	protected override bool ReadData()
	{
		base.ReadData();
		InstanceId = ReadInt();
		x = ReadFloat();
		y = ReadFloat();
		z = ReadFloat();
		Distance = ReadFloat();
		return true;
	}
}
