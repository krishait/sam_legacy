using UEEngine;
using UnityEngine;

public class DlgButtonSkill : DlgButton
{
	public enum IconState
	{
		NONE = 0,
		SHOW_ALL = 1,
		NO_LOCKED = 2
	}

	public bool IsLock;

	protected UISprite SkillIcon;

	protected UILabel mUnlockLabel;

	protected UISprite mCDCover;

	protected UISprite mLockCover;

	protected UISprite mReadyCover;

	protected UIEffect mBtnEffect;

	public GameObject NoticeObj;

	protected int mBtnID;

	protected UEShortcutSkill mShortcut;

	public Vector3 UnfoldPos;

	public Vector3 FoldPos;

	public float UnfoldAlpha;

	public float FoldAlpha;

	private UIWidget mWidget;

	private UITweener[] mTweeners;

	private UITweener mOneFoldTween;

	private UITweener mOneUnfoldTween;

	// Numeric cooldown shown over the CD cover.
	private UILabel mCDLabel;

	private string mCDText;

	protected override void Start()
	{
		base.Start();
		Transform transform = base.transform.Find("SkillIcon");
		if (transform != null)
		{
			SkillIcon = transform.GetComponent<UISprite>();
		}
		transform = base.transform.Find("UnlockLabel");
		if (transform != null)
		{
			mUnlockLabel = transform.GetComponent<UILabel>();
		}
		transform = base.transform.Find("CoverCD");
		if (transform != null)
		{
			mCDCover = transform.GetComponent<UISprite>();
			mCDCover.type = UIBasicSprite.Type.Filled;
		}
		transform = base.transform.Find("CoverLock");
		if (transform != null)
		{
			mLockCover = transform.GetComponent<UISprite>();
		}
		transform = base.transform.Find("CoverReady");
		if (transform != null)
		{
			mReadyCover = transform.GetComponent<UISprite>();
		}
		SetProgress(0f);
		mWidget = GetComponent<UIWidget>();
		mTweeners = UEMonoTools.GetComponentsInChildren<UITweener>(base.gameObject, true);
		if (mTweeners != null)
		{
			for (int i = 0; i < mTweeners.Length; i++)
			{
				if (!(mTweeners[i] != null))
				{
					continue;
				}
				if (mTweeners[i].tweenGroup == 1)
				{
					if (mOneUnfoldTween == null)
					{
						mOneUnfoldTween = mTweeners[i];
					}
				}
				else if (mTweeners[i].tweenGroup == 2 && mOneFoldTween == null)
				{
					mOneFoldTween = mTweeners[i];
				}
			}
		}
		ShowNotice(false);
	}

