using UnityEngine;

public class UECameraCtrl
{
	public enum CTRL_TYPE
	{
		INVALID = 0,
		LOGIN = 1,
		GAME = 2,
		ANIM = 3,
		FREE = 4,
		HOME = 5
	}

	private Quaternion mQuaternion;

	private Quaternion mQuatStart;

	private Quaternion mQuatEnd;

	private UECounter mCntRotate;

	private bool mRotate;

	private Vector3 mPosStart;

	private Vector3 mPosEnd;

	private UECounter mCntTrans;

	private bool mTrans;

	public Vector3 Pos { get; private set; }

	public Vector3 Dir
	{
		get
		{
			return mQuaternion * Vector3.forward;
		}
		set
		{
		}
	}

	public Vector3 Right
	{
		get
		{
			return mQuaternion * Vector3.right;
		}
		set
		{
		}
	}

	public Vector3 Up
	{
		get
		{
			return mQuaternion * Vector3.up;
		}
		set
		{
		}
	}

	public CTRL_TYPE CtrlType { get; protected set; }

	public UECameraCtrl()
	{
		CtrlType = CTRL_TYPE.INVALID;
		mCntRotate = new UECounter();
		mCntTrans = new UECounter();
		mQuaternion = Quaternion.identity;
	}

	public virtual bool Reset()
	{
		return true;
	}

	public virtual void Tick(uint deltime)
	{
		mCntRotate.IncCounter(deltime);
		if (mRotate)
		{
			if (!mCntRotate.IsFull())
			{
				float t = (float)mCntRotate.counter / (float)mCntRotate.period;
				mQuaternion = Quaternion.Lerp(mQuatStart, mQuatEnd, t);
			}
			else
			{
				mQuaternion = mQuatEnd;
				mRotate = false;
			}
		}
		mCntTrans.IncCounter(deltime);
		if (mTrans)
		{
			if (!mCntTrans.IsFull())
			{
				float t2 = (float)mCntTrans.counter / (float)mCntTrans.period;
				Pos = Vector3.Lerp(mPosStart, mPosEnd, t2);
			}
			else
			{
				Pos = mPosEnd;
				mTrans = false;
			}
		}
	}

	public virtual void SetDestDir(Vector3 dir, uint time = 100u)
	{
		SetDestDir(dir, Vector3.up, time);
	}

	public virtual void SetDestDir(Vector3 dir, Vector3 up, uint time = 100u)
	{
		mCntRotate.period = time;
		mCntRotate.Reset();
		mQuatStart = mQuaternion;
		mQuatEnd.SetLookRotation(dir, up);
		mRotate = true;
	}

	public virtual void SetDir(Vector3 dir)
	{
		SetDir(dir, Vector3.up);
	}

	public virtual void SetDir(Vector3 dir, Vector3 up)
	{
		Quaternion quaternion = default(Quaternion);
		quaternion.SetLookRotation(dir, up);
		mQuaternion = quaternion;
	}

	public virtual void SetPos(Vector3 pos)
	{
		Pos = pos;
	}

	public virtual void SetDestPos(Vector3 pos, uint time = 100u)
	{
		mCntTrans.period = time;
		mCntTrans.Reset();
		mPosStart = Pos;
		mPosEnd = pos;
		mTrans = true;
	}

	public float GetDegreePixcelRatioWidth()
	{
		return 360f / (float)Screen.width;
	}

	public float GetDegreePixcelRatioHeight()
	{
		return 180f / (float)Screen.height;
	}

	public float ClipYawDegree(float fYawDeg)
	{
		while (fYawDeg < 0f)
		{
			fYawDeg += 360f;
		}
		while (fYawDeg > 360f)
		{
			fYawDeg -= 360f;
		}
		return fYawDeg;
	}

	private float ClipPitchDegree(ref float pitch)
	{
		pitch = Mathf.Clamp(pitch, -89f, 60f);
		return pitch;
	}

	public void Apply()
	{
		SetPos(Pos);
		SetDir(Dir);
	}
}
