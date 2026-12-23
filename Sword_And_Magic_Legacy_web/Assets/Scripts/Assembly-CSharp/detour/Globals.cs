using System;
using System.Collections;
using System.IO;
using UEEngine;
using UnityEngine;

namespace detour
{
	public class Globals
	{
		public class BVItem
		{
			public ushort[] bmin = new ushort[3];

			public ushort[] bmax = new ushort[3];

			public int i;
		}

		public class _compareItemX : IComparer
		{
			public int Compare(object x, object y)
			{
				return compareItemX(x, y);
			}
		}

		public class _compareItemY : IComparer
		{
			public int Compare(object x, object y)
			{
				return compareItemY(x, y);
			}
		}

		public class _compareItemZ : IComparer
		{
			public int Compare(object x, object y)
			{
				return compareItemZ(x, y);
			}
		}

		public static float FLT_MAX = float.MaxValue;

		public static int DT_VERTS_PER_POLYGON = 6;

		public static int DT_NAVMESH_MAGIC = 1145979222;

		public static int DT_NAVMESH_VERSION = 7;

		public static int DT_NAVMESH_STATE_MAGIC = 1145982291;

		public static int DT_NAVMESH_STATE_VERSION = 1;

		public static ushort DT_EXT_LINK = 32768;

		public static uint DT_NULL_LINK = uint.MaxValue;

		public static uint DT_OFFMESH_CON_BIDIR = 1u;

		public static int DT_MAX_AREAS = 64;

		public static int NAVMESHSET_MAGIC = 1297302868;

		public static int NAVMESHSET_VERSION = 1;

		public static ushort MESH_NULL_IDX = ushort.MaxValue;

		public static float H_SCALE = 0.999f;

		public static ushort DT_NULL_IDX = ushort.MaxValue;

		public static uint DT_FAILURE = 2147483648u;

		public static uint DT_SUCCESS = 1073741824u;

		public static uint DT_IN_PROGRESS = 536870912u;

		public static uint DT_STATUS_DETAIL_MASK = 16777215u;

		public static uint DT_WRONG_MAGIC = 1u;

		public static uint DT_WRONG_VERSION = 2u;

		public static uint DT_OUT_OF_MEMORY = 4u;

		public static uint DT_INVALID_PARAM = 8u;

		public static uint DT_BUFFER_TOO_SMALL = 16u;

		public static uint DT_OUT_OF_NODES = 32u;

		public static uint DT_PARTIAL_RESULT = 64u;

		public static void dtSwap(ref uint a, ref uint b)
		{
			uint num = a;
			a = b;
			b = num;
		}

		public static uint dtMin(uint a, uint b)
		{
			return (a >= b) ? b : a;
		}

		public static uint dtMax(uint a, uint b)
		{
			return (a <= b) ? b : a;
		}

		public static uint dtSqr(uint a)
		{
			return a * a;
		}

		public static uint dtClamp(uint v, uint mn, uint mx)
		{
			return (v < mn) ? mn : ((v <= mx) ? v : mx);
		}

		public static void dtSwap(ref int a, ref int b)
		{
			int num = a;
			a = b;
			b = num;
		}

		public static int dtMin(int a, int b)
		{
			return (a >= b) ? b : a;
		}

		public static int dtMax(int a, int b)
		{
			return (a <= b) ? b : a;
		}

		public static int dtAbs(int a)
		{
			return (a >= 0) ? a : (-a);
		}

		public static int dtSqr(int a)
		{
			return a * a;
		}

		public static int dtClamp(int v, int mn, int mx)
		{
			return (v < mn) ? mn : ((v <= mx) ? v : mx);
		}

		public static void dtSwap(ref float a, ref float b)
		{
			float num = a;
			a = b;
			b = num;
		}

		public static float dtMin(float a, float b)
		{
			return (!(a < b)) ? b : a;
		}

		public static float dtMax(float a, float b)
		{
			return (!(a > b)) ? b : a;
		}

		public static float dtAbs(float a)
		{
			return (!(a < 0f)) ? a : (0f - a);
		}

		public static float dtSqr(float a)
		{
			return a * a;
		}

		public static float dtClamp(float v, float mn, float mx)
		{
			return (v < mn) ? mn : ((!(v > mx)) ? v : mx);
		}

		public static float[] dtSplit(float[] array, int offset, int count)
		{
			float[] array2 = new float[count];
			Array.Copy(array, offset, array2, 0, count);
			return array2;
		}

		public static float dtSqrt(float x)
		{
			return Mathf.Sqrt(x);
		}

