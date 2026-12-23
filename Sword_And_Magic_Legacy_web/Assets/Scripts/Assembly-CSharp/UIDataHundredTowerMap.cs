public class UIDataHundredTowerMap : UIDataBase
{
	public int mapId;

	public string bgPath;

	public string name;

	protected override bool ReadData()
	{
		base.ReadData();
		mapId = ReadInt();
		bgPath = ReadString();
		name = ReadString();
		return true;
	}
}
