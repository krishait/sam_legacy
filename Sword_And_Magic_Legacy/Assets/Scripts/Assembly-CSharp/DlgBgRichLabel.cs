using UnityEngine;

public class DlgBgRichLabel : DlgBgLabel
{
	public Transform Offset;

	public bool AlignRight;

	public float SpriteAnimDeltaTime = 0.2f;

	public bool TestOnStart;

	public string TestLabel = "test";

	protected DlgRichLabel _RichLabel;

	protected DlgRichLabel mRichLabel
	{
		get
		{
			if (_RichLabel == null && _label != null)
			{
				_RichLabel = GetRichLabel();
			}
			return _RichLabel;
		}
	}

	public int Height
	{
		get
		{
			if (mRichLabel != null)
			{
				return mRichLabel.Height;
			}
			return 0;
		}
	}

	public int Width
	{
		get
		{
			if (mRichLabel != null)
			{
				return mRichLabel.Width;
			}
			return 0;
		}
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		if (TestOnStart)
		{
			SetText(TestLabel);
		}
	}

	protected DlgRichLabel GetRichLabel()
	{
		DlgRichLabel dlgRichLabel = null;
		if (_label != null)
		{
			dlgRichLabel = _label.gameObject.GetComponent<DlgRichLabel>();
			dlgRichLabel.spriteAnimDeltaTime = SpriteAnimDeltaTime;
			dlgRichLabel.Init();
		}
		return dlgRichLabel;
	}

	protected override void Tick()
	{
		base.Tick();
		if (AlignRight)
		{
			if (!_autoWidth && _bg != null && _bg.transform.parent != base.transform)
			{
				_bg.transform.parent = base.transform;
			}
			if (Offset != null && mRichLabel != null)
			{
				Offset.localPosition = Vector3.right * (_maxLength - mRichLabel.Width);
			}
		}
	}

	public override void SetText(string str)
	{
		if (!(_label == null) && !_label.text.Equals(str))
		{
			_label.text = str;
			if (mRichLabel != null)
			{
				mRichLabel.UpdateView();
			}
			SetWidgt();
			Tick();
		}
	}

	protected override void SetWidgt()
	{
		if (!(mRichLabel != null) || !(_bg != null) || !(_label != null))
		{
			return;
		}
		int height = mRichLabel.Height;
		int width = mRichLabel.Width;
		UIWidget.Pivot pivot = base.pivot;
		if (base.pivot == UIWidget.Pivot.Center)
		{
			pivot = UIWidget.Pivot.Left;
		}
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
		if (base.pivot == UIWidget.Pivot.Center && Offset != null)
		{
			Offset.transform.localPosition = Vector3.zero - width / 2 * Vector3.right;
		}
		ShowBg(true);
	}

	public void SetAtlas(UIAtlas atlas)
	{
		if (mRichLabel != null)
		{
			mRichLabel.atlas = atlas;
		}
	}
}