		public static void dtVcross(ref float[] dest, float[] v1, float[] v2)
		{
			dest[0] = v1[1] * v2[2] - v1[2] * v2[1];
			dest[1] = v1[2] * v2[0] - v1[0] * v2[2];
			dest[2] = v1[0] * v2[1] - v1[1] * v2[0];
		}

		public static float dtVdot(float[] v1, float[] v2)
		{
			return v1[0] * v2[0] + v1[1] * v2[1] + v1[2] * v2[2];
		}

		public static void dtVmad(ref float[] dest, float[] v1, float[] v2, float s)
		{
			dest[0] = v1[0] + v2[0] * s;
			dest[1] = v1[1] + v2[1] * s;
			dest[2] = v1[2] + v2[2] * s;
		}

		public static void dtVlerp(ref float[] dest, float[] v1, float[] v2, float t)
		{
			dest[0] = v1[0] + (v2[0] - v1[0]) * t;
			dest[1] = v1[1] + (v2[1] - v1[1]) * t;
			dest[2] = v1[2] + (v2[2] - v1[2]) * t;
		}

		public static void dtVadd(ref float[] dest, float[] v1, float[] v2)
		{
			dest[0] = v1[0] + v2[0];
			dest[1] = v1[1] + v2[1];
			dest[2] = v1[2] + v2[2];
		}

		public static void dtVsub(ref float[] dest, float[] v1, float[] v2)
		{
			dest[0] = v1[0] - v2[0];
			dest[1] = v1[1] - v2[1];
			dest[2] = v1[2] - v2[2];
		}

		public static void dtVscale(ref float[] dest, float[] v, float t)
		{
			dest[0] = v[0] * t;
			dest[1] = v[1] * t;
			dest[2] = v[2] * t;
		}

		public static void dtVmin(ref float[] mn, float[] v)
		{
			mn[0] = dtMin(mn[0], v[0]);
			mn[1] = dtMin(mn[1], v[1]);
			mn[2] = dtMin(mn[2], v[2]);
		}

		public static void dtVmax(ref float[] mx, float[] v)
		{
			mx[0] = dtMax(mx[0], v[0]);
			mx[1] = dtMax(mx[1], v[1]);
			mx[2] = dtMax(mx[2], v[2]);
		}

		public static void dtVset(ref float[] dest, float x, float y, float z)
		{
			dest[0] = x;
			dest[1] = y;
			dest[2] = z;
		}

		public static void dtVcopy(float[] dest, float[] a)
		{
			dest[0] = a[0];
			dest[1] = a[1];
			dest[2] = a[2];
		}

		public static float dtVlen(float[] v)
		{
			return dtSqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
		}

		public static float dtVlenSqr(float[] v)
		{
			return v[0] * v[0] + v[1] * v[1] + v[2] * v[2];
		}

		public static float dtVdist(float[] v1, float[] v2)
		{
			float num = v2[0] - v1[0];
			float num2 = v2[1] - v1[1];
			float num3 = v2[2] - v1[2];
			return dtSqrt(num * num + num2 * num2 + num3 * num3);
		}

		public static float dtVdistSqr(float[] v1, float[] v2)
		{
			float num = v2[0] - v1[0];
			float num2 = v2[1] - v1[1];
			float num3 = v2[2] - v1[2];
			return num * num + num2 * num2 + num3 * num3;
		}

		public static float dtVdist2D(float[] v1, float[] v2)
		{
			float num = v2[0] - v1[0];
			float num2 = v2[2] - v1[2];
			return dtSqrt(num * num + num2 * num2);
		}

		public static float dtVdist2DSqr(float[] v1, float[] v2)
		{
			float num = v2[0] - v1[0];
			float num2 = v2[2] - v1[2];
			return num * num + num2 * num2;
		}

		public static void dtVnormalize(ref float[] v)
		{
			float num = 1f / dtSqrt(dtSqr(v[0]) + dtSqr(v[1]) + dtSqr(v[2]));
			v[0] *= num;
			v[1] *= num;
			v[2] *= num;
		}

		public static bool dtVequal(float[] p0, float[] p1)
		{
			float num = dtSqr(1f / 16384f);
			float num2 = dtVdistSqr(p0, p1);
			return num2 < num;
		}

		public static float dtVdot2D(float[] u, float[] v)
		{
			return u[0] * v[0] + u[2] * v[2];
		}

		public static float dtVperp2D(float[] u, float[] v)
		{
			return u[2] * v[0] - u[0] * v[2];
		}