	public void Init(string effectPath)
	{
		if (mBtnEffect == null)
		{
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan != null)
			{
				uIMan.AddEffect(effectPath, base.gameObject.transform, EffectObjLoadedCallBack);
			}
		}
	}

	private void EffectObjLoadedCallBack(UIEffect effect)
	{
		mBtnEffect = effect;
		if (mBtnEffect != null)
		{
			UEGameObjectUtil.SetLayer(base.gameObject, 16);
			mBtnEffect.SetVisible(false);
		}
	}

	public void SetBtnEffectVisible(bool yesOrNo)
	{
		if (mBtnEffect != null)
		{
			mBtnEffect.SetVisible(yesOrNo);
		}
	}

	private void Clear()
	{
		SetProgress(0f);
	}

	// Hides the cooldown number when the shortcut is gone.
	public void ClearCDText()
	{
		SetCDText(null);
	}

	public UEShortcut GetShortcut()
	{
		return mShortcut;
	}

	public void SetBtnID(int id)
	{
		mBtnID = id;
	}

	public void SetShortcut(UEShortcutSkill sc)
	{
		mShortcut = sc;
	}

	private void ShowCDCover(bool isShow)
	{
		if (mCDCover != null)
		{
			mCDCover.gameObject.SetActive(isShow);
		}
	}

	public void UpdateShortcutIcon(IconState state)
	{
		if (mShortcut == null)
		{
			return;
		}
		Show(true);
		UESkill skill = mShortcut.GetSkill();
		if (state != IconState.NO_LOCKED)
		{
			int unlockLevel = mShortcut.GetUnlockLevel();
			if (skill == null)
			{
				LockSkillBtn(true, unlockLevel);
			}
			else if (UEGlobal.GetHelpHintMan() != null && UEGlobal.GetHelpHintMan().IsGuideSkill(skill.GetSkillID(), mShortcut.GetSlot()))
			{
				LockSkillBtn(true, unlockLevel);
			}
			else
			{
				LockSkillBtn(false, unlockLevel);
			}
		}
		else
		{
			LockSkillBtn(false, -1);
		}
		UpdateSkillIcon(state);
	}

	private void LockSkillBtn(bool isLock, int level)
	{
		IsLock = isLock;
		ShowLockCover(isLock);
		ShowSkillIcon(!isLock);
		if (isLock)
		{
			ShowCDCover(false);
		}
		if (mUnlockLabel != null)
		{
			mUnlockLabel.text = ((!isLock) ? string.Empty : UIUtility.GetLevelText(level));
		}
	}

	private void UpdateSkillIcon(IconState state)
	{
		Clear();
		if (mShortcut == null)
		{
			SetCDText(null);
			return;
		}
		UESkill skill = mShortcut.GetSkill();
		if (skill == null || UEGlobal.GetHostPlayer() == null || UEGlobal.GetHostUserSkill() == null)
		{
			SetCDText(null);
			return;
		}
		if (!skill.ReadyToCast())
		{
			ShowCDCover(!IsLock);
			SetProgress(UESkill.GetCoolPercent(skill.GetSkillID()));
			SetCDText(IsLock ? null : GetCDString(skill.GetSkillID()));
		}
		else
		{
			ShowCDCover(false);
			SetCDText(null);
		}
		float useSkillLimitedTimeScale = mShortcut.GetUseSkillLimitedTimeScale(skill.GetSkillID());
		if (useSkillLimitedTimeScale > 0f)
		{
			ShowReadyCover(true);
			SetReadyCoverScale(useSkillLimitedTimeScale);
		}
		else
		{
			ShowReadyCover(false);
		}
		if (SkillIcon != null)
		{
			UIAtlas atlasBySpriteName = UIAtlasMan.Instance.GetAtlasBySpriteName(SkillIcon.spriteName);
			if (SkillIcon.atlas != atlasBySpriteName)
			{
				SkillIcon.atlas = atlasBySpriteName;
			}
			string iconName = skill.GetIconName();
			if (!SkillIcon.spriteName.Equals(iconName))
			{
				SkillIcon.spriteName = iconName;
			}
		}
	}

	// Remaining cooldown: whole seconds, tenths below one second.
	private static string GetCDString(int skillID)
	{
		var hostUser = UEGlobal.GetHostUser();
		if (hostUser == null || hostUser.CoolTimeMan == null)
		{
			return null;
		}
		UEHostCoolTime.CoolTime skillCT = hostUser.CoolTimeMan.GetSkillCT(skillID);
		if (skillCT == null || skillCT.CurTime <= 0)
		{
			return null;
		}
		if (skillCT.CurTime < 1000)
		{
			return (skillCT.CurTime / 100 / 10f).ToString("0.0");
		}
		int seconds = (skillCT.CurTime + 999) / 1000;
		if (seconds >= 60)
		{
			return (seconds / 60) + "m";
		}
		return seconds.ToString();
	}

	private void SetCDText(string text)
	{
		if (text == mCDText)
		{
			return;
		}
		mCDText = text;
		if (string.IsNullOrEmpty(text))
		{
			if (mCDLabel != null)
			{
				mCDLabel.gameObject.SetActive(false);
			}
			return;
		}
		if (mCDLabel == null)
		{
			mCDLabel = CreateCDLabel();
			if (mCDLabel == null)
			{
				return;
			}
		}
		if (!mCDLabel.gameObject.activeSelf)
		{
			mCDLabel.gameObject.SetActive(true);
		}
		mCDLabel.text = text;
	}

	private UILabel CreateCDLabel()
	{
		GameObject go = new GameObject("SamCDLabel");
		go.transform.SetParent(base.transform, false);
		go.layer = base.gameObject.layer;
		go.transform.localPosition = (SkillIcon != null) ? SkillIcon.transform.localPosition : Vector3.zero;
		go.transform.localScale = Vector3.one;
		UILabel uILabel = go.AddComponent<UILabel>();
		if (mUnlockLabel != null)
		{
			uILabel.bitmapFont = mUnlockLabel.bitmapFont;
			uILabel.trueTypeFont = mUnlockLabel.trueTypeFont;
		}
		else
		{
			uILabel.ambigiousFont = UIAtlasMan.Instance.GetCommonFont();
		}
		int size = (SkillIcon != null) ? Mathf.Max(SkillIcon.width, SkillIcon.height) : 60;
		uILabel.fontSize = Mathf.Clamp(Mathf.RoundToInt(size * 0.42f), 16, 40);
		uILabel.color = Color.white;
		uILabel.effectStyle = UILabel.Effect.Outline;
		uILabel.effectColor = new Color(0f, 0f, 0f, 0.95f);
		uILabel.effectDistance = new Vector2(1.5f, 1.5f);
		uILabel.alignment = NGUIText.Alignment.Center;
		uILabel.overflowMethod = UILabel.Overflow.ShrinkContent;
		uILabel.width = size;
		uILabel.height = uILabel.fontSize + 8;
		int depth = (mCDCover != null) ? mCDCover.depth : ((SkillIcon != null) ? SkillIcon.depth : 10);
		uILabel.depth = depth + 3;
		return uILabel;
	}

	private void ShowReadyCover(bool isShow)
	{
		if (mReadyCover != null)
		{
			mReadyCover.gameObject.SetActive(isShow);
		}
	}

	private void SetReadyCoverScale(float showTimeScale)
	{
		if (mReadyCover != null)
		{
			mReadyCover.transform.localScale = Vector3.one * showTimeScale;
		}
	}

	private void ShowSkillIcon(bool isShow)
	{
		if (SkillIcon != null)
		{
			SkillIcon.gameObject.SetActive(isShow);
		}
	}

	private void ShowLockCover(bool isShow)
	{
		if (mLockCover != null)
		{
			mLockCover.gameObject.SetActive(isShow);
		}
	}

	public virtual void ShowNotice(bool isShow)
	{
		if (NoticeObj != null)
		{
			NoticeObj.SetActive(isShow);
		}
	}

	public void ResetUnfold(bool isUnfold)
	{
		if (base.transform != null)
		{
			if (isUnfold)
			{
				base.transform.localPosition = UnfoldPos;
				base.transform.localRotation = Quaternion.Euler(Vector3.zero);
			}
			else
			{
				base.transform.localPosition = FoldPos;
				base.transform.localRotation = Quaternion.Euler(Vector3.zero);
			}
		}
		ResetAlpha(isUnfold);
	}

	public void ResetAlpha(bool isUnfold)
	{
		if (isUnfold)
		{
			SetAlpha(UnfoldAlpha);
		}
		else
		{
			SetAlpha(FoldAlpha);
		}
	}

	private void SetAlpha(float alpha)
	{
		if (mWidget != null)
		{
			mWidget.alpha = alpha;
		}
	}

	private float GetAlpha()
	{
		if (mWidget != null)
		{
			return mWidget.alpha;
		}
		return 1f;
	}

	public bool IsPlaying()
	{
		if (mOneFoldTween != null && mOneUnfoldTween != null)
		{
			if (!mOneFoldTween.enabled)
			{
				return mOneUnfoldTween.enabled;
			}
			return true;
		}
		return false;
	}

	public bool IsUnfold()
	{
		if (base.transform != null)
		{
			return base.transform.localPosition == UnfoldPos;
		}
		return false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTweeners = null;
	}

	private void SetProgress(float progress)
	{
		if (mCDCover != null)
		{
			mCDCover.fillAmount = progress;
		}
	}
}
