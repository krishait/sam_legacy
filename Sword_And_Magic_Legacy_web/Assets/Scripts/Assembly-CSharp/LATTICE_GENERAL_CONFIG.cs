using System.IO;

public class LATTICE_GENERAL_CONFIG : DATA_CONFIG
{
	public class lattice_node
	{
		public class edges
		{
			public int edge_id;

			public int link_id;

			public int edge_link_to_id;
		}

		public int lattice_id;

		public edges[] theEdges;

		public lattice_node()
		{
			theEdges = new edges[4];
			for (int i = 0; i < 4; i++)
			{
				theEdges[i] = new edges();
			}
		}
	}

	public lattice_node[] theNodes;

	public override void load_data(BinaryReader br)
	{
		theNodes = new lattice_node[8];
		for (int i = 0; i < theNodes.Length; i++)
		{
			theNodes[i] = new lattice_node();
			theNodes[i].lattice_id = i + 1;
			for (int j = 0; j < 4; j++)
			{
				theNodes[i].theEdges[j].edge_id = br.ReadInt32();
				theNodes[i].theEdges[j].link_id = br.ReadInt32();
				theNodes[i].theEdges[j].edge_link_to_id = 0;
			}
		}
		for (int k = 0; k < theNodes.Length; k++)
		{
			for (int l = k + 1; l < theNodes.Length; l++)
			{
				lattice_node.edges[] theEdges = theNodes[k].theEdges;
				foreach (lattice_node.edges edges in theEdges)
				{
					lattice_node.edges[] theEdges2 = theNodes[l].theEdges;
					foreach (lattice_node.edges edges2 in theEdges2)
					{
						if (edges.link_id == edges2.link_id)
						{
							edges.edge_link_to_id = edges2.edge_id;
							edges2.edge_link_to_id = edges.edge_id;
						}
					}
				}
			}
		}
	}
}
