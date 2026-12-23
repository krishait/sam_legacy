namespace detour
{
	public class dtNodeQueue
	{
		public dtNode[] m_heap;

		public int m_capacity;

		public int m_size;

		public dtNodeQueue(int n)
		{
			m_capacity = n;
			m_heap = new dtNode[n];
			for (int i = 0; i < m_heap.Length; i++)
			{
				m_heap[i] = new dtNode();
			}
		}

		public void clear()
		{
			for (int i = 0; i < m_capacity; i++)
			{
				m_heap[i].id = 0u;
			}
			m_size = 0;
		}

		public dtNode top()
		{
			return m_heap[0];
		}

		public dtNode pop()
		{
			dtNode result = m_heap[0];
			m_size--;
			trickleDown(0, m_heap[m_size]);
			return result;
		}

		public void push(dtNode node)
		{
			m_size++;
			bubbleUp(m_size - 1, node);
		}

		public void modify(dtNode node)
		{
			for (int i = 0; i < m_size; i++)
			{
				if (m_heap[i] == node)
				{
					bubbleUp(i, node);
					break;
				}
			}
		}

		public bool empty()
		{
			return m_size == 0;
		}

		public int getMemUsed()
		{
			return 0;
		}

		public int getCapacity()
		{
			return m_capacity;
		}

		private void bubbleUp(int i, dtNode node)
		{
			int num = (i - 1) / 2;
			while (i > 0 && m_heap[num].total > node.total)
			{
				m_heap[i] = m_heap[num];
				i = num;
				num = (i - 1) / 2;
			}
			m_heap[i] = node;
		}

		private void trickleDown(int i, dtNode node)
		{
			for (int num = i * 2 + 1; num < m_size; num = i * 2 + 1)
			{
				if (num + 1 < m_size && m_heap[num].total > m_heap[num + 1].total)
				{
					num++;
				}
				m_heap[i] = m_heap[num];
				i = num;
			}
			bubbleUp(i, node);
		}
	}
}
