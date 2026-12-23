public class UIDataDailyTaskConf : UIDataBase
{
	public string name;

	public string idList;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		idList = ReadString();
		return true;
	}
}
