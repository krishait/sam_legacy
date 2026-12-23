using UnityEngine;

public class DlgBuffCell : DlgGridCell
{
	public UISprite Icon;

	public UISprite Bg;

	public UILabel CountLabel;

	public int ItemIndex = -1;

	private BuffInfo mBuffInfo;

	private TweenAlpha _Alpha;

	private TweenScale _Scale;

	public override void OnInit()
	{
		base.OnInit();
		_Alpha = Icon.GetComponent<TweenAlpha>();
		_Scale = GetComponent<TweenScale>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (null == Bg || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (mBuffInfo == null)
		{
			Bg.fillAmount = 0f;
			return;
		}
		Bg.fillAmount = mBuffInfo.GetPercent();
		if (mBuffInfo.IsShowAlpha())
		{
			SetAlpha(true);
			return;
		}
		SetAlpha(false);
		Icon.alpha = 1f;
	}

	public void Clear()
	{
		mBuffInfo = null;
		ShowItem(false);
	}

	public void SetInfo(BuffInfo info)
	{
		mBuffInfo = info;
		if (mBuffInfo == null)
		{
			ShowItem(false);
			return;
		}
		ShowItem(true);
		UEUITools.SetSpriteName(Icon, mBuffInfo.GetIconFile());
		string count = ((mBuffInfo.level <= 1) ? string.Empty : mBuffInfo.level.ToString());
		SetCount(count);
		if (mBuffInfo.BuffType == BuffInfo.BUFF_TYPE.DEBUFF)
		{
			Bg.color = Color.red;
		}
	}

	public void SetAlpha(bool bshow)
	{
		if (!(null == _Alpha))
		{
			_Alpha.enabled = bshow;
		}
	}

	public void ShowItem(bool isShow)
	{
		base.gameObject.SetActive(isShow);
		if (_Alpha != null)
		{
			_Alpha.enabled = false;
		}
		Icon.alpha = 1f;
		if (null != _Scale)
		{
			if (!isShow)
			{
				_Scale.value = _Scale.to;
			}
			else if (mBuffInfo.IsNew)
			{
				UEUITools.PlayTween(base.gameObject, 1);
			}
		}
	}

	public void SetCount(string count)
	{
		if (CountLabel != null)
		{
			CountLabel.text = count;
		}
	}

	public void ShowHint(bool withCompare = false)
	{
	}
}
