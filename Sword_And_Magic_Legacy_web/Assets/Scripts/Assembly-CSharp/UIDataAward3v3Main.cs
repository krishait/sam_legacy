public class UIDataAward3v3Main : UIDataBase
{
	public string name;

	public int leftTid;

	public int rightTid;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		leftTid = ReadInt();
		rightTid = ReadInt();
		return true;
	}
}
