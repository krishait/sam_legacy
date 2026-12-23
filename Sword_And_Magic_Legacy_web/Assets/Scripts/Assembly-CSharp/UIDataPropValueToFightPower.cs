public class UIDataPropValueToFightPower : UIDataBase
{
	private string TypeName;

	public float ValueToFightPower;

	protected override bool ReadData()
	{
		base.ReadData();
		TypeName = ReadString();
		ValueToFightPower = ReadFloat();
		return true;
	}
}
