using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEScnDataBezier : UEScnData
	{
		private List<UEBezierPoint> mLstPoint = new List<UEBezierPoint>();

		private List<UEBezierSeg> mLstSeg = new List<UEBezierSeg>();

		public uint NextPathID { get; set; }

		public BEZIER_LOOP LoopType { get; set; }

		public bool PassMapVail { get; set; }

		public bool HighAccuracy { get; set; }

		public bool PathMoveCurve { get; set; }

		public float PathMoveCheckRadius { get; set; }

		public bool ParadeCurve { get; set; }

		public List<UEBezierSample> LstPathMoveSamples { get; private set; }

		public List<AABB> LstPathMoveAABBs { get; set; }

		public UEScnDataBezier()
			: base(ScnDataType.SDT_BEZIER)
		{
			LstPathMoveSamples = new List<UEBezierSample>();
			LstPathMoveAABBs = new List<AABB>();
			PathMoveCheckRadius = 20f;
		}

		internal bool IsSkipInClient()
		{
			return !PathMoveCurve && !ParadeCurve;
		}

		public bool IsClosedCurve()
		{
			if (GetPointNum() < 4)
			{
				return false;
			}
			UEBezierPoint point = GetPoint(GetPointNum() - 1);
			UEBezierPoint point2 = GetPoint(0);
			return point2.Pos == point.Pos;
		}

		public UEBezierPoint AddPoint(Vector3 pos, int idx = 0)
		{
			UEBezierPoint uEBezierPoint = new UEBezierPoint();
			uEBezierPoint.Pos = pos;
			mLstPoint.Add(uEBezierPoint);
			if (mLstPoint.Count > 1)
			{
				int num = mLstPoint.Count - 2;
				UEBezierPoint uEBezierPoint2 = mLstPoint[num];
				UEBezierSeg uEBezierSeg = new UEBezierSeg();
				mLstSeg.Add(uEBezierSeg);
				uEBezierSeg.Init(mLstPoint, num, mLstPoint.Count - 1, uEBezierPoint2.Pos, uEBezierPoint.Pos);
			}
			return uEBezierPoint;
		}

		public bool RemovePoint(int index)
		{
			UEBezierSeg segpre = null;
			UEBezierSeg segnex = null;
			if (GetCurPointSeg(index, ref segpre, ref segnex))
			{
				if (segpre == null)
				{
					mLstSeg.Remove(segnex);
					for (int i = 0; i < mLstSeg.Count; i++)
					{
						mLstSeg[i].HeadIdx--;
						mLstSeg[i].TailIdx--;
					}
				}
				else if (segnex == null)
				{
					mLstSeg.Remove(segpre);
				}
				else
				{
					segnex.HeadCtrl = segpre.HeadCtrl;
					segnex.HeadIdx = segpre.HeadIdx;
					segnex.TailIdx--;
					int num = mLstSeg.IndexOf(segnex);
					for (int j = num + 1; j < mLstSeg.Count; j++)
					{
						mLstSeg[j].HeadIdx--;
						mLstSeg[j].TailIdx--;
					}
					mLstSeg.Remove(segpre);
				}
				mLstPoint.RemoveAt(index);
				for (int k = 0; k < mLstSeg.Count; k++)
				{
					mLstSeg[k].UpdateSegment();
				}
				return true;
			}
			return false;
		}

		public void CheckBezier()
		{
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				mLstSeg[i].HeadIdx = i;
				mLstSeg[i].TailIdx = i + 1;
			}
		}

		public void UpdateBezierCurve()
		{
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				mLstSeg[i].UpdateSegment();
			}
		}

		public UEBezierSeg GetPreSeg(UEBezierSeg seg)
		{
			if (seg == null)
			{
				return null;
			}
			if (seg.HeadIdx <= 0 || seg.HeadIdx >= mLstPoint.Count)
			{
				return null;
			}
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				if (mLstSeg[i].TailIdx == seg.HeadIdx)
				{
					return mLstSeg[i];
				}
			}
			return null;
		}

		public UEBezierSeg GetNextSeg(UEBezierSeg seg)
		{
			if (seg == null)
			{
				return null;
			}
			if (seg.TailIdx <= 0 || seg.TailIdx >= mLstPoint.Count - 1)
			{
				return null;
			}
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				if (mLstSeg[i].HeadIdx == seg.TailIdx)
				{
					return mLstSeg[i];
				}
			}
			return null;
		}

		public bool GetCurPointSeg(int point, ref UEBezierSeg segpre, ref UEBezierSeg segnex)
		{
			if (point < 0 || point >= mLstPoint.Count)
			{
				segpre = null;
				segnex = null;
				return false;
			}
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				if (mLstSeg[i].HeadIdx == point)
				{
					segnex = mLstSeg[i];
				}
				if (mLstSeg[i].TailIdx == point)
				{
					segpre = mLstSeg[i];
				}
			}
			return true;
		}

		public bool IsSelfIntersect()
		{
			if (mLstSeg.Count <= 0)
			{
				return false;
			}
			UEBezierSeg uEBezierSeg = null;
			UEBezierSeg uEBezierSeg2 = null;
			int num = 0;
			while (num < mLstSeg.Count)
			{
				UEBezierSeg segment = GetSegment(num++);
				int num2 = num;
				if (num2 < mLstSeg.Count)
				{
					uEBezierSeg = GetSegment(num2++);
				}
				Vector3 headPos = segment.GetHeadPos();
				Vector3 tailPos = segment.GetTailPos();
				int num3 = 0;
				while (num3 < mLstSeg.Count)
				{
					UEBezierSeg segment2 = GetSegment(num3++);
					if (segment2 != segment)
					{
						Vector3 headPos2 = segment2.GetHeadPos();
						Vector3 tailPos2 = segment2.GetTailPos();
						float Px = 0f;
						float Py = 0f;
						int num4 = UEMathUtil.UE_2DIntersectSS(ref Px, ref Py, headPos.x, headPos.z, tailPos.x, tailPos.z, headPos2.x, headPos2.z, tailPos2.x, tailPos2.z);
						if (num4 == 1)
						{
							return true;
						}
					}
				}
				uEBezierSeg2 = segment;
			}
			UEBezierSeg segment3 = GetSegment(0);
			UEBezierSeg segment4 = GetSegment(mLstSeg.Count - 1);
			if (segment3 == null || segment4 == null)
			{
				return false;
			}
			Vector3 pos = GetPoint(0).Pos;
			Vector3 pos2 = GetPoint(mLstPoint.Count - 1).Pos;
			int num5 = 0;
			while (num5 < mLstSeg.Count)
			{
				UEBezierSeg segment5 = GetSegment(num5++);
				Vector3 headPos3 = segment5.GetHeadPos();
				Vector3 tailPos3 = segment5.GetTailPos();
				float Px2 = 0f;
				float Py2 = 0f;
				int num6 = UEMathUtil.UE_2DIntersectSS(ref Px2, ref Py2, pos.x, pos.z, pos2.x, pos2.z, headPos3.x, headPos3.z, tailPos3.x, tailPos3.z);
				if (num6 == 1)
				{
					return true;
				}
			}
			return false;
		}

		public int GetSegNum()
		{
			return (mLstSeg != null) ? mLstSeg.Count : 0;
		}

		public int GetPointNum()
		{
			return (mLstPoint != null) ? mLstPoint.Count : 0;
		}

		public UEBezierSeg GetSegment(int n)
		{
			return (n < 0 || n >= mLstSeg.Count) ? null : mLstSeg[n];
		}

		public UEBezierPoint GetPoint(int n)
		{
			return (n < 0 || n >= mLstPoint.Count) ? null : mLstPoint[n];
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataBezier uEScnDataBezier = data as UEScnDataBezier;
			if (uEScnDataBezier != null)
			{
				NextPathID = uEScnDataBezier.NextPathID;
				LoopType = uEScnDataBezier.LoopType;
				PassMapVail = uEScnDataBezier.PassMapVail;
				HighAccuracy = uEScnDataBezier.HighAccuracy;
				PathMoveCurve = uEScnDataBezier.PathMoveCurve;
				ParadeCurve = uEScnDataBezier.ParadeCurve;
				mLstPoint.Clear();
				int count = uEScnDataBezier.mLstPoint.Count;
				for (int i = 0; i < count; i++)
				{
					UEBezierPoint uEBezierPoint = new UEBezierPoint();
					uEBezierPoint.CloneData(uEScnDataBezier.mLstPoint[i]);
					mLstPoint.Add(uEBezierPoint);
				}
				mLstSeg.Clear();
				int count2 = uEScnDataBezier.mLstSeg.Count;
				for (int j = 0; j < count2; j++)
				{
					UEBezierSeg uEBezierSeg = new UEBezierSeg();
					Vector3 headCtrl = uEScnDataBezier.mLstSeg[j].HeadCtrl;
					Vector3 tailCtrl = uEScnDataBezier.mLstSeg[j].TailCtrl;
					int headIdx = uEScnDataBezier.mLstSeg[j].HeadIdx;
					int tailIdx = uEScnDataBezier.mLstSeg[j].TailIdx;
					uEBezierSeg.Init(mLstPoint, headIdx, tailIdx, headCtrl, tailCtrl);
					uEBezierSeg.Length = uEScnDataBezier.mLstSeg[j].Length;
					mLstSeg.Add(uEBezierSeg);
				}
			}
		}

		public void GeneratePathMoveSamples()
		{
			float val = PathMoveCheckRadius;
			UEMathUtil.ClampFloor(ref val, 5f);
			LstPathMoveSamples.Clear();
			LstPathMoveAABBs.Clear();
			if (mLstPoint.Count < 2 || mLstSeg.Count < 1)
			{
				return;
			}
			for (int i = 0; i < mLstSeg.Count; i++)
			{
				mLstSeg[i].UpdateSegment();
			}
			float num = 0f;
			float num2 = 0f;
			UEBezierPoint uEBezierPoint = mLstPoint[0];
			UEBezierPoint uEBezierPoint2 = mLstPoint[mLstPoint.Count - 1];
			float num3 = uEBezierPoint.Speed;
			UEBezierSample uEBezierSample = new UEBezierSample();
			uEBezierSample.Pos = uEBezierPoint.Pos;
			uEBezierSample.Time = num2;
			uEBezierSample.Speed = uEBezierPoint.Speed;
			LstPathMoveSamples.Add(uEBezierSample);
			AABB aABB = new AABB();
			aABB.AddVertex(uEBezierPoint.Pos);
			for (int j = 0; j < mLstSeg.Count; j++)
			{
				UEBezierPoint uEBezierPoint3 = mLstPoint[j];
				UEBezierPoint uEBezierPoint4 = mLstPoint[j + 1];
				UEBezierSeg uEBezierSeg = mLstSeg[j];
				for (int k = 0; k < uEBezierSeg.LstSamples.Count - 1; k++)
				{
					UEBezierSample uEBezierSample2 = uEBezierSeg.LstSamples[k];
					UEBezierSample uEBezierSample3 = uEBezierSeg.LstSamples[k + 1];
					Vector3 vec = uEBezierSample3.Pos - uEBezierSample2.Pos;
					float num4 = UEMathUtil.Normalize(ref vec);
					Vector3 pos = uEBezierSample2.Pos;
					float num5 = num4;
					while (num5 + num > val)
					{
						float num6 = val - num;
						pos += vec * num6;
						float num7 = Mathf.Sqrt(uEBezierSample2.Speed * uEBezierSample2.Speed + 2f * uEBezierSeg.Acceleration * num6);
						num2 += 2f * num6 / (num3 + num7);
						num3 = num7;
						aABB.AddVertex(pos);
						aABB.CompleteCenterExts();
						LstPathMoveAABBs.Add(aABB);
						uEBezierSample = new UEBezierSample();
						uEBezierSample.Pos = pos;
						uEBezierSample.Time = num2;
						uEBezierSample.Speed = num3;
						LstPathMoveSamples.Add(uEBezierSample);
						aABB.Clear();
						aABB.AddVertex(pos);
						num5 -= num6;
						num = 0f;
					}
					num += num5;
					num2 += 2f * num5 / (uEBezierSample3.Speed + num3);
					num3 = uEBezierSample3.Speed;
					if (num > 0f)
					{
						aABB.AddVertex(uEBezierSample3.Pos);
					}
				}
			}
			aABB.AddVertex(uEBezierPoint2.Pos);
			aABB.CompleteCenterExts();
			LstPathMoveAABBs.Add(aABB);
			uEBezierSample = new UEBezierSample();
			uEBezierSample.Pos = uEBezierPoint2.Pos;
			uEBezierSample.Time = num2;
			uEBezierSample.Speed = num3;
			LstPathMoveSamples.Add(uEBezierSample);
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version > 4)
			{
				UELogMan.LogError("bezier data was exported by a newer editor!");
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			if (version <= 1)
			{
				PathMoveCurve = false;
				PathMoveCheckRadius = 20f;
			}
			else
			{
				PathMoveCurve = fs.Reader.ReadBoolean();
				PathMoveCheckRadius = fs.Reader.ReadSingle();
			}
			NextPathID = fs.Reader.ReadUInt32();
			LoopType = (BEZIER_LOOP)fs.Reader.ReadInt32();
			PassMapVail = fs.Reader.ReadBoolean();
			HighAccuracy = fs.Reader.ReadBoolean();
			if (version >= 4)
			{
				ParadeCurve = fs.Reader.ReadBoolean();
			}
			mLstPoint.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEBezierPoint uEBezierPoint = new UEBezierPoint();
				uEBezierPoint.Pos = EditSLBinary.LoadVector3(fs);
				uEBezierPoint.Dir = EditSLBinary.LoadVector3(fs);
				uEBezierPoint.Speed = fs.Reader.ReadSingle();
				if (version >= 3)
				{
					uEBezierPoint.MoveActFlag = (SPECIAL_MOVE)fs.Reader.ReadInt32();
				}
				mLstPoint.Add(uEBezierPoint);
			}
			mLstSeg.Clear();
			int num2 = fs.Reader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				UEBezierSeg uEBezierSeg = new UEBezierSeg();
				Vector3 ctrlHead = EditSLBinary.LoadVector3(fs);
				Vector3 ctrlTail = EditSLBinary.LoadVector3(fs);
				int idxHead = fs.Reader.ReadInt32();
				int idxTail = fs.Reader.ReadInt32();
				uEBezierSeg.Length = fs.Reader.ReadSingle();
				uEBezierSeg.Init(mLstPoint, idxHead, idxTail, ctrlHead, ctrlTail);
				mLstSeg.Add(uEBezierSeg);
			}
			if (version > 1)
			{
				LstPathMoveSamples.Clear();
				LstPathMoveAABBs.Clear();
				int num3 = fs.Reader.ReadInt32();
				for (int k = 0; k < num3; k++)
				{
					UEBezierSample uEBezierSample = new UEBezierSample();
					uEBezierSample.Pos = EditSLBinary.LoadVector3(fs);
					uEBezierSample.Time = fs.Reader.ReadSingle();
					uEBezierSample.Speed = fs.Reader.ReadSingle();
					LstPathMoveSamples.Add(uEBezierSample);
				}
				int num4 = fs.Reader.ReadInt32();
				for (int l = 0; l < num4; l++)
				{
					AABB item = EditSLBinary.LoadAABB(fs);
					LstPathMoveAABBs.Add(item);
				}
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(PathMoveCurve);
			fs.Writer.Write(PathMoveCheckRadius);
			fs.Writer.Write(NextPathID);
			fs.Writer.Write((int)LoopType);
			fs.Writer.Write(PassMapVail);
			fs.Writer.Write(HighAccuracy);
			fs.Writer.Write(ParadeCurve);
			int pointNum = GetPointNum();
			fs.Writer.Write(pointNum);
			for (int i = 0; i < pointNum; i++)
			{
				UEBezierPoint uEBezierPoint = mLstPoint[i];
				EditSLBinary.SaveVector3(fs, uEBezierPoint.Pos);
				EditSLBinary.SaveVector3(fs, uEBezierPoint.Dir);
				fs.Writer.Write(uEBezierPoint.Speed);
				fs.Writer.Write((int)uEBezierPoint.MoveActFlag);
			}
			int segNum = GetSegNum();
			fs.Writer.Write(segNum);
			for (int j = 0; j < segNum; j++)
			{
				UEBezierSeg uEBezierSeg = mLstSeg[j];
				uEBezierSeg.UpdateSegment();
				EditSLBinary.SaveVector3(fs, uEBezierSeg.HeadCtrl);
				EditSLBinary.SaveVector3(fs, uEBezierSeg.TailCtrl);
				fs.Writer.Write(uEBezierSeg.HeadIdx);
				fs.Writer.Write(uEBezierSeg.TailIdx);
				fs.Writer.Write(uEBezierSeg.Length);
			}
			int count = LstPathMoveSamples.Count;
			fs.Writer.Write(count);
			for (int k = 0; k < count; k++)
			{
				UEBezierSample uEBezierSample = LstPathMoveSamples[k];
				EditSLBinary.SaveVector3(fs, uEBezierSample.Pos);
				fs.Writer.Write(uEBezierSample.Time);
				fs.Writer.Write(uEBezierSample.Speed);
			}
			int count2 = LstPathMoveAABBs.Count;
			fs.Writer.Write(count2);
			for (int l = 0; l < count2; l++)
			{
				AABB aabb = LstPathMoveAABBs[l];
				EditSLBinary.SaveAABB(fs, aabb);
			}
			return true;
		}
	}
}
