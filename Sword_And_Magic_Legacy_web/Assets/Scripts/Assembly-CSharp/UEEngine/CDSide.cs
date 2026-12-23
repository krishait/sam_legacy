using UnityEngine;

namespace UEEngine
{
	public class CDSide
	{
		public HalfSpace Plane { get; set; }

		public bool Bevel { get; set; }

		public CDSide()
		{
		}

		public CDSide(HalfSpace hs, bool bevel)
		{
			Init(hs, bevel);
		}

		public void Init(HalfSpace hs, bool bevel)
		{
			Plane = hs;
			Bevel = bevel;
		}

		public void Init(Vector3 normal, float dist, bool bevel)
		{
			Plane = new HalfSpace();
			Plane.Normal = normal;
			Plane.Dist = dist;
			Bevel = bevel;
		}
	}
}
