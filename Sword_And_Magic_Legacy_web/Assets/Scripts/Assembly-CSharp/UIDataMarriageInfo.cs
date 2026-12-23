public class UIDataMarriageInfo : UIDataBase
{
	public string MarryName;

	public string SKillName1;

	public string SkillIcon1;

	public string SkillDesc1;

	public string SKillName2;

	public string SkillIcon2;

	public string SkillDesc2;

	public string SKillName3;

	public string SkillIcon3;

	public string SkillDesc3;

	public string SKillName4;

	public string SkillIcon4;

	public string SkillDesc4;

	protected override bool ReadData()
	{
		base.ReadData();
		MarryName = ReadStringByID();
		SKillName1 = ReadStringByID();
		SkillIcon1 = ReadString();
		SkillDesc1 = ReadStringByID();
		SKillName2 = ReadStringByID();
		SkillIcon2 = ReadString();
		SkillDesc2 = ReadStringByID();
		SKillName3 = ReadStringByID();
		SkillIcon3 = ReadString();
		SkillDesc3 = ReadStringByID();
		SKillName4 = ReadStringByID();
		SkillIcon4 = ReadString();
		SkillDesc4 = ReadStringByID();
		return true;
	}
}
