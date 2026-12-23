using System.Collections.Generic;

public class UIDataReturnHonor : UIDataBase
{
	public string name;

	public int type;

	public int base_id;

	public string invisible_server_list;

	public int visible_server;

	public int visible_role;

	public int open_time_type;

	public string time_begin;

	public string time_end;

	public int delay;

	public int period;

	public int currency_type;

	public int currency_id;

	public int price;

	public int times;

	public int award_id;

	public int finish_clear;

	private List<int> invisibleServer;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		type = ReadInt();
		base_id = ReadInt();
		invisible_server_list = ReadString();
		visible_server = ReadInt();
		visible_role = ReadInt();
		open_time_type = ReadInt();
		time_begin = ReadString();
		time_end = ReadString();
		delay = ReadInt();
		period = ReadInt();
		currency_type = ReadInt();
		currency_id = ReadInt();
		price = ReadInt();
		times = ReadInt();
		award_id = ReadInt();
		finish_clear = ReadInt();
		return true;
	}

	public List<int> GetInvisibleServer()
	{
		if (invisibleServer == null)
		{
			invisibleServer = new List<int>();
			string[] array = invisible_server_list.Split(',');
			int result = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					invisibleServer.Add(result);
				}
			}
		}
		return invisibleServer;
	}
}
