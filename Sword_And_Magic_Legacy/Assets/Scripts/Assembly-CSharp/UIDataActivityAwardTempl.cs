using System.Collections.Generic;

public class UIDataActivityAwardTempl : UIDataBase
{
	public string name;

	public int award_temp;

	public int pre_activity_id;

	public string invisible_server_list;

	public int visible_server;

	public int visible_role;

	public int open_time_type;

	public string time_begin;

	public string time_end;

	public int delay;

	public int period;

	public int award_cond;

	public int award_cond_param1;

	public int award_cond_param2;

	public int award_cond_param3;

	public string threshold_list;

	public string award_content_id_list;

	public string award_double_vip_list;

	public string welfare_card_param;

	public string award_charge_id_list;

	public string award_show_vip_level;

	public string award_number_list;

	public string award_price_list;

	public string award_ori_price_list;

	public string award_weight_list;

	private List<int> mInvisibleServer;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		award_temp = ReadInt();
		pre_activity_id = ReadInt();
		invisible_server_list = ReadString();
		visible_server = ReadInt();
		visible_role = ReadInt();
		open_time_type = ReadInt();
		time_begin = ReadString();
		time_end = ReadString();
		delay = ReadInt();
		period = ReadInt();
		award_cond = ReadInt();
		award_cond_param1 = ReadInt();
		award_cond_param2 = ReadInt();
		award_cond_param3 = ReadInt();
		threshold_list = ReadString();
		award_content_id_list = ReadString();
		award_double_vip_list = ReadString();
		welfare_card_param = ReadString();
		award_charge_id_list = ReadString();
		award_show_vip_level = ReadString();
		award_number_list = ReadString();
		award_price_list = ReadString();
		award_ori_price_list = ReadString();
		award_weight_list = ReadString();
		return true;
	}

	public List<int> GetInvisibleServer()
	{
		if (mInvisibleServer == null)
		{
			mInvisibleServer = new List<int>();
			string[] array = invisible_server_list.Split(',');
			int result = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					mInvisibleServer.Add(result);
				}
			}
		}
		return mInvisibleServer;
	}
}
