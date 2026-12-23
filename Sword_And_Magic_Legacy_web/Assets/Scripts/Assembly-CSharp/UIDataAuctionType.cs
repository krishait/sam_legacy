public class UIDataAuctionType : UIDataBase
{
	public string name;

	public int type1;

	public int type2;

	public int type3;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		type1 = ReadInt();
		type2 = ReadInt();
		type3 = ReadInt();
		return true;
	}
}
