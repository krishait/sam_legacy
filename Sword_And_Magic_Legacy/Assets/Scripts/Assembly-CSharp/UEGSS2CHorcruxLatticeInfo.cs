using GNET.Common;

public class UEGSS2CHorcruxLatticeInfo : UEGSCmd
{
	public class nodeInfo
	{
		public int nodeID;

		public int nodePowerUpLevel;
	}

	public class linkInfo
	{
		public class edges
		{
			public int edge_id;

			public int edge_color;
		}

		public int linkID;

		public int edge_size;

		public edges[] edge;
	}

	public class HorcruxLatticeInfo
	{
		public int horcrux_id;

		public int unlocked_node_size;

		public nodeInfo[] unlocked_node_info;

		public int link_size;

		public linkInfo[] link_info;

		public void UnMarshal(OctetsStreamLE os)
		{
			horcrux_id = os.unmarshal_int();
			unlocked_node_size = os.unmarshal_int();
			unlocked_node_info = new nodeInfo[unlocked_node_size];
			for (int i = 0; i < unlocked_node_info.Length; i++)
			{
				unlocked_node_info[i] = new nodeInfo();
				unlocked_node_info[i].nodeID = os.unmarshal_int();
				unlocked_node_info[i].nodePowerUpLevel = os.unmarshal_int();
			}
			link_size = os.unmarshal_int();
			link_info = new linkInfo[link_size];
			for (int j = 0; j < link_size; j++)
			{
				link_info[j] = new linkInfo();
				link_info[j].linkID = os.unmarshal_int();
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

	public int horcLatticeInfoSize;

	public HorcruxLatticeInfo[] theHorcLatticeInfo;

	public UEGSS2CHorcruxLatticeInfo()
		: base(359)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		horcLatticeInfoSize = os.unmarshal_int();
		theHorcLatticeInfo = new HorcruxLatticeInfo[horcLatticeInfoSize];
		for (int i = 0; i < theHorcLatticeInfo.Length; i++)
		{
			theHorcLatticeInfo[i] = new HorcruxLatticeInfo();
			theHorcLatticeInfo[i].UnMarshal(os);
		}
	}
}
