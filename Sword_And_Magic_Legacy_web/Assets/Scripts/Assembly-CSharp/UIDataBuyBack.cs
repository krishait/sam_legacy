public class UIDataBuyBack : UIDataBase
{
	public string name;

	public int task_id;

	public int max_times;

	public int ori_price;

	public int price;

	public string award_content_id_list;

	public string level_list;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		task_id = ReadInt();
		max_times = ReadInt();
		ori_price = ReadInt();
		price = ReadInt();
		award_content_id_list = ReadString();
		level_list = ReadString();
		return true;
	}
}
