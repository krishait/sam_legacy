using UnityEngine;

namespace UEEngine
{
	public class UECollisionUtil
	{
		public static float EPSILON_COLLISION = 0.0001f;

		public static float EPSILON_DISTANCE = 0.01f;

		private static Vector3 mvN;

		private static Vector3 mvMaxT = new Vector3(-1f, -1f, -1f);

		private static float[] maSign = new float[3];

		private static Vector3 mRTTriDir;

		private static Vector3 mRTTritvec;

		private static Vector3 mRTTriqvec;

		private static float mRTTriu;

		private static float mRTTriv;

		private static float mRTTrit;

		private static float mRTTrifErr;

		private static float mRTTrifErr2 = 0.001f;

		public static bool RayToAABB3(Vector3 start, Vector3 delta, Vector3 mins, Vector3 maxs, out Vector3 point, out float fraction, out Vector3 normal)
		{
			point = start;
			mvMaxT = new Vector3(-1f, -1f, -1f);
			bool flag = true;
			maSign[0] = 0f;
			maSign[1] = 0f;
			maSign[2] = 0f;
			for (int i = 0; i < 3; i++)
			{
				if (start[i] < mins[i])
				{
					point[i] = mins[i];
					flag = false;
					maSign[i] = 1f;
					if (delta[i] != 0f)
					{
						mvMaxT[i] = (mins[i] - start[i]) / delta[i];
					}
				}
				else if (start[i] > maxs[i])
				{
					point[i] = maxs[i];
					flag = false;
					maSign[i] = -1f;
					if (delta[i] != 0f)
					{
						mvMaxT[i] = (maxs[i] - start[i]) / delta[i];
					}
				}
			}
			if (flag)
			{
				point = start;
				fraction = 0f;
				normal = Vector3.zero;
				return true;
			}
			int num = 0;
			mvN = new Vector3(0f - maSign[0], 0f, 0f);
			if (mvMaxT[1] > mvMaxT[num])
			{
				num = 1;
				mvN = new Vector3(0f, 0f - maSign[1], 0f);
			}
			if (mvMaxT[2] > mvMaxT[num])
			{
				num = 2;
				mvN = new Vector3(0f, 0f, 0f - maSign[2]);
			}
			if (mvMaxT[num] < 0f)
			{
				point = start;
				fraction = 0f;
				normal = Vector3.zero;
				return false;
			}
			for (int i = 0; i < 3; i++)
			{
				if (i != num)
				{
					point[i] = start[i] + mvMaxT[num] * delta[i];
					if (point[i] < mins[i] - EPSILON_COLLISION || point[i] > maxs[i] + EPSILON_COLLISION)
					{
						point = start;
						fraction = 0f;
						normal = Vector3.zero;
						return false;
					}
				}
			}
			fraction = mvMaxT[num];
			normal = mvN;
			return true;
		}

		public static bool RayToTriangle(Vector3 start, Vector3 delta, Vector3 v0, Vector3 v1, Vector3 v2, out Vector3 point, bool b2Sides, out float fraction)
		{
			mRTTriu = 1E-05f;
			mRTTriv = 1E-05f;
			mRTTrit = 1E-05f;
			mRTTrifErr = 1E-05f;
			mRTTriDir = delta;
			float magnitude = mRTTriDir.magnitude;
			mRTTriDir.Normalize();
			Vector3 vector = v1 - v0;
			Vector3 vector2 = v2 - v0;
			Vector3 rhs = Vector3.Cross(mRTTriDir, vector2);
			float num = Vector3.Dot(vector, rhs);
			if (!b2Sides)
			{
				if (num < mRTTrifErr)
				{
					point = Vector3.zero;
					fraction = 0f;
					return false;
				}
			}
			else if (num < mRTTrifErr && num > 0f - mRTTrifErr)
			{
				point = Vector3.zero;
				fraction = 0f;
				return false;
			}
			mRTTritvec = start - v0;
			mRTTriu = Vector3.Dot(mRTTritvec, rhs);
			if (mRTTriu < 0f - mRTTrifErr || mRTTriu > num + mRTTrifErr)
			{
				point = Vector3.zero;
				fraction = 0f;
				return false;
			}
			mRTTriqvec = Vector3.Cross(mRTTritvec, vector);
			mRTTriv = Vector3.Dot(mRTTriDir, mRTTriqvec);
			if (mRTTriv < 0f - mRTTrifErr || mRTTriu + mRTTriv > num + mRTTrifErr)
			{
				point = Vector3.zero;
				fraction = 0f;
				return false;
			}
			mRTTrit = Vector3.Dot(vector2, mRTTriqvec) / num;
			if (mRTTrit < 0f - mRTTrifErr2 || mRTTrit > magnitude)
			{
				point = Vector3.zero;
				fraction = 0f;
				return false;
			}
			if (mRTTrit < mRTTrifErr2)
			{
				mRTTrit = mRTTrifErr2;
			}
			float num2 = (mRTTrit - mRTTrifErr2) / magnitude;
			point = start + delta * num2;
			fraction = num2;
			return true;
		}