		public static float dtTriArea2D(float[] a, float[] b, float[] c)
		{
			float num = b[0] - a[0];
			float num2 = b[2] - a[2];
			float num3 = c[0] - a[0];
			float num4 = c[2] - a[2];
			return num3 * num2 - num * num4;
		}

		public static bool dtOverlapQuantBounds(ushort[] amin, ushort[] amax, ushort[] bmin, ushort[] bmax)
		{
			bool flag = true;
			flag = amin[0] <= bmax[0] && amax[0] >= bmin[0] && flag;
			flag = amin[1] <= bmax[1] && amax[1] >= bmin[1] && flag;
			return amin[2] <= bmax[2] && amax[2] >= bmin[2] && flag;
		}

		public static bool dtOverlapBounds(float[] amin, float[] amax, float[] bmin, float[] bmax)
		{
			bool flag = true;
			flag = !(amin[0] > bmax[0]) && !(amax[0] < bmin[0]) && flag;
			flag = !(amin[1] > bmax[1]) && !(amax[1] < bmin[1]) && flag;
			return !(amin[2] > bmax[2]) && !(amax[2] < bmin[2]) && flag;
		}

		public static uint dtNextPow2(uint v)
		{
			v--;
			v |= v >> 1;
			v |= v >> 2;
			v |= v >> 4;
			v |= v >> 8;
			v |= v >> 16;
			v++;
			return v;
		}

		public static uint dtIlog2(uint v)
		{
			int num = ((v > 65535) ? 1 : 0) << 4;
			v >>= num;
			int num2 = ((v > 255) ? 1 : 0) << 3;
			v >>= num2;
			num |= num2;
			num2 = ((v > 15) ? 1 : 0) << 2;
			v >>= num2;
			num |= num2;
			num2 = ((v > 3) ? 1 : 0) << 1;
			v >>= num2;
			num |= num2;
			return (uint)(num | ((int)v >> 1));
		}

		public static int dtAlign4(int x)
		{
			return (x + 3) & -4;
		}

		public static int dtOppositeTile(int side)
		{
			return (side + 4) & 7;
		}

		public static void dtClosestPtPointTriangle(ref float[] closest, float[] p, float[] a, float[] b, float[] c)
		{
			float[] dest = new float[3];
			float[] dest2 = new float[3];
			float[] dest3 = new float[3];
			dtVsub(ref dest, b, a);
			dtVsub(ref dest2, c, a);
			dtVsub(ref dest3, p, a);
			float num = dtVdot(dest, dest3);
			float num2 = dtVdot(dest2, dest3);
			if (num <= 0f && num2 <= 0f)
			{
				dtVcopy(closest, a);
				return;
			}
			float[] dest4 = new float[3];
			dtVsub(ref dest4, p, b);
			float num3 = dtVdot(dest, dest4);
			float num4 = dtVdot(dest2, dest4);
			if (num3 >= 0f && num4 <= num3)
			{
				dtVcopy(closest, b);
				return;
			}
			float num5 = num * num4 - num3 * num2;
			if (num5 <= 0f && num >= 0f && num3 <= 0f)
			{
				float num6 = num / (num - num3);
				closest[0] = a[0] + num6 * dest[0];
				closest[1] = a[1] + num6 * dest[1];
				closest[2] = a[2] + num6 * dest[2];
				return;
			}
			float[] dest5 = new float[3];
			dtVsub(ref dest5, p, c);
			float num7 = dtVdot(dest, dest5);
			float num8 = dtVdot(dest2, dest5);
			if (num8 >= 0f && num7 <= num8)
			{
				dtVcopy(closest, c);
				return;
			}
			float num9 = num7 * num2 - num * num8;
			if (num9 <= 0f && num2 >= 0f && num8 <= 0f)
			{
				float num10 = num2 / (num2 - num8);
				closest[0] = a[0] + num10 * dest2[0];
				closest[1] = a[1] + num10 * dest2[1];
				closest[2] = a[2] + num10 * dest2[2];
				return;
			}
			float num11 = num3 * num8 - num7 * num4;
			if (num11 <= 0f && num4 - num3 >= 0f && num7 - num8 >= 0f)
			{
				float num12 = (num4 - num3) / (num4 - num3 + (num7 - num8));
				closest[0] = b[0] + num12 * (c[0] - b[0]);
				closest[1] = b[1] + num12 * (c[1] - b[1]);
				closest[2] = b[2] + num12 * (c[2] - b[2]);
			}
			else
			{
				float num13 = 1f / (num11 + num9 + num5);
				float num14 = num9 * num13;
				float num15 = num5 * num13;
				closest[0] = a[0] + dest[0] * num14 + dest2[0] * num15;
				closest[1] = a[1] + dest[1] * num14 + dest2[1] * num15;
				closest[2] = a[2] + dest[2] * num14 + dest2[2] * num15;
			}
		}

