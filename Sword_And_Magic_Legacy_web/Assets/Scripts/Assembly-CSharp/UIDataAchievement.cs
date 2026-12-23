public class UIDataAchievement : UIDataBase
{
	public string name;

	public string typeIcon;

	public int type;

	public string included_sub_category;

	public string included_achievements;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		typeIcon = ReadString();
		type = ReadInt();
		included_sub_category = ReadString();
		included_achievements = ReadString();
		return true;
	}
}