		public static bool AABBSphereOverlap(AABB aabb, Vector3 vCenter, float radius)
		{
			float num = 0f;
			float num2 = radius * radius;
			float num3 = vCenter.x - aabb.Center.x;
			float num4 = num3 + aabb.Extents.x;
			if (num4 < 0f)
			{
				if ((num += num4 * num4) > num2)
				{
					return false;
				}
			}
			else
			{
				num4 = num3 - aabb.Extents.x;
				if (num4 > 0f && (num += num4 * num4) > num2)
				{
					return false;
				}
			}
			num3 = vCenter.y - aabb.Center.y;
			num4 = num3 + aabb.Extents.y;
			if (num4 < 0f)
			{
				if ((num += num4 * num4) > num2)
				{
					return false;
				}
			}
			else
			{
				num4 = num3 - aabb.Extents.y;
				if (num4 > 0f && (num += num4 * num4) > num2)
				{
					return false;
				}
			}
			num3 = vCenter.z - aabb.Center.z;
			num4 = num3 + aabb.Extents.z;
			if (num4 < 0f)
			{
				if ((num += num4 * num4) > num2)
				{
					return false;
				}
			}
			else
			{
				num4 = num3 - aabb.Extents.z;
				if (num4 > 0f && (num += num4 * num4) > num2)
				{
					return false;
				}
			}
			return num <= num2;
		}

		public static bool AABBAABBOverlap(Vector3 vCenter1, Vector3 vExt1, Vector3 vCenter2, Vector3 vExt2)
		{
			float num = vCenter1.x - vCenter2.x;
			if (num < 0f)
			{
				num = 0f - num;
			}
			if (vExt1.x + vExt2.x < num)
			{
				return false;
			}
			num = vCenter1.y - vCenter2.y;
			if (num < 0f)
			{
				num = 0f - num;
			}
			if (vExt1.y + vExt2.y < num)
			{
				return false;
			}
			num = vCenter1.z - vCenter2.z;
			if (num < 0f)
			{
				num = 0f - num;
			}
			if (vExt1.z + vExt2.z < num)
			{
				return false;
			}
			return true;
		}

		public static bool AABBAABBOverlap(AABB aabb1, AABB aabb2)
		{
			if (aabb1.Mins.x > aabb2.Maxs.x || aabb2.Mins.x > aabb1.Maxs.x)
			{
				return false;
			}
			if (aabb1.Mins.y > aabb2.Maxs.y || aabb2.Mins.y > aabb1.Maxs.y)
			{
				return false;
			}
			if (aabb1.Mins.z > aabb2.Maxs.z || aabb2.Mins.z > aabb1.Maxs.z)
			{
				return false;
			}
			return true;
		}

		public static bool AABBAABBOverlap(Bounds aabb1, Bounds aabb2)
		{
			if (aabb1.min.x > aabb2.max.x || aabb2.min.x > aabb1.max.x)
			{
				return false;
			}
			if (aabb1.min.y > aabb2.max.y || aabb2.min.y > aabb1.max.y)
			{
				return false;
			}
			if (aabb1.min.z > aabb2.max.z || aabb2.min.z > aabb1.max.z)
			{
				return false;
			}
			return true;
		}

