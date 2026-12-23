using UEEngine;
using UnityEngine;

public class UEBezierWalker
{
	protected UEScnDataBezier mBezier;

	protected float mSpeed;

	protected int mCurSeg;

	protected int mCurSegTime;

	protected int mPasSegTime;

	protected bool mForwardStop;

	public uint BezierID { get; set; }

	public bool Forward { get; set; }

	public int TotalTime { get; private set; }

	public int TimeCnt { get; private set; }

	public bool Loop { get; set; }

	public bool Walking { get; private set; }

	public bool Paused { get; private set; }

	private void CalcTotalTime()
	{
		if (mBezier == null)
		{
			TotalTime = 0;
			return;
		}
		int segNum = mBezier.GetSegNum();
		float num = 0f;
		for (int i = 0; i < segNum; i++)
		{
			num += mBezier.GetSegment(i).SegTime;
		}
		TotalTime = (int)(1000f * num);
	}

	public bool BindBezier(UEScnDataBezier bezier)
	{
		TimeCnt = 0;
		mCurSeg = 0;
		mPasSegTime = 0;
		mForwardStop = false;
		Walking = false;
		Paused = false;
		if (bezier == null)
		{
			BezierID = 0u;
			mBezier = null;
			return true;
		}
		mBezier = bezier;
		BezierID = bezier.ID;
		CalcTotalTime();
		return true;
	}

	public bool StartWalk(bool loop, bool forward)
	{
		if (mBezier == null || mBezier.GetSegNum() <= 0)
		{
			return false;
		}
		Loop = loop;
		Forward = forward;
		TimeCnt = 0;
		mCurSeg = ((!Forward) ? (mBezier.GetSegNum() - 1) : 0);
		mCurSegTime = (int)(mBezier.GetSegment(0).SegTime * 1000f);
		mPasSegTime = 0;
		Walking = true;
		Paused = false;
		return true;
	}

	public void Pause(bool pause)
	{
		if (pause)
		{
			if (Walking)
			{
				Paused = true;
				Walking = false;
			}
		}
		else if (Paused)
		{
			Paused = false;
			Walking = true;
		}
	}

	public bool Tick(uint deltime)
	{
		if (mBezier == null || !Walking)
		{
			return true;
		}
		int segNum = mBezier.GetSegNum();
		if (segNum <= 0)
		{
			return true;
		}
		int num = (int)deltime;
		num %= TotalTime;
		TimeCnt += num;
		if (Forward)
		{
			while (TimeCnt >= mPasSegTime + mCurSegTime)
			{
				if (mCurSeg + 1 >= segNum)
				{
					if (!Loop)
					{
						TimeCnt = mPasSegTime + mCurSegTime;
						Walking = false;
						mForwardStop = true;
						break;
					}
					mCurSeg = 0;
					mPasSegTime = 0;
					TimeCnt -= TotalTime;
					if (TimeCnt < 0)
					{
						TimeCnt = 0;
					}
				}
				else
				{
					mCurSeg++;
					mPasSegTime += mCurSegTime;
				}
				UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
				mCurSegTime = (int)(segment.SegTime * 1000f);
			}
		}
		else
		{
			while (TimeCnt >= mPasSegTime + mCurSegTime)
			{
				if (mCurSegTime - 1 < 0)
				{
					if (!Loop)
					{
						TimeCnt = mPasSegTime + mCurSegTime;
						Walking = false;
						mForwardStop = false;
						break;
					}
					mCurSeg = segNum - 1;
					mPasSegTime = 0;
					TimeCnt -= TotalTime;
					if (TimeCnt < 0)
					{
						TimeCnt = 0;
					}
				}
				else
				{
					mCurSeg--;
					mPasSegTime += mCurSegTime;
				}
				UEBezierSeg segment2 = mBezier.GetSegment(mCurSeg);
				mCurSegTime = (int)(segment2.SegTime * 1000f);
			}
		}
		return true;
	}

	public Vector3 GetPos()
	{
		if (mBezier == null || mBezier.GetSegNum() <= 0)
		{
			return Vector3.zero;
		}
		UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
		if (segment == null)
		{
			return Vector3.zero;
		}
		float num = 0.001f * (float)(TimeCnt - mPasSegTime);
		for (int i = 0; i < segment.LstSamples.Count - 1; i++)
		{
			UEBezierSample uEBezierSample = segment.LstSamples[i + 1];
			if (!(num > uEBezierSample.Time))
			{
				UEBezierSample uEBezierSample2 = segment.LstSamples[i];
				float num2 = num - uEBezierSample2.Time;
				Vector3 vector = uEBezierSample.Pos - uEBezierSample2.Pos;
				vector.Normalize();
				return uEBezierSample2.Pos + (uEBezierSample2.Speed * num2 + 0.5f * segment.Acceleration * num2 * num2) * vector;
			}
		}
		return segment.GetTailPos();
	}

