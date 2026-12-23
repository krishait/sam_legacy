public class UIDataFeederTask : UIDataBase
{
	public int task_id;

	protected override bool ReadData()
	{
		base.ReadData();
		task_id = ReadInt();
		return true;
	}
}
