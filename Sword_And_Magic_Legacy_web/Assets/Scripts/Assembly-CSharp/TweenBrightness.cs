using System;
using UnityEngine;

[AddComponentMenu("NGUI/Tween/Tween Brightness")]
public class TweenBrightness : UITweener
{
	[Range(0f, 1f)]
	public float from = 1f;

	[Range(0f, 1f)]
	public float to = 1f;

	private bool mCached;

	private UIWidget mWidget;

	private Material mMat;

	private Light mLight;

	private SpriteRenderer mSr;

	private Color mColor;

	[Obsolete("Use 'value' instead")]
	public float brightness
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
			if (!mCached)
			{
				Cache();
			}
			return GetBrightness(mColor);
		}
		set
		{
			if (!mCached)
			{
				Cache();
			}
			if (mWidget != null)
			{
				mWidget.color = SetBrightness(mColor, value);
			}
			else if (mMat != null)
			{
				mMat.color = SetBrightness(mColor, value);
			}
			else if (mSr != null)
			{
				mSr.color = SetBrightness(mColor, value);
			}
			else if (mLight != null)
			{
				mLight.color = SetBrightness(mColor, value);
				mLight.enabled = mLight.color.r + mLight.color.g + mLight.color.b > 0.01f;
			}
		}
	}

	private void Cache()
	{
		mCached = true;
		mWidget = GetComponent<UIWidget>();
		if (mWidget != null)
		{
			mColor = mWidget.color;
			return;
		}
		mSr = GetComponent<SpriteRenderer>();
		if (mSr != null)
		{
			mColor = mSr.color;
			return;
		}
		Renderer component = GetComponent<Renderer>();
		if (component != null)
		{
			mMat = component.material;
			mColor = mMat.color;
			return;
		}
		mLight = GetComponent<Light>();
		if (mLight == null)
		{
			mWidget = GetComponentInChildren<UIWidget>();
			mColor = mWidget.color;
		}
	}

	private float GetBrightness(Color rgb_color)
	{
		float H;
		float S;
		float V;
		Color.RGBToHSV(rgb_color, out H, out S, out V);
		return V;
	}

	private Color SetBrightness(Color rgb_color, float brightness)
	{
		brightness = ((!(brightness <= 1f)) ? 1f : brightness);
		brightness = ((!(brightness >= 0f)) ? 0f : brightness);
		float H;
		float S;
		float V;
		Color.RGBToHSV(rgb_color, out H, out S, out V);
		return Color.HSVToRGB(H, S, brightness);
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		value = Mathf.Lerp(from, to, factor);
	}

	public static TweenBrightness Begin(GameObject go, float duration, float brightness)
	{
		TweenBrightness tweenBrightness = UITweener.Begin<TweenBrightness>(go, duration);
		tweenBrightness.from = tweenBrightness.value;
		tweenBrightness.to = brightness;
		if (duration <= 0f)
		{
			tweenBrightness.Sample(1f, true);
			tweenBrightness.enabled = false;
		}
		return tweenBrightness;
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