		public static bool dtIntersectSegmentPoly2D(float[] p0, float[] p1, float[] verts, int nverts, ref float tmin, ref float tmax, ref int segMin, ref int segMax)
		{
			float num = 1E-08f;
			tmin = 0f;
			tmax = 1f;
			segMin = -1;
			segMax = -1;
			float[] dest = new float[3];
			dtVsub(ref dest, p1, p0);
			int num2 = 0;
			int num3 = nverts - 1;
			while (num2 < nverts)
			{
				float[] dest2 = new float[3];
				float[] dest3 = new float[3];
				dtVsub(ref dest2, dtSplit(verts, num2 * 3, 3), dtSplit(verts, num3 * 3, 3));
				dtVsub(ref dest3, p0, dtSplit(verts, num3 * 3, 3));
				float num4 = dtVperp2D(dest2, dest3);
				float num5 = dtVperp2D(dest, dest2);
				if (Math.Abs(num5) < num)
				{
					if (num4 < 0f)
					{
						return false;
					}
				}
				else
				{
					float num6 = num4 / num5;
					if (num5 < 0f)
					{
						if (num6 > tmin)
						{
							tmin = num6;
							segMin = num3;
							if (tmin > tmax)
							{
								return false;
							}
						}
					}
					else if (num6 < tmax)
					{
						tmax = num6;
						segMax = num3;
						if (tmax < tmin)
						{
							return false;
						}
					}
				}
				num3 = num2++;
			}
			return true;
		}

		public static float dtDistancePtSegSqr2D(float[] pt, float[] p, float[] q, ref float t)
		{
			float num = q[0] - p[0];
			float num2 = q[2] - p[2];
			float num3 = pt[0] - p[0];
			float num4 = pt[2] - p[2];
			float num5 = num * num + num2 * num2;
			t = num * num3 + num2 * num4;
			if (num5 > 0f)
			{
				t /= num5;
			}
			if (t < 0f)
			{
				t = 0f;
			}
			else if (t > 1f)
			{
				t = 1f;
			}
			num3 = p[0] + t * num - pt[0];
			num4 = p[2] + t * num2 - pt[2];
			return num3 * num3 + num4 * num4;
		}

		public static void dtCalcPolyCenter(ref float[] tc, ushort[] idx, int nidx, float[] verts)
		{
			tc[0] = 0f;
			tc[1] = 0f;
			tc[2] = 0f;
			for (int i = 0; i < nidx; i++)
			{
				tc[0] += verts[idx[i] * 3];
				tc[1] += verts[idx[i] * 3 + 1];
				tc[2] += verts[idx[i] * 3 + 2];
			}
			float num = 1f / (float)nidx;
			tc[0] *= num;
			tc[1] *= num;
			tc[2] *= num;
		}

		public static bool dtClosestHeightPointTriangle(float[] p, float[] a, float[] b, float[] c, ref float h)
		{
			float[] dest = new float[3];
			float[] dest2 = new float[3];
			float[] dest3 = new float[3];
			dtVsub(ref dest, c, a);
			dtVsub(ref dest2, b, a);
			dtVsub(ref dest3, p, a);
			float num = dtVdot2D(dest, dest);
			float num2 = dtVdot2D(dest, dest2);
			float num3 = dtVdot2D(dest, dest3);
			float num4 = dtVdot2D(dest2, dest2);
			float num5 = dtVdot2D(dest2, dest3);
			float num6 = 1f / (num * num4 - num2 * num2);
			float num7 = (num4 * num3 - num2 * num5) * num6;
			float num8 = (num * num5 - num2 * num3) * num6;
			float num9 = 0.0001f;
			if (num7 >= 0f - num9 && num8 >= 0f - num9 && num7 + num8 <= 1f + num9)
			{
				h = a[1] + dest[1] * num7 + dest2[1] * num8;
				return true;
			}
			return false;
		}

		public static bool dtPointInPolygon(float[] pt, float[] verts, int nverts)
		{
			bool flag = false;
			int num = 0;
			int num2 = nverts - 1;
			while (num < nverts)
			{
				float[] array = dtSplit(verts, num * 3, 3);
				float[] array2 = dtSplit(verts, num2 * 3, 3);
				if (array[2] > pt[2] != array2[2] > pt[2] && pt[0] < (array2[0] - array[0]) * (pt[2] - array[2]) / (array2[2] - array[2]) + array[0])
				{
					flag = !flag;
				}
				num2 = num++;
			}
			return flag;
		}

