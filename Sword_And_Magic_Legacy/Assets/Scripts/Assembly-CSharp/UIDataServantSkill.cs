public class UIDataServantSkill : UIDataBase
{
	public string name;

	public uint tid;

	public string useDesc;

	public string descNum;

	public string compDesc;

	public string compDescNum;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		useDesc = ReadStringByID();
		descNum = ReadString();
		compDesc = ReadStringByID();
		compDescNum = ReadString();
		return true;
	}
}
