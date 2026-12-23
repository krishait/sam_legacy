using UnityEngine;

namespace UEEngine
{
	public class UEAnimationMotion
	{
		public const float STOP_TIME = 0.2f;

		protected string mClipName = string.Empty;

		protected AnimationState mActiveState;

		protected ANIM_STOP_STATE mState;

		protected float mBeginTime;

		public bool IsLoop { get; set; }

		public UEAnimationMotion(string clipname, AnimationState animstate)
		{
			mClipName = clipname;
			mActiveState = animstate;
			mState = ANIM_STOP_STATE.ANIM_PLAY;
		}

		public ANIM_STOP_STATE GetState()
		{
			return mState;
		}

		public AnimationState GetAnimState()
		{
			return mActiveState;
		}

		public void ResetState(AnimationState stat)
		{
			Release();
			mActiveState = stat;
			mState = ANIM_STOP_STATE.ANIM_PLAY;
		}

		public void SetSpeed(float speed)
		{
			if (null != mActiveState)
			{
				mActiveState.speed = speed;
			}
		}

		public bool IsPlaying()
		{
			return mState == ANIM_STOP_STATE.ANIM_PLAY;
		}

		public bool IsStoped()
		{
			return mState == ANIM_STOP_STATE.ANIM_STOPED;
		}

		public void StopAnimation()
		{
			if (null == mActiveState)
			{
				mState = ANIM_STOP_STATE.ANIM_STOPED;
				return;
			}
			if (!IsLoop)
			{
				mState = ANIM_STOP_STATE.ANIM_STOPED;
				return;
			}
			mState = ANIM_STOP_STATE.ANIM_STOPING;
			mBeginTime = 0f;
		}

		public void Update()
		{
			if (mState == ANIM_STOP_STATE.ANIM_STOPED)
			{
				return;
			}
			if (null == mActiveState || !mActiveState.enabled)
			{
				mState = ANIM_STOP_STATE.ANIM_STOPED;
			}
			else if (mState == ANIM_STOP_STATE.ANIM_STOPING)
			{
				mBeginTime += UEEngineRoot.RealTime.DeltaTime;
				if (mBeginTime >= 0.2f)
				{
					mActiveState.enabled = false;
					mState = ANIM_STOP_STATE.ANIM_STOPED;
				}
				else
				{
					mActiveState.weight = 1f - mBeginTime / 0.2f;
				}
			}
		}

		public void Release()
		{
			mState = ANIM_STOP_STATE.ANIM_NONE;
			mActiveState = null;
			mBeginTime = 0f;
		}
	}
}
