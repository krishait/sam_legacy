public class UIDataExchange : UIDataBase
{
	public string name;

	public int shop_tid;

	public string icon;

	public int token_type;

	public int token_id;

	public int limitTaskId;

	public string taskPos;

	public string taskErro;

	public int type;

	public int fromIndex;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		shop_tid = ReadInt();
		icon = ReadString();
		token_type = ReadInt();
		token_id = ReadInt();
		limitTaskId = ReadInt();
		taskPos = ReadString();
		taskErro = ReadStringByID();
		type = ReadInt();
		fromIndex = ReadInt();
		return true;
	}
}
