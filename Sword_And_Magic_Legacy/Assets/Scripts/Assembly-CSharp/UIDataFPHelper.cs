public class UIDataFPHelper : UIDataBase
{
	public string name;

	public int level;

	public int equipFP;

	public float equipFPWeight;

	public int equipFPStarLength;

	public int skillFP;

	public float skillFPWeight;

	public int skillFPStarLength;

	public int servantFP;

	public float servantFPWeight;

	public int servantFPStarLength;

	public int mountFP;

	public float mountFPWeight;

	public int mountFPStarLength;

	public int wingFP;

	public float wingFPWeight;

	public int wingFPStarLength;

	public int gemFP;

	public float gemFPWeight;

	public int gemFPStarLength;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		level = ReadInt();
		equipFP = ReadInt();
		equipFPWeight = ReadFloat();
		equipFPStarLength = ReadInt();
		skillFP = ReadInt();
		skillFPWeight = ReadFloat();
		skillFPStarLength = ReadInt();
		servantFP = ReadInt();
		servantFPWeight = ReadFloat();
		servantFPStarLength = ReadInt();
		mountFP = ReadInt();
		mountFPWeight = ReadFloat();
		mountFPStarLength = ReadInt();
		wingFP = ReadInt();
		wingFPWeight = ReadFloat();
		wingFPStarLength = ReadInt();
		gemFP = ReadInt();
		gemFPWeight = ReadFloat();
		gemFPStarLength = ReadInt();
		return true;
	}
}
