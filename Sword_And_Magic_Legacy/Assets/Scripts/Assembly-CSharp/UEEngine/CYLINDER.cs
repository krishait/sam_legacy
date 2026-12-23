using UnityEngine;

namespace UEEngine
{
	public class CYLINDER
	{
		public Vector3 Center { get; set; }

		public Vector3 AxisX { get; set; }

		public Vector3 AxisY { get; set; }

		public Vector3 AxisZ { get; set; }

		public float HalfLen { get; set; }

		public float Radius { get; set; }

		public CYLINDER()
		{
		}

		public CYLINDER(CYLINDER src)
		{
			Center = src.Center;
			AxisX = src.AxisX;
			AxisY = src.AxisY;
			AxisZ = src.AxisZ;
			HalfLen = src.HalfLen;
			Radius = src.Radius;
		}

		public bool IsPointIn(Vector3 pos)
		{
			Vector3 lhs = pos - Center;
			float num = Mathf.Abs(Vector3.Dot(lhs, AxisX));
			if (num > Radius)
			{
				return false;
			}
			float num2 = Mathf.Abs(Vector3.Dot(lhs, AxisZ));
			if (num2 > Radius)
			{
				return false;
			}
			if (num * num + num2 * num2 > Radius * Radius)
			{
				return false;
			}
			float f = Vector3.Dot(lhs, AxisY);
			if (Mathf.Abs(f) > HalfLen)
			{
				return false;
			}
			return true;
		}
	}
}
