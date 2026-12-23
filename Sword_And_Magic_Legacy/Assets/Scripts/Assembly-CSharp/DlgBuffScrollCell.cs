using UnityEngine;

public class DlgBuffScrollCell : DlgScrollCell
{
	public UILabel NameLabel;

	public UILabel DestLabel;

	public UISprite Icon;

	public UISprite Bg;

	public BuffInfo BuffInfo;

	private TweenAlpha _Alpha;

	public override void OnInit()
	{
		base.OnInit();
		_Alpha = Icon.GetComponent<TweenAlpha>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (null == Bg || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (BuffInfo == null)
		{
			Bg.fillAmount = 0f;
			return;
		}
		Bg.fillAmount = BuffInfo.GetPercent();
		if (BuffInfo.IsShowAlpha())
		{
			SetAlpha(true);
			return;
		}
		SetAlpha(false);
		Icon.alpha = 1f;
	}

	public void SetShow(bool bshow)
	{
		base.gameObject.SetActive(bshow);
	}

	public void SetInfo(BuffInfo info)
	{
		BuffInfo = info;
		if (BuffInfo == null)
		{
			SetShow(false);
			return;
		}
		SetShow(true);
		string text = ((BuffInfo.level <= 1) ? string.Empty : BuffInfo.level.ToString());
		NameLabel.text = text;
		UEUITools.SetSpriteName(Icon, BuffInfo.GetIconFile());
		DestLabel.text = BuffInfo.Desc;
		if (BuffInfo.BuffType == BuffInfo.BUFF_TYPE.DEBUFF)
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

	public void Clear()
	{
		BuffInfo = null;
		SetInfo(BuffInfo);
	}
}
