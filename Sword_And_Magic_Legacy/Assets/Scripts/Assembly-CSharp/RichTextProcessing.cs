using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UEEngine;
using UnityEngine;

public class RichTextProcessing : MonoBehaviour
{
	public enum RichTextInfoType
	{
		Invalid = -1,
		Text = 0,
		Select = 1,
		Sprite = 2
	}

	public enum HyperlinksType
	{
		item = 0,
		hero = 1,
		url = 2
	}

	public class RichTextStruct
	{
		public bool bNewLine;

		public string info;

		public RichTextInfoType type;

		public string hyperlinksType;

		public string data;
	}

	public class RichWidget
	{
		public float posX;

		public UIWidget widget;

		public RichTextInfoType type;

		public void Set(float posX, UIWidget widget)
		{
			this.posX = posX;
			this.widget = widget;
		}

		public void Show(bool isShow)
		{
			if (widget != null)
			{
				widget.gameObject.SetActive(isShow);
			}
		}

		public bool IsSprite()
		{
			return widget is UISprite;
		}
	}

	public class RichLine
	{
		public bool isEmpty = true;

		public int height;

		public int width;

		public List<RichWidget> goList = new List<RichWidget>();
	}

	public enum SpriteSizeType
	{
		Original = 0,
		Label = 1,
		Custom = 2
	}

	[Serializable]
	public class SpriteSize
	{
		public SpriteSizeType sizeType;

		public Vector2 customSize;
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<HyperlinksType, string> EventOnClickHyperlinks__BackingField;

	private UIAtlas mAtlas;

	private GameObject mSourceLabelObj;

	private UILabel mSourceLabel;

	private GameObject mContentParent;

	private float mPositionX;

	private List<RichTextStruct> mRichTextlist = new List<RichTextStruct>();

	private List<RichLine> mRichLineList = new List<RichLine>();

	private int mDepth;

	private int mLabelHeight;

	private int mLabelSpacingX;

	private int mLabelSpacingY;

	private int mLineHeight;

	private float mLineWidth;

	private int mStartIndex;

	private int mEndIndex;

	private string mCommand = string.Empty;

	private string mCommandFirst = string.Empty;

	private string mCommandLast = string.Empty;

	private int mEqualIndex = -1;

	private bool mIsWriting;

	private float mSpriteAnimDeltaTime = 0.2f;

	private string mCachedSymbol = string.Empty;

	private SpriteSize mSpriteSize;

	public bool UseResPool = true;

	private UIResPool mResPoolLabel;

	private const int POOL_LABEL_INIT_COUNT = 3;

	private GameObject mResPoolParentLabel;

	private UIResPool mResPoolSprite;

	private const int POOL_SPRITE_INIT_COUNT = 2;

	private GameObject mResPoolParentSprite;

	private GameObject mSourceSpriteObj;

	private bool isInited;

	private List<GameObject> mChildList = new List<GameObject>();

	public float SpriteAnimDeltaTime
	{
		get
		{
			return mSpriteAnimDeltaTime;
		}
		set
		{
			mSpriteAnimDeltaTime = value;
		}
	}

