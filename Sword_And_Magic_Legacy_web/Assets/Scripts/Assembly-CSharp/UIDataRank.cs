public class UIDataRank : UIDataBase
{
	public string name;

	public int type;

	public int fromIndex;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		type = ReadInt();
		fromIndex = ReadInt();
		return true;
	}
}
