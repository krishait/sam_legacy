public class UIDataBountyTask : UIDataBase
{
	public string name;

	public int taskID;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		taskID = ReadInt();
		return true;
	}
}
