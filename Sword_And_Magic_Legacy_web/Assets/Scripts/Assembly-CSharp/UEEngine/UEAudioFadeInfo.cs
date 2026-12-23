using UnityEngine;

namespace UEEngine
{
	public class UEAudioFadeInfo
	{
		public AUDIO_FADE_TYPE mFadeType;

		private AnimationCurve mFadeCurve = new AnimationCurve();

		private float mBeingTime;

		private UEAudioParam mParam;

		public float FadeBeginVolum { get; set; }

		public float FadeEndVolum { get; set; }

		public UEAudioFadeInfo(UEAudioParam param)
		{
			mParam = param;
		}

		public bool IsFadeOut()
		{
			return mFadeType == AUDIO_FADE_TYPE.FINISHED;
		}

		public void BeginFade(float fadetime, float beginvolum, float endvolum)
		{
			if (!(fadetime <= 0f) && beginvolum != endvolum)
			{
				FadeBeginVolum = beginvolum;
				FadeEndVolum = endvolum;
				mParam.VolumeScale = beginvolum;
				mFadeCurve = new AnimationCurve();
				mFadeCurve.AddKey(0f, beginvolum);
				mFadeCurve.AddKey(fadetime, endvolum);
				mBeingTime = Time.realtimeSinceStartup;
				if (beginvolum > endvolum)
				{
					mFadeType = AUDIO_FADE_TYPE.FADEOUT;
				}
				else
				{
					mFadeType = AUDIO_FADE_TYPE.FADDIN;
				}
			}
		}

		public void StopFade()
		{
			mParam = null;
			mFadeCurve = null;
			mBeingTime = 0f;
			mFadeType = AUDIO_FADE_TYPE.NONE;
		}

		public void Update()
		{
			if (mFadeType != AUDIO_FADE_TYPE.NONE && mFadeType != AUDIO_FADE_TYPE.FINISHED && mParam != null)
			{
				mParam.VolumeScale = mFadeCurve.Evaluate(Time.realtimeSinceStartup - mBeingTime);
				if (IsFadeOver(Time.realtimeSinceStartup))
				{
					mFadeType = AUDIO_FADE_TYPE.FINISHED;
				}
			}
		}

		private bool IsFadeOver(float time)
		{
			if (mFadeCurve == null)
			{
				return false;
			}
			float num = 0f;
			if (mFadeCurve.keys.Length > 0)
			{
				num = mFadeCurve.keys[mFadeCurve.keys.Length - 1].time + 0.1f;
			}
			if (time - mBeingTime >= num)
			{
				return true;
			}
			return false;
		}
	}
}