	public static event Action<HyperlinksType, string> EventOnClickHyperlinks
	{
		add
		{
			Action<HyperlinksType, string> action = EventOnClickHyperlinks__BackingField;
			Action<HyperlinksType, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref EventOnClickHyperlinks__BackingField, (Action<HyperlinksType, string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<HyperlinksType, string> action = EventOnClickHyperlinks__BackingField;
			Action<HyperlinksType, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref EventOnClickHyperlinks__BackingField, (Action<HyperlinksType, string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public void SetSpriteSize(SpriteSize spriteSize)
	{
		mSpriteSize = spriteSize;
	}

	private void Awake()
	{
		Init();
	}

	public void InitRichText()
	{
		Init();
	}

	private void Init()
	{
		if (!isInited)
		{
			UILabel component = base.gameObject.GetComponent<UILabel>();
			mDepth = component.depth + 1;
			mLabelHeight = component.fontSize;
			mLabelSpacingX = component.spacingX;
			mLabelSpacingY = component.spacingY;
			mLineWidth = component.width;
			isInited = true;
		}
	}

	private void InitResPool()
	{
		if (!UseResPool)
		{
			return;
		}
		if (GetSourceLabelObj() != null && mResPoolLabel == null)
		{
			if (mResPoolParentLabel == null)
			{
				mResPoolParentLabel = UEMonoTools.NewGameObject("ResPoolLabel");
				mResPoolParentLabel.SetActive(false);
				UEMonoTools.SetChildIdentity(base.gameObject, mResPoolParentLabel);
			}
			mResPoolLabel = new UIResPool(mResPoolParentLabel, GetSourceLabelObj(), 3);
		}
		if (GetSourceSpriteObj() != null && mResPoolSprite == null)
		{
			if (mResPoolParentSprite == null)
			{
				mResPoolParentSprite = UEMonoTools.NewGameObject("ResPoolSprite");
				mResPoolParentSprite.SetActive(false);
				UEMonoTools.SetChildIdentity(base.gameObject, mResPoolParentSprite);
			}
			mResPoolSprite = new UIResPool(mResPoolParentSprite, GetSourceSpriteObj(), 2);
		}
	}

	private void AddGameObjectToLine(bool bNewLine, float tempXPos, UIWidget tempWidget, RichTextInfoType type = RichTextInfoType.Invalid)
	{
		if (bNewLine)
		{
			RichLine richLine = new RichLine();
			richLine.height = ((mRichLineList.Count > 0) ? mLabelHeight : 0);
			richLine.width = 0;
			richLine.isEmpty = true;
			mRichLineList.Add(richLine);
		}
		if (tempWidget == null)
		{
			return;
		}
		RichLine richLine2 = mRichLineList[mRichLineList.Count - 1];
		RichWidget richWidget = new RichWidget();
		richWidget.type = type;
		richWidget.Set(tempXPos, tempWidget);
		richLine2.goList.Add(richWidget);
		UILabel uILabel = richWidget.widget as UILabel;
		if (uILabel != null)
		{
			if (mRichLineList.Count == 1 && richLine2.height < mLabelHeight)
			{
				richLine2.height = mLabelHeight;
			}
			richLine2.width += Mathf.RoundToInt(uILabel.printedSize.x) + mLabelSpacingX;
			richLine2.isEmpty = false;
		}
		UISprite uISprite = richWidget.widget as UISprite;
		if (uISprite != null && IsSpriteActived(uISprite))
		{
			if (richLine2.height < uISprite.height)
			{
				richLine2.height = uISprite.height;
			}
			richLine2.width += uISprite.width + mLabelSpacingX;
			richLine2.isEmpty = false;
		}
	}

	public GameObject GetParentContent()
	{
		if (mContentParent == null)
		{
			Transform transform = base.transform.Find("Content");
			if (transform != null)
			{
				mContentParent = transform.gameObject;
			}
			if (mContentParent == null)
			{
				mContentParent = UEMonoTools.NewGameObject("Content");
				UEMonoTools.SetChildIdentity(base.gameObject, mContentParent);
			}
		}
		return mContentParent;
	}

	public GameObject GetSourceSpriteObj()
	{
		if (mSourceSpriteObj == null)
		{
			mSourceSpriteObj = CreateTemplate("_SourceSprite", null);
			if (mSourceSpriteObj != null)
			{
				UISprite widget = mSourceSpriteObj.AddComponent<UISprite>();
				ActiveSprite(widget, true);
			}
		}
		return mSourceSpriteObj;
	}

	public UILabel GetSourceLabel()
	{
		if (mSourceLabel == null)
		{
			GetSourceLabelObj();
			mSourceLabel = mSourceLabelObj.GetComponent<UILabel>();
		}
		return mSourceLabel;
	}

	public GameObject GetSourceLabelObj()
	{
		if (mSourceLabelObj == null)
		{
			mSourceLabelObj = CreateTemplate("_SourceLabel", base.gameObject);
			if (mSourceLabelObj != null)
			{
				Component[] componentsInChildren = UEMonoTools.GetComponentsInChildren<Component>(mSourceLabelObj, true);
				if (componentsInChildren != null)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (!(componentsInChildren[i] is UILabel) && !(componentsInChildren[i] is Transform))
						{
							UEMonoTools.Destroy(componentsInChildren[i], true);
						}
					}
				}
				mSourceLabel = mSourceLabelObj.GetComponent<UILabel>();
				mSourceLabel.enabled = true;
			}
		}
		return mSourceLabelObj;
	}

	public GameObject CreateTemplate(string templateName, GameObject oriObj)
	{
		GameObject gameObject = null;
		Transform transform = base.transform.Find(templateName);
		if (transform != null)
		{
			gameObject = transform.gameObject;
		}
		if (gameObject == null)
		{
			gameObject = ((!(oriObj != null)) ? UEMonoTools.NewGameObject() : (UEMonoTools.Instantiate(oriObj) as GameObject));
			gameObject.name = templateName;
			gameObject.SetActive(false);
			gameObject.transform.parent = base.transform;
		}
		return gameObject;
	}

	private void Reset()
	{
		GetSourceLabelObj();
		GetSourceSpriteObj();
		GetParentContent();
		mPositionX = 0f;
		mRichTextlist.Clear();
		mRichLineList.Clear();
		AddGameObjectToLine(true, 0f, null);
		ClearChild(GetParentContent());
		mStartIndex = 0;
		mEndIndex = 0;
		mCommand = string.Empty;
		mCommandFirst = string.Empty;
		mCommandLast = string.Empty;
		mEqualIndex = -1;
		mCachedSymbol = string.Empty;
	}

	private void Analyze(string str)
	{
		str = str.Replace("\n", "*#%%%#*");
		while (str.Length > 0)
		{
			mStartIndex = str.IndexOf("*#");
			if (mStartIndex >= 0)
			{
				if (mStartIndex > 0)
				{
					RichTextStruct richTextStruct = new RichTextStruct();
					richTextStruct.bNewLine = false;
					string text = str.Substring(0, mStartIndex);
					richTextStruct.info = mCachedSymbol + text;
					richTextStruct.type = RichTextInfoType.Text;
					mRichTextlist.Add(richTextStruct);
					str = str.Remove(0, mStartIndex);
					mCachedSymbol = UEUITools.GetInheritSimbol(richTextStruct.info);
				}
				mEndIndex = str.IndexOf("#*");
				if (mEndIndex >= 2)
				{
					mCommand = str.Substring(2, mEndIndex - 2);
					str = str.Remove(0, mEndIndex + 2);
				}
				else
				{
					RichTextStruct richTextStruct2 = new RichTextStruct();
					richTextStruct2.bNewLine = false;
					richTextStruct2.info = str;
					richTextStruct2.type = RichTextInfoType.Text;
					mRichTextlist.Add(richTextStruct2);
					str = str.Remove(0, str.Length);
				}
				if (string.IsNullOrEmpty(mCommand))
				{
					continue;
				}
				mEqualIndex = mCommand.IndexOf("%%%");
				if (mEqualIndex >= 0)
				{
					RichTextStruct richTextStruct3 = new RichTextStruct();
					richTextStruct3.bNewLine = true;
					mRichTextlist.Add(richTextStruct3);
					continue;
				}
				if (mCommand.IndexOf("=") > 0)
				{
					CutString(mCommand, "=", out mCommandFirst, out mCommandLast);
				}
				RichTextStruct richTextStruct4 = new RichTextStruct();
				richTextStruct4.bNewLine = false;
				switch (mCommandFirst)
				{
				case "img":
					richTextStruct4.info = mCommandLast;
					richTextStruct4.type = RichTextInfoType.Sprite;
					break;
				case "select":
				{
					string oFirstStr = string.Empty;
					string oLastStr = string.Empty;
					string oLastStr2 = string.Empty;
					if (mCommandLast.IndexOf(",") > -1)
					{
						CutString(mCommandLast, ",", out oFirstStr, out oLastStr);
					}
					if (oLastStr.IndexOf(",") > -1)
					{
						CutString(oLastStr, ",", out oLastStr, out oLastStr2);
					}
					if (oFirstStr.Length <= 0)
					{
						richTextStruct4.info = mCommandLast;
						richTextStruct4.type = RichTextInfoType.Text;
						break;
					}
					richTextStruct4.info = oFirstStr;
					richTextStruct4.type = RichTextInfoType.Select;
					richTextStruct4.hyperlinksType = oLastStr;
					richTextStruct4.data = oLastStr2;
					break;
				}
				default:
					richTextStruct4.info = mCommand;
					richTextStruct4.type = RichTextInfoType.Text;
					break;
				}
				mRichTextlist.Add(richTextStruct4);
			}
			else
			{
				RichTextStruct richTextStruct5 = new RichTextStruct();
				richTextStruct5.bNewLine = false;
				richTextStruct5.info = mCachedSymbol + str;
				richTextStruct5.type = RichTextInfoType.Text;
				mRichTextlist.Add(richTextStruct5);
				str = str.Remove(0, str.Length);
				mCachedSymbol = UEUITools.GetInheritSimbol(richTextStruct5.info);
			}
		}
	}

	private void CreateAll(bool isTypewriter)
	{
		for (int i = 0; i < mRichTextlist.Count; i++)
		{
			if (mRichTextlist[i].bNewLine)
			{
				mPositionX = 0f;
				AddGameObjectToLine(true, 0f, null);
			}
			switch (mRichTextlist[i].type)
			{
			case RichTextInfoType.Text:
				if (!string.IsNullOrEmpty(mRichTextlist[i].info))
				{
					CreateTextLabel(mRichTextlist[i].info, isTypewriter);
				}
				break;
			case RichTextInfoType.Sprite:
				if (!string.IsNullOrEmpty(mRichTextlist[i].info))
				{
					CreateSprite(mRichTextlist[i].info, isTypewriter);
				}
				break;
			case RichTextInfoType.Select:
				CreateEventLabel(mRichTextlist[i], isTypewriter, string.Empty);
				break;
			}
		}
	}

	private void Sort()
	{
		float num = 0f;
		UILabel sourceLabel = GetSourceLabel();
		if (sourceLabel.pivot == UIWidget.Pivot.Left && mRichLineList.Count > 1)
		{
			num = ((mRichLineList.Count % 2 != 0) ? (num + (float)((mLabelHeight + mLabelSpacingY) * (mRichLineList.Count - 1) / 2)) : (num + (float)(mLabelHeight + mLabelSpacingY) * 0.5f * (float)mRichLineList.Count / 2f));
		}
		for (int i = 0; i < mRichLineList.Count; i++)
		{
			if (i != 0)
			{
				num -= (float)mRichLineList[i].height;
				num -= (float)mLabelSpacingY;
			}
			else if (mRichLineList[i].height > 0 && mRichLineList[i].height > mLabelHeight && sourceLabel.pivot == UIWidget.Pivot.TopLeft)
			{
				num -= (float)(mRichLineList[i].height - mLabelHeight);
			}
			for (int j = 0; j < mRichLineList[i].goList.Count; j++)
			{
				RichWidget richWidget = mRichLineList[i].goList[j];
				float num2 = num;
				if (richWidget.IsSprite())
				{
					num2 = ((sourceLabel.pivot != UIWidget.Pivot.TopLeft) ? ((sourceLabel.pivot != UIWidget.Pivot.BottomLeft) ? (num2 - (float)(mLabelHeight / 2)) : (num2 + (float)(sourceLabel.height - mLabelHeight))) : (num2 - (float)mLabelHeight));
				}
				richWidget.widget.transform.localPosition = new Vector3(richWidget.posX, num2);
			}
		}
	}

	private IEnumerator Typewriter()
	{
		mIsWriting = true;
		for (int i = 0; i < mRichLineList.Count; i++)
		{
			List<RichWidget> list = mRichLineList[i].goList;
			for (int k = 0; k < list.Count; k++)
			{
				yield return null;
				RichWidget iter = list[k];
				iter.Show(true);
				if (iter.type == RichTextInfoType.Text)
				{
					UILabel label = iter.widget as UILabel;
					if (label != null)
					{
						string content = label.text;
						yield return StartCoroutine(TypewriterDialog(label, content));
					}
				}
			}
			yield return null;
		}
		mIsWriting = false;
	}

	private void CreateTextLabel(string str, bool isTypewriter)
	{
		str = str.Trim();
		string inheritSimbol = UEUITools.GetInheritSimbol(str);
		if (str.Equals(inheritSimbol))
		{
			return;
		}
		UILabel uILabel = CreateLabel();
		uILabel.text = str;
		int b = Mathf.RoundToInt(mLineWidth - mPositionX);
		uILabel.width = Mathf.Min(uILabel.width + uILabel.spacingX, b);
		string text = (uILabel.text = uILabel.processedText);
		AddGameObjectToLine(false, mPositionX, uILabel, RichTextInfoType.Text);
		mPositionX += uILabel.printedSize.x + (float)mLabelSpacingX;
		if (isTypewriter)
		{
			uILabel.gameObject.SetActive(false);
		}
		string inheritSimbol2 = UEUITools.GetInheritSimbol(text);
		int num = text.Length;
		if (text.Length >= 3 && text.IndexOf("[b]", 0, 3) == 0 && (str.Length < 3 || str.IndexOf("[b]", 0, 3) != 0))
		{
			num -= 3;
		}
		str = str.Remove(0, Math.Min(num, str.Length)).Trim();
		str = inheritSimbol2 + str;
		if (str.Length >= 1)
		{
			inheritSimbol = UEUITools.GetInheritSimbol(str);
			if (!str.Equals(inheritSimbol))
			{
				AddGameObjectToLine(true, 0f, null, RichTextInfoType.Text);
				mPositionX = 0f;
				CreateTextLabel(str, isTypewriter);
			}
		}
	}

	private void CreateEventLabel(RichTextStruct data, bool isTypewriter, string lastStr = "")
	{
		UILabel uILabel = CreateLabel();
		uILabel.width = (int)(mLineWidth - mPositionX);
		string text = data.info;
		if (!string.IsNullOrEmpty(lastStr))
		{
			text = lastStr;
		}
		uILabel.text = text;
		string processedText = uILabel.processedText;
		uILabel.text = "[u][url=" + data.hyperlinksType + "/" + data.data + "]" + processedText + "[/url][/u]";
		BoxCollider boxCollider = uILabel.gameObject.GetComponent<BoxCollider>();
		if (boxCollider == null)
		{
			boxCollider = uILabel.gameObject.AddComponent<BoxCollider>();
		}
		boxCollider.center = new Vector3(uILabel.printedSize.x * 0.5f, (0f - uILabel.printedSize.y) * 0.5f);
		boxCollider.size = new Vector3(uILabel.printedSize.x, uILabel.printedSize.y);
		uILabel.gameObject.AddComponent<RichTextClickEvent>();
		AddGameObjectToLine(false, mPositionX, uILabel, RichTextInfoType.Select);
		mPositionX += uILabel.printedSize.x + (float)mLabelSpacingX;
		if (isTypewriter)
		{
			uILabel.gameObject.SetActive(false);
		}
		text = text.Remove(0, processedText.Length);
		if (text.Length >= 1)
		{
			AddGameObjectToLine(true, 0f, null);
			mPositionX = 0f;
			CreateEventLabel(data, isTypewriter, text);
		}
	}

	private void CreateSprite(string spriteName, bool isTypewriter)
	{
		InitResPool();
		GameObject gameObject = null;
		if (UseResPool)
		{
			gameObject = mResPoolSprite.GetRes();
			UEMonoTools.SetChildIdentity(GetParentContent(), gameObject);
		}
		else
		{
			gameObject = UEMonoTools.CreateChild(GetParentContent(), GetSourceSpriteObj());
		}
		if (!(gameObject != null))
		{
			return;
		}
		UISprite orAddComponent = UEMonoTools.GetOrAddComponent<UISprite>(gameObject);
		if (orAddComponent != null)
		{
			orAddComponent.gameObject.SetActive(true);
			orAddComponent.name = "Sprite_" + spriteName;
			orAddComponent.depth = mDepth;
			orAddComponent.pivot = UIWidget.Pivot.BottomLeft;
			SetSprite(orAddComponent, spriteName);
			if (mPositionX + (float)orAddComponent.width > mLineWidth)
			{
				mPositionX = 0f;
				AddGameObjectToLine(true, 0f, null);
			}
			AddGameObjectToLine(false, mPositionX, orAddComponent, RichTextInfoType.Sprite);
			mPositionX += orAddComponent.width + mLabelSpacingX;
			if (isTypewriter)
			{
				orAddComponent.gameObject.SetActive(false);
			}
		}
	}

	private void SetSprite(UISprite sprite, string spriteName, bool isDynamic = true)
	{
		if (sprite == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(spriteName))
		{
			sprite.spriteName = string.Empty;
			ActiveSprite(sprite, false);
			UELogMan.LogError("SetSprite Error : string.IsNullOrEmpty(spriteName) ");
			return;
		}
		UISpriteData sprite2 = mAtlas.GetSprite(spriteName);
		if (sprite2 == null)
		{
			sprite.spriteName = string.Empty;
			ActiveSprite(sprite, false);
			UELogMan.LogError("GetSpriteData error : spriteName == " + spriteName);
			return;
		}
		sprite.atlas = mAtlas;
		sprite.spriteName = spriteName;
		ActiveSprite(sprite, true);
		if (isDynamic)
		{
			UEUITools.MakeDynamicSprite(sprite, mSpriteAnimDeltaTime);
		}
		if (mSpriteSize != null)
		{
			if (mSpriteSize.sizeType == SpriteSizeType.Original)
			{
				sprite.width = mAtlas.GetSprite(spriteName).width;
				sprite.height = mAtlas.GetSprite(spriteName).height;
			}
			else if (mSpriteSize.sizeType == SpriteSizeType.Label)
			{
				sprite.width = mLabelHeight;
				sprite.height = mLabelHeight;
			}
			else if (mSpriteSize.sizeType == SpriteSizeType.Custom)
			{
				sprite.width = (int)mSpriteSize.customSize.x;
				sprite.height = (int)mSpriteSize.customSize.y;
			}
		}
		else
		{
			sprite.width = mAtlas.GetSprite(spriteName).width;
			sprite.height = mAtlas.GetSprite(spriteName).height;
		}
	}

	private void ActiveSprite(UISprite widget, bool isActive)
	{
		if (widget != null)
		{
			widget.enabled = isActive;
		}
	}

	private bool IsSpriteActived(UISprite widget)
	{
		if (widget != null)
		{
			return widget.enabled;
		}
		return false;
	}

	private void ClearChild(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		mChildList.Clear();
		for (int i = 0; i < go.transform.childCount; i++)
		{
			mChildList.Add(go.transform.GetChild(i).gameObject);
		}
		for (int j = 0; j < mChildList.Count; j++)
		{
			GameObject gameObject = mChildList[j];
			if (gameObject == null)
			{
				continue;
			}
			gameObject.SetActive(false);
			UIWidget component = gameObject.GetComponent<UIWidget>();
			bool flag = false;
			if (component != null)
			{
				if ((object)component != null)
				{
					UILabel sourceLabel = GetSourceLabel();
					UILabel uILabel = component as UILabel;
					if (sourceLabel != null && uILabel != null)
					{
						uILabel.text = sourceLabel.text;
						uILabel.SetDimensions(sourceLabel.width, sourceLabel.height);
						gameObject.transform.position = GetSourceLabelObj().transform.position;
						if (UseResPool && mResPoolLabel != null)
						{
							mResPoolLabel.ReleaseRes(gameObject);
							flag = true;
						}
					}
				}
				else if (component is UISprite && UseResPool && mResPoolSprite != null)
				{
					mResPoolSprite.ReleaseRes(gameObject);
					flag = true;
				}
			}
			if (!flag)
			{
				UEMonoTools.Destroy(gameObject);
			}
		}
	}

	private IEnumerator TypewriterDialog(UILabel label, string content, int charsPerSecond = 40)
	{
		label.text = string.Empty;
		string text = string.Empty;
		int offset = 0;
		float nextChar = 0f;
		text = content;
		while (offset < text.Length)
		{
			if (nextChar <= Time.time)
			{
				charsPerSecond = Mathf.Max(1, charsPerSecond);
				float num = 1f / (float)charsPerSecond;
				char c = text[offset];
				if (c == '.' || c == '\n' || c == '!' || c == '?')
				{
					num *= 4f;
				}
				nextChar = Time.time + num;
				string text2 = text;
				int length;
				offset = (length = offset + 1);
				label.text = text2.Substring(0, length);
			}
			yield return null;
		}
		label.text = content;
	}

	private UILabel CreateLabel()
	{
		InitResPool();
		GameObject gameObject = null;
		gameObject = ((!UseResPool) ? UEMonoTools.CreateChild(GetParentContent(), GetSourceLabelObj()) : mResPoolLabel.GetRes());
		UEMonoTools.SetChildIdentity(GetParentContent(), gameObject);
		gameObject.name = "Label";
		UILabel component = gameObject.GetComponent<UILabel>();
		component.depth = mDepth;
		component.overflowMethod = UILabel.Overflow.ResizeHeight;
		component.maxLineCount = 1;
		component.ChangeLineIgnoreMaxLines = true;
		gameObject.SetActive(true);
		return component;
	}

	private void CutString(string iString, string iCommand, out string oFirstStr, out string oLastStr)
	{
		int num = iString.IndexOf(iCommand);
		oFirstStr = iString.Substring(0, num);
		oLastStr = iString.Substring(num + iCommand.Length, iString.Length - (num + iCommand.Length));
	}

	public bool IsWriting()
	{
		return mIsWriting;
	}

	public void ClickHyperLinks(string data)
	{
		string[] array = data.Split('/');
		if (array.Length >= 2)
		{
			HyperlinksType arg = (HyperlinksType)int.Parse(array[0]);
			string arg2 = array[1];
			if (EventOnClickHyperlinks__BackingField != null)
			{
				EventOnClickHyperlinks__BackingField(arg, arg2);
			}
		}
	}

	public IEnumerator ShowStr(string str, UIAtlas atlas, bool isTypewriter = false)
	{
		if (!string.IsNullOrEmpty(str))
		{
			mAtlas = atlas;
			Reset();
			Analyze(str);
			CreateAll(isTypewriter);
			Sort();
			if (isTypewriter)
			{
				yield return StartCoroutine(Typewriter());
			}
		}
	}

	public void SetText(string str, UIAtlas atlas)
	{
		if (!string.IsNullOrEmpty(str))
		{
			mAtlas = atlas;
			Reset();
			Analyze(str);
			CreateAll(false);
			Sort();
		}
	}

	public int GetHeight()
	{
		int num = 0;
		for (int i = 0; i < mRichLineList.Count; i++)
		{
			num += ((mRichLineList[i].height <= 0) ? mLabelHeight : mRichLineList[i].height);
			if (i != mRichLineList.Count - 1)
			{
				num += mLabelSpacingY;
			}
		}
		return num;
	}

	public int GetWidth()
	{
		int num = 0;
		for (int i = 0; i < mRichLineList.Count; i++)
		{
			if (!mRichLineList[i].isEmpty && mRichLineList[i].width > num)
			{
				num = mRichLineList[i].width;
			}
		}
		return num - mLabelSpacingX;
	}

	private void OnDestroy()
	{
		mRichTextlist = null;
		mRichLineList = null;
	}
}
