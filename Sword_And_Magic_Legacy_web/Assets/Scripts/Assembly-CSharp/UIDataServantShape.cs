public class UIDataServantShape : UIDataBase
{
	public string name;

	public uint tid;

	public uint awake_tid;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		awake_tid = ReadUInt();
		return true;
	}
}
