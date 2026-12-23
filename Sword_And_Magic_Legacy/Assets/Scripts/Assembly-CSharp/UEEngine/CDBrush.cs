using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class CDBrush
	{
		public uint Flags { get; set; }

		public List<CDSide> LstSides { get; set; }

		public AABB BoundAABB { get; set; }

		public CDBrush()
		{
			BoundAABB = new AABB();
			LstSides = new List<CDSide>();
			Flags = 0u;
		}

		public CDBrush(CDBrush src)
		{
			BoundAABB = new AABB(src.BoundAABB);
			LstSides = new List<CDSide>();
			for (int i = 0; i < src.LstSides.Count; i++)
			{
				CDSide item = new CDSide(src.LstSides[i].Plane, src.LstSides[i].Bevel);
				LstSides.Add(item);
			}
			Flags = src.Flags;
		}

		public void Release()
		{
			LstSides.Clear();
			BoundAABB.Clear();
		}

		public CDBrush Clone(CDBrush src)
		{
			return new CDBrush(src);
		}

		public CDSide GetSide(int i)
		{
			return (i < 0 || i >= LstSides.Count) ? null : LstSides[i];
		}

		public bool Load(UEBinaryFile fs)
		{
			Release();
			BoundAABB = EditSLBinary.LoadAABB(fs);
			Flags = fs.Reader.ReadUInt32();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				Vector3 normal = EditSLBinary.LoadVector3(fs);
				float dist = fs.Reader.ReadSingle();
				bool bevel = EditSLBinary.LoadBool(fs);
				CDSide cDSide = new CDSide();
				cDSide.Init(normal, dist, bevel);
				LstSides.Add(cDSide);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			EditSLBinary.SaveAABB(fs, BoundAABB);
			fs.Writer.Write(Flags);
			int count = LstSides.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				EditSLBinary.SaveVector3(fs, LstSides[i].Plane.Normal);
				fs.Writer.Write(LstSides[i].Plane.Dist);
				EditSLBinary.SaveBool(fs, LstSides[i].Bevel);
			}
			return true;
		}

		public bool Trace(BrushTraceInfo info)
		{
			if ((Flags & info.ChkFlags) != 0)
			{
				return false;
			}
			bool flag = false;
			if (info.IsPoint)
			{
				Vector3 point;
				float fraction;
				Vector3 normal;
				if (UECollisionUtil.RayToAABB3(info.Start, info.Delta, BoundAABB.Mins, BoundAABB.Maxs, out point, out fraction, out normal))
				{
					flag = RayTraceBrush(info, LstSides);
				}
			}
			else if (UECollisionUtil.AABBAABBOverlap(BoundAABB.Center, BoundAABB.Extents, info.Bound.Center, info.Bound.Extents))
			{
				flag = ClipBrush(info, LstSides);
			}
			if (flag)
			{
				info.HitObject = this;
				info.HitFlags = Flags;
			}
			return flag;
		}

		public static bool RayTraceBrush(BrushTraceInfo info, List<CDSide> lstSides)
		{
			if (lstSides == null || lstSides.Count <= 0 || info == null || !info.IsPoint)
			{
				return false;
			}
			info.ClipPlaneIdx = -1;
			float num = -1f;
			float num2 = 1f;
			HalfSpace clipPlane = null;
			bool flag = false;
			bool flag2 = false;
			Vector3 start = info.Start;
			Vector3 lhs = info.Start + info.Delta;
			for (int i = 0; i < lstSides.Count; i++)
			{
				if (lstSides[i].Bevel)
				{
					continue;
				}
				HalfSpace plane = lstSides[i].Plane;
				Vector3 normal = plane.Normal;
				float dist = plane.Dist;
				float num3 = Vector3.Dot(start, normal) - dist;
				float num4 = Vector3.Dot(lhs, normal) - dist;
				if (num4 > 0f)
				{
					flag = true;
				}
				if (num3 > 0f)
				{
					flag2 = true;
				}
				float val = num3;
				UEMathUtil.ClampRoof(ref val, 0.1f);
				if (num3 > 0f && num4 >= val)
				{
					return false;
				}
				if (num3 <= 0f && num4 <= 0f)
				{
					continue;
				}
				if (num3 > num4)
				{
					float num5 = (num3 - info.Epsilon) / (num3 - num4);
					if (num5 < 0f)
					{
						num5 = 0f;
					}
					if (num5 > num)
					{
						num = num5;
						clipPlane = plane;
						info.ClipPlaneIdx = i;
					}
				}
				else
				{
					float num5 = (num3 + info.Epsilon) / (num3 - num4);
					if (num5 > 1f)
					{
						num5 = 1f;
					}
					if (num5 < num2)
					{
						num2 = num5;
					}
				}
			}
			if (!flag2)
			{
				info.StartSolid = true;
				if (!flag)
				{
					info.AllSolid = true;
				}
				info.Fraction = 0f;
				return false;
			}
			if (num < num2 && num > -1f && num < 1f)
			{
				if (num < 0f)
				{
					num = 0f;
				}
				info.Fraction = num;
				info.ClipPlane = clipPlane;
				return true;
			}
			return false;
		}

		public static bool ClipBrush(BrushTraceInfo info, List<CDSide> lstSides)
		{
			if (lstSides == null || lstSides.Count <= 0 || info == null || info.IsPoint)
			{
				return false;
			}
			Vector3 extents = info.Extents;
			Vector3 vector = -info.Extents;
			info.ClipPlaneIdx = -1;
			float num = -1f;
			float num2 = 1f;
			HalfSpace clipPlane = null;
			bool flag = false;
			bool flag2 = false;
			Vector3 start = info.Start;
			Vector3 vector2 = info.Start + info.Delta;
			for (int i = 0; i < lstSides.Count; i++)
			{
				HalfSpace plane = lstSides[i].Plane;
				Vector3 normal = plane.Normal;
				Vector3 zero = Vector3.zero;
				for (int j = 0; j < 3; j++)
				{
					zero[j] = ((!(normal[j] < 0f)) ? vector[j] : extents[j]);
				}
				Vector3 pos = info.Start + zero;
				Vector3 pos2 = vector2 + zero;
				float num3 = plane.Dist2Plane(pos);
				float num4 = plane.Dist2Plane(pos2);
				if (num4 >= 0f)
				{
					flag = true;
				}
				if (num3 >= 0f)
				{
					flag2 = true;
				}
				float val = num3;
				UEMathUtil.ClampRoof(ref val, 0.1f);
				if (num3 >= 0f && num4 >= val)
				{
					return false;
				}
				if (num3 < 0f && num4 < 0f)
				{
					continue;
				}
				if (num3 >= 0f && num4 >= 0f && UEMathUtil.FloatEqual(num3, num4, info.Epsilon))
				{
					return false;
				}
				if (num3 > num4)
				{
					float num5 = (num3 - info.Epsilon) / (num3 - num4);
					if (num5 < 0f)
					{
						num5 = 0f;
					}
					if (num5 > num)
					{
						num = num5;
						clipPlane = plane;
						info.ClipPlaneIdx = i;
					}
				}
				else
				{
					float num5 = (num3 + info.Epsilon) / (num3 - num4);
					if (num5 > 1f)
					{
						num5 = 1f;
					}
					if (num5 < num2)
					{
						num2 = num5;
					}
				}
			}
			if (!flag2)
			{
				info.StartSolid = true;
				if (!flag)
				{
					info.AllSolid = true;
				}
				info.Fraction = 0f;
				return true;
			}
			if (num < num2 && num > -1f && num < 1f)
			{
				if (num < 0f)
				{
					num = 0f;
				}
				info.Fraction = num;
				info.ClipPlane = clipPlane;
				return true;
			}
			return false;
		}
	}
}
