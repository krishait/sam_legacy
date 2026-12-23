using UEPlayerDef;
using UEPlatform;
using UnityEngine;

public class DlgMainSkill : DlgChild
{
	public class SkillBtnType
	{
		public const int NORMAL = 0;

		public const int SHAPE = 1;
	}

	public class SkillBtnID
	{
		public const int Big = 0;

		public const int Noraml1 = 1;

		public const int Noraml2 = 2;

		public const int Noraml3 = 3;

		public const int Noraml4 = 4;

		public const int Servant = 5;

		public const int Count = 6;
	}

	public const int UNFOLD_TWEEN_ID = 1;

	public const int FOLD_TWEEN_ID = 2;

	public DlgButtonSkill[] _btns;

	public DlgButton MountBtn;

	public string _activeCSkillEffectPath;

	private int mBtnType;

	private uint mLastClickTime;

	private bool mLongPress;

	private int mLongPressBtnId;

	public override void OnCreate()
	{
		base.OnCreate();
		if (_btns == null)
		{
			return;
		}
		for (int i = 0; i < _btns.Length; i++)
		{
			if (_btns[i] != null)
			{
				_btns[i].Show(false);
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		_btns[0].SetOnPressDownCallback(OnPressBigBtn);
		_btns[1].SetOnPressDownCallback(OnPressBtn1);
		_btns[2].SetOnPressDownCallback(OnPressBtn2);
		_btns[3].SetOnPressDownCallback(OnPressBtn3);
		_btns[4].SetOnPressDownCallback(OnPressBtn4);
		_btns[5].SetOnPressDownCallback(OnPressBtnServant);
		_btns[0].SetOnPressUpCallback(OnReleaseBigBtn);
		_btns[1].SetOnPressUpCallback(OnReleaseBtn1);
		_btns[2].SetOnPressUpCallback(OnReleaseBtn2);
		_btns[3].SetOnPressUpCallback(OnReleaseBtn3);
		_btns[4].SetOnPressUpCallback(OnReleaseBtn4);
		_btns[5].SetOnPressUpCallback(OnReleaseBtnServant);
		_btns[0].SetOnLongPressCallback(OnLongPressBigBtn);
		_btns[1].SetOnLongPressCallback(OnLongPressBtn1);
		_btns[2].SetOnLongPressCallback(OnLongPressBtn2);
		_btns[3].SetOnLongPressCallback(OnLongPressBtn3);
		_btns[4].SetOnLongPressCallback(OnLongPressBtn4);
		// Long press on the servant button opens quick companion slots (SamServantSlots).
		_btns[5].SetOnLongPressCallback(OnLongPressBtnServant);
		_btns[5].LongPressTime = 0.5f;
		mBtnType = 0;
		mLastClickTime = 0u;
		mLongPress = false;
		mLongPressBtnId = -1;
		Vector3 localPosition = _btns[0].transform.localPosition;
		for (int i = 0; i < _btns.Length; i++)
		{
			if (_btns[i] != null)
			{
				_btns[i].Show();
				_btns[i].Init(_activeCSkillEffectPath);
			}
		}
		Reset(false);
		InitKeyBadges();
		CacheOriginalLayout();
		ApplyLayoutMode();
		PCInputConfig.OnConfigChanged -= ApplyLayoutMode;
		PCInputConfig.OnConfigChanged += ApplyLayoutMode;
	}

	public void TriggerPressSkill(int skillBtnId)
	{
		OnPressSkillButton(skillBtnId);
	}

	public void TriggerReleaseSkill(int skillBtnId)
	{
		OnReleaseSkillButton(skillBtnId);
	}

	private Vector3[] mOriginalUnfoldPos;
	private Vector3[] mOriginalFoldPos;
	private Vector3[] mOriginalScales;
	private Vector3 mOriginalMountPos;
	private Vector3 mOriginalMountScale;
	private bool mHasCachedLayout = false;

	private void CacheOriginalLayout()
	{
		if (mHasCachedLayout || _btns == null) return;
		mOriginalUnfoldPos = new Vector3[_btns.Length];
		mOriginalFoldPos = new Vector3[_btns.Length];
		mOriginalScales = new Vector3[_btns.Length];

		for (int i = 0; i < _btns.Length; i++)
		{
			if (_btns[i] != null)
			{
				mOriginalUnfoldPos[i] = _btns[i].UnfoldPos;
				mOriginalFoldPos[i] = _btns[i].FoldPos;
				mOriginalScales[i] = _btns[i].transform.localScale;
			}
		}
		if (MountBtn != null)
		{
			mOriginalMountPos = MountBtn.transform.localPosition;
			mOriginalMountScale = MountBtn.transform.localScale;
		}
		mHasCachedLayout = true;
	}

	public void ApplyLayoutMode()
	{
		CacheOriginalLayout();

		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		bool pcBar = isPC && PCInputConfig.Instance.HideTouchControls;

		mPcBarActive = pcBar;
		if (pcBar)
		{
			// Classic horizontal action bar for PC: 1..4, 5 (servant), attack, mount above attack.
			// Every button is scaled to the same visible size, measured from its own widgets.
			ComputePcBarLayout();
			ApplyPcBarTransforms();
		}
		else
		{
			// Restore original Mobile Touch Arc layout
			if (mOriginalUnfoldPos != null)
			{
				for (int i = 0; i < _btns.Length; i++)
				{
					if (_btns[i] != null && i < mOriginalUnfoldPos.Length)
					{
						_btns[i].UnfoldPos = mOriginalUnfoldPos[i];
						_btns[i].FoldPos = mOriginalFoldPos[i];
						_btns[i].transform.localScale = mOriginalScales[i];
						_btns[i].transform.localPosition = IsUnfold() ? _btns[i].UnfoldPos : _btns[i].FoldPos;
					}
				}
			}
			if (MountBtn != null && mOriginalMountScale != Vector3.zero)
			{
				MountBtn.transform.localPosition = mOriginalMountPos;
				MountBtn.transform.localScale = mOriginalMountScale;
			}
		}

		RebaseButtonScales();
		RefreshKeyBadges();
	}

	private const float PC_BAR_SIZE = 50f;

	private const float PC_BAR_GAP = 8f;

	private const float PC_BAR_RIGHT_X = -40f;

	private const float PC_BAR_Y = 48f;

	private bool mPcBarActive;

	private Vector3[] mPcBarPos;

	private float[] mPcBarScale;

	private float[] mPcBarHalf;

	private Vector3 mPcMountPos;

	private float mPcMountScale = 0.7f;

	private float mPcMountHalf = 30f;

	// Visible size of a button in its own local space: the root widget if it has a size, otherwise all its sprites.
	private static float MeasureButtonSize(Transform btn)
	{
		UIWidget rootWidget = btn.GetComponent<UIWidget>();
		if ((rootWidget is UISprite || rootWidget is UITexture) && rootWidget.width > 8 && rootWidget.height > 8)
		{
			return Mathf.Max(rootWidget.width, rootWidget.height);
		}
		return MeasureSpritesSize(btn);
	}

	private static float MeasureSpritesSize(Transform btn)
	{
		bool has = false;
		Vector3 min = Vector3.zero;
		Vector3 max = Vector3.zero;
		UISprite[] sprites = btn.GetComponentsInChildren<UISprite>(true);
		for (int i = 0; i < sprites.Length; i++)
		{
			UISprite sp = sprites[i];
			if (sp == null || sp.width <= 4 || sp.height <= 4)
			{
				continue;
			}
			string n = sp.name;
			if (n.Contains("Cover") || n.Contains("Notice") || n.Contains("Effect") || n.StartsWith("KeyBadge"))
			{
				continue;
			}
			Vector3[] corners = sp.worldCorners;
			for (int c = 0; c < 4; c++)
			{
				Vector3 lp = btn.InverseTransformPoint(corners[c]);
				if (!has)
				{
					min = lp;
					max = lp;
					has = true;
				}
				else
				{
					min = Vector3.Min(min, lp);
					max = Vector3.Max(max, lp);
				}
			}
		}
		if (!has)
		{
			return 0f;
		}
		return Mathf.Max(max.x - min.x, max.y - min.y);
	}

	private void ComputePcBarLayout()
	{
		if (_btns == null)
		{
			return;
		}
		mPcBarPos = new Vector3[_btns.Length];
		mPcBarScale = new float[_btns.Length];
		mPcBarHalf = new float[_btns.Length];
		// Left to right: 1, 2, 3, 4, servant (5), attack (0)
		int[] order = { 1, 2, 3, 4, 5, 0 };
		float step = PC_BAR_SIZE + PC_BAR_GAP;
		string log = string.Empty;
		for (int k = 0; k < order.Length; k++)
		{
			int i = order[k];
			if (i >= _btns.Length || _btns[i] == null)
			{
				continue;
			}
			float native = MeasureButtonSize(_btns[i].transform);
			float scale = (native > 8f) ? (PC_BAR_SIZE / native) : 0.8f;
			if (i == 0)
			{
				// Attack keeps a slightly bigger look, like a main action.
				scale *= 1.1f;
			}
			mPcBarScale[i] = scale;
			mPcBarHalf[i] = (native > 8f) ? (native * 0.5f) : 30f;
			mPcBarPos[i] = new Vector3(PC_BAR_RIGHT_X - (order.Length - 1 - k) * step, PC_BAR_Y, 0f);
			UIWidget rw = _btns[i].GetComponent<UIWidget>();
			log += i + ":" + native.ToString("F0") + " (root " + ((rw != null) ? (rw.GetType().Name + " " + rw.width + "x" + rw.height) : "none") + ", sprites " + MeasureSpritesSize(_btns[i].transform).ToString("F0") + ", prefabScale " + ((mOriginalScales != null && i < mOriginalScales.Length) ? mOriginalScales[i].x.ToString("F2") : "?") + ")\n";
		}
		if (MountBtn != null)
		{
			float nativeMount = MeasureButtonSize(MountBtn.transform);
			mPcMountScale = (nativeMount > 8f) ? (PC_BAR_SIZE * 0.8f / nativeMount) : 0.7f;
			mPcMountHalf = (nativeMount > 8f) ? (nativeMount * 0.5f) : 30f;
			mPcMountPos = new Vector3(PC_BAR_RIGHT_X, PC_BAR_Y + step, 0f);
			log += "mount:" + nativeMount.ToString("F0");
		}
		if (Application.isEditor)
		{
			try
			{
				string dir = System.IO.Path.Combine(Application.dataPath, "../ClaudeCLI/logs");
				System.IO.Directory.CreateDirectory(dir);
				System.IO.File.WriteAllText(System.IO.Path.Combine(dir, "pc_bar_layout.txt"), log);
			}
			catch (System.Exception)
			{
			}
		}
	}

	// Called on layout change and every tick (fold/unfold tween resets would otherwise restore prefab scales).
	private void ApplyPcBarTransforms()
	{
		if (mPcBarPos == null || _btns == null)
		{
			return;
		}
		for (int i = 0; i < _btns.Length && i < mPcBarPos.Length; i++)
		{
			if (_btns[i] == null || mPcBarScale[i] <= 0f)
			{
				continue;
			}
			_btns[i].UnfoldPos = mPcBarPos[i];
			_btns[i].FoldPos = mPcBarPos[i];
			Transform t = _btns[i].transform;
			if (t.localPosition != mPcBarPos[i])
			{
				t.localPosition = mPcBarPos[i];
			}
			Vector3 sc = new Vector3(mPcBarScale[i], mPcBarScale[i], 1f);
			TweenScale pressTween = t.GetComponent<TweenScale>();
			// Leave the press/hover scale animation alone while it plays.
			if (t.localScale != sc && (pressTween == null || !pressTween.enabled))
			{
				t.localScale = sc;
			}
		}
		if (MountBtn != null)
		{
			MountBtn.transform.localPosition = mPcMountPos;
			TweenScale mountTween = MountBtn.GetComponent<TweenScale>();
			if (mountTween == null || !mountTween.enabled)
			{
				MountBtn.transform.localScale = new Vector3(mPcMountScale, mPcMountScale, 1f);
			}
		}
	}

	// UIButtonScale remembers the scale it saw at Start; refresh it after a layout switch,
	// otherwise pressing a button animates it back to the other layout's size.
	private void RebaseButtonScales()
	{
		if (_btns != null)
		{
			for (int i = 0; i < _btns.Length; i++)
			{
				if (_btns[i] != null)
				{
					RebaseButtonScales(_btns[i].gameObject);
				}
			}
		}
		if (MountBtn != null)
		{
			RebaseButtonScales(MountBtn.gameObject);
		}
	}

	private static void RebaseButtonScales(GameObject go)
	{
		UIButtonScale[] scalers = go.GetComponentsInChildren<UIButtonScale>(true);
		for (int i = 0; i < scalers.Length; i++)
		{
			scalers[i].RebaseScale();
		}
	}

	private UILabel[] mKeyBadges;

	// The PC tutorial (DlgGuidMoving) switches the key badges setting on, once per install,
	// so a player who turns it off later is not overridden by the next tutorial hint.
	private const string TUTORIAL_KEY_HINTS_PREF = "PC_KeyHintsTutorialOn";

	public static void EnableKeyHintsForTutorial()
	{
		if (PlayerPrefs.GetInt(TUTORIAL_KEY_HINTS_PREF, 0) == 1)
		{
			return;
		}
		PlayerPrefs.SetInt(TUTORIAL_KEY_HINTS_PREF, 1);
		PCInputConfig cfg = PCInputConfig.Instance;
		if (!cfg.ShowKeyHints)
		{
			cfg.ShowKeyHints = true;
			cfg.Save(); // OnConfigChanged -> RefreshKeyBadges
		}
		else
		{
			PlayerPrefs.Save();
		}
	}

	private void InitKeyBadges()
	{
		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		if (!isPC)
		{
			return;
		}

		if (mKeyBadges == null)
		{
			mKeyBadges = new UILabel[7];
		}

		for (int i = 0; i < 6; i++)
		{
			if (_btns != null && i < _btns.Length && _btns[i] != null)
			{
				mKeyBadges[i] = CreateOrGetBadge(_btns[i].transform, "KeyBadge_" + i, i == 0);
			}
		}

		if (MountBtn != null)
		{
			mKeyBadges[6] = CreateOrGetBadge(MountBtn.transform, "KeyBadge_Mount", false);
		}

		RefreshKeyBadges();
		PCInputConfig.OnConfigChanged += RefreshKeyBadges;
	}

	private UILabel CreateOrGetBadge(Transform parent, string name, bool isBigBtn)
	{
		Transform existing = parent.Find(name);
		if (existing != null)
		{
			return existing.GetComponent<UILabel>();
		}

		Transform unlockTrans = parent.Find("UnlockLabel");
		UILabel template = null;
		if (unlockTrans != null)
		{
			template = unlockTrans.GetComponent<UILabel>();
		}
		if (template == null && _btns != null && _btns.Length > 1 && _btns[1] != null)
		{
			Transform t = _btns[1].transform.Find("UnlockLabel");
			if (t != null)
			{
				template = t.GetComponent<UILabel>();
			}
		}

		GameObject badgeGo = new GameObject(name);
		badgeGo.transform.SetParent(parent, false);
		badgeGo.layer = parent.gameObject.layer;

		badgeGo.transform.localPosition = isBigBtn ? new Vector3(45f, 45f, 0f) : new Vector3(25f, 25f, 0f);
		badgeGo.transform.localScale = Vector3.one;

		UILabel label = badgeGo.AddComponent<UILabel>();
		if (template != null)
		{
			label.bitmapFont = template.bitmapFont;
			label.trueTypeFont = template.trueTypeFont;
		}
		label.fontSize = isBigBtn ? 22 : 18;
		label.color = new Color(1f, 0.92f, 0.3f, 1f);
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.95f);
		label.effectDistance = new Vector2(1.5f, 1.5f);
		label.alignment = NGUIText.Alignment.Center;
		label.width = 60;
		label.height = 28;
		label.depth = 120;

		return label;
	}

	public void RefreshKeyBadges()
	{
		if (mKeyBadges == null)
		{
			return;
		}
		PCInputConfig cfg = PCInputConfig.Instance;
		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		bool showBadges = isPC && cfg.ShowKeyHints;

		for (int i = 0; i < mKeyBadges.Length; i++)
		{
			if (mKeyBadges[i] != null)
			{
				mKeyBadges[i].gameObject.SetActive(showBadges);
			}
		}

		if (!showBadges)
		{
			return;
		}

		bool pcBar = isPC && cfg.HideTouchControls;

		for (int i = 0; i < mKeyBadges.Length; i++)
		{
			UILabel badge = mKeyBadges[i];
			if (badge == null)
			{
				continue;
			}
			if (pcBar && mPcBarScale != null)
			{
				// Same on-screen size and corner for every button regardless of its prefab size.
				float scale = (i < 6) ? ((i < mPcBarScale.Length) ? mPcBarScale[i] : 0.8f) : mPcMountScale;
				float half = (i < 6) ? ((i < mPcBarHalf.Length) ? mPcBarHalf[i] : 30f) : mPcMountHalf;
				if (scale <= 0f)
				{
					scale = 0.8f;
				}
				badge.fontSize = 16;
				badge.transform.localScale = Vector3.one / scale;
				badge.transform.localPosition = new Vector3(half * 0.62f, half * 0.62f, 0f);
			}
			else
			{
				badge.fontSize = (i == 0) ? 22 : 18;
				badge.transform.localScale = Vector3.one;
				badge.transform.localPosition = (i == 0) ? new Vector3(45f, 45f, 0f) : new Vector3(25f, 25f, 0f);
			}
		}

		if (mKeyBadges[0] != null) mKeyBadges[0].text = PCInputConfig.GetKeyName(cfg.KeyNormalAttack);
		if (mKeyBadges[1] != null) mKeyBadges[1].text = PCInputConfig.GetKeyName(cfg.KeySkill1);
		if (mKeyBadges[2] != null) mKeyBadges[2].text = PCInputConfig.GetKeyName(cfg.KeySkill2);
		if (mKeyBadges[3] != null) mKeyBadges[3].text = PCInputConfig.GetKeyName(cfg.KeySkill3);
		if (mKeyBadges[4] != null) mKeyBadges[4].text = PCInputConfig.GetKeyName(cfg.KeySkill4);
		if (mKeyBadges[5] != null) mKeyBadges[5].text = PCInputConfig.GetKeyName(cfg.KeyServantSkill);
		if (mKeyBadges.Length > 6 && mKeyBadges[6] != null) mKeyBadges[6].text = PCInputConfig.GetKeyName(cfg.KeyMount);
	}

	protected override void OnDestroy()
	{
		PCInputConfig.OnConfigChanged -= RefreshKeyBadges;
		PCInputConfig.OnConfigChanged -= ApplyLayoutMode;
	}

	public void Unfold(bool isUnfold, bool withAnim)
	{
		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		if (isPC && PCInputConfig.Instance.HideTouchControls)
		{
			Reset(isUnfold);
			if (mPcBarActive)
			{
				ApplyPcBarTransforms();
			}
			return;
		}
		// Touch layout: the skill buttons fold into the attack button, the companion slots go with them.
		if (!isUnfold && SamServantSlots.IsOpen && !SamServantSlots.IsEditing)
		{
			SamServantSlots.Close();
		}

		if (withAnim)
		{
			if (IsUnfold() != isUnfold && !IsPlaying())
			{
				Reset(!isUnfold);
				PlayAnim(isUnfold);
			}
		}
		else
		{
			Reset(isUnfold);
		}
	}

	private void Reset(bool isUnfold)
	{
		if (isUnfold)
		{
			if (MountBtn != null)
			{
				MountBtn.Show(false);
			}
			UEUITools.ResetTween(this, 1, false);
			for (int i = 0; i < 6; i++)
			{
				if (_btns[i] != null)
				{
					_btns[i].ResetUnfold(true);
				}
			}
			return;
		}
		UEUITools.ResetTween(this, 2, false);
		for (int j = 0; j < 6; j++)
		{
			if (_btns[j] != null)
			{
				_btns[j].ResetUnfold(false);
			}
		}
	}

	private bool PlayAnim(bool isUnfold)
	{
		int num = ((UEGlobal.GetHostUser() != null) ? UEGlobal.GetHostUser().HostMount.GetCanMountNum() : 0);
		if (isUnfold && !IsPlaying())
		{
			if (MountBtn != null && num > 0)
			{
				MountBtn.Show(false);
			}
			UEUITools.PlayTween(this, 1);
			return true;
		}
		if (!isUnfold && !IsPlaying())
		{
			if (MountBtn != null && num > 0)
			{
				MountBtn.Show(true);
			}
			UEUITools.PlayTween(this, 2);
			return true;
		}
		if (num == 0 && MountBtn != null)
		{
			MountBtn.Show(false);
		}
		return false;
	}

	public override void OnHide()
	{
		base.OnHide();
		mLongPress = false;
		mServantPressPending = false;
		SamServantSlots.Close();
	}

	private void OnPressBigBtn()
	{
		OnPressSkillButton(0);
	}

	private void OnPressBtn1()
	{
		OnPressSkillButton(1);
	}

	private void OnPressBtn2()
	{
		OnPressSkillButton(2);
	}

	private void OnPressBtn3()
	{
		OnPressSkillButton(3);
	}

	private void OnPressBtn4()
	{
		OnPressSkillButton(4);
	}

	// Touch/mouse press on the servant button casts on release, so a long press can open the slots instead.
	private bool mServantPressPending;

	private bool mServantSlotsOpened;

	private void OnPressBtnServant()
	{
		mServantSlotsOpened = false;
		if (_btns[5] != null && _btns[5].IsLock)
		{
			// No companion yet: keep the original behaviour (the hint shows while the button is held).
			mServantPressPending = false;
			mServantLockedPress = true;
			OnPressSkillButton(5);
			return;
		}
		mServantLockedPress = false;
		mServantPressPending = true;
	}

	private bool mServantLockedPress;

	public void OpenServantSlots()
	{
		if (_btns != null && _btns.Length > 5 && _btns[5] != null)
		{
			SamServantSlots.Open(_btns[5].transform);
		}
	}

	private void OnLongPressBtnServant()
	{
		if (!mServantPressPending || mServantLockedPress)
		{
			return;
		}
		mServantPressPending = false;
		mServantSlotsOpened = true;
		SamServantSlots.Open(_btns[5].transform);
	}

	private void OnReleaseBigBtn()
	{
		OnReleaseSkillButton(0);
	}

	private void OnReleaseBtn1()
	{
		OnReleaseSkillButton(1);
	}

	private void OnReleaseBtn2()
	{
		OnReleaseSkillButton(2);
	}

	private void OnReleaseBtn3()
	{
		OnReleaseSkillButton(3);
	}

	private void OnReleaseBtn4()
	{
		OnReleaseSkillButton(4);
	}

	private void OnReleaseBtnServant()
	{
		if (mServantLockedPress)
		{
			mServantLockedPress = false;
			OnReleaseSkillButton(5);
			return;
		}
		if (mServantSlotsOpened)
		{
			mServantSlotsOpened = false;
			return;
		}
		if (mServantPressPending)
		{
			mServantPressPending = false;
			OnPressSkillButton(5);
		}
		OnReleaseSkillButton(5);
	}

	private void OnLongPressBigBtn()
	{
		OnLongPressSkillBtn(0);
	}

	private void OnLongPressBtn1()
	{
		OnLongPressSkillBtn(1);
	}

	private void OnLongPressBtn2()
	{
		OnLongPressSkillBtn(2);
	}

	private void OnLongPressBtn3()
	{
		OnLongPressSkillBtn(3);
	}

	private void OnLongPressBtn4()
	{
		OnLongPressSkillBtn(4);
	}

	private void OnLongPressSkillBtn(int quickIdx)
	{
		if (quickIdx == 0)
		{
			mLastClickTime = UETimeUtil.GetMilliSecond();
			mLongPressBtnId = quickIdx;
			mLongPress = true;
		}
	}

	protected void OnReleaseSkillButton(int skillBtnId)
	{
		if (skillBtnId == 0)
		{
			mLongPress = false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || !hostPlayer.CheckCanCastSkill() || (skillBtnId < 0 && skillBtnId >= _btns.Length))
		{
			return;
		}
		DlgButtonSkill dlgButtonSkill = _btns[skillBtnId];
		if (dlgButtonSkill.IsLock)
		{
			dlgButtonSkill.ShowNotice(false);
			return;
		}
		UEShortcut shortcut = dlgButtonSkill.GetShortcut();
		UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
		if (shortcut != null && hostUserSkill != null)
		{
			shortcut.ExecuteRelease();
		}
	}

	protected void OnPressSkillButton(int skillBtnId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || !hostPlayer.CheckCanCastSkill() || (skillBtnId < 0 && skillBtnId >= _btns.Length))
		{
			return;
		}
		DlgButtonSkill dlgButtonSkill = _btns[skillBtnId];
		if (hostPlayer.ChangedEntity == null && dlgButtonSkill.IsLock)
		{
			dlgButtonSkill.ShowNotice(true);
			return;
		}
		if (skillBtnId == 0 && !hostPlayer.PrepareFighting)
		{
			hostPlayer.CntPrepareFighting.Reset();
			hostPlayer.CntPrepareFighting.pause = false;
			if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().InstanceID == 4)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_HERE"));
				return;
			}
			if (hostPlayer.GetWeaponID(true) == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_NO_WEAPON"));
				return;
			}
			if (hostPlayer.BindMode != BIND_MODE.BIND_NONE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_WHEN_HUG"));
				return;
			}
			if (hostPlayer.isRidingMultiMountWithOther())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_WHEN_MULTI_MOUNT"));
				return;
			}
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_IN_HOME"));
				return;
			}
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsCurrentInHomeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_FIGHT_IN_HOME_LAND"));
				return;
			}
			hostPlayer.EnterPrepareFighting();
		}
		else
		{
			UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
			hostPlayer.CntPrepareFighting.Reset();
			hostPlayer.CntOutOfFighting.Reset();
			UEShortcut shortcut = dlgButtonSkill.GetShortcut();
			if (shortcut == null || hostUserSkill == null)
			{
				return;
			}
			shortcut.Execute(true);
		}
		if (hostPlayer.MountID != 0)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null)
			{
				hostMount.RequestMount(0, (int)hostPlayer.MountID);
			}
		}
	}

	protected override void Tick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (hostPlayer.IsUsingShapedSkill())
			{
				mBtnType = 1;
			}
			else
			{
				mBtnType = 0;
			}
		}
		if (mLongPress && UETimeUtil.GetMilliSecond() - mLastClickTime >= 355)
		{
			OnPressSkillButton(mLongPressBtnId);
			mLastClickTime = UETimeUtil.GetMilliSecond();
		}
		UpdateSkillBtns();
		UpdateSkillBtnState(false);
	}

	public void UpdateSkillBtnState(bool forceReset)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (forceReset)
			{
				Unfold(hostPlayer.PrepareFighting, false);
			}
			else
			{
				Unfold(hostPlayer.PrepareFighting, true);
			}
		}
		if (!IsPlaying())
		{
			MakeSureBtnsAlpha(IsUnfold());
		}
	}

	private void UpdateSkillBtns()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		long selTarget = hostPlayer.GetSelTarget();
		bool flag = !IsPlaying() && hostPlayer.PrepareFighting;
		for (int i = 0; i < 6; i++)
		{
			if (_btns == null || i >= _btns.Length)
			{
				continue;
			}
			DlgButtonSkill dlgButtonSkill = _btns[i];
			if (!(dlgButtonSkill == null) && dlgButtonSkill.IsShow() && i >= 0 && i < 6)
			{
				UEShortcutSkill uEShortcutSkill = null;
				DlgButtonSkill.IconState state = DlgButtonSkill.IconState.NONE;
				if (i == 5)
				{
					uEShortcutSkill = UEShortcutMan.Get().GetServantShortCut();
					state = DlgButtonSkill.IconState.SHOW_ALL;
				}
				else if (mBtnType == 0)
				{
					UEShortcutSet normalSCSet = UEShortcutMan.Get().GetNormalSCSet();
					uEShortcutSkill = ((normalSCSet == null) ? null : (normalSCSet.GetShortcut(i) as UEShortcutSkill));
					state = DlgButtonSkill.IconState.SHOW_ALL;
				}
				else if (mBtnType == 1)
				{
					UEShortcutSet changedSCSet = UEShortcutMan.Get().GetChangedSCSet();
					uEShortcutSkill = ((changedSCSet == null) ? null : (changedSCSet.GetShortcut(i) as UEShortcutSkill));
					state = DlgButtonSkill.IconState.NO_LOCKED;
				}
				dlgButtonSkill.SetBtnID(i);
				dlgButtonSkill.SetShortcut(uEShortcutSkill);
				dlgButtonSkill.UpdateShortcutIcon(state);
				dlgButtonSkill.SetBtnEffectVisible(flag && uEShortcutSkill != null && !uEShortcutSkill.IsCurrentSkillDefault());
			}
		}
	}

	private bool IsUnfold()
	{
		if (1 < _btns.Length && _btns[1] != null)
		{
			return _btns[1].IsUnfold();
		}
		return false;
	}

	private bool IsPlaying()
	{
		if (1 < _btns.Length && _btns[1] != null)
		{
			return _btns[1].IsPlaying();
		}
		return false;
	}

	private void MakeSureBtnsAlpha(bool isUnfold)
	{
		for (int i = 0; i < 6; i++)
		{
			if (_btns != null && i < _btns.Length && !(_btns[i] == null))
			{
				_btns[i].ResetAlpha(isUnfold);
			}
		}
	}
}
