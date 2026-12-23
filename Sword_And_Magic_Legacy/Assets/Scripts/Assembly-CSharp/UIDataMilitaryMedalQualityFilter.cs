public class UIDataMilitaryMedalQualityFilter : UIDataBase
{
	public int quality;

	protected override bool ReadData()
	{
		base.ReadData();
		quality = ReadInt();
		return true;
	}
}
