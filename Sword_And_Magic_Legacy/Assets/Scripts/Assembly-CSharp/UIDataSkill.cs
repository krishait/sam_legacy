public class UIDataSkill : UIDataBase
{
	public string name;

	public uint tid;

	public string attackType;

	public string useDesc;

	public string descNum;

	public string compDesc;

	public string compDescNum;

	public string actionName;

	public string postion;

	public int resultType;

	public int useDetail;

	public string useDescDetail;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		attackType = ReadStringByID();
		useDesc = ReadStringByID();
		descNum = ReadString();
		compDesc = ReadStringByID();
		compDescNum = ReadString();
		actionName = ReadString();
		postion = ReadString();
		resultType = ReadInt();
		useDetail = ReadInt();
		useDescDetail = ReadStringByID();
		return true;
	}
}