		public static bool dtDistancePtPolyEdgesSqr(float[] pt, float[] verts, int nverts, ref float[] ed, ref float[] et)
		{
			bool flag = false;
			int num = 0;
			int num2 = nverts - 1;
			while (num < nverts)
			{
				float[] array = dtSplit(verts, num * 3, 3);
				float[] array2 = dtSplit(verts, num2 * 3, 3);
				if (array[2] > pt[2] != array2[2] > pt[2] && pt[0] < (array2[0] - array[0]) * (pt[2] - array[2]) / (array2[2] - array[2]) + array[0])
				{
					flag = !flag;
				}
				ed[num2] = dtDistancePtSegSqr2D(pt, array2, array, ref et[num2]);
				num2 = num++;
			}
			return flag;
		}

		private static void projectPoly(float[] axis, float[] poly, int npoly, ref float rmin, ref float rmax)
		{
			rmin = (rmax = dtVdot2D(axis, poly));
			for (int i = 1; i < npoly; i++)
			{
				float[] v = dtSplit(poly, i * 3, 3);
				float b = dtVdot2D(axis, v);
				rmin = dtMin(rmin, b);
				rmax = dtMax(rmax, b);
			}
		}

		private static bool overlapRange(float amin, float amax, float bmin, float bmax, float eps)
		{
			return (!(amin + eps > bmax) && !(amax - eps < bmin)) ? true : false;
		}

		public static bool dtOverlapPolyPoly2D(float[] polya, int npolya, float[] polyb, int npolyb)
		{
			float eps = 0.0001f;
			int num = 0;
			int num2 = npolya - 1;
			while (num < npolya)
			{
				float[] array = dtSplit(polya, num2 * 3, 3);
				float[] array2 = dtSplit(polya, num * 3, 3);
				float[] axis = new float[3]
				{
					array2[2] - array[2],
					0f,
					0f - (array2[0] - array[0])
				};
				float rmin = 0f;
				float rmax = 0f;
				float rmin2 = 0f;
				float rmax2 = 0f;
				projectPoly(axis, polya, npolya, ref rmin, ref rmax);
				projectPoly(axis, polyb, npolyb, ref rmin2, ref rmax2);
				if (!overlapRange(rmin, rmax, rmin2, rmax2, eps))
				{
					return false;
				}
				num2 = num++;
			}
			int num3 = 0;
			int num4 = npolyb - 1;
			while (num3 < npolyb)
			{
				float[] array3 = dtSplit(polyb, num4 * 3, 3);
				float[] array4 = dtSplit(polyb, num3 * 3, 3);
				float[] axis2 = new float[3]
				{
					array4[2] - array3[2],
					0f,
					0f - (array4[0] - array3[0])
				};
				float rmin3 = 0f;
				float rmax3 = 0f;
				float rmin4 = 0f;
				float rmax4 = 0f;
				projectPoly(axis2, polya, npolya, ref rmin3, ref rmax3);
				projectPoly(axis2, polyb, npolyb, ref rmin4, ref rmax4);
				if (!overlapRange(rmin3, rmax3, rmin4, rmax4, eps))
				{
					return false;
				}
				num4 = num3++;
			}
			return true;
		}

		public static void dtRandomPointInConvexPoly(float[] pts, int npts, ref float[] areas, float s, float t, ref float[] _out)
		{
			float num = 0f;
			for (int i = 2; i < npts; i++)
			{
				float[] a = pts.Slice(0, 3);
				float[] b = pts.Slice((i - 1) * 3, 3);
				float[] c = pts.Slice(i * 3, 3);
				areas[i] = dtTriArea2D(a, b, c);
				num += dtMax(0.001f, areas[i]);
			}
			float num2 = s * num;
			float num3 = 0f;
			float num4 = 0f;
			int num5 = 0;
			for (int j = 2; j < npts; j++)
			{
				float num6 = areas[j];
				if (num2 >= num3 && num2 < num3 + num6)
				{
					num4 = (num2 - num3) / num6;
					num5 = j;
					break;
				}
				num3 += num6;
			}
			float num7 = dtSqrt(t);
			float num8 = 1f - num7;
			float num9 = (1f - num4) * num7;
			float num10 = num4 * num7;
			float[] array = pts.Slice(0, 3);
			float[] array2 = pts.Slice((num5 - 1) * 3, 3);
			float[] array3 = pts.Slice(num5 * 3, 3);
			_out[0] = num8 * array[0] + num9 * array2[0] + num10 * array3[0];
			_out[1] = num8 * array[1] + num9 * array2[1] + num10 * array3[1];
			_out[2] = num8 * array[2] + num9 * array2[2] + num10 * array3[2];
		}

