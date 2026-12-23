using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEBezierSeg
	{
		private List<UEBezierPoint> mLstPoints;

		public int HeadIdx { get; set; }

		public int TailIdx { get; set; }

		public Vector3 HeadCtrl { get; set; }

		public Vector3 TailCtrl { get; set; }

		public float Length { get; set; }

		public float SegTime { get; set; }

		public float Acceleration { get; set; }

		public List<UEBezierSample> LstSamples { get; private set; }

		public UEBezierSeg()
		{
			LstSamples = new List<UEBezierSample>();
		}

		public void Init(List<UEBezierPoint> lstPt, int idxHead, int idxTail, Vector3 ctrlHead, Vector3 ctrlTail)
		{
			mLstPoints = lstPt;
			HeadIdx = idxHead;
			TailIdx = idxTail;
			HeadCtrl = ctrlHead;
			TailCtrl = ctrlTail;
			UpdateSegment();
		}

		public void UpdateSegment()
		{
			if (mLstPoints.Count <= HeadIdx || mLstPoints.Count <= TailIdx)
			{
				return;
			}
			Vector3 pos = mLstPoints[HeadIdx].Pos;
			Vector3 pos2 = mLstPoints[TailIdx].Pos;
			float magnitude = (pos2 - pos).magnitude;
			Vector3 headCtrl = HeadCtrl;
			Vector3 tailCtrl = TailCtrl;
			headCtrl.Normalize();
			tailCtrl.Normalize();
			float f = Vector3.Dot(headCtrl, tailCtrl);
			magnitude *= 1f + Mathf.Abs(Mathf.Sin(Mathf.Acos(f)));
			int val = (int)(magnitude * 1f + 0.5f);
			UEMathUtil.Clamp(ref val, 5, 50);
			LstSamples.Clear();
			UEBezierSample uEBezierSample = new UEBezierSample();
			uEBezierSample.Pos = pos;
			LstSamples.Add(uEBezierSample);
			Length = 0f;
			Vector3 vector = Bezier(1f / (float)val);
			for (int i = 1; i < val - 1; i++)
			{
				float u = (float)(i + 1) / (float)val;
				Vector3 vector2 = Bezier(u);
				int index = LstSamples.Count - 1;
				Vector3 lhs = vector - LstSamples[index].Pos;
				Vector3 rhs = vector2 - vector;
				if (lhs.sqrMagnitude == 0f || rhs.sqrMagnitude == 0f)
				{
					return;
				}
				lhs.Normalize();
				rhs.Normalize();
				float num = Mathf.Abs(Vector3.Dot(lhs, rhs));
				if (num < 0.99998f)
				{
					UEBezierSample uEBezierSample2 = new UEBezierSample();
					Length += (vector - LstSamples[index].Pos).magnitude;
					uEBezierSample2.Pos = vector;
					LstSamples.Add(uEBezierSample2);
				}
				vector = vector2;
			}
			UEBezierSample uEBezierSample3 = new UEBezierSample();
			uEBezierSample3.Pos = pos2;
			Length += (pos2 - LstSamples[LstSamples.Count - 1].Pos).magnitude;
			LstSamples.Add(uEBezierSample3);
			float headSpeed = GetHeadSpeed();
			float tailSpeed = GetTailSpeed();
			SegTime = ((!(headSpeed + tailSpeed > 0f)) ? float.MaxValue : (2f * Length / (headSpeed + tailSpeed)));
			Acceleration = ((!(SegTime > float.Epsilon)) ? float.MaxValue : ((tailSpeed - headSpeed) / SegTime));
			float num2 = 0f;
			for (int j = 0; j < LstSamples.Count; j++)
			{
				UEBezierSample uEBezierSample4 = LstSamples[j];
				if (j == 0)
				{
					uEBezierSample4.Time = 0f;
					uEBezierSample4.Speed = headSpeed;
				}
				else if (j < LstSamples.Count - 1)
				{
					num2 += (uEBezierSample4.Pos - LstSamples[j - 1].Pos).magnitude;
					uEBezierSample4.Speed = Mathf.Sqrt(headSpeed * headSpeed + 2f * Acceleration * num2);
					uEBezierSample4.Time = ((!(Mathf.Abs(Acceleration) < float.Epsilon)) ? ((uEBezierSample4.Speed - headSpeed) / Acceleration) : (num2 / headSpeed));
				}
				else
				{
					uEBezierSample4.Time = SegTime;
					uEBezierSample4.Speed = tailSpeed;
				}
			}
		}

		public UEBezierPoint GetHeadPoint()
		{
			return (mLstPoints == null || HeadIdx < 0 || HeadIdx >= mLstPoints.Count) ? null : mLstPoints[HeadIdx];
		}

		public UEBezierPoint GetTailPoint()
		{
			return (mLstPoints == null || TailIdx < 0 || TailIdx >= mLstPoints.Count) ? null : mLstPoints[TailIdx];
		}

		public Vector3 GetHeadPos()
		{
			UEBezierPoint headPoint = GetHeadPoint();
			return (headPoint == null) ? Vector3.zero : headPoint.Pos;
		}

		public Vector3 GetTailPos()
		{
			UEBezierPoint tailPoint = GetTailPoint();
			return (tailPoint == null) ? Vector3.zero : tailPoint.Pos;
		}

		public float GetHeadSpeed()
		{
			return (GetHeadPoint() == null) ? 0f : GetHeadPoint().Speed;
		}

		public float GetTailSpeed()
		{
			return (GetTailPoint() == null) ? 0f : GetTailPoint().Speed;
		}

		public Vector3 Bezier(float u, bool forward = true)
		{
			if (mLstPoints == null)
			{
				return Vector3.zero;
			}
			Vector3 vector = ((!forward) ? mLstPoints[TailIdx].Pos : mLstPoints[HeadIdx].Pos);
			Vector3 vector2 = ((!forward) ? mLstPoints[HeadIdx].Pos : mLstPoints[TailIdx].Pos);
			Vector3 vector3 = ((!forward) ? TailCtrl : HeadCtrl);
			Vector3 vector4 = ((!forward) ? HeadCtrl : TailCtrl);
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			Vector3 zero4 = Vector3.zero;
			for (int i = 0; i < 3; i++)
			{
				zero3[i] = 3f * (vector3[i] - vector[i]);
				zero2[i] = 3f * (vector4[i] - vector3[i]) - zero3[i];
				zero[i] = vector2[i] - vector[i] - zero3[i] - zero2[i];
			}
			for (int j = 0; j < 3; j++)
			{
				zero4[j] = zero[j] * u * u * u + zero2[j] * u * u + zero3[j] * u + vector[j];
			}
			return zero4;
		}

		public Vector3 Vector(float u, bool forward = true)
		{
			Vector3 vector = ((!forward) ? mLstPoints[TailIdx].Dir : mLstPoints[HeadIdx].Dir);
			Vector3 vector2 = ((!forward) ? mLstPoints[HeadIdx].Dir : mLstPoints[TailIdx].Dir);
			if (u <= 0f)
			{
				return vector;
			}
			if (u >= 1f)
			{
				return vector2;
			}
			Vector3 vector3 = vector;
			Vector3 rhs = vector2;
			float magnitude = vector3.magnitude;
			vector3.Normalize();
			float magnitude2 = rhs.magnitude;
			rhs.Normalize();
			float num = Vector3.Dot(vector3, rhs);
			if (num > 1f)
			{
				return vector;
			}
			if (num < -1f)
			{
				num = -1f;
			}
			float num2 = Mathf.Acos(num);
			num2 *= u;
			Vector3 axis = Vector3.Normalize(Vector3.Cross(vector3, rhs));
			Quaternion quaternion = Quaternion.AngleAxis(num2, axis);
			vector3 = quaternion * vector3;
			if (forward)
			{
				return vector3 * (magnitude + (magnitude2 - magnitude) * u);
			}
			return -vector3 * (magnitude + (magnitude2 - magnitude) * u);
		}
	}
}
