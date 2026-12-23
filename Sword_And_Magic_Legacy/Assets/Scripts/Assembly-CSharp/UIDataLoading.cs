public class UIDataLoading : UIDataBase
{
	public string name;

	public int level;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		level = ReadInt();
		return true;
	}
}
