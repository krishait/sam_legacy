using System;
using UnityEngine;

namespace UEDialog
{
	[AddComponentMenu("NGUI/Tween/Tween Fill Amount")]
	public class TweenFillAmount : UITweener
	{
		[Range(0f, 1f)]
		public float from = 1f;

		[Range(0f, 1f)]
		public float to = 1f;

		private UIBasicSprite mSprite;

		public UIBasicSprite cachedSprite
		{
			get
			{
				if (mSprite == null)
				{
					mSprite = GetComponent<UIBasicSprite>();
				}
				return mSprite;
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
				return cachedSprite.fillAmount;
			}
			set
			{
				cachedSprite.fillAmount = value;
			}
		}

		protected override void OnUpdate(float factor, bool isFinished)
		{
			value = Mathf.Lerp(from, to, factor);
		}

		public static TweenFillAmount Begin(GameObject go, float duration, float fillAmount)
		{
			TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(go, duration);
			tweenFillAmount.from = tweenFillAmount.value;
			tweenFillAmount.to = fillAmount;
			if (duration <= 0f)
			{
				tweenFillAmount.Sample(1f, true);
				tweenFillAmount.enabled = false;
			}
			return tweenFillAmount;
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
