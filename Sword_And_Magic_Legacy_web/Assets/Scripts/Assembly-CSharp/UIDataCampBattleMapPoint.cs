public class UIDataCampBattleMapPoint : UIDataBase
{
	public string pointName;

	public float PosX;

	public float PosZ;

	public string Icon;

	public int PointType;

	public int Index;

	public int ShowType;

	public int ShowInList;

	public int FindPath;

	protected override bool ReadData()
	{
		base.ReadData();
		pointName = ReadStringByID();
		PosX = ReadFloat();
		PosZ = ReadFloat();
		Icon = ReadString();
		PointType = ReadInt();
		Index = ReadInt();
		ShowType = ReadInt();
		ShowInList = ReadInt();
		FindPath = ReadInt();
		return true;
	}
}
