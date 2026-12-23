using System;

namespace detour
{
	public class dtNodePool
	{
		public dtNode[] m_nodes;

		public ushort[] m_first;

		public ushort[] m_next;

		public int m_maxNodes;

		public int m_hashSize;

		public int m_nodeCount;

		public dtNodePool(int maxNodes, int hashSize)
		{
			m_maxNodes = maxNodes;
			m_hashSize = hashSize;
			m_nodes = new dtNode[m_maxNodes];
			for (int i = 0; i < m_maxNodes; i++)
			{
				m_nodes[i] = new dtNode();
			}
			m_next = new ushort[m_maxNodes];
			for (int j = 0; j < m_maxNodes; j++)
			{
				m_next[j] = ushort.MaxValue;
			}
			m_first = new ushort[m_maxNodes];
			for (int k = 0; k < m_maxNodes; k++)
			{
				m_first[k] = ushort.MaxValue;
			}
		}

		public void clear()
		{
			for (int i = 0; i < m_first.Length; i++)
			{
				m_first[i] = ushort.MaxValue;
			}
			m_nodeCount = 0;
		}

		public dtNode getNode(uint id)
		{
			uint num = Globals.dtHashRef(id) & (uint)(m_hashSize - 1);
			ushort num2 = m_first[num];
			dtNode dtNode2 = null;
			while (num2 != Globals.DT_NULL_IDX)
			{
				if (m_nodes[num2].id == id)
				{
					return m_nodes[num2];
				}
				num2 = m_next[num2];
			}
			if (m_nodeCount >= m_maxNodes)
			{
				return null;
			}
			num2 = (ushort)m_nodeCount;
			m_nodeCount++;
			dtNode2 = m_nodes[num2];
			dtNode2.pidx = 0u;
			dtNode2.cost = 0f;
			dtNode2.total = 0f;
			dtNode2.id = id;
			dtNode2.flags = 0u;
			m_next[num2] = m_first[num];
			m_first[num] = num2;
			return dtNode2;
		}

		public dtNode findNode(uint id)
		{
			uint num = Globals.dtHashRef(id) & (uint)(m_hashSize - 1);
			for (ushort num2 = m_first[num]; num2 != Globals.DT_NULL_IDX; num2 = m_next[num2])
			{
				if (m_nodes[num2].id == id)
				{
					return m_nodes[num2];
				}
			}
			return null;
		}

		public uint getNodeIdx(dtNode node)
		{
			if (node == null)
			{
				return 0u;
			}
			return (uint)(Array.IndexOf(m_nodes, node) + 1);
		}

		public dtNode getNodeAtIdx(uint idx)
		{
			if (idx == 0)
			{
				return null;
			}
			return m_nodes[idx - 1];
		}

		public int getMemUsed()
		{
			return 0;
		}

		public int getMaxNodes()
		{
			return m_maxNodes;
		}

		public int getHashSize()
		{
			return m_hashSize;
		}

		public ushort getFirst(int bucket)
		{
			return m_first[bucket];
		}

		public ushort getNext(int i)
		{
			return m_next[i];
		}
	}
}
