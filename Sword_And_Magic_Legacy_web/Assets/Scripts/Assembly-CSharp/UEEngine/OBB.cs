using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class OBB
	{
		private Vector3 mCenter;

		private Vector3 mXAxis;

		private Vector3 mYAxis;

		private Vector3 mZAxis;

		private Vector3 mExtX;

		private Vector3 mExtY;

		private Vector3 mExtZ;

		private Vector3 mExtents;

		private static short[] mIndexTriangle = new short[36]
		{
			0, 1, 3, 3, 1, 2, 2, 1, 6, 6,
			1, 5, 5, 1, 4, 4, 1, 0, 0, 3,
			4, 4, 3, 7, 3, 2, 7, 7, 2, 6,
			7, 6, 4, 4, 6, 5
		};

		private static short[] mIndexWire = new short[24]
		{
			0, 1, 1, 2, 2, 3, 3, 0, 0, 4,
			1, 5, 2, 6, 3, 7, 4, 5, 5, 6,
			6, 7, 7, 4
		};

		public Vector3 Center
		{
			get
			{
				return mCenter;
			}
			set
			{
				mCenter = value;
			}
		}

		public Vector3 XAxis
		{
			get
			{
				return mXAxis;
			}
			set
			{
				mXAxis = value;
			}
		}

		public Vector3 YAxis
		{
			get
			{
				return mYAxis;
			}
			set
			{
				mYAxis = value;
			}
		}

		public Vector3 ZAxis
		{
			get
			{
				return mZAxis;
			}
			set
			{
				mZAxis = value;
			}
		}

		public Vector3 ExtX
		{
			get
			{
				return mExtX;
			}
			set
			{
				mExtX = value;
			}
		}

		public Vector3 ExtY
		{
			get
			{
				return mExtY;
			}
			set
			{
				mExtY = value;
			}
		}

		public Vector3 ExtZ
		{
			get
			{
				return mExtZ;
			}
			set
			{
				mExtZ = value;
			}
		}

		public Vector3 Extents
		{
			get
			{
				return mExtents;
			}
			set
			{
				mExtents = value;
			}
		}

		public OBB()
		{
		}

		public OBB(OBB obb)
		{
			Center = obb.Center;
			XAxis = obb.XAxis;
			YAxis = obb.YAxis;
			ZAxis = obb.ZAxis;
			ExtX = obb.ExtX;
			ExtY = obb.ExtY;
			ExtZ = obb.ExtZ;
			Extents = obb.Extents;
		}

		private void Clear()
		{
			Center = Vector3.zero;
			XAxis = Vector3.zero;
			YAxis = Vector3.zero;
			ZAxis = Vector3.zero;
			ExtX = Vector3.zero;
			ExtY = Vector3.zero;
			ExtZ = Vector3.zero;
			Extents = Vector3.zero;
		}

		public void CompleteExtAxis()
		{
			ExtX = XAxis * Extents.x;
			ExtY = YAxis * Extents.y;
			ExtZ = ZAxis * Extents.z;
		}

		public bool IsPointIn(Vector3 v)
		{
			Vector3 rhs = v - Center;
			float num = Vector3.Dot(XAxis, rhs);
			if (num < 0f - Extents.x || num > Extents.x)
			{
				return false;
			}
			num = Vector3.Dot(YAxis, rhs);
			if (num < 0f - Extents.y || num > Extents.y)
			{
				return false;
			}
			num = Vector3.Dot(ZAxis, rhs);
			if (num < 0f - Extents.z || num > Extents.z)
			{
				return false;
			}
			return true;
		}

		public void Build(AABB aabb)
		{
			Center = aabb.Center;
			XAxis = Vector3.right;
			YAxis = Vector3.up;
			ZAxis = Vector3.forward;
			Extents = aabb.Extents;
			CompleteExtAxis();
		}

		public void Build(List<Vector3> lstVertPos)
		{
			Clear();
			if (lstVertPos.Count > 0)
			{
				Matrix3x3 oBBOrientation = GetOBBOrientation(lstVertPos);
				oBBOrientation.Transpose();
				Vector3 vector = new Vector3(lstVertPos[0].x, lstVertPos[0].y, lstVertPos[0].z) * oBBOrientation;
				Vector3 vector2 = vector;
				for (int i = 1; i < lstVertPos.Count; i++)
				{
					Vector3 rhs = new Vector3(lstVertPos[i].x, lstVertPos[i].y, lstVertPos[i].z) * oBBOrientation;
					vector = Vector3.Max(vector, rhs);
					vector2 = Vector3.Min(vector2, rhs);
				}
				oBBOrientation.Transpose();
				Vector3 row = oBBOrientation.GetRow(0);
				Vector3 row2 = oBBOrientation.GetRow(1);
				Vector3 row3 = oBBOrientation.GetRow(2);
				Center = 0.5f * (vector + vector2) * oBBOrientation;
				XAxis = Vector3.Normalize(row);
				YAxis = Vector3.Normalize(row2);
				ZAxis = Vector3.Normalize(row3);
				Extents = 0.5f * (vector - vector2);
				CompleteExtAxis();
			}
		}

		public void Build(OBB obb1, OBB obb2)
		{
			Clear();
			List<Vector3> list = new List<Vector3>();
			obb1.GetVertices(list, null, true);
			List<Vector3> list2 = new List<Vector3>();
			obb2.GetVertices(list2, null, true);
			list.AddRange(list2);
			Build(list);
		}

		public void GetVertices(List<Vector3> lstVertPos, List<short> lstIndices, bool wire)
		{
			if (lstVertPos != null)
			{
				lstVertPos.Clear();
				lstVertPos[0] = Center - ExtX + ExtY + ExtZ;
				lstVertPos[1] = lstVertPos[0] + 2f * ExtX;
				lstVertPos[2] = lstVertPos[1] - 2f * ExtZ;
				lstVertPos[3] = lstVertPos[2] - 2f * ExtX;
				lstVertPos[4] = Center - ExtX - ExtY + ExtZ;
				lstVertPos[5] = lstVertPos[4] + 2f * ExtX;
				lstVertPos[6] = lstVertPos[5] - 2f * ExtZ;
				lstVertPos[7] = lstVertPos[6] - 2f * ExtX;
			}
			if (lstIndices != null)
			{
				lstIndices.Clear();
				if (wire)
				{
					lstIndices.AddRange(mIndexWire);
				}
				else
				{
					lstIndices.AddRange(mIndexTriangle);
				}
			}
		}

		public static Matrix3x3 GetOBBOrientation(List<Vector3> lstVertPos)
		{
			Matrix3x3 result = default(Matrix3x3);
			if (lstVertPos == null || lstVertPos.Count <= 0)
			{
				return result;
			}
			result = GetConvarianceMatrix(lstVertPos);
			Matrix3x3 vout;
			Vector3 dout;
			GetEigenVectors(out vout, out dout, result);
			return vout;
		}

		public static Matrix3x3 GetConvarianceMatrix(List<Vector3> lstVertPos)
		{
			Matrix3x3 result = default(Matrix3x3);
			if (lstVertPos == null || lstVertPos.Count <= 0)
			{
				return result;
			}
			double[] array = new double[3];
			double[,] array2 = new double[3, 3];
			array[0] = (array[1] = (array[2] = 0.0));
			array2[0, 0] = (array2[1, 0] = (array2[2, 0] = 0.0));
			array2[0, 1] = (array2[1, 1] = (array2[2, 1] = 0.0));
			array2[0, 2] = (array2[1, 2] = (array2[2, 2] = 0.0));
			for (int i = 0; i < lstVertPos.Count; i++)
			{
				array[0] += lstVertPos[i].x;
				array[1] += lstVertPos[i].y;
				array[2] += lstVertPos[i].z;
				array2[0, 0] += lstVertPos[i].x * lstVertPos[i].x;
				array2[1, 1] += lstVertPos[i].y * lstVertPos[i].y;
				array2[2, 2] += lstVertPos[i].z * lstVertPos[i].z;
				array2[0, 1] += lstVertPos[i].x * lstVertPos[i].y;
				array2[0, 2] += lstVertPos[i].x * lstVertPos[i].z;
				array2[1, 2] += lstVertPos[i].y * lstVertPos[i].z;
			}
			float num = lstVertPos.Count;
			result[0, 0] = (float)(array2[0, 0] - array[0] * array[0] / (double)num) / num;
			result[1, 1] = (float)(array2[1, 1] - array[1] * array[1] / (double)num) / num;
			result[2, 2] = (float)(array2[2, 2] - array[2] * array[2] / (double)num) / num;
			result[0, 1] = (float)(array2[0, 1] - array[0] * array[1] / (double)num) / num;
			result[1, 2] = (float)(array2[1, 2] - array[1] * array[2] / (double)num) / num;
			result[0, 2] = (float)(array2[0, 2] - array[0] * array[2] / (double)num) / num;
			result[1, 0] = result[0, 1];
			result[2, 0] = result[0, 2];
			result[2, 1] = result[1, 2];
			return result;
		}

		public static void Rotate(ref Matrix3x3 a, ref double g, ref double h, double s, double tau, int i, int j, int k, int l)
		{
			g = a[i, j];
			h = a[k, l];
			a[i, j] = (float)(g - s * (h + g * tau));
			a[k, l] = (float)(h + s * (g - h * tau));
		}

		public static void GetEigenVectors(out Matrix3x3 vout, out Vector3 dout, Matrix3x3 a)
		{
			int num = 3;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Matrix3x3 a2 = Matrix3x3.zero;
			Vector3 zero3 = Vector3.zero;
			a2.Identity();
			for (int i = 0; i < num; i++)
			{
				zero[i] = a[i, i];
				zero3[i] = a[i, i];
				zero2[i] = 0f;
			}
			int num2 = 0;
			for (int j = 0; j < 50; j++)
			{
				double num3 = 0.0;
				for (int i = 0; i < num; i++)
				{
					for (int k = i + 1; k < num; k++)
					{
						num3 += (double)Mathf.Abs(a[i, k]);
					}
				}
				if (num3 == 0.0)
				{
					a2.Transpose();
					vout = a2;
					dout = zero3;
					return;
				}
				double num4 = ((j >= 3) ? 0.0 : (0.2 * num3 / (double)(num * num)));
				for (int i = 0; i < num; i++)
				{
					for (int k = i + 1; k < num; k++)
					{
						double g = 100.0 * (double)Mathf.Abs(a[i, k]);
						if (j > 3 && (double)Mathf.Abs(zero3[i]) + g == (double)Mathf.Abs(zero3[i]) && (double)Mathf.Abs(zero3[k]) + g == (double)Mathf.Abs(zero3[k]))
						{
							a[i, k] = 0f;
						}
						else
						{
							if (!((double)Mathf.Abs(a[i, k]) > num4))
							{
								continue;
							}
							double num5 = zero3[k] - zero3[i];
							double num6;
							if (g == 0.0)
							{
								num6 = (double)a[i, k] / num5;
							}
							else
							{
								double num7 = 0.5 * num5 / (double)a[i, k];
								num6 = 1.0 / (double)(Mathf.Abs((float)num7) + Mathf.Sqrt((float)(1.0 + num7 * num7)));
								if (num7 < 0.0)
								{
									num6 = 0.0 - num6;
								}
							}
							double num8 = 1.0 / (double)Mathf.Sqrt((float)(1.0 + num6 * num6));
							double num9 = num6 * num8;
							double tau = num9 / (1.0 + num8);
							num5 = num6 * (double)a[i, k];
							zero2[i] -= (float)num5;
							zero2[k] += (float)num5;
							zero3[i] -= (float)num5;
							zero3[k] += (float)num5;
							a[i, k] = 0f;
							for (int l = 0; l < i; l++)
							{
								Rotate(ref a, ref g, ref num5, num9, tau, l, i, l, k);
							}
							for (int l = i + 1; l < k; l++)
							{
								Rotate(ref a, ref g, ref num5, num9, tau, i, l, l, k);
							}
							for (int l = k + 1; l < num; l++)
							{
								Rotate(ref a, ref g, ref num5, num9, tau, i, l, k, l);
							}
							for (int l = 0; l < num; l++)
							{
								Rotate(ref a2, ref g, ref num5, num9, tau, l, i, l, k);
							}
							num2++;
						}
					}
				}
				for (int i = 0; i < num; i++)
				{
					zero[i] += zero2[i];
					zero3[i] = zero[i];
					zero2[i] = 0f;
				}
			}
			a2.Transpose();
			vout = a2;
			dout = zero3;
		}
	}
}
