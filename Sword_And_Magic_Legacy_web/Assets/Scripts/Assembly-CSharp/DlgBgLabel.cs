using UnityEngine;

public class DlgBgLabel : DlgObject
{
	public UIWidget _bg;

	public UILabel _label;

	public int _offHeight;

	public int _offWidth;

	public int _maxLength = 100;

	public bool _autoWidth = true;

	public UIWidget.Pivot pivot;

	protected bool mChangeWidget;

	protected string mLastText;

	private float mOriAlpha = 1f;

	protected override void Start()
	{
		_label.width = _maxLength;
		ShowBg(false);
		SetWidgt();
	}

	protected override void Tick()
	{
		if (string.IsNullOrEmpty(mLastText) || !mLastText.Equals(_label.text))
		{
			mLastText = _label.text;
			SetWidgt();
		}
	}

	public virtual void SetText(string str)
	{
		if (!(_label == null) && !_label.text.Equals(str))
		{
			_label.text = str;
			SetWidgt();
		}
	}

	public int GetHeight()
	{
		return _bg.height;
	}

	protected virtual void SetWidgt()
	{
		if (_label != null)
		{
			SetWidget(Mathf.RoundToInt(_label.printedSize.x), Mathf.RoundToInt(_label.printedSize.y));
		}
	}

	protected void SetWidget(int width, int height)
	{
		if (_bg != null && _label != null)
		{
			_bg.height = height + _offHeight;
			if (_autoWidth)
			{
				_bg.width = width + _offWidth;
				_label.pivot = pivot;
				_bg.pivot = _label.pivot;
				_label.transform.localPosition = Vector3.zero;
				_bg.transform.localPosition = _label.transform.localPosition + GetOffsetByPivot(_label.pivot);
				_bg.transform.localScale = _label.transform.localScale;
			}
		}
		ShowBg(true);
	}

	protected Vector3 GetOffsetByPivot(UIWidget.Pivot pivot)
	{
		Vector3 result = Vector3.zero;
		switch (pivot)
		{
		case UIWidget.Pivot.TopLeft:
			result = new Vector3((float)(-_offWidth) * 0.5f, (float)_offHeight * 0.5f, 0f);
			break;
		case UIWidget.Pivot.Top:
			result = new Vector3(0f, (float)_offHeight * 0.5f, 0f);
			break;
		case UIWidget.Pivot.TopRight:
			result = new Vector3((float)_offWidth * 0.5f, (float)_offHeight * 0.5f, 0f);
			break;
		case UIWidget.Pivot.Left:
			result = new Vector3((float)(-_offWidth) * 0.5f, 0f, 0f);
			break;
		case UIWidget.Pivot.Center:
			result = Vector3.zero;
			break;
		case UIWidget.Pivot.Right:
			result = new Vector3((float)_offWidth * 0.5f, 0f, 0f);
			break;
		case UIWidget.Pivot.BottomLeft:
			result = new Vector3((float)(-_offWidth) * 0.5f, (float)(-_offHeight) * 0.5f, 0f);
			break;
		case UIWidget.Pivot.Bottom:
			result = new Vector3(0f, (float)(-_offHeight) * 0.5f, 0f);
			break;
		case UIWidget.Pivot.BottomRight:
			result = new Vector3((float)_offWidth * 0.5f, (float)(-_offHeight) * 0.5f, 0f);
			break;
		}
		return result;
	}

	protected void ShowBg(bool isShow)
	{
		if (_bg != null)
		{
			if (isShow)
			{
				_bg.alpha = mOriAlpha;
			}
			else if (_bg.alpha > 0f)
			{
				mOriAlpha = _bg.alpha;
				_bg.alpha = 0f;
			}
		}
	}
}
