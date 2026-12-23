using System;
using UnityEngine;

namespace UEDialog
{
	[AddComponentMenu("NGUI/Tween/Tween UISlider")]
	public class TweenUISlider : UITweener
	{
		[Range(0f, 1f)]
		public float from = 1f;

		[Range(0f, 1f)]
		public float to = 1f;

		private UISlider mSlider;

		public UISlider cachedSlider
		{
			get
			{
				if (mSlider == null)
				{
					mSlider = GetComponent<UISlider>();
				}
				return mSlider;
			}
		}

		[Obsolete("Use 'value' instead")]
		public float fillAmount
		{
			get
			{
				return value;
			}
			set
			{
				this.value = value;
			}
		}

		public float value
		{
			get
			{
				return cachedSlider.value;
			}
			set
			{
				cachedSlider.value = value;
			}
		}

		protected override void OnUpdate(float factor, bool isFinished)
		{
			value = Mathf.Lerp(from, to, factor);
		}

		public static TweenUISlider Begin(GameObject go, float duration, float progress)
		{
			TweenUISlider tweenUISlider = UITweener.Begin<TweenUISlider>(go, duration);
			tweenUISlider.from = tweenUISlider.value;
			tweenUISlider.to = progress;
			if (duration <= 0f)
			{
				tweenUISlider.Sample(1f, true);
				tweenUISlider.enabled = false;
			}
			return tweenUISlider;
		}

		public override void SetStartToCurrentValue()
		{
			from = value;
		}

		public override void SetEndToCurrentValue()
		{
			to = value;
		}
	}
}
