using System.Collections.Generic;

namespace UEEngine
{
	public class EdgeStack
	{
		private Stack<Edge> mEdgeStack = new Stack<Edge>();

		public int Count
		{
			get
			{
				return mEdgeStack.Count;
			}
		}

		public void Clear()
		{
			mEdgeStack.Clear();
		}

		public bool IsEmpty()
		{
			return mEdgeStack.Count == 0;
		}

		public void Push(Edge edge)
		{
			if (edge != null)
			{
				mEdgeStack.Push(edge);
			}
		}

		public Edge Pop()
		{
			return mEdgeStack.Pop();
		}

		public bool CheckPush(Edge edge)
		{
			bool flag = false;
			if (mEdgeStack.Count > 0)
			{
				Stack<Edge> stack = new Stack<Edge>();
				while (mEdgeStack.Count > 0)
				{
					Edge edge2 = mEdgeStack.Pop();
					if (edge2 != null && edge2.Equals(edge))
					{
						flag = true;
						break;
					}
					stack.Push(edge2);
				}
				while (stack.Count > 0)
				{
					mEdgeStack.Push(stack.Pop());
				}
			}
			if (flag)
			{
				return false;
			}
			mEdgeStack.Push(edge);
			return true;
		}
	}
}
