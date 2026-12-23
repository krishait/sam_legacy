public class UIDataBountyTaskTarget : UIDataBase
{
	public string name;

	public string bgIcon;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		bgIcon = ReadString();
		return true;
	}
}
