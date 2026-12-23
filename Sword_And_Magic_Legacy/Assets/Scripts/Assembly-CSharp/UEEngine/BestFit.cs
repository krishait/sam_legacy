using System;
using UnityEngine;

namespace UEEngine
{
	internal class BestFit
	{
		private class Eigen
		{
			private float[,] mElement = new float[3, 3];

			private float[] mDiag = new float[3];

			private float[] mSubd = new float[3];

			private bool mIsRotation;

			public float[,] Elements
			{
				get
				{
					return mElement;
				}
			}

			public void DecrSortEigenStuff()
			{
				Tridiagonal();
				QLAlgorithm();
				DecreasingSort();
				GuaranteeRotation();
			}

			private void Tridiagonal()
			{
				float num = mElement[0, 0];
				float num2 = mElement[0, 1];
				float num3 = mElement[0, 2];
				float num4 = mElement[1, 1];
				float num5 = mElement[1, 2];
				float num6 = mElement[2, 2];
				mDiag[0] = num;
				mSubd[2] = 0f;
				if (num3 != 0f)
				{
					float num7 = Mathf.Sqrt(num2 * num2 + num3 * num3);
					float num8 = 1f / num7;
					num2 *= num8;
					num3 *= num8;
					float num9 = 2f * num2 * num5 + num3 * (num6 - num4);
					mDiag[1] = num4 + num3 * num9;
					mDiag[2] = num6 - num3 * num9;
					mSubd[0] = num7;
					mSubd[1] = num5 - num2 * num9;
					mElement[0, 0] = 1f;
					mElement[0, 1] = 0f;
					mElement[0, 2] = 0f;
					mElement[1, 0] = 0f;
					mElement[1, 1] = num2;
					mElement[1, 2] = num3;
					mElement[2, 0] = 0f;
					mElement[2, 1] = num3;
					mElement[2, 2] = 0f - num2;
					mIsRotation = false;
				}
				else
				{
					mDiag[1] = num4;
					mDiag[2] = num6;
					mSubd[0] = num2;
					mSubd[1] = num5;
					mElement[0, 0] = 1f;
					mElement[0, 1] = 0f;
					mElement[0, 2] = 0f;
					mElement[1, 0] = 0f;
					mElement[1, 1] = 1f;
					mElement[1, 2] = 0f;
					mElement[2, 0] = 0f;
					mElement[2, 1] = 0f;
					mElement[2, 2] = 1f;
					mIsRotation = true;
				}
			}

			private bool QLAlgorithm()
			{
				for (int i = 0; i < 3; i++)
				{
					int j;
					for (j = 0; j < 32; j++)
					{
						int k;
						for (k = i; k <= 1; k++)
						{
							float num = Mathf.Abs(mDiag[k]) + Mathf.Abs(mDiag[k + 1]);
							if (Mathf.Abs(mSubd[k]) + num == num)
							{
								break;
							}
						}
						if (k == i)
						{
							break;
						}
						float num2 = (mDiag[i + 1] - mDiag[i]) / (2f * mSubd[i]);
						float num3 = Mathf.Sqrt(num2 * num2 + 1f);
						num2 = ((!(num2 < 0f)) ? (mDiag[k] - mDiag[i] + mSubd[i] / (num2 + num3)) : (mDiag[k] - mDiag[i] + mSubd[i] / (num2 - num3)));
						float num4 = 1f;
						float num5 = 1f;
						float num6 = 0f;
						for (int num7 = k - 1; num7 >= i; num7--)
						{
							float num8 = num4 * mSubd[num7];
							float num9 = num5 * mSubd[num7];
							if (Mathf.Abs(num8) >= Mathf.Abs(num2))
							{
								num5 = num2 / num8;
								num3 = Mathf.Sqrt(num5 * num5 + 1f);
								mSubd[num7 + 1] = num8 * num3;
								num4 = 1f / num3;
								num5 *= num4;
							}
							else
							{
								num4 = num8 / num2;
								num3 = Mathf.Sqrt(num4 * num4 + 1f);
								mSubd[num7 + 1] = num2 * num3;
								num5 = 1f / num3;
								num4 *= num5;
							}
							num2 = mDiag[num7 + 1] - num6;
							num3 = (mDiag[num7] - num2) * num4 + 2f * num9 * num5;
							num6 = num4 * num3;
							mDiag[num7 + 1] = num2 + num6;
							num2 = num5 * num3 - num9;
							for (int l = 0; l < 3; l++)
							{
								num8 = mElement[l, num7 + 1];
								mElement[l, num7 + 1] = num4 * mElement[l, num7] + num5 * num8;
								mElement[l, num7] = num5 * mElement[l, num7] - num4 * num8;
							}
						}
						mDiag[i] -= num6;
						mSubd[i] = num2;
						mSubd[k] = 0f;
					}
					if (j == 32)
					{
						return false;
					}
				}
				return true;
			}

