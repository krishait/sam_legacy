using UnityEngine;

public class UEHeadDlgText : UEHeadDlgBase
{
	public string Text;

	public UILabel TextLabel;

	public UEHeadDlgText(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		Text = string.Empty;
		TextLabel = lableMan.CreateLabel();
		mDlgObj = TextLabel.gameObject;
	}

	public void SetText(string text)
	{
		if (text != null && !Text.Equals(text))
		{
			Text = text;
			if (TextLabel != null)
			{
				TextLabel.text = text;
			}
		}
	}

	public bool IsEmpty()
	{
		return string.IsNullOrEmpty(Text);
	}

	public override void SetColor(Color color)
	{
		if (TextLabel != null && TextLabel.color != color)
		{
			TextLabel.color = color;
		}
	}

	public override void SetAlpha(float alpha)
	{
		TextLabel.alpha = alpha;
	}

	public override float GetHeight()
	{
		return 20f;
	}

	public override void clear()
	{
		base.clear();
		Text = string.Empty;
		TextLabel.text = string.Empty;
	}
}
