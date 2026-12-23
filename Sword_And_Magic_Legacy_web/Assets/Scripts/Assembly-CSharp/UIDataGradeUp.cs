public class UIDataGradeUp : UIDataBase
{
	public string name;

	public int level;

	public string imgName0;

	public string imgName1;

	public string imgName2;

	public string imgName3;

	public string imgName4;

	public string imgName5;

	public int operationID0;

	public int operationID1;

	public int operationID2;

	public int operationID3;

	public int operationID4;

	public int operationID5;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		level = ReadInt();
		imgName0 = ReadString();
		imgName1 = ReadString();
		imgName2 = ReadString();
		imgName3 = ReadString();
		imgName4 = ReadString();
		imgName5 = ReadString();
		operationID0 = ReadInt();
		operationID1 = ReadInt();
		operationID2 = ReadInt();
		operationID3 = ReadInt();
		operationID4 = ReadInt();
		operationID5 = ReadInt();
		return true;
	}
}
