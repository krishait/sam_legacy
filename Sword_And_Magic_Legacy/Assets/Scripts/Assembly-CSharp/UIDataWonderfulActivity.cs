public class UIDataWonderfulActivity : UIDataBase
{
	public string texturePath;

	public string title1;

	public string title2;

	public int linkId;

	public int activityId;

	protected override bool ReadData()
	{
		base.ReadData();
		texturePath = ReadString();
		title1 = ReadStringByID();
		title2 = ReadStringByID();
		linkId = ReadInt();
		activityId = ReadInt();
		return true;
	}
}
