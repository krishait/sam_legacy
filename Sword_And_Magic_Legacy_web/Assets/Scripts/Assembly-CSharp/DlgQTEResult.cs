using UnityEngine;

public class DlgQTEResult : DlgChild
{
	public UILabel _result;

	public UILabel _content;

	public UISprite _contentBg;

	public void SetSpriteName(string name, int percent, Color color)
	{
		_result.text = name;
		if (percent < 1)
		{
			_content.enabled = false;
		}
		else
		{
			_content.text = string.Format(UEGlobal.GetString("QTE_DAMAGE_INCREASE"), percent);
		}
		_contentBg.color = color;
	}
}
