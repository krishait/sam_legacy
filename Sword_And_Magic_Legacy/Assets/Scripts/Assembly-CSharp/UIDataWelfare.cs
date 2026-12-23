public class UIDataWelfare : UIDataBase
{
	public string name;

	public string title1;

	public string title2;

	public string icon;

	public string icon2;

	public int welfare_show_type;

	public int welfare_type;

	public int task_active_id;

	public int active_id;

	public string award_ui_name;

	public string buy_ui_name;

	public int pre_notice_time;

	public string desc1;

	public string desc2;

	public string desc3;

	public string desc4;

	public string desc5;

	public string bg;

	public int link_id;

	public int push_priority;

	public string push_award_indexs;

	public string push_award_states;

	public bool hide_if_all_awards_geted;

	public bool pop_if_login_role;

	public string pop_bg;

	public int rank_num;

	public int welfare_restraint_type;

	public string server_ids;

	public string child_welfare_ids;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		title1 = ReadStringByID();
		title2 = ReadStringByID();
		icon = ReadString();
		icon2 = ReadString();
		welfare_show_type = ReadInt();
		welfare_type = ReadInt();
		task_active_id = ReadInt();
		active_id = ReadInt();
		award_ui_name = ReadString();
		buy_ui_name = ReadString();
		pre_notice_time = ReadInt();
		desc1 = ReadStringByID();
		desc2 = ReadStringByID();
		bg = ReadString();
		link_id = ReadInt();
		push_priority = ReadInt();
		push_award_indexs = ReadString();
		push_award_states = ReadString();
		desc3 = ReadStringByID();
		desc4 = ReadStringByID();
		desc5 = ReadStringByID();
		hide_if_all_awards_geted = ReadInt() > 0;
		pop_if_login_role = ReadInt() > 0;
		pop_bg = ReadString();
		rank_num = ReadInt();
		welfare_restraint_type = ReadInt();
		server_ids = ReadString();
		child_welfare_ids = ReadString();
		return true;
	}
}
