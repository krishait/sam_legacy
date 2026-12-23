public class UIDataAutoMatch : UIDataBase
{
	public string DungeonName;

	public uint DungeonId;

	public int DefaultCheckMinLv;

	public int DefaultCheckMaxLv;

	public int ShowMinLv;

	public int ShowMaxLv;

	public string Desc;

	public int StartNum;

	protected override bool ReadData()
	{
		base.ReadData();
		DungeonName = ReadString();
		DungeonId = ReadUInt();
		DefaultCheckMinLv = ReadInt();
		DefaultCheckMaxLv = ReadInt();
		ShowMinLv = ReadInt();
		ShowMaxLv = ReadInt();
		Desc = ReadStringByID();
		StartNum = ReadInt();
		return true;
	}
}