			private void DecreasingSort()
			{
				for (int i = 0; i <= 1; i++)
				{
					int num = i;
					float num2 = mDiag[num];
					for (int j = i + 1; j < 3; j++)
					{
						if (mDiag[j] > num2)
						{
							num = j;
							num2 = mDiag[num];
						}
					}
					if (num != i)
					{
						mDiag[num] = mDiag[i];
						mDiag[i] = num2;
						for (int j = 0; j < 3; j++)
						{
							float num3 = mElement[j, i];
							mElement[j, i] = mElement[j, num];
							mElement[j, num] = num3;
							mIsRotation = !mIsRotation;
						}
					}
				}
			}

			private void GuaranteeRotation()
			{
				if (!mIsRotation)
				{
					for (int i = 0; i < 3; i++)
					{
						mElement[i, 0] = 0f - mElement[i, 0];
					}
				}
			}
		}

		private const float FM_PI = (float)Math.PI;

		private const float FM_DEG_TO_RAD = (float)Math.PI / 180f;

		private const float FM_RAD_TO_DEG = 180f / (float)Math.PI;

		private static void fm_identity(ref Matrix4x4 matrix)
		{
			matrix = Matrix4x4.identity;
		}

		private static void fm_matrixMultiply(Matrix4x4 a, Matrix4x4 b, ref Matrix4x4 ret)
		{
			ret = a * b;
		}

		private static void fm_matrixToQuat(Matrix4x4 matrix, ref Quaternion quat)
		{
			Vector4 column = matrix.GetColumn(1);
			Vector4 column2 = matrix.GetColumn(2);
			quat = Quaternion.LookRotation(new Vector3(column2.x, column2.y, column2.z), new Vector3(column.x, column.y, column.z));
		}

		private static void fm_getTranslation(Matrix4x4 matrix, ref Vector3 t)
		{
			t[0] = matrix[12];
			t[1] = matrix[13];
			t[2] = matrix[14];
		}

		private static void fm_rotate(Matrix4x4 matrix, Vector3 v, ref Vector3 t)
		{
			float value = matrix[0] * v[0] + matrix[4] * v[1] + matrix[8] * v[2];
			float value2 = matrix[1] * v[0] + matrix[5] * v[1] + matrix[9] * v[2];
			float value3 = matrix[2] * v[0] + matrix[6] * v[1] + matrix[10] * v[2];
			t[0] = value;
			t[1] = value2;
			t[2] = value3;
		}

		private static void fm_inverseRT(Matrix4x4 matrix, Vector3 pos, ref Vector3 t)
		{
			float num = pos[0] - matrix[12];
			float num2 = pos[1] - matrix[13];
			float num3 = pos[2] - matrix[14];
			t[0] = matrix[0] * num + matrix[1] * num2 + matrix[2] * num3;
			t[1] = matrix[4] * num + matrix[5] * num2 + matrix[6] * num3;
			t[2] = matrix[8] * num + matrix[9] * num2 + matrix[10] * num3;
		}

		private static void fm_setTranslation(Vector3 translation, ref Matrix4x4 matrix)
		{
			matrix[12] = translation[0];
			matrix[13] = translation[1];
			matrix[14] = translation[2];
		}

		private static void fm_transform(Matrix4x4 matrix, Vector3 v, ref Vector3 t)
		{
			float value = matrix[0] * v[0] + matrix[4] * v[1] + matrix[8] * v[2] + matrix[12];
			float value2 = matrix[1] * v[0] + matrix[5] * v[1] + matrix[9] * v[2] + matrix[13];
			float value3 = matrix[2] * v[0] + matrix[6] * v[1] + matrix[10] * v[2] + matrix[14];
			t[0] = value;
			t[1] = value2;
			t[2] = value3;
		}

		private static void fm_quatToMatrix(Quaternion quat, ref Matrix4x4 matrix)
		{
			matrix.SetTRS(Vector3.zero, quat, new Vector3(1f, 1f, 1f));
		}

		private static void fm_cross(Vector3 a, Vector3 b, ref Vector3 cross)
		{
			cross = Vector3.Cross(a, b);
		}

		private static float fm_dot(Vector3 p1, Vector3 p2)
		{
			return Vector3.Dot(p1, p2);
		}