		public static bool IsSphereOutsideCH(Vector3 centroid, float radius, ConvexData ch)
		{
			int faceNum = ch.GetFaceNum();
			for (int i = 0; i < faceNum; i++)
			{
				HalfSpace halfSpace = new HalfSpace(ch.GetFace(i));
				halfSpace.Translate(radius);
				if (halfSpace.Outside(centroid))
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsVertexOutsideCH(Vector3 v, ConvexData ch)
		{
			return IsSphereOutsideCH(v, 0f, ch);
		}

		public static bool SphereCollideWithCH(Vector3 start, Vector3 delta, float radius, ConvexData ch, ref CovFace hitFace, ref Vector3 hitPos, ref float fraction)
		{
			CovFace covFace = null;
			int faceNum = ch.GetFaceNum();
			for (int i = 0; i < faceNum; i++)
			{
				covFace = ch.GetFace(i);
				if (SphereIntersectFacePreTest(start, delta, radius, covFace) && SphereIntersectFaceExactTest(start, delta, radius, covFace, ref hitPos, ref fraction))
				{
					hitFace = covFace;
					return true;
				}
			}
			return false;
		}

		public static bool RayIntersectWithCH(Vector3 start, Vector3 delta, ConvexData ch, ref CovFace hitFace, ref Vector3 hitPos, ref float fraction)
		{
			return SphereCollideWithCH(start, delta, 0f, ch, ref hitFace, ref hitPos, ref fraction);
		}

		private static bool SphereIntersectFacePreTest(Vector3 start, Vector3 delta, float radius, CovFace face)
		{
			Vector3 pos = start + delta;
			return face.Dist2Plane(start) > radius - 2E-05f && face.Dist2Plane(pos) < radius + 2E-05f;
		}

		private static bool SphereIntersectPolygonTest(Vector3 start, Vector3 delta, float radius, CovFace face, ref Vector3 hitpos, ref float fraction)
		{
			Vector3 vector = start + delta;
			float num = face.Dist2Plane(start);
			if (Vector3.Dot(delta, face.Normal) > 0f)
			{
				return false;
			}
			if (Mathf.Abs(num) < radius + 2E-05f)
			{
				for (int i = 0; i < face.GetEdgeNum(); i++)
				{
					HalfSpace halfSpace = new HalfSpace(face.GetEdgeHalfSpace(i));
					halfSpace.Translate(radius);
					if (halfSpace.Outside(start))
					{
						return false;
					}
				}
				for (int j = 0; j < face.GetExtraHSNum(); j++)
				{
					HalfSpace halfSpace2 = new HalfSpace(face.GetExtraHalfSpace(j));
					halfSpace2.Translate(radius);
					if (halfSpace2.Outside(start))
					{
						return false;
					}
				}
				fraction = 0f;
				hitpos = start;
				return true;
			}
			float num2 = face.Dist2Plane(vector);
			if (Mathf.Abs(num - num2) < 2E-05f)
			{
				return false;
			}
			if (num > radius + 2E-05f && num2 < radius + 2E-05f)
			{
				fraction = (num - radius) / (num - num2);
				hitpos = start * (1f - fraction) + vector * fraction;
				Vector3 pos = hitpos - face.Normal * radius;
				for (int k = 0; k < face.GetEdgeNum(); k++)
				{
					HalfSpace halfSpace3 = new HalfSpace(face.GetEdgeHalfSpace(k));
					if (halfSpace3.Outside(pos))
					{
						return false;
					}
				}
				for (int l = 0; l < face.GetExtraHSNum(); l++)
				{
					HalfSpace halfSpace4 = new HalfSpace(face.GetExtraHalfSpace(l));
					if (halfSpace4.Outside(pos))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		private static bool SphereIntersectFaceExactTest(Vector3 start, Vector3 delta, float radius, CovFace face, ref Vector3 hitPos, ref float fraction)
		{
			float num = Vector3.Dot(face.Normal, delta);
			if (Mathf.Abs(num) < 2E-05f)
			{
				return false;
			}
			fraction = face.Dist + radius - Vector3.Dot(face.Normal, start);
			fraction /= num;
			if (fraction < 0f || fraction > 1f)
			{
				return false;
			}
			hitPos = start + fraction * delta;
			int edgeNum = face.GetEdgeNum();
			for (int i = 0; i < edgeNum; i++)
			{
				HalfSpace halfSpace = new HalfSpace(face.GetEdgeHalfSpace(i));
				halfSpace.Translate(radius);
				if (halfSpace.Outside(hitPos))
				{
					return false;
				}
			}
			int extraHSNum = face.GetExtraHSNum();
			for (int j = 0; j < extraHSNum; j++)
			{
				HalfSpace halfSpace2 = new HalfSpace(face.GetExtraHalfSpace(j));
				halfSpace2.Translate(radius);
				if (halfSpace2.Outside(hitPos))
				{
					return false;
				}
			}
			return true;
		}
	}
}
