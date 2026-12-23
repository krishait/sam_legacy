public class UIDataLoadingTip : UIDataBase
{
	public string name;

	public int img;

	public string Tip;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		img = ReadInt();
		Tip = ReadStringByID();
		return true;
	}
}
