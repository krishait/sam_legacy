using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgPanel : DlgChild
{
	[Serializable]
	public class DefaultTweenSetting
	{
		public bool EnableDefaultTween = true;

		public bool PlayWhenShow = true;

		public bool PlayWhenHide;

		public float MaxHideTime = 0.45f;

		public bool ActiveHideTimeLimit()
		{
			return MaxHideTime > 0f;
		}
	}

	[Serializable]
	public class LoadTexture
	{
		public UITexture TargetTexture;

		public string Path;

		public void Load()
		{
			if (TargetTexture != null && !string.IsNullOrEmpty(Path))
			{
				UEGlobal.GetUIAsset(Path, OnTextureLoaded);
			}
		}

		private void OnTextureLoaded(string str, object obj)
		{
			Texture texture = obj as Texture;
			if (TargetTexture != null && texture != null)
			{
				TargetTexture.mainTexture = texture;
			}
		}
	}

	public DlgButton BackButton;

	public DlgButton CloseButton;

	public bool _withBackground;

	public UIDepthType PanelDepth;

	public bool _outerAreaEvent;

	public bool _exceptCollider = true;

	public UIRect[] _exceptRects;

	public bool IgnoreFucus;

	public bool ChangeLayerOnShow;

	public bool ChangeLayerOnHide = true;

	public bool IsRealClose = true;

	public bool IsRealHide = true;

	public bool IsDisableIfDontClose = true;

	public DefaultTweenSetting TweenSetting;

	protected List<UITweener> mDefaultTweens;

	public LoadTexture[] Textures;

	protected UIShowState mShowState;

	protected List<DlgChild> mDlgs;

	protected DlgBackground mBackground;

	protected List<DlgPanel> mHandledBgPanels;

	protected bool mWaitToClose;

	protected float mCurHideTime;

	private bool mIsFirstShow = true;

	private List<UIPanel> mUIPanels;

	private List<UIAnchor> mUIAnchors;

	private DlgLocalize mLocalize;

	private UIPanel mPanel;

	private bool mIsOnFocus;

	public string PanelName { get; set; }

	public string PrefabPath { get; set; }

	public UIShowState ShowState
	{
		get
		{
			return mShowState;
		}
	}

	public UIPanel Panel
	{
		get
		{
			return mPanel;
		}
	}

	public bool IsOnFocus
	{
		get
		{
			return mIsOnFocus;
		}
	}

	public override string ObjName
	{
		get
		{
			return PanelName;
		}
	}

	public bool WithBackground
	{
		get
		{
			return _withBackground;
		}
	}

	public bool WithDefaultAnim
	{
		get
		{
			if (TweenSetting != null && TweenSetting.EnableDefaultTween && mDefaultTweens != null && mDefaultTweens.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	public static DlgPanel CreateInstance(string panelName)
	{
		DlgPanel dlgPanel = null;
		Type typeByName = DlgPanelMapping.GetTypeByName(panelName);
		return CreateInstance(typeByName, panelName);
	}

	private static DlgPanel CreateInstance(Type type, string panelName)
	{
		bool flag = false;
		flag = UIManager.Instance.IsPhone();
		DlgPanel dlgPanel = null;
		if (flag)
		{
			dlgPanel = CreateInstance(type, "Interface&Dialog&Phone&", panelName, true, false);
			if (dlgPanel == null)
			{
				dlgPanel = CreateInstance(type, "Interface&Dialog&Pad&", panelName);
			}
		}
		else
		{
			dlgPanel = CreateInstance(type, "Interface&Dialog&Pad&", panelName);
		}
		return dlgPanel;
	}

	public static T CreateFromResource<T>(string panelPath) where T : DlgPanel
	{
		string panelName;
		string panelPathRoot;
		if (panelPath.Contains("/"))
		{
			int num = panelPath.LastIndexOf('/');
			panelName = panelPath.Substring(num + 1, panelPath.Length - num - 1);
			panelPathRoot = panelPath.Substring(0, num + 1);
		}
		else
		{
			panelName = panelPath;
			panelPathRoot = string.Empty;
		}
		return CreateInstance(typeof(T), panelPathRoot, panelName, false) as T;
	}

	private static T CreateInstance<T>(string panelPath) where T : DlgPanel
	{
		string panelName;
		string panelPathRoot;
		if (panelPath.Contains("&"))
		{
			int num = panelPath.LastIndexOf('&');
			panelName = panelPath.Substring(num + 1, panelPath.Length - num - 1);
			panelPathRoot = panelPath.Substring(0, num + 1);
		}
		else
		{
			panelName = panelPath;
			panelPathRoot = string.Empty;
		}
		return CreateInstance(typeof(T), panelPathRoot, panelName) as T;
	}

	private static DlgPanel CreateInstance(Type type, string panelPathRoot, string panelName, bool fromBundle = true, bool showLog = true)
	{
		if (panelName == "DlgPCKeySetting")
		{
			GameObject go = new GameObject("DlgPCKeySetting");
			go.layer = LayerMask.NameToLayer("UI");
			if (DlgRoot.Instance != null && DlgRoot.Instance.gameObject != null)
			{
				go.transform.parent = DlgRoot.Instance.gameObject.transform;
			}
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			go.transform.localScale = Vector3.one;

			UIPanel uiPanel = go.AddComponent<UIPanel>();
			uiPanel.depth = 110;

			DlgPCKeySetting pcDlg = go.AddComponent<DlgPCKeySetting>();
			pcDlg.PanelName = panelName;
			pcDlg.PrefabPath = string.Empty;
			pcDlg.Create();
			return pcDlg;
		}

		if (panelName == "DlgExtraSetting")
		{
			GameObject extraGo = new GameObject("DlgExtraSetting");
			extraGo.layer = LayerMask.NameToLayer("UI");
			if (DlgRoot.Instance != null && DlgRoot.Instance.gameObject != null)
			{
				extraGo.transform.parent = DlgRoot.Instance.gameObject.transform;
			}
			extraGo.transform.localPosition = Vector3.zero;
			extraGo.transform.localRotation = Quaternion.identity;
			extraGo.transform.localScale = Vector3.one;

			UIPanel extraPanel = extraGo.AddComponent<UIPanel>();
			extraPanel.depth = 110;

			DlgExtraSetting extraDlg = extraGo.AddComponent<DlgExtraSetting>();
			extraDlg.PanelName = panelName;
			extraDlg.PrefabPath = string.Empty;
			extraDlg.Create();
			return extraDlg;
		}

		string text = panelPathRoot + panelName;
		GameObject panelPrefab = UEUITools.GetPanelPrefab(text, fromBundle);
		if (panelPrefab == null)
		{
			if (showLog)
			{
				UELogMan.LogError("cannot find ui path : " + text);
			}
			return null;
		}
		GameObject gameObject = DlgRoot.CreateDlgPanel(panelPrefab);
		DlgPanel dlgPanel = gameObject.GetComponent(type) as DlgPanel;
		if (dlgPanel == null)
		{
			UELogMan.LogError("instance == null, panelName == " + panelName);
		}
		else
		{
			dlgPanel.PanelName = panelName;
			dlgPanel.PrefabPath = text;
			dlgPanel.Create();
		}
		return dlgPanel;
	}

	private T CreateWidget<T>(string panelName) where T : DlgBase
	{
		string text = "Interface&Dialog&DynWidget&" + panelName;
		GameObject prefab = UEUITools.GetPrefab(text);
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : " + text);
			return (T)null;
		}
		GameObject gameObject = UEMonoTools.CreateChild(base.gameObject, prefab);
		return gameObject.GetComponent<T>();
	}

	public override bool ActiveShow(bool isActive)
	{
		TryInit();
		if (!base.ActiveShow(isActive))
		{
			return false;
		}
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i] != null && mDlgs[i] != this && mDlgs[i].IsShowInHierarchy())
				{
					mDlgs[i].ActiveShow(isActive);
				}
			}
		}
		if (!WithDefaultAnim)
		{
			mShowState = UIShowState.Show;
		}
		else
		{
			if (mShowState == UIShowState.PlayOpen)
			{
				return true;
			}
			if (mShowState == UIShowState.PlayHide)
			{
				mWaitToClose = false;
			}
			if (WithDefaultAnim && TweenSetting != null)
			{
				mShowState = UIShowState.PlayOpen;
				if (TweenSetting.PlayWhenShow)
				{
					if (!UEUITools.PlayTween(this, 0, true, "TweenOnFinish"))
					{
						TweenOnFinish();
					}
				}
				else
				{
					TweenOnFinish();
				}
			}
		}
		return true;
	}

	public override void Hide()
	{
		if (mIsShow)
		{
			if (WithDefaultAnim)
			{
				mWaitToClose = false;
				PlayHide();
			}
			else
			{
				RealHide();
			}
		}
	}

	public override void Close()
	{
		UIManager.Instance.RemoveDialogData(PanelName, this);
		if (!WithDefaultAnim)
		{
			RealClose();
			return;
		}
		if (!mIsShow)
		{
			RealClose();
			return;
		}
		mWaitToClose = true;
		PlayHide();
	}

	public void Create()
	{
		SetGameObjectActive(true);
		Localize();
		if (mPanel == null)
		{
			mPanel = base.gameObject.GetComponent<UIPanel>();
		}
		if (_withBackground)
		{
			if (mBackground == null)
			{
				mBackground = CreateWidget<DlgBackground>("DlgBackground");
			}
			if (mBackground != null)
			{
				mBackground.Show();
			}
		}
		if (mUIPanels == null)
		{
			mUIPanels = new List<UIPanel>(UEMonoTools.GetComponentsInChildren<UIPanel>(base.gameObject, true));
		}
		if (mUIAnchors == null)
		{
			mUIAnchors = new List<UIAnchor>(UEMonoTools.GetComponentsInChildren<UIAnchor>(base.gameObject, true));
			if (mUIAnchors != null)
			{
				for (int i = 0; i < mUIAnchors.Count; i++)
				{
					if (mUIAnchors[i] != null)
					{
						mUIAnchors[i].runOnlyOnce = true;
						DlgRoot.Instance.SetUIAnchorTarget(mUIAnchors[i]);
						mUIAnchors[i].SetOnUpdatedCallback(OnEachAnchorUpdated);
					}
				}
			}
		}
		if (BackButton != null)
		{
			BackButton.SetOnClickCallback(BackButtonOnClick);
		}
		if (CloseButton != null)
		{
			CloseButton.SetOnClickCallback(CloseButtonOnClick);
		}
		if (mDlgs == null)
		{
			DlgChild[] componentsInChildren = UEMonoTools.GetComponentsInChildren<DlgChild>(base.gameObject, true, false);
			if (componentsInChildren != null)
			{
				mDlgs = new List<DlgChild>(componentsInChildren);
			}
		}
		if (mDlgs != null)
		{
			for (int j = 0; j < mDlgs.Count; j++)
			{
				if (mDlgs[j] != null)
				{
					mDlgs[j].Reset();
					mDlgs[j].OnCreate();
				}
			}
		}
		if (mHandledBgPanels == null)
		{
			mHandledBgPanels = new List<DlgPanel>();
		}
		else
		{
			mHandledBgPanels.Clear();
		}
		if (mDefaultTweens == null)
		{
			mDefaultTweens = GetDefaultTweens();
		}
		if (WithDefaultAnim)
		{
			CheckDefaultTween();
		}
		Reset();
		ResetLayer();
		UICamera.onScreenResize = (UICamera.OnScreenResize)Delegate.Remove(UICamera.onScreenResize, new UICamera.OnScreenResize(ScreenSizeChanged));
		UICamera.onScreenResize = (UICamera.OnScreenResize)Delegate.Combine(UICamera.onScreenResize, new UICamera.OnScreenResize(ScreenSizeChanged));
		OnCreate();
		LoadTextures();
	}

	private void Localize()
	{
		if (mLocalize == null)
		{
			mLocalize = base.gameObject.GetComponent<DlgLocalize>();
		}
		if (mLocalize != null)
		{
			mLocalize.Translate();
			UEMonoTools.Destroy(mLocalize);
		}
	}

	private void LoadTextures()
	{
		if (Textures == null)
		{
			return;
		}
		for (int i = 0; i < Textures.Length; i++)
		{
			if (Textures[i] != null)
			{
				Textures[i].Load();
			}
		}
	}

	public void ChangeDepth(UIDepthType depth)
	{
		PanelDepth = depth;
		ForceChangeLayer();
	}

	private void ForceChangeLayer()
	{
		DlgRoot.Instance.ChangeLayerOnShowDlg(this);
	}

	public List<UITweener> GetDefaultTweens()
	{
		List<UITweener> list = new List<UITweener>();
		UITweener[] componentsInChildren = UEMonoTools.GetComponentsInChildren<UITweener>(base.gameObject, true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tweenGroup == 0)
			{
				list.Add(componentsInChildren[i]);
			}
		}
		return list;
	}

	protected bool CheckDefaultTween()
	{
		UITweener[] componentsInChildren = UEMonoTools.GetComponentsInChildren<UITweener>(base.gameObject, true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tweenGroup == 0 && (componentsInChildren[i].style == UITweener.Style.Loop || componentsInChildren[i].style == UITweener.Style.PingPong))
			{
				UELogMan.LogError("Check Default Tween Error: tweens style == " + componentsInChildren[i].style.ToString() + ", obj == " + NGUITools.GetHierarchy(componentsInChildren[i].gameObject).Replace("\"", string.Empty));
				return false;
			}
		}
		return true;
	}

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (mDlgs == null)
		{
			return;
		}
		for (int i = 0; i < mDlgs.Count; i++)
		{
			if (mDlgs[i] != null && mDlgs[i] != this)
			{
				mDlgs[i].TryOnPostInit();
			}
		}
	}

	private void TweenOnFinish()
	{
		if (mShowState == UIShowState.PlayOpen)
		{
			mShowState = UIShowState.Show;
		}
		if (mShowState == UIShowState.PlayHide)
		{
			if (mWaitToClose)
			{
				RealClose();
			}
			else
			{
				RealHide();
			}
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (_outerAreaEvent)
		{
			EasyTouch.On_TouchStart += On_TouchStart;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (_outerAreaEvent)
		{
			EasyTouch.On_TouchStart -= On_TouchStart;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i] != null && mDlgs[i] != this && mDlgs[i].IsShow())
				{
					mDlgs[i].OnHide();
				}
			}
		}
		mShowState = UIShowState.Hide;
		UIManager.Instance.FocusPanel(this);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i] != null && mDlgs[i] != this && mDlgs[i].IsShow())
				{
					mDlgs[i].OnShow();
				}
			}
		}
		UIManager.Instance.FocusPanel(this);
		if (ChangeLayerOnShow)
		{
			if (!mIsFirstShow)
			{
				ForceChangeLayer();
			}
		}
		else
		{
			DlgRoot.Instance.SetShowCamera(null, this);
		}
		if (mIsFirstShow)
		{
			mIsFirstShow = false;
		}
	}

	public void Focus(bool isFocus)
	{
		if (mIsOnFocus != isFocus)
		{
			mIsOnFocus = isFocus;
			if (mIsOnFocus)
			{
				OnFocus();
			}
			else
			{
				OnUnfocus();
			}
		}
	}

	public virtual void OnFocus()
	{
		HandleBackground(true);
	}

	public virtual void OnUnfocus()
	{
		HandleBackground(false);
	}

	private void On_TouchStart(Gesture gesture)
	{
		if (gesture != null && IsClickOnOuterArea(gesture.startPosition))
		{
			OnClickOuterArea();
		}
	}

	protected virtual void OnClickOuterArea()
	{
		Close();
	}

	protected bool IsClickOnOuterArea(Vector2 fingerPos)
	{
		if (!IgnoreFucus && !mIsOnFocus)
		{
			return false;
		}
		if (_exceptCollider && UICamera.selectedObject != null)
		{
			if (mBackground != null && mBackground.IsShow() && mBackground.gameObject == UICamera.selectedObject)
			{
				return true;
			}
			if (UEMonoTools.IsChild(base.transform, UICamera.selectedObject.transform))
			{
				return false;
			}
		}
		if (_exceptRects == null || _exceptRects.Length <= 0)
		{
			return true;
		}
		for (int i = 0; i < _exceptRects.Length; i++)
		{
			if (UEUITools.IsScreenPosOnUIRect(fingerPos, _exceptRects[i]))
			{
				return false;
			}
		}
		return true;
	}

	public T GetDialog<T>() where T : DlgChild
	{
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (!(mDlgs[i] == null) && mDlgs[i] is T)
				{
					return mDlgs[i] as T;
				}
			}
		}
		return (T)null;
	}

	public List<DlgChild> GetDialogs()
	{
		return mDlgs;
	}

	public List<DlgChild> GetShownDialogs()
	{
		if (mDlgs == null)
		{
			return null;
		}
		List<DlgChild> list = new List<DlgChild>();
		for (int i = 0; i < mDlgs.Count; i++)
		{
			if (mDlgs[i].IsShowInHierarchy())
			{
				list.Add(mDlgs[i]);
			}
		}
		return list;
	}

	public T RemoveDialog<T>() where T : DlgChild
	{
		T dialog = GetDialog<T>();
		if (dialog != null)
		{
			mDlgs.Remove(dialog);
		}
		return dialog;
	}

	public void RemoveDialog(DlgChild dlgBase)
	{
		if (mDlgs != null && dlgBase != null && mDlgs.Contains(dlgBase))
		{
			mDlgs.Remove(dlgBase);
		}
	}

	public override void ResetLayer()
	{
		SetLayer(DlgCamLayer.UI_2D);
	}

	public override void SetLayer(DlgCamLayer cameraDepth)
	{
		if (IsSameLayer(cameraDepth))
		{
			return;
		}
		base.SetLayer(cameraDepth);
		if (mDlgs == null)
		{
			return;
		}
		for (int i = 0; i < mDlgs.Count; i++)
		{
			if (mDlgs[i] is Dlg3DViewPort)
			{
				mDlgs[i].ResetLayer();
			}
		}
	}

	public bool ContainsLayer(DlgCamLayer layer)
	{
		DlgChild dialogByLayer = GetDialogByLayer(layer);
		return dialogByLayer != null;
	}

	public DlgChild GetDialogByLayer(DlgCamLayer layer)
	{
		if (GetLayer() == layer)
		{
			return this;
		}
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i].GetLayer() == layer)
				{
					return mDlgs[i];
				}
			}
		}
		return null;
	}

	protected virtual void BackButtonOnClick()
	{
		Close();
	}

	protected virtual void CloseButtonOnClick()
	{
		CloseAll();
	}

	public static void CloseAll()
	{
		UEGlobal.GetUIMan().CloseAllDialogBut(UIDataUtil.GetDlgsSavedOnBtnClose());
	}

	protected void HandleBackground(bool isFocus)
	{
		if (!_withBackground)
		{
			return;
		}
		if (isFocus)
		{
			mHandledBgPanels.Clear();
			List<DlgPanel> allShownPanels = UIManager.Instance.GetAllShownPanels();
			if (allShownPanels == null)
			{
				return;
			}
			for (int i = 0; i < allShownPanels.Count; i++)
			{
				DlgPanel dlgPanel = allShownPanels[i];
				if (!(dlgPanel != null) || !dlgPanel._withBackground)
				{
					continue;
				}
				if (dlgPanel != this)
				{
					if (dlgPanel.IsShowBackground())
					{
						dlgPanel.ShowBackground(false);
						mHandledBgPanels.Add(dlgPanel);
					}
				}
				else
				{
					ShowBackground(true);
				}
			}
			return;
		}
		for (int j = 0; j < mHandledBgPanels.Count; j++)
		{
			if (mHandledBgPanels[j] != null)
			{
				mHandledBgPanels[j].ShowBackground(true);
			}
		}
	}

	public void ShowBackground(bool isShow)
	{
		if (_withBackground && mBackground != null)
		{
			mBackground.Show(isShow);
		}
	}

	public bool IsShowBackground()
	{
		if (_withBackground && mBackground != null)
		{
			return mBackground.IsShow();
		}
		return false;
	}

	private void PlayHide()
	{
		if (mShowState == UIShowState.PlayHide || !WithDefaultAnim || TweenSetting == null)
		{
			return;
		}
		mShowState = UIShowState.PlayHide;
		if (TweenSetting.PlayWhenHide)
		{
			if (!UEUITools.PlayTween(this, 0, false, "TweenOnFinish"))
			{
				TweenOnFinish();
			}
		}
		else
		{
			TweenOnFinish();
		}
	}

	public virtual void RealHide()
	{
		base.Hide();
		mShowState = UIShowState.Hide;
		mCurHideTime = 0f;
		if (ChangeLayerOnHide)
		{
			DlgRoot.Instance.ChangeLayerOnHideDlg(this);
		}
	}

	public void CloseImmediately()
	{
		UIManager.Instance.RemoveDialogData(PanelName, this);
		RealClose();
	}

	private void RealClose()
	{
		RealHide();
		mIsClosed = true;
		mWaitToClose = false;
		mShowState = UIShowState.Close;
		mIsCalledOnPostInit = false;
		mIsCalledOnPreInit = false;
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				mDlgs[i].Close();
			}
		}
		OnClose();
		if (IsRealClose)
		{
			Destroy();
		}
		else
		{
			SetDestroy();
		}
	}

	private void SetDestroy()
	{
		DlgRoot.Instance.SetDlgDestory(this, true);
	}

	protected override void Update()
	{
		base.Update();
		if (TweenSetting != null && mShowState == UIShowState.PlayHide && TweenSetting.ActiveHideTimeLimit())
		{
			mCurHideTime += Time.deltaTime;
			if (mCurHideTime >= TweenSetting.MaxHideTime)
			{
				TweenOnFinish();
			}
		}
	}

	public virtual DlgCellBase GetCellByID(uint id)
	{
		return null;
	}

	public override bool IsShow()
	{
		if (mShowState == UIShowState.PlayHide)
		{
			return false;
		}
		return base.IsShow();
	}

	public override void Reset()
	{
		base.Reset();
		mShowState = UIShowState.None;
		mWaitToClose = false;
		mCurHideTime = 0f;
		mIsFirstShow = true;
		mIsOnFocus = false;
	}

	public List<UIPanel> GetUIPanels()
	{
		return mUIPanels;
	}

	public void SetRefresh(bool isRefresh)
	{
		EnableUIAnchors(isRefresh);
		SetUpdateUIPanels(isRefresh);
	}

	private void SetUpdateUIPanels(bool isUpdate)
	{
		if (mUIPanels == null)
		{
			return;
		}
		for (int i = 0; i < mUIPanels.Count; i++)
		{
			if (mUIPanels[i] != null)
			{
				mUIPanels[i].SetUpdatePanel(isUpdate);
			}
		}
	}

	private void EnableUIAnchors(bool isEnable)
	{
		if (mUIAnchors == null)
		{
			return;
		}
		for (int i = 0; i < mUIAnchors.Count; i++)
		{
			if (mUIAnchors[i] != null)
			{
				mUIAnchors[i].enabled = isEnable;
				mUIAnchors[i].SetUpdateAnchor(isEnable);
			}
		}
	}

	public override void TryOnPreInit()
	{
		if (!mIsCalledOnPreInit)
		{
			ForceChangeLayer();
		}
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i] != null && mDlgs[i] != this)
				{
					mDlgs[i].TryOnPreInit();
				}
			}
		}
		base.TryOnPreInit();
	}

	public override void TryOnPostInit()
	{
		if (mDlgs != null)
		{
			for (int i = 0; i < mDlgs.Count; i++)
			{
				if (mDlgs[i] != null && mDlgs[i] != this)
				{
					mDlgs[i].TryOnPostInit();
				}
			}
		}
		base.TryOnPostInit();
	}

	private void TryInit()
	{
		if (mIsInited)
		{
			return;
		}
		Init(this);
		if (mDlgs == null)
		{
			return;
		}
		for (int i = 0; i < mDlgs.Count; i++)
		{
			if (mDlgs[i] != null && mDlgs[i] != this)
			{
				mDlgs[i].Init(this);
			}
		}
	}

	protected override void ActiveObj(bool isActive)
	{
		if (IsRealHide)
		{
			base.ActiveObj(isActive);
		}
		else
		{
			DlgRoot.Instance.SetDlgHide(this, !isActive);
		}
	}

	public override bool IsClosed()
	{
		if (mIsClosed || mWaitToClose)
		{
			return true;
		}
		return false;
	}

	private void ScreenSizeChanged()
	{
		if (mUIAnchors == null)
		{
			return;
		}
		for (int i = 0; i < mUIAnchors.Count; i++)
		{
			if (mUIAnchors[i] != null)
			{
				mUIAnchors[i].enabled = true;
			}
		}
	}

	protected virtual void OnEachAnchorUpdated()
	{
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (mDefaultTweens != null)
		{
			mDefaultTweens.Clear();
			mDefaultTweens = null;
		}
		if (mDlgs != null)
		{
			mDlgs.Clear();
			mDlgs = null;
		}
		if (mHandledBgPanels != null)
		{
			mHandledBgPanels.Clear();
			mHandledBgPanels = null;
		}
		if (mUIPanels != null)
		{
			mUIPanels.Clear();
			mUIPanels = null;
		}
		if (mUIAnchors != null)
		{
			mUIAnchors.Clear();
			mUIAnchors = null;
		}
		UICamera.onScreenResize = (UICamera.OnScreenResize)Delegate.Remove(UICamera.onScreenResize, new UICamera.OnScreenResize(ScreenSizeChanged));
	}
}
