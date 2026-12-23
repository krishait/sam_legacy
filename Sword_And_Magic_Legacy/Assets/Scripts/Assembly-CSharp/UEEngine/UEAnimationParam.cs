using UnityEngine;

namespace UEEngine
{
	public struct UEAnimationParam
	{
		public string ClipName;

		public float FadeLength;

		public float Weight;

		public float PlayTime;

		public float Cliptime;

		public float PlaySpeed;

		public bool IsLoop;

		public PlayMode mode;

		public QueueMode queue;

		public UEAnimationParam(string clipname)
		{
			ClipName = clipname;
			FadeLength = 0.3f;
			Weight = 1f;
			PlayTime = 0f;
			Cliptime = 0f;
			PlaySpeed = 1f;
			IsLoop = false;
			mode = PlayMode.StopSameLayer;
			queue = QueueMode.PlayNow;
		}

		private void ResetState(AnimationState state)
		{
			state.weight = 1f;
			state.normalizedTime = 0f;
			state.speed = 1f;
		}

		public void UpdateAnimState(AnimationState state)
		{
			state.blendMode = AnimationBlendMode.Blend;
			ResetState(state);
			if (Weight > 0f && Weight < 1f)
			{
				state.weight = Weight;
			}
			if (Cliptime > 0f)
			{
				state.normalizedTime = Cliptime;
			}
			if (PlaySpeed != 1f)
			{
				state.speed = PlaySpeed;
			}
			else if (PlayTime > 0f)
			{
				state.speed = state.length / PlayTime;
			}
		}
	}
}