	public Vector3 GetDir()
	{
		if (!Walking || mBezier == null || mBezier.GetSegNum() <= 0)
		{
			return Vector3.forward;
		}
		UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
		if (segment == null)
		{
			return Vector3.forward;
		}
		if (TimeCnt - mPasSegTime == 0)
		{
			return segment.GetHeadPoint().Dir;
		}
		float num = 0.001f * (float)(TimeCnt - mPasSegTime);
		for (int i = 0; i < segment.LstSamples.Count - 1; i++)
		{
			UEBezierSample uEBezierSample = segment.LstSamples[i + 1];
			if (!(num > uEBezierSample.Time))
			{
				UEBezierSample uEBezierSample2 = segment.LstSamples[i];
				Vector3 result = uEBezierSample.Pos - uEBezierSample2.Pos;
				result.Normalize();
				return result;
			}
		}
		return segment.GetTailPoint().Dir;
	}

	public SPECIAL_MOVE GetSpecialMoveFlag(bool end = false)
	{
		if (mBezier == null || mBezier.GetSegNum() <= 0 || mBezier.GetPointNum() <= 0)
		{
			return SPECIAL_MOVE.SPECIAL_PM_NONE;
		}
		if (end)
		{
			int n = (Forward ? (mBezier.GetPointNum() - 1) : 0);
			UEBezierPoint point = mBezier.GetPoint(n);
			if (point == null)
			{
				return SPECIAL_MOVE.SPECIAL_PM_NONE;
			}
			return point.MoveActFlag;
		}
		UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
		if (segment == null)
		{
			return SPECIAL_MOVE.SPECIAL_PM_NONE;
		}
		return segment.GetHeadPoint().MoveActFlag;
	}

	protected float GetCurSegRatio(out int segidx)
	{
		if (mBezier == null || mBezier.GetPointNum() <= 0)
		{
			segidx = -1;
			return 0f;
		}
		int num = -1;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (Walking || Paused)
		{
			num4 = ((!Forward) ? ((float)(mCurSegTime - (TimeCnt - mPasSegTime)) * 0.001f) : ((float)(TimeCnt - mPasSegTime) * 0.001f));
			UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
			if (segment == null)
			{
				segidx = -1;
				return 0f;
			}
			num3 = segment.GetHeadSpeed() * num4 + 0.5f * segment.Acceleration * num4 * num4;
			num2 = num3 / segment.Length;
			UEMathUtil.Clamp(ref num2, 0f, 1f);
			num = mCurSeg;
		}
		else if (mForwardStop)
		{
			num2 = 1f;
			num = mBezier.GetSegNum() - 1;
		}
		else
		{
			num2 = 1f;
			num = 0;
		}
		segidx = num;
		return num2;
	}

	public Vector3 GetMoveDir()
	{
		if (!Walking || mBezier == null || mBezier.GetSegNum() <= 0)
		{
			return Vector3.forward;
		}
		float num = (float)(TimeCnt - mPasSegTime) * 0.001f;
		UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
		if (segment == null || segment.LstSamples.Count <= 0)
		{
			return Vector3.forward;
		}
		for (int i = 0; i < segment.LstSamples.Count - 1; i++)
		{
			int num2 = i;
			UEBezierSample uEBezierSample = segment.LstSamples[num2];
			UEBezierSample uEBezierSample2 = segment.LstSamples[num2 + 1];
			if (!(num > uEBezierSample2.Time))
			{
				float num3 = num - uEBezierSample.Time;
				Vector3 result = uEBezierSample2.Pos - uEBezierSample.Pos;
				result.Normalize();
				return result;
			}
		}
		return Vector3.forward;
	}

	public bool GetMoveDirSpeed(out Vector3 dir, out float curspd, out float deltaspd)
	{
		if (!Walking || mBezier == null || mBezier.GetSegNum() <= 0)
		{
			dir = Vector3.forward;
			curspd = 0f;
			deltaspd = 0f;
			return false;
		}
		float num = (float)(TimeCnt - mPasSegTime) * 0.001f;
		UEBezierSeg segment = mBezier.GetSegment(mCurSeg);
		if (segment == null || segment.LstSamples.Count <= 0)
		{
			dir = Vector3.forward;
			curspd = 0f;
			deltaspd = 0f;
			return false;
		}
		for (int i = 0; i < segment.LstSamples.Count - 1; i++)
		{
			int num2 = i;
			UEBezierSample uEBezierSample = segment.LstSamples[num2];
			UEBezierSample uEBezierSample2 = segment.LstSamples[num2 + 1];
			if (!(num > uEBezierSample2.Time))
			{
				float num3 = num - uEBezierSample.Time;
				dir = uEBezierSample2.Pos - uEBezierSample.Pos;
				dir.Normalize();
				deltaspd = uEBezierSample2.Speed - uEBezierSample.Speed;
				curspd = uEBezierSample.Speed + segment.Acceleration * num3;
				return true;
			}
		}
		dir = Vector3.forward;
		curspd = 0f;
		deltaspd = 0f;
		return false;
	}
}