		private static void fm_rotationArc(Vector3 v0, Vector3 v1, ref Quaternion quat)
		{
			Vector3 cross = Vector3.zero;
			fm_cross(v0, v1, ref cross);
			float num = fm_dot(v0, v1);
			float num2 = Mathf.Sqrt((1f + num) * 2f);
			float num3 = 1f / num2;
			quat[0] = cross[0] * num3;
			quat[1] = cross[1] * num3;
			quat[2] = cross[2] * num3;
			quat[3] = num2 * 0.5f;
		}

		private static void fm_planeToMatrix(Vector4 plane, ref Matrix4x4 matrix)
		{
			Vector3 up = Vector3.up;
			Quaternion quat = Quaternion.identity;
			Vector3 v = new Vector3(plane[0], plane[1], plane[2]);
			fm_rotationArc(up, v, ref quat);
			fm_quatToMatrix(quat, ref matrix);
			Vector3 v2 = new Vector3(0f, 0f - plane[3], 0f);
			Vector3 t = Vector3.zero;
			fm_transform(matrix, v2, ref t);
			fm_setTranslation(t, ref matrix);
		}

		private static void fm_planeToQuat(Vector4 plane, ref Quaternion quat, ref Vector3 pos)
		{
			Vector3 up = Vector3.up;
			Matrix4x4 matrix = Matrix4x4.identity;
			fm_rotationArc(up, plane, ref quat);
			fm_quatToMatrix(quat, ref matrix);
			fm_transform(v: new Vector3(0f, plane[3], 0f), matrix: matrix, t: ref pos);
		}

		private static void fm_eulerToQuat(float roll, float pitch, float yaw, ref Quaternion quat)
		{
			roll *= 0.5f;
			pitch *= 0.5f;
			yaw *= 0.5f;
			float num = Mathf.Cos(roll);
			float num2 = Mathf.Cos(pitch);
			float num3 = Mathf.Cos(yaw);
			float num4 = Mathf.Sin(roll);
			float num5 = Mathf.Sin(pitch);
			float num6 = Mathf.Sin(yaw);
			float num7 = num2 * num3;
			float num8 = num5 * num6;
			float num9 = num5 * num3;
			float num10 = num2 * num6;
			quat[0] = num4 * num7 - num * num8;
			quat[1] = num * num9 + num4 * num10;
			quat[2] = num * num10 - num4 * num9;
			quat[3] = num * num7 + num4 * num8;
		}

		private static void fm_eulerToQuat(Vector3 euler, ref Quaternion quat)
		{
			fm_eulerToQuat(euler[0], euler[1], euler[2], ref quat);
		}

		private static void fm_eulerMatrix(float ax, float ay, float az, ref Matrix4x4 matrix)
		{
			Quaternion quat = Quaternion.identity;
			fm_eulerToQuat(ax, ay, az, ref quat);
			fm_quatToMatrix(quat, ref matrix);
		}

		public static bool ComputeBestFitPlane(Vector3[] points, float[] weights, ref Vector4 plane)
		{
			if (points == null || points.Length <= 0)
			{
				return false;
			}
			if (weights != null && weights.Length != points.Length)
			{
				return false;
			}
			Vector3 zero = Vector3.zero;
			float num = 0f;
			for (int i = 0; i < points.Length; i++)
			{
				float num2 = ((weights == null) ? 1f : weights[i]);
				zero += num2 * points[i];
				num += num2;
			}
			float num3 = 1f / num;
			zero = num3 * zero;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			for (int j = 0; j < points.Length; j++)
			{
				float num10 = ((weights == null) ? 1f : weights[j]);
				zero += num10 * points[j];
				Vector3 vector = num10 * (points[j] - zero);
				num4 += vector[0] * vector[0];
				num5 += vector[0] * vector[1];
				num6 += vector[0] * vector[2];
				num7 += vector[1] * vector[1];
				num8 += vector[1] * vector[2];
				num9 += vector[2] * vector[2];
			}
			num4 *= num3;
			num5 *= num3;
			num6 *= num3;
			num7 *= num3;
			num8 *= num3;
			num9 *= num3;
			Eigen eigen = new Eigen();
			eigen.Elements[0, 0] = num4;
			eigen.Elements[0, 1] = num5;
			eigen.Elements[0, 2] = num6;
			eigen.Elements[1, 0] = num5;
			eigen.Elements[1, 1] = num7;
			eigen.Elements[1, 2] = num8;
			eigen.Elements[2, 0] = num6;
			eigen.Elements[2, 1] = num8;
			eigen.Elements[2, 2] = num9;
			eigen.DecrSortEigenStuff();
			Vector3 p = new Vector3(eigen.Elements[0, 2], eigen.Elements[1, 2], eigen.Elements[2, 2]);
			plane[0] = p[0];
			plane[1] = p[1];
			plane[2] = p[2];
			plane[3] = 0f - fm_dot(p, zero);
			return true;
		}
	}
}
