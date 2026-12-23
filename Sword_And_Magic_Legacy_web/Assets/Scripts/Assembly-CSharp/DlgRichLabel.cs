public class DlgRichLabel : DlgObject
{
	public UIAtlas atlas;

	public float spriteAnimDeltaTime = 0.2f;

	public RichTextProcessing.SpriteSize spriteSize;

	public bool UseResPool = true;

	public bool UpdateOnStart;

	protected UILabel mLabel;

	protected RichTextProcessing mTextProc;

	public int Height
	{
		get
		{
			if (mTextProc != null)
			{
				return mTextProc.GetHeight();
			}
			return 0;
		}
	}

	public int Width
	{
		get
		{
			if (mTextProc != null)
			{
				return mTextProc.GetWidth();
			}
			return 0;
		}
	}

	public void Init()
	{
		if (mTextProc == null)
		{
			mTextProc = UEMonoTools.GetOrAddComponent<RichTextProcessing>(base.gameObject);
			mTextProc.SpriteAnimDeltaTime = spriteAnimDeltaTime;
			mTextProc.SetSpriteSize(spriteSize);
			mTextProc.UseResPool = UseResPool;
			mTextProc.InitRichText();
		}
		if (mLabel == null)
		{
			mLabel = GetComponent<UILabel>();
			mLabel.enabled = false;
		}
	}

	protected new virtual void Start()
	{
		base.Start();
		Init();
		if (UpdateOnStart)
		{
			UpdateView();
		}
	}

	public void SetText(string text)
	{
		if (mLabel != null)
		{
			mLabel.text = text;
		}
		UpdateView();
	}

	public void UpdateView()
	{
		if (mTextProc != null)
		{
			mTextProc.SetText(mLabel.text, atlas);
		}
	}
}
