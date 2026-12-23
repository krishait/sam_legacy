using GNET.Common;

public class UEGSS2CApocalypseMazeInfo : UEGSCmd
{
	public class buff_info
	{
		public int buff_id;

		public int buff_count;

		public void UnMarshal(OctetsStreamLE os)
		{
			buff_id = os.unmarshal_int();
			buff_count = os.unmarshal_int();
		}
	}

	public class grid_info
	{
		public int grid_type;

		public int map_type;

		public int instance_id;

		public int is_pass;

		public void UnMarshal(OctetsStreamLE os)
		{
			grid_type = os.unmarshal_int();
			map_type = os.unmarshal_int();
			instance_id = os.unmarshal_int();
			is_pass = os.unmarshal_int();
		}
	}

	public int instance_cur_hp;

	public int instance_cur_layer;

	public int instance_cur_grid;

	public int instance_refresh;

	public int instance_ticket_buy_count;

	public buff_info[] buff_data = new buff_info[50];

	public grid_info[] grid_data = new grid_info[25];

	public UEGSS2CApocalypseMazeInfo()
		: base(377)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		instance_cur_hp = os.unmarshal_int();
		instance_cur_layer = os.unmarshal_int();
		instance_cur_grid = os.unmarshal_int();
		instance_refresh = os.unmarshal_int();
		instance_ticket_buy_count = os.unmarshal_int();
		for (int i = 0; i < buff_data.Length; i++)
		{
			buff_data[i] = new buff_info();
			buff_data[i].UnMarshal(os);
		}
		for (int j = 0; j < grid_data.Length; j++)
		{
			grid_data[j] = new grid_info();
			grid_data[j].UnMarshal(os);
		}
	}
}
