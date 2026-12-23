namespace UEEngine
{
	public class Face
	{
		public int v1;

		public int v2;

		public int v3;

		public bool InPolygon;

		public Face()
		{
		}

		public Face(int p1, int p2, int p3, bool inP = false)
		{
			v1 = p1;
			v2 = p2;
			v3 = p3;
			InPolygon = inP;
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
			Face face = obj as Face;
			if (face == null)
			{
				return false;
			}
			return (v1 == face.v1 || v1 == face.v2 || v1 == face.v3) && (v2 == face.v1 || v2 == face.v2 || v2 == face.v3) && (v3 == face.v1 || v3 == face.v2 || v3 == face.v3);
		}
	}
}
