using GNET.Common;

public class UEGSS2CHorcruxLattice_Re : UEGSCmd
{
	public class nodeInfo
	{
		public int node_id;

		public int node_level;
	}

	public class linkInfo
	{
		public class edges
		{
			public int edge_id;

			public int edge_color;
		}

		public int link_id;

		public int edge_size;

		public edges[] edge;
	}

	public int op_type;

	public int retcode;

	public int horcrux_id;

	public int node_id;

	public int unlocked_node_size;

	public nodeInfo[] node_info;

	public int link_size;

	public linkInfo[] link_info;

	public UEGSS2CHorcruxLattice_Re()
		: base(358)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		op_type = os.unmarshal_int();
		retcode = os.unmarshal_int();
		horcrux_id = os.unmarshal_int();
		node_id = os.unmarshal_int();
		unlocked_node_size = os.unmarshal_int();
		if (unlocked_node_size > 0)
		{
			node_info = new nodeInfo[unlocked_node_size];
		}
		for (int i = 0; i < unlocked_node_size; i++)
		{
			node_info[i] = new nodeInfo();
			node_info[i].node_id = os.unmarshal_int();
			node_info[i].node_level = os.unmarshal_int();
		}
		link_size = os.unmarshal_int();
		if (link_size > 0)
		{
			link_info = new linkInfo[link_size];
		}
		for (int j = 0; j < link_size; j++)
		{
			link_info[j] = new linkInfo();
			link_info[j].link_id = os.unmarshal_int();
			link_info[j].edge_size = os.unmarshal_int();
			link_info[j].edge = new linkInfo.edges[link_info[j].edge_size];
			for (int k = 0; k < link_info[j].edge_size; k++)
			{
				link_info[j].edge[k] = new linkInfo.edges();
				link_info[j].edge[k].edge_id = os.unmarshal_int();
				link_info[j].edge[k].edge_color = os.unmarshal_int();
			}
		}
	}
}
