using UnityEngine;

namespace UEEngine
{
	public class HalfSpace
	{
		private static float mDistTreash = 2E-05f;

		protected Vector3 mNormal = Vector3.up;

		protected float mD;

		public Vector3 Normal
		{
			get
			{
				return mNormal;
			}
			set
			{
				mNormal = value;
			}
		}

		public float Dist
		{
			get
			{
				return mD;
			}
			set
			{
				mD = value;
			}
		}

		public HalfSpace()
		{
		}

		public HalfSpace(Vector3 v1, Vector3 v2, Vector3 v3)
		{
			Set(v1, v2, v3);
		}

		public HalfSpace(HalfSpace hs)
		{
			mNormal = hs.Normal;
			mD = hs.Dist;
		}

		public static void SetDistThresh(float treash = 2E-05f)
		{
			mDistTreash = treash;
		}

		public void Set(Vector3 v1, Vector3 v2, Vector3 v3)
		{
			mNormal = Vector3.Cross(v2 - v1, v3 - v1);
			mNormal.Normalize();
			SetNV(mNormal, v1);
		}

		public void SetNV(Vector3 normal, Vector3 v)
		{
			mNormal = normal;
			mNormal.Normalize();
			mD = Vector3.Dot(mNormal, v);
		}

		public virtual void Transform(Matrix4x4 mtxTrans)
		{
			Matrix4x4 transpose = mtxTrans.transpose;
			Vector3 rhs = new Vector3(transpose.GetRow(3).x, transpose.GetRow(3).y, transpose.GetRow(3).z);
			Vector3 vector = new Vector3(transpose.GetColumn(0).x, transpose.GetColumn(0).y, transpose.GetColumn(0).z);
			float magnitude = vector.magnitude;
			Matrix3x3 matrix3x = new Matrix3x3(transpose.m00 / magnitude, transpose.m01 / magnitude, transpose.m02 / magnitude, transpose.m10 / magnitude, transpose.m11 / magnitude, transpose.m12 / magnitude, transpose.m20 / magnitude, transpose.m21 / magnitude, transpose.m22 / magnitude);
			mNormal = matrix3x * mNormal;
			mNormal.Normalize();
			mD = magnitude * mD + Vector3.Dot(mNormal, rhs);
		}

		public virtual void MirrorTransform(ConvexData.MIRROR_TYPE mirror)
		{
			switch (mirror)
			{
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_X:
				mNormal.x = 0f - mNormal.x;
				break;
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_Y:
				mNormal.y = 0f - mNormal.y;
				break;
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_Z:
				mNormal.z = 0f - mNormal.z;
				break;
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_XY:
			{
				float x = mNormal.x;
				mNormal.x = mNormal.y;
				mNormal.y = x;
				break;
			}
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_YZ:
			{
				float x = mNormal.y;
				mNormal.y = mNormal.z;
				mNormal.z = x;
				break;
			}
			case ConvexData.MIRROR_TYPE.MIRROR_AXIS_XZ:
			{
				float x = mNormal.x;
				mNormal.x = mNormal.z;
				mNormal.z = x;
				break;
			}
			}
		}

		public void Translate(float delta)
		{
			mD += delta;
		}

		public void Inverse()
		{
			mD = 0f - mD;
			mNormal = -mNormal;
		}

		public float Dist2Plane(Vector3 pos)
		{
			float num = Vector3.Dot(pos, mNormal);
			return num - mD;
		}

		public bool Inside(Vector3 pos)
		{
			return Dist2Plane(pos) < 0f - mDistTreash;
		}

		public bool Outside(Vector3 pos)
		{
			return Dist2Plane(pos) > mDistTreash;
		}

		public bool OnPlane(Vector3 pos)
		{
			return Mathf.Abs(Dist2Plane(pos)) <= mDistTreash;
		}

		public Vector3 GetPorjectPos(Vector3 pos)
		{
			return pos - Dist2Plane(pos) * mNormal;
		}

		public int IntersectLineSeg(Vector3 v1, Vector3 v2, ref Vector3 inter)
		{
			inter = Vector3.zero;
			bool flag = OnPlane(v1);
			bool flag2 = OnPlane(v2);
			if (flag && flag2)
			{
				return 3;
			}
			if (flag)
			{
				return 1;
			}
			if (flag2)
			{
				return 2;
			}
			if (Outside(v1) == Outside(v2))
			{
				return 0;
			}
			Vector3 vector = v2 - v1;
			float num = mD - Vector3.Dot(mNormal, v1);
			num /= Vector3.Dot(mNormal, vector);
			inter = v1 + num * vector;
			return 4;
		}

		public static bool BestFitPlane(Vector3[] verts, ref HalfSpace plane, float maxDistErr)
		{
			Vector4 plane2 = Vector4.zero;
			BestFit.ComputeBestFitPlane(verts, null, ref plane2);
			Vector3 normal = new Vector3(plane2[0], plane2[1], plane2[2]);
			plane.Normal = normal;
			plane.Dist = 0f - plane2[3];
			for (int i = 0; i < verts.Length; i++)
			{
				if (plane.Dist2Plane(verts[i]) > maxDistErr)
				{
					return false;
				}
			}
			return true;
		}
	}
}
