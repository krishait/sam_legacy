public class UIDataFightPointConf : UIDataBase
{
	public string name;

	public int taskID;

	public string icon;

	public string title;

	public string desc;

	public int lv_Num;

	public string taskErroDes;

	public int type;

	public int fromIndex;

	public int link_Num;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		taskID = ReadInt();
		icon = ReadString();
		title = ReadStringByID();
		desc = ReadStringByID();
		lv_Num = ReadInt();
		taskErroDes = ReadStringByID();
		type = ReadInt();
		fromIndex = ReadInt();
		link_Num = ReadInt();
		return true;
	}
}
