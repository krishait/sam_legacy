public class UIDataDungeonPrize : UIDataBase
{
	public string name;

	public int prize_1;

	public int prize_2;

	public int prize_3;

	public int prize_4;

	public int prize_5;

	public int prize_6;

	public int prize_7;

	public int prize_8;

	public int prize_9;

	public int prize_10;

	public int prize_11;

	public int prize_12;

	public string notes;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		prize_1 = ReadInt();
		prize_2 = ReadInt();
		prize_3 = ReadInt();
		prize_4 = ReadInt();
		prize_5 = ReadInt();
		prize_6 = ReadInt();
		prize_7 = ReadInt();
		prize_8 = ReadInt();
		prize_9 = ReadInt();
		prize_10 = ReadInt();
		prize_11 = ReadInt();
		prize_12 = ReadInt();
		notes = ReadString();
		return true;
	}
}
