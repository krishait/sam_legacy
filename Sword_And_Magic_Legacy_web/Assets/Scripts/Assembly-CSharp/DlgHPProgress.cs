using System.Text;
using UEDialog;
using UnityEngine;

public class DlgHPProgress : DlgWidget
{
	public UISlider _Slider;

	public UISprite _hpForeground;

	public UISprite NextHp;

	public UILabel _barNumlabel;

	public UISprite _tweenShineSp;

	public TweenFillAmount _tweenShine;

	public UISprite _tweenSp;

	public TweenFillAmount _tween;

	public UISprite _redHp;

	public TweenFillAmount _tweenRedHp;

	public Color32[] colors;

	public Color32 LastColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public Color32 tweenNormalColor = new Color32(210, 0, 0, byte.MaxValue);

	public Color32 tweenLastColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private int mCurHp;

	public int CurHpIndex { get; private set; }

	protected new void Awake()
	{
		if (_tweenShine != null && _tweenShine != null)
		{
			_tweenShine.AddOnFinished(ShineFillAmountFinish);
			_tweenShineSp.alpha = 0f;
		}
		if (_tween != null && _tweenSp != null)
		{
			_tween.AddOnFinished(FillAmountFinish);
			_tweenSp.alpha = 0f;
		}
		if (_redHp != null)
		{
			_redHp.fillAmount = 0.1f;
		}
	}

	public void SetValue(int curHp, int maxHp, int totalHPNum = 1, bool showTween = true)
	{
		if (totalHPNum <= 0 || maxHp <= 0 || curHp < 0)
		{
			return;
		}
		float num = (float)maxHp / (float)totalHPNum;
		int num2 = totalHPNum - (int)((float)curHp / num);
		if (num2 == 0)
		{
			num2 = 1;
		}
		CurHpIndex = num2;
		float num3 = (float)curHp - (float)(totalHPNum - num2) * num;
		float num4 = _Slider.value;
		float num5 = Mathf.Clamp(num3 / num, 0f, 1f);
		if (num4 < num5)
		{
			num4 = 1f;
		}
		if (_Slider != null && _Slider.value != num5)
		{
			if (showTween && curHp < mCurHp)
			{
				if (_tweenRedHp != null && _redHp != null)
				{
					_redHp.fillAmount = num4;
					_tweenRedHp.from = num4;
					_tweenRedHp.to = num5;
					_tweenRedHp.Play(true);
				}
				if (_tweenSp != null && _tween != null)
				{
					_tweenSp.alpha = 1f;
					_tween.from = _Slider.value;
					_tween.to = num5;
					UEUITools.ResetTween(_tweenSp.gameObject, -1, true, true);
					UEUITools.PlayTween(_tweenSp.gameObject, -1);
					if (num2 < totalHPNum - 1)
					{
						_tweenSp.color = tweenNormalColor;
					}
					else
					{
						_tweenSp.color = tweenLastColor;
					}
				}
			}
			_Slider.value = num5;
			if ((!showTween || curHp > mCurHp) && _redHp != null)
			{
				_redHp.fillAmount = num5;
			}
		}
		mCurHp = curHp;
		if (_barNumlabel != null)
		{
			if (totalHPNum > 1 && num2 < totalHPNum)
			{
				_barNumlabel.alpha = 1f;
				StringBuilder stringBuilder = new StringBuilder("x");
				stringBuilder.Append((totalHPNum - num2 + 1).ToString());
				string text = stringBuilder.ToString();
				if (!_barNumlabel.text.Equals(text))
				{
					_barNumlabel.text = text;
				}
			}
			else
			{
				_barNumlabel.alpha = 0f;
			}
		}
		if (NextHp != null)
		{
			if (totalHPNum > 1 && num2 < totalHPNum && colors != null && colors.Length > 0)
			{
				NextHp.alpha = 1f;
				if (num2 < totalHPNum - 1)
				{
					NextHp.color = GetColorByIndex(num2 + 1, totalHPNum);
				}
				else
				{
					NextHp.color = LastColor;
				}
			}
			else
			{
				NextHp.alpha = 0f;
			}
		}
		if (!(_hpForeground != null))
		{
			return;
		}
		if (totalHPNum > 1 && colors != null && colors.Length > 0)
		{
			if (num2 < totalHPNum)
			{
				_hpForeground.color = GetColorByIndex(num2, totalHPNum);
			}
			else
			{
				_hpForeground.color = LastColor;
			}
		}
		else
		{
			_hpForeground.color = LastColor;
		}
	}

	public float GetValue()
	{
		return _Slider.value;
	}

	private void FillAmountFinish()
	{
		_tweenSp.alpha = 0f;
	}

	private void ShineFillAmountFinish()
	{
		_tweenShineSp.alpha = 0f;
	}

	private Color32 GetColorByIndex(int curNum, int totalNum)
	{
		if (colors == null || colors.Length == 0)
		{
			return default(Color32);
		}
		int num = (totalNum - curNum - 1) % colors.Length;
		return colors[num];
	}

	public void Clear()
	{
		if (_tweenShineSp != null)
		{
			_tweenShineSp.alpha = 0f;
		}
	}
}
