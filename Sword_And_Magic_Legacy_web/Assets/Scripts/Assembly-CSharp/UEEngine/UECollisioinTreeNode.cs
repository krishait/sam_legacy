using System.Collections.Generic;

namespace UEEngine
{
	public class UECollisioinTreeNode
	{
		public AABB AABB { get; set; }

		public List<CDBrush> LstCDBrush { get; set; }

		public UECollisioinTreeNode[] Children { get; set; }

		public bool Used { get; set; }

		public UECollisioinTreeNode()
		{
			AABB = new AABB();
			AABB.Clear();
			LstCDBrush = new List<CDBrush>();
			Children = new UECollisioinTreeNode[8];
		}

		public bool IsLeaf()
		{
			return Children[0] == null;
		}
	}
}
