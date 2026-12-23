public class UIDataDailyTask : UIDataBase
{
	public string name;

	public int taskID;

	public string des;

	public string finished_name;

	public int help_type;

	public string help_content;

	public int task_type;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		taskID = ReadInt();
		des = ReadStringByID();
		finished_name = ReadStringByID();
		help_type = ReadInt();
		help_content = ReadString();
		task_type = ReadInt();
		return true;
	}
}
