public class UIDataDungeon : UIDataBase
{
	public string name;

	public string name_en;

	public int level_req;

	public int level_mp_req;

	public int sp_id;

	public int mp_id;

	public string img_bg;

	public int prizeId1;

	public int prizeId2;

	public int prizeId3;

	public int prizeId4;

	public int prizeId5;

	public int prizeId6;

	public int dungeonType;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		name_en = ReadString();
		level_req = ReadInt();
		level_mp_req = ReadInt();
		sp_id = ReadInt();
		mp_id = ReadInt();
		img_bg = ReadString();
		prizeId1 = ReadInt();
		prizeId2 = ReadInt();
		prizeId3 = ReadInt();
		prizeId4 = ReadInt();
		prizeId5 = ReadInt();
		prizeId6 = ReadInt();
		dungeonType = ReadInt();
		return true;
	}
}