		public static void read_uint32(Stream stream, ref uint value)
		{
			byte[] array = new byte[4];
			if (stream.Read(array, 0, 4) != 4)
			{
				throw new IOException("error bytes");
			}
			value = BitConverter.ToUInt32(array, 0);
		}

		public static void read_int32(Stream stream, ref int value)
		{
			byte[] array = new byte[4];
			if (stream.Read(array, 0, 4) != 4)
			{
				throw new IOException("error bytes");
			}
			value = BitConverter.ToInt32(array, 0);
		}

		public static void read_int16(Stream stream, ref short value)
		{
			byte[] array = new byte[2];
			if (stream.Read(array, 0, 2) != 2)
			{
				throw new IOException("error bytes");
			}
			value = BitConverter.ToInt16(array, 0);
		}

		public static void read_int16s(Stream stream, short[] value, int count)
		{
			for (int i = 0; i < count; i++)
			{
				read_int16(stream, ref value[i]);
			}
		}

		public static void read_uint16(Stream stream, ref ushort value)
		{
			byte[] array = new byte[2];
			if (stream.Read(array, 0, 2) != 2)
			{
				throw new IOException("error bytes");
			}
			value = BitConverter.ToUInt16(array, 0);
		}

		public static void read_uint16s(Stream stream, ushort[] value, int count)
		{
			for (int i = 0; i < count; i++)
			{
				read_uint16(stream, ref value[i]);
			}
		}

		public static void read_floats(Stream stream, float[] value, int count)
		{
			for (int i = 0; i < count; i++)
			{
				read_float(stream, ref value[i]);
			}
		}

		public static void read_float(Stream stream, ref float value)
		{
			byte[] array = new byte[4];
			if (stream.Read(array, 0, 4) != 4)
			{
				throw new IOException("error bytes");
			}
			value = BitConverter.ToSingle(array, 0);
		}

		public void read_bytes(Stream stream, out byte[] value, int len)
		{
			value = new byte[len];
			if (stream.Read(value, 0, len) != len)
			{
				throw new IOException("error bytes");
			}
		}

		public static bool overlapSlabs(float[] amin, float[] amax, float[] bmin, float[] bmax, float px, float py)
		{
			float num = dtMax(amin[0] + px, bmin[0] + px);
			float num2 = dtMin(amax[0] - px, bmax[0] - px);
			if (num > num2)
			{
				return false;
			}
			float num3 = (amax[1] - amin[1]) / (amax[0] - amin[0]);
			float num4 = amin[1] - num3 * amin[0];
			float num5 = (bmax[1] - bmin[1]) / (bmax[0] - bmin[0]);
			float num6 = bmin[1] - num5 * bmin[0];
			float num7 = num3 * num + num4;
			float num8 = num3 * num2 + num4;
			float num9 = num5 * num + num6;
			float num10 = num5 * num2 + num6;
			float num11 = num9 - num7;
			float num12 = num10 - num8;
			if (num11 * num12 < 0f)
			{
				return true;
			}
			float num13 = dtSqr(py * 2f);
			if (num11 * num11 <= num13 || num12 * num12 <= num13)
			{
				return true;
			}
			return false;
		}

		public static float getSlabCoord(float[] va, int side)
		{
			switch (side)
			{
			case 0:
			case 4:
				return va[0];
			case 2:
			case 6:
				return va[2];
			default:
				return 0f;
			}
		}

		public static void calcSlabEndPoints(float[] va, float[] vb, ref float[] bmin, ref float[] bmax, int side)
		{
			switch (side)
			{
			case 0:
			case 4:
				if (va[2] < vb[2])
				{
					bmin[0] = va[2];
					bmin[1] = va[1];
					bmax[0] = vb[2];
					bmax[1] = vb[1];
				}
				else
				{
					bmin[0] = vb[2];
					bmin[1] = vb[1];
					bmax[0] = va[2];
					bmax[1] = va[1];
				}
				break;
			case 2:
			case 6:
				if (va[0] < vb[0])
				{
					bmin[0] = va[0];
					bmin[1] = va[1];
					bmax[0] = vb[0];
					bmax[1] = vb[1];
				}
				else
				{
					bmin[0] = vb[0];
					bmin[1] = vb[1];
					bmax[0] = va[0];
					bmax[1] = va[1];
				}
				break;
			}
		}

