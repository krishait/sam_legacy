public class UIDataHomeLandObj : UIDataBase
{
	public int type;

	public uint dateId;

	public string modelPath;

	public float px;

	public float py;

	public float pz;

	public float rx;

	public float ry;

	public float rz;

	protected override bool ReadData()
	{
		base.ReadData();
		type = ReadInt();
		modelPath = ReadString();
		dateId = ReadUInt();
		px = ReadFloat();
		py = ReadFloat();
		pz = ReadFloat();
		rx = ReadFloat();
		ry = ReadFloat();
		rz = ReadFloat();
		return true;
	}
}
