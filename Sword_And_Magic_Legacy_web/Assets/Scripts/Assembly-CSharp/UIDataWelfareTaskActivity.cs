using System.Collections.Generic;

public class UIDataWelfareTaskActivity : UIDataBase
{
	public string name;

	public string invisible_server_list;

	public int visible_server;

	public int visible_role;

	public int open_time_type;

	public string time_begin;

	public string time_end;

	public int delay;

	public int period;

	public string task_content_id_list;

	private List<int> invisibleServer;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		invisible_server_list = ReadString();
		visible_server = ReadInt();
		visible_role = ReadInt();
		open_time_type = ReadInt();
		time_begin = ReadString();
		time_end = ReadString();
		delay = ReadInt();
		period = ReadInt();
		task_content_id_list = ReadString();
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
