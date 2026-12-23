public class UIDataArena3v3Title : UIDataBase
{
	public string name;

	public int titleId;

	public string iconSp;

	public int starLv;

	public string rank;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		titleId = ReadInt();
		iconSp = ReadString();
		starLv = ReadInt();
		rank = ReadString();
		return true;
	}
}
