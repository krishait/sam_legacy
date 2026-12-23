public class UIDataAdventure : UIDataBase
{
	public string name;

	public string bg_name;

	public int simple_id;

	public string simple_award_des1;

	public string simple_award_des2;

	public string simple_award_des3;

	public int hard_id;

	public string hard_award_des1;

	public string hard_award_des2;

	public string hard_award_des3;

	public int simple_award_fp;

	public int hard_award_fp;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		bg_name = ReadString();
		simple_id = ReadInt();
		simple_award_des1 = ReadStringByID();
		simple_award_des2 = ReadStringByID();
		simple_award_des3 = ReadStringByID();
		hard_id = ReadInt();
		hard_award_des1 = ReadStringByID();
		hard_award_des2 = ReadStringByID();
		hard_award_des3 = ReadStringByID();
		simple_award_fp = ReadInt();
		hard_award_fp = ReadInt();
		return true;
	}
}
