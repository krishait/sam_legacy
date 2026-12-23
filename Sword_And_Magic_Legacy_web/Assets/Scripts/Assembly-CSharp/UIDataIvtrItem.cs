public class UIDataIvtrItem : UIDataBase
{
	public string name;

	public uint tid;

	public string desc;

	public string extraDesc;

	public int level;

	public int getWay1;

	public string getWayDesc1;

	public int getWay2;

	public string getWayDesc2;

	public int getWay3;

	public string getWayDesc3;

	public int getWay4;

	public string getWayDesc4;

	public int useWay1;

	public string useWayDesc1;

	public int useWay2;

	public string useWayDesc2;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		tid = ReadUInt();
		desc = ReadStringByID();
		extraDesc = ReadStringByID();
		level = ReadInt();
		getWay1 = ReadInt();
		getWayDesc1 = ReadStringByID();
		getWay2 = ReadInt();
		getWayDesc2 = ReadStringByID();
		getWay3 = ReadInt();
		getWayDesc3 = ReadStringByID();
		getWay4 = ReadInt();
		getWayDesc4 = ReadStringByID();
		useWay1 = ReadInt();
		useWayDesc1 = ReadStringByID();
		useWay2 = ReadInt();
		useWayDesc2 = ReadStringByID();
		return true;
	}
}
