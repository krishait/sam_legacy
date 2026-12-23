namespace UEEngine
{
	public class Edge
	{
		public int start;

		public int end;

		public Edge()
		{
		}

		public Edge(int v1, int v2)
		{
			Set(v1, v2);
		}

		public void Set(int v1, int v2)
		{
			start = v1;
			end = v2;
		}

		public bool InFace(Face f)
		{
			return (start == f.v1 || start == f.v2 || start == f.v3) && (end == f.v1 || end == f.v2 || end == f.v3);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (base.Equals(obj))
			{
				return true;
			}
			Edge edge = obj as Edge;
			if (edge == null)
			{
				return false;
			}
			return (start == edge.start && end == edge.end) || (start == edge.end && end == edge.start);
		}
	}
}
