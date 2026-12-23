using UnityEngine;

namespace UEEngine
{
	public class UERealtime : IUERealtime
	{
		private float realTime;

		private float deltaTime;

		private float mUpdateInterval = 0.5f;

		private float mLastTimeRec;

		private int mFrameCnt;

		private float mFPS;

		public float FPS
		{
			get
			{
				return mFPS;
			}
		}

		public float DeltaTime
		{
			get
			{
				return deltaTime;
			}
		}

		public float MilliDeltaTime
		{
			get
			{
				return deltaTime * 1000f;
			}
		}

		public float RealTime
		{
			get
			{
				return realTime;
			}
		}

		internal void Start()
		{
			realTime = Time.realtimeSinceStartup;
			mLastTimeRec = Time.realtimeSinceStartup;
			mFrameCnt = 0;
		}

		internal void Update()
		{
			deltaTime = (Time.realtimeSinceStartup - realTime) * Time.timeScale;
			realTime = Time.realtimeSinceStartup;
			mFrameCnt++;
			if (Time.realtimeSinceStartup > mLastTimeRec + mUpdateInterval)
			{
				mFPS = (float)mFrameCnt / (Time.realtimeSinceStartup - mLastTimeRec);
				mFrameCnt = 0;
				mLastTimeRec = Time.realtimeSinceStartup;
			}
		}
	}
}
