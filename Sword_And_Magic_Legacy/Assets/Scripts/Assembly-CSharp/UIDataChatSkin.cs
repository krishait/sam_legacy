public class UIDataChatSkin : UIDataBase
{
	public int tid;

	public string desc;

	public string desc2;

	protected override bool ReadData()
	{
		base.ReadData();
		tid = ReadInt();
		desc = ReadStringByID();
		desc2 = ReadStringByID();
		return true;
	}
}
