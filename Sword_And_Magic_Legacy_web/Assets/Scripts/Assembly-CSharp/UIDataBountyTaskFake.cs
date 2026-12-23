public class UIDataBountyTaskFake : UIDataBase
{
	public string name;

	public int taskId;

	public int adventureLV;

	public string bgIcon;

	public int traceCondition;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		taskId = ReadInt();
		adventureLV = ReadInt();
		bgIcon = ReadString();
		traceCondition = ReadInt();
		return true;
	}
}