		public static int computeTileHash(int x, int y, int mask)
		{
			uint num = 2376512323u;
			uint num2 = 3625334849u;
			uint num3 = (uint)((int)num * x + (int)num2 * y);
			return (int)(num3 & mask);
		}

		public static uint allocLink(dtMeshTile tile)
		{
			if (tile.linksFreeList == DT_NULL_LINK)
			{
				return DT_NULL_LINK;
			}
			uint linksFreeList = tile.linksFreeList;
			tile.linksFreeList = tile.links[linksFreeList].next;
			return linksFreeList;
		}

		public static void freeLink(dtMeshTile tile, uint link)
		{
			tile.links[link].next = tile.linksFreeList;
			tile.linksFreeList = link;
		}

		public static int compareItemX(object va, object vb)
		{
			BVItem bVItem = (BVItem)va;
			BVItem bVItem2 = (BVItem)vb;
			if (bVItem.bmin[0] < bVItem2.bmin[0])
			{
				return -1;
			}
			if (bVItem.bmin[0] > bVItem2.bmin[0])
			{
				return 1;
			}
			return 0;
		}

		public static int compareItemY(object va, object vb)
		{
			BVItem bVItem = (BVItem)va;
			BVItem bVItem2 = (BVItem)vb;
			if (bVItem.bmin[1] < bVItem2.bmin[1])
			{
				return -1;
			}
			if (bVItem.bmin[1] > bVItem2.bmin[1])
			{
				return 1;
			}
			return 0;
		}

		public static int compareItemZ(object va, object vb)
		{
			BVItem bVItem = (BVItem)va;
			BVItem bVItem2 = (BVItem)vb;
			if (bVItem.bmin[2] < bVItem2.bmin[2])
			{
				return -1;
			}
			if (bVItem.bmin[2] > bVItem2.bmin[2])
			{
				return 1;
			}
			return 0;
		}

		public static void calcExtends(BVItem[] items, int imin, int imax, ushort[] bmin, ushort[] bmax)
		{
			bmin[0] = items[imin].bmin[0];
			bmin[1] = items[imin].bmin[1];
			bmin[2] = items[imin].bmin[2];
			bmax[0] = items[imin].bmax[0];
			bmax[1] = items[imin].bmax[1];
			bmax[2] = items[imin].bmax[2];
			for (int i = imin + 1; i < imax; i++)
			{
				BVItem bVItem = items[i];
				if (bVItem.bmin[0] < bmin[0])
				{
					bmin[0] = bVItem.bmin[0];
				}
				if (bVItem.bmin[1] < bmin[1])
				{
					bmin[1] = bVItem.bmin[1];
				}
				if (bVItem.bmin[2] < bmin[2])
				{
					bmin[2] = bVItem.bmin[2];
				}
				if (bVItem.bmax[0] > bmax[0])
				{
					bmax[0] = bVItem.bmax[0];
				}
				if (bVItem.bmax[1] > bmax[1])
				{
					bmax[1] = bVItem.bmax[1];
				}
				if (bVItem.bmax[2] > bmax[2])
				{
					bmax[2] = bVItem.bmax[2];
				}
			}
		}

		public static int longestAxis(ushort x, ushort y, ushort z)
		{
			int result = 0;
			ushort num = x;
			if (y > num)
			{
				result = 1;
				num = y;
			}
			if (z > num)
			{
				result = 2;
				num = z;
			}
			return result;
		}

		public static void subdivide(BVItem[] items, int imin, int imax, ref int curNode, dtBVNode[] nodes)
		{
			int num = imax - imin;
			int num2 = curNode;
			dtBVNode dtBVNode2 = nodes[curNode++];
			if (num == 1)
			{
				dtBVNode2.bmin[0] = items[imin].bmin[0];
				dtBVNode2.bmin[1] = items[imin].bmin[1];
				dtBVNode2.bmin[2] = items[imin].bmin[2];
				dtBVNode2.bmax[0] = items[imin].bmax[0];
				dtBVNode2.bmax[1] = items[imin].bmax[1];
				dtBVNode2.bmax[2] = items[imin].bmax[2];
				dtBVNode2.i = items[imin].i;
				return;
			}
			calcExtends(items, imin, imax, dtBVNode2.bmin, dtBVNode2.bmax);
			switch (longestAxis((ushort)(dtBVNode2.bmax[0] - dtBVNode2.bmin[0]), (ushort)(dtBVNode2.bmax[1] - dtBVNode2.bmin[1]), (ushort)(dtBVNode2.bmax[2] - dtBVNode2.bmin[2])))
			{
			case 0:
				Array.Sort(items, imin, num, new _compareItemX());
				break;
			case 1:
				Array.Sort(items, imin, num, new _compareItemY());
				break;
			default:
				Array.Sort(items, imin, num, new _compareItemZ());
				break;
			}
			int num3 = imin + num / 2;
			subdivide(items, imin, num3, ref curNode, nodes);
			subdivide(items, num3, imax, ref curNode, nodes);
			int num4 = curNode - num2;
			dtBVNode2.i = -num4;
		}

