public class UIDataHomeFurnitureUpgrade : UIDataBase
{
	public uint upgradeTid;

	protected override bool ReadData()
	{
		base.ReadData();
		upgradeTid = ReadUInt();
		return true;
	}
}
