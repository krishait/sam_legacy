using System;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Round")]
public class TweenRound : UITweener
{
	public float from;

	public float to;

	public Vector3 center;

	public int radius = 1;

	private float mCur;

	private Transform mTrans;

	private UIRect mRect;

	public Transform cachedTransform
	{
		get
		{
			if (mTrans == null)
			{
				mTrans = base.transform;
			}
			return mTrans;
		}
	}

	public float value
	{
		get
		{
			return mCur;
		}
		set
		{
			if (mRect == null || !mRect.isAnchored)
			{
				mCur = value;
				float num = (float)radius * Mathf.Sin(value * ((float)Math.PI / 180f));
				float num2 = (float)radius * Mathf.Cos(value * ((float)Math.PI / 180f));
				cachedTransform.localPosition = new Vector3(center.x + num, center.y + num2, center.z);
			}
			else
			{
				value -= mCur;
			}
		}
	}

	private void Awake()
	{
		mRect = GetComponent<UIRect>();
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		value = from * (1f - factor) + to * factor;
	}

	public static TweenRound Begin(GameObject go, float duration, float angle)
	{
		TweenRound tweenRound = UITweener.Begin<TweenRound>(go, duration);
		tweenRound.from = tweenRound.value;
		tweenRound.to = angle;
		if (duration <= 0f)
		{
			tweenRound.Sample(1f, true);
			tweenRound.enabled = false;
		}
		return tweenRound;
	}

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		from = value;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		to = value;
	}

	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		value = from;
	}

	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		value = to;
	}
}
