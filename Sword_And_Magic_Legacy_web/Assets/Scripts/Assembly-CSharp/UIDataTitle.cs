public class UIDataTitle : UIDataBase
{
	public string name;

	public int titleID;

	public string imgPath;

	public string unlock;

	public string timeLimit;

	public int titleType;

	public string titleColor;

	public int titleFightPower;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		titleID = ReadInt();
		imgPath = ReadString();
		unlock = ReadStringByID();
		timeLimit = ReadStringByID();
		titleType = ReadInt();
		titleColor = ReadString();
		titleFightPower = ReadInt();
		return true;
	}
}
