using UnityEngine;

namespace UEEngine
{
	internal class CAPSULE
	{
		public Vector3 Center { get; set; }

		public Vector3 AxisX { get; set; }

		public Vector3 AxisY { get; set; }

		public Vector3 AxisZ { get; set; }

		public float HalfLen { get; set; }

		public float Radius { get; set; }

		public CAPSULE()
		{
		}

		public CAPSULE(CAPSULE src)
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
			if (HalfLen == 0f)
			{
				if (lhs.sqrMagnitude <= Radius * Radius)
				{
					return true;
				}
				return false;
			}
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
			float num3 = Vector3.Dot(lhs, AxisY);
			if (Mathf.Abs(num3) < HalfLen)
			{
				return true;
			}
			if (((!(num3 > 0f)) ? (pos - (Center - AxisY * HalfLen)) : (pos - (Center + AxisY * HalfLen))).sqrMagnitude <= Radius * Radius)
			{
				return true;
			}
			return false;
		}
	}
}