		public static int createBVTree(ushort[] verts, ushort[] polys, int npolys, int nvp, float cs, float ch, int nnodes, dtBVNode[] nodes)
		{
			BVItem[] array = new BVItem[npolys];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new BVItem();
			}
			for (int j = 0; j < npolys; j++)
			{
				BVItem bVItem = array[j];
				bVItem.i = j;
				ushort[] array2 = polys.Slice(j * nvp * 2, 3);
				bVItem.bmin[0] = (bVItem.bmax[0] = verts[array2[0] * 3]);
				bVItem.bmin[1] = (bVItem.bmax[1] = verts[array2[0] * 3 + 1]);
				bVItem.bmin[2] = (bVItem.bmax[2] = verts[array2[0] * 3 + 2]);
				for (int k = 1; k < nvp && array2[k] != MESH_NULL_IDX; k++)
				{
					ushort num = verts[array2[k] * 3];
					ushort num2 = verts[array2[k] * 3 + 1];
					ushort num3 = verts[array2[k] * 3 + 2];
					if (num < bVItem.bmin[0])
					{
						bVItem.bmin[0] = num;
					}
					if (num2 < bVItem.bmin[1])
					{
						bVItem.bmin[1] = num2;
					}
					if (num3 < bVItem.bmin[2])
					{
						bVItem.bmin[2] = num3;
					}
					if (num > bVItem.bmax[0])
					{
						bVItem.bmax[0] = num;
					}
					if (num2 > bVItem.bmax[1])
					{
						bVItem.bmax[1] = num2;
					}
					if (num3 > bVItem.bmax[2])
					{
						bVItem.bmax[2] = num3;
					}
				}
				bVItem.bmin[1] = (ushort)UEMathUtil.Floor((float)(int)bVItem.bmin[1] * ch / cs);
				bVItem.bmax[1] = (ushort)UEMathUtil.Ceil((float)(int)bVItem.bmax[1] * ch / cs);
			}
			int curNode = 0;
			subdivide(array, 0, npolys, ref curNode, nodes);
			array = null;
			return curNode;
		}

		public static byte classifyOffMeshPoint(float[] pt, float[] bmin, float[] bmax)
		{
			byte b = 0;
			b = (byte)(b | ((pt[0] >= bmax[0]) ? 1 : 0));
			b = (byte)(b | ((pt[2] >= bmax[2]) ? 2 : 0));
			b = (byte)(b | ((pt[0] < bmin[0]) ? 4 : 0));
			switch ((byte)(b | ((pt[2] < bmin[2]) ? 8 : 0)))
			{
			case 1:
				return 0;
			case 3:
				return 1;
			case 2:
				return 2;
			case 6:
				return 3;
			case 4:
				return 4;
			case 12:
				return 5;
			case 8:
				return 6;
			case 9:
				return 7;
			default:
				return byte.MaxValue;
			}
		}

		public static bool dtNavMeshHeaderSwapEndian(dtMeshHeader header)
		{
			return true;
		}

		public static bool dtNavMeshDataSwapEndian(dtMeshTileData mesh)
		{
			return true;
		}

		public static uint dtHashRef(uint a)
		{
			a += ~(a << 15);
			a ^= a >> 10;
			a += a << 3;
			a ^= a >> 6;
			a += ~(a << 11);
			a ^= a >> 16;
			return a;
		}

		public static bool dtStatusSucceed(uint status)
		{
			return (status & DT_SUCCESS) != 0;
		}

		public static bool dtStatusFailed(uint status)
		{
			return (status & DT_FAILURE) != 0;
		}

		public static bool dtStatusInProgress(uint status)
		{
			return (status & DT_IN_PROGRESS) != 0;
		}

		public static bool dtStatusDetail(uint status, uint detail)
		{
			return (status & detail) != 0;
		}
	}
}
