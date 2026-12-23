using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgRoot : MonoBehaviour
{
	public readonly Vector3 CAMERA_3D_VIEWPORT_LOCAL_POS = new Vector3(1024f, 1024f, -512f);

	public readonly Vector3 CAMERA_3D_LOCAL_POS = new Vector3(0f, 0f, -668f);

	public readonly Vector3 CLOSE_PARENT_POS = new Vector3(0f, 10000f, 0f);

	public readonly Vector3 HIDE_PARENT_POS = new Vector3(0f, 10000f, 0f);

	public const int UI_STANDARD_WIDTH = 1280;

	public const int UI_STANDARD_HEIGHT = 720;

	public const float UI_STANDARD_WH_RATIO = 1.7777778f;

	private static DlgRoot msInstance;

	public Camera Camera2D;

	public Camera Camera3DViewport;

	public Camera Camera3D;

	public Camera Camera2DTop;

	public Camera Camera3DTop;

	private GameObject mUIParent;

	private GameObject mCloseParent;

	private GameObject mHideParent;

	private Camera[] mUICameras;

	private UIWidget mAnchorWidget;

	private UIWidget mHorizontalAnchorWidget;

	private UIWidget mVerticalAnchorWidget;

	private bool isNeedToUpdate = true;

	private int mLastScreenWidth = -1;

	private int mLastScreenHeight = -1;

	private void Awake()
	{
		msInstance = this;
		Init();
	}

	public static DlgRoot Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = Object.FindAnyObjectByType(typeof(DlgRoot)) as DlgRoot;
				if (msInstance == null)
				{
					msInstance = CretateInstance();
					msInstance.Init();
					Object.DontDestroyOnLoad(msInstance.gameObject);
				}
				else if (msInstance.mUICameras == null)
				{
					msInstance.Init();
				}
			}
			else if (msInstance.mUICameras == null)
			{
				msInstance.Init();
			}
			return msInstance;
		}
	}

	public static Camera CreateUICamera(DlgRoot dlgRoot, string name, bool is2D, bool withUICamera)
	{
		Camera camera = null;
		GameObject gameObject = UEMonoTools.NewGameObject(name);
		camera = gameObject.AddComponent<Camera>();
		camera.clearFlags = CameraClearFlags.Depth;
		camera.rect = new Rect(0f, 0f, 1f, 1f);
		UEMonoTools.SetChildIdentity(dlgRoot.gameObject, gameObject);
		if (is2D)
		{
			camera.orthographic = true;
			camera.orthographicSize = 1f;
			camera.nearClipPlane = -10f;
			camera.farClipPlane = 10f;
		}
		else
		{
			camera.orthographic = false;
			camera.fieldOfView = 60f;
			camera.nearClipPlane = 0.03f;
			camera.farClipPlane = 100f;
		}
		camera.useOcclusionCulling = false;
		camera.allowHDR = false;
		if (withUICamera)
		{
			UICamera uICamera = gameObject.AddComponent<UICamera>();
			uICamera.autoHideCursor = false;
		}
		return camera;
	}

	public static DlgRoot CreateRoot()
	{
		GameObject gameObject = UEMonoTools.NewGameObject("DlgRoot");
		gameObject.layer = 16;
		gameObject.transform.position = new Vector3(0f, 1000f, 0f);
		UIRoot uIRoot = gameObject.AddComponent<UIRoot>();
		uIRoot.scalingStyle = UIRoot.Scaling.ConstrainedOnMobiles;
		uIRoot.manualWidth = UI_STANDARD_WIDTH;
		uIRoot.manualHeight = SamClientSettings.GetUiManualHeight();
		uIRoot.fitWidth = true;
		uIRoot.fitHeight = true;
		uIRoot.minimumHeight = 320;
		uIRoot.maximumHeight = 1536;
		return gameObject.AddComponent<DlgRoot>();
	}

	public static DlgRoot CretateInstance()
	{
		DlgRoot dlgRoot = CreateRoot();
		dlgRoot.Camera2D = CreateUICamera(dlgRoot, "Camera_2D", true, true);
		dlgRoot.Camera2DTop = CreateUICamera(dlgRoot, "Camera_2D_Top", true, true);
		dlgRoot.Camera3DViewport = CreateUICamera(dlgRoot, "Camera_3D_Viewport", false, false);
		dlgRoot.Camera3D = CreateUICamera(dlgRoot, "Camera_3D", false, true);
		dlgRoot.Camera3DTop = CreateUICamera(dlgRoot, "Camera_3D_Top", false, true);
		UEMonoTools.GetOrAddComponent<UIPanel>(dlgRoot.gameObject);
		if (dlgRoot.Camera2DTop != null)
		{
			dlgRoot.Camera2DTop.rect = new Rect(0.0001f, 0f, 1f, 1f);
		}
		return dlgRoot;
	}

	public void Init()
	{
		if (Camera2D == null)
		{
			Transform t = transform.Find("Camera_2D");
			if (t != null) Camera2D = t.GetComponent<Camera>();
		}
		if (Camera2DTop == null)
		{
			Transform t = transform.Find("Camera_2D_Top");
			if (t != null) Camera2DTop = t.GetComponent<Camera>();
		}
		if (Camera3DViewport == null)
		{
			Transform t = transform.Find("Camera_3D_Viewport");
			if (t != null) Camera3DViewport = t.GetComponent<Camera>();
		}
		if (Camera3D == null)
		{
			Transform t = transform.Find("Camera_3D");
			if (t != null) Camera3D = t.GetComponent<Camera>();
		}
		if (Camera3DTop == null)
		{
			Transform t = transform.Find("Camera_3D_Top");
			if (t != null) Camera3DTop = t.GetComponent<Camera>();
		}
		SetUICamera(Camera2D, DlgCamLayer.UI_2D);
		SetUICamera(Camera2DTop, DlgCamLayer.UI_2D_Top);
		SetUICamera(Camera3D, DlgCamLayer.UI_3D);
		SetUICamera(Camera3DTop, DlgCamLayer.UI_3D_Top);
		Reset3DViewCam();
		if (Camera3D != null)
		{
			Camera3D.transform.localPosition = CAMERA_3D_LOCAL_POS;
		}
		if (Camera3DTop != null)
		{
			Camera3DTop.transform.localPosition = CAMERA_3D_LOCAL_POS;
		}
		mUICameras = new Camera[5] { Camera3D, Camera2D, Camera3DViewport, Camera3DTop, Camera2DTop };
		mUIParent = base.gameObject;
		if (mCloseParent == null)
		{
			mCloseParent = UEMonoTools.NewGameObject("CloseParent");
			UEMonoTools.SetChildIdentity(mUIParent, mCloseParent);
			mCloseParent.transform.localPosition = CLOSE_PARENT_POS;
		}
		if (mHideParent == null)
		{
			mHideParent = UEMonoTools.NewGameObject("HideParent");
			UEMonoTools.SetChildIdentity(mUIParent, mHideParent);
			mHideParent.transform.localPosition = HIDE_PARENT_POS;
		}
		InitAnchorWidgets();
	}

	internal void InitAnchorWidgets()
	{
		if (mHorizontalAnchorWidget == null)
		{
			mHorizontalAnchorWidget = InitAnchorWidget(true);
		}
		if (mVerticalAnchorWidget == null)
		{
			mVerticalAnchorWidget = InitAnchorWidget(false);
		}
		mLastScreenWidth = Screen.width;
		mLastScreenHeight = Screen.height;
		isNeedToUpdate = true;
	}

	private void InitAnchorWidget()
	{
		if (mAnchorWidget == null && Camera2D != null)
		{
			GameObject gameObject = NGUITools.AddChild(Camera2D.gameObject);
			gameObject.name = "Widget_AnchorTarget";
			mAnchorWidget = Camera2D.gameObject.AddComponent<UIWidget>();
			mAnchorWidget.pivot = UIWidget.Pivot.Center;
			float pixelSizeAdjustment = UIRoot.list[0].GetPixelSizeAdjustment(Screen.height);
			mAnchorWidget.width = Mathf.RoundToInt((float)UEUITools.GetScreenSafeWidth() * pixelSizeAdjustment);
			mAnchorWidget.height = Mathf.RoundToInt((float)UEUITools.GetScreenSafeHeight() * pixelSizeAdjustment);
			UIAnchor uIAnchor = gameObject.AddComponent<UIAnchor>();
			uIAnchor.uiCamera = Camera2D;
			uIAnchor.Adapt_Type = UIAnchor.AdaptType.Screen;
			uIAnchor.side = UIAnchor.Side.Center;
			uIAnchor.runOnlyOnce = true;
			isNeedToUpdate = true;
		}
	}

	private UIWidget InitAnchorWidget(bool isHorizontal)
	{
		UIWidget uIWidget = null;
		if (Camera2D != null)
		{
			GameObject gameObject = NGUITools.AddChild(Camera2D.gameObject);
			gameObject.name = ((!isHorizontal) ? "Widget_AnchorTarget_V" : "Widget_AnchorTarget_H");
			uIWidget = gameObject.AddComponent<UIWidget>();
			uIWidget.pivot = UIWidget.Pivot.Top;
			SetAnchorWidgetSize(uIWidget, isHorizontal);
			UIAnchor uIAnchor = gameObject.AddComponent<UIAnchor>();
			uIAnchor.uiCamera = Camera2D;
			uIAnchor.Adapt_Type = UIAnchor.AdaptType.Screen;
			uIAnchor.side = UIAnchor.Side.Top;
			uIAnchor.runOnlyOnce = true;
		}
		return uIWidget;
	}

	internal void ResetAnchorWidgetSize()
	{
		if (UIRoot.list == null || UIRoot.list.Count == 0 || Screen.height <= 0)
		{
			return;
		}
		SetAnchorWidgetSize(mHorizontalAnchorWidget, true);
		SetAnchorWidgetSize(mVerticalAnchorWidget, false);
		if (mAnchorWidget != null)
		{
			float pixelSizeAdjustment = UIRoot.list[0].GetPixelSizeAdjustment(Screen.height);
			mAnchorWidget.width = Mathf.RoundToInt((float)UEUITools.GetScreenSafeWidth() * pixelSizeAdjustment);
			mAnchorWidget.height = Mathf.RoundToInt((float)UEUITools.GetScreenSafeHeight() * pixelSizeAdjustment);
		}
	}

	private void SetAnchorWidgetSize(UIWidget anchorWidget, bool isHorizontal)
	{
		if (anchorWidget == null || UIRoot.list == null || UIRoot.list.Count == 0 || Screen.height <= 0)
		{
			return;
		}
		float pixelSizeAdjustment = UIRoot.list[0].GetPixelSizeAdjustment(Screen.height);
		if (isHorizontal)
		{
			anchorWidget.width = Mathf.RoundToInt((float)UEUITools.GetScreenSafeWidth() * pixelSizeAdjustment);
			anchorWidget.height = Mathf.RoundToInt((float)Screen.height * pixelSizeAdjustment);
		}
		else
		{
			anchorWidget.width = Mathf.RoundToInt((float)Screen.width * pixelSizeAdjustment);
			anchorWidget.height = Mathf.RoundToInt((float)UEUITools.GetScreenSafeHeight() * pixelSizeAdjustment);
		}
	}

	private void UpdateAnchorWidgetSize()
	{
		if (isNeedToUpdate)
		{
			UIDataMan uIDataMan = UEGlobal.GetUIDataMan();
			if (uIDataMan != null && uIDataMan.IsGlobalDataLoaded)
			{
				ResetAnchorWidgetSize();
				isNeedToUpdate = false;
			}
		}
	}

	private void Update()
	{
		if (Screen.width > 0 && Screen.height > 0 && (Screen.width != mLastScreenWidth || Screen.height != mLastScreenHeight))
		{
			HandleScreenResize(false);
		}
	}

	public static void TryHandleScreenResize(bool force = false)
	{
		if (msInstance != null)
		{
			msInstance.HandleScreenResize(force);
		}
	}

	public void HandleScreenResize(bool force = false)
	{
		if (Screen.width <= 0 || Screen.height <= 0)
		{
			return;
		}
		if (!force && mLastScreenWidth == Screen.width && mLastScreenHeight == Screen.height)
		{
			return;
		}
		mLastScreenWidth = Screen.width;
		mLastScreenHeight = Screen.height;

		for (int i = 0; i < UIRoot.list.Count; i++)
		{
			if (UIRoot.list[i] != null)
			{
				UIRoot.list[i].UpdateScale(false);
			}
		}

		UEUITools.ResetScreenSafeWidthHeight();
		UEUITools.ResetScreenOriWidthHeight();
		UEMainFrame mf = UEMainFrame.Get();
		if (mf != null)
		{
			mf.CalcScreenScale();
		}

		ResetAnchorWidgetSize();
		UIDataMan uIDataMan = UEGlobal.GetUIDataMan();
		if (uIDataMan != null && uIDataMan.IsGlobalDataLoaded)
		{
			isNeedToUpdate = false;
		}

		UIAnchor hAnchor = mHorizontalAnchorWidget != null ? mHorizontalAnchorWidget.GetComponent<UIAnchor>() : null;
		UIAnchor vAnchor = mVerticalAnchorWidget != null ? mVerticalAnchorWidget.GetComponent<UIAnchor>() : null;
		UIAnchor mAnchor = mAnchorWidget != null ? mAnchorWidget.GetComponent<UIAnchor>() : null;
		if (hAnchor != null) hAnchor.ForceUpdate();
		if (vAnchor != null) vAnchor.ForceUpdate();
		if (mAnchor != null) mAnchor.ForceUpdate();

		UIAnchor[] anchors = Object.FindObjectsByType<UIAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		for (int i = 0; i < anchors.Length; i++)
		{
			UIAnchor a = anchors[i];
			if (a != null && a != hAnchor && a != vAnchor && a != mAnchor)
			{
				a.ForceUpdate();
			}
		}

		UIStretch[] stretches = Object.FindObjectsByType<UIStretch>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		for (int i = 0; i < stretches.Length; i++)
		{
			if (stretches[i] != null)
			{
				stretches[i].ForceUpdate();
			}
		}

		UIRoot.Broadcast("UpdateAnchors");
	}

	public Camera GetCameraByLayer(DlgCamLayer layer)
	{
		int num = (int)(layer - 1);
		if (mUICameras != null && num >= 0 && num < mUICameras.Length)
		{
			return mUICameras[num];
		}
		return null;
	}

	public void Reset3DViewCam()
	{
		if (Camera3DViewport != null)
		{
			Camera3DViewport.transform.localPosition = CAMERA_3D_VIEWPORT_LOCAL_POS;
			Camera3DViewport.transform.localRotation = Quaternion.identity;
			Camera3DViewport.orthographic = false;
			Camera3DViewport.fieldOfView = 60f;
			SetUICamera(Camera3DViewport, DlgCamLayer.UI_3D_Viewport);
		}
	}

	public void SetTestCamera()
	{
		if (Camera2D != null)
		{
			Camera2D.clearFlags = CameraClearFlags.Color;
			Camera2D.backgroundColor = new Color32(53, 107, 9, byte.MaxValue);
			UEMonoTools.GetOrAddComponent<ShowScreenInEditor>(Camera2D.gameObject);
		}
		if (Camera3D != null)
		{
			Camera3D.clearFlags = CameraClearFlags.Color;
			Camera3D.backgroundColor = new Color32(35, 97, 118, byte.MaxValue);
			UEMonoTools.GetOrAddComponent<ShowScreenInEditor>(Camera3D.gameObject);
		}
		EnableCamera(DlgCamLayer.UI_2D, false);
		EnableCamera(DlgCamLayer.UI_3D_Viewport, false);
		EnableCamera(DlgCamLayer.UI_2D_Top, false);
		EnableCamera(DlgCamLayer.UI_3D_Top, false);
	}

	private void SetUICamera(Camera camera, DlgCamLayer depth)
	{
		if (!(camera == null))
		{
			camera.clearFlags = CameraClearFlags.Depth;
			camera.cullingMask = GetLayerMaskByCamLayer(depth);
			camera.depth = (float)depth;
			UICamera component = camera.GetComponent<UICamera>();
			if (component != null)
			{
				component.eventType = UICamera.EventType.UI_3D;
				component.eventReceiverMask = 1 << GetLayerByCamLayer(depth);
			}
		}
	}

	public Camera[] GetUICameras()
	{
		if (mUICameras == null)
		{
			Init();
		}
		return mUICameras ?? new Camera[0];
	}

	public LayerMask GetUILayerMask()
	{
		return 2031616;
	}

	public static GameObject CreateDlgPanel(GameObject uiPrefab)
	{
		if (uiPrefab == null)
		{
			return null;
		}
		GameObject gameObject = UEMonoTools.Instantiate(uiPrefab) as GameObject;
		gameObject.transform.parent = Instance.mUIParent.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	private void SetUIDepth(DlgPanel dlgPanel, UIDepthType depthType)
	{
		if (dlgPanel == null)
		{
			return;
		}
		UIPanel panel = dlgPanel.Panel;
		if (panel == null)
		{
			UELogMan.LogError("parentPanel == null, " + dlgPanel.name);
			return;
		}
		List<UIPanel> uIPanels = dlgPanel.GetUIPanels();
		if (uIPanels != null)
		{
			for (int i = 0; i < uIPanels.Count; i++)
			{
				if (uIPanels[i] != null && uIPanels[i] != panel)
				{
					uIPanels[i].depth -= panel.depth;
					if (uIPanels[i].depth <= 0)
					{
						uIPanels[i].depth = panel.depth + 1;
					}
				}
			}
		}
		int maxDepth;
		int minDepth;
		GetEdgeDepth(dlgPanel, depthType, out maxDepth, out minDepth);
		int num = 0;
		UIDepthType nextDepthType = GetNextDepthType(depthType);
		num = ((nextDepthType == depthType) ? (maxDepth + 1) : ((maxDepth + 1 >= (int)nextDepthType) ? maxDepth : (maxDepth + 1)));
		panel.depth = num;
		if (uIPanels == null || uIPanels.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < uIPanels.Count; j++)
		{
			if (uIPanels[j] != null && uIPanels[j] != panel)
			{
				uIPanels[j].depth += panel.depth;
			}
		}
	}

	private void GetEdgeDepth(DlgPanel butPanel, UIDepthType curDepth, out int maxDepth, out int minDepth)
	{
		maxDepth = (int)curDepth;
		minDepth = (int)curDepth;
		List<DlgPanel> allShownPanels = UIManager.Instance.GetAllShownPanels();
		if (allShownPanels == null || allShownPanels.Count <= 0)
		{
			return;
		}
		DlgPanel dlgPanel = null;
		for (int i = 0; i < allShownPanels.Count; i++)
		{
			dlgPanel = allShownPanels[i];
			if (dlgPanel == null || dlgPanel.PanelDepth != curDepth || dlgPanel == butPanel)
			{
				continue;
			}
			List<UIPanel> uIPanels = dlgPanel.GetUIPanels();
			if (uIPanels != null)
			{
				for (int j = 0; j < uIPanels.Count; j++)
				{
					UIPanel uIPanel = uIPanels[j];
					if (uIPanel != null && IsInCurrentDepth(uIPanel.depth, curDepth))
					{
						if (uIPanel.depth > maxDepth)
						{
							maxDepth = uIPanel.depth;
						}
						if (uIPanel.depth < minDepth)
						{
							minDepth = uIPanel.depth;
						}
					}
				}
			}
			else
			{
				UELogMan.LogError("GetEdgeDepth Error, allPanels == null");
			}
		}
	}

	private bool IsInCurrentDepth(int panelDepth, UIDepthType curDepthType)
	{
		UIDepthType nextDepthType = GetNextDepthType(curDepthType);
		if (nextDepthType != curDepthType)
		{
			return panelDepth >= (int)curDepthType && panelDepth < (int)nextDepthType;
		}
		return panelDepth >= (int)curDepthType;
	}

	private UIDepthType GetNextDepthType(UIDepthType curDepth)
	{
		switch (curDepth)
		{
		case UIDepthType.BottomLast:
			return UIDepthType.Bottom3;
		case UIDepthType.Bottom3:
			return UIDepthType.Bottom2;
		case UIDepthType.Bottom2:
			return UIDepthType.Bottom1;
		case UIDepthType.Bottom1:
			return UIDepthType.Bottom;
		case UIDepthType.Bottom:
			return UIDepthType.Default;
		case UIDepthType.Default:
			return UIDepthType.Top;
		case UIDepthType.Top:
			return UIDepthType.Top1;
		case UIDepthType.Top1:
			return UIDepthType.Top2;
		case UIDepthType.Top2:
			return UIDepthType.Top3;
		case UIDepthType.Top3:
			return UIDepthType.Toppest;
		case UIDepthType.Toppest:
			return UIDepthType.Toppest;
		default:
			return UIDepthType.Toppest;
		}
	}

	public static void SetViewByCamera(GameObject ui, DlgCamLayer cameraDepth)
	{
		if (!IsLayerInCamLayer(ui.layer, cameraDepth))
		{
			NGUITools.SetLayer(ui.gameObject, GetLayerByCamLayer(cameraDepth));
		}
		Instance.EnableCamera(cameraDepth, true);
	}

	public static int GetLayerByCamLayer(DlgCamLayer cameraDepth)
	{
		int result = -1;
		switch (cameraDepth)
		{
		case DlgCamLayer.UI_2D:
			result = 16;
			break;
		case DlgCamLayer.UI_3D:
			result = 17;
			break;
		case DlgCamLayer.UI_3D_Viewport:
			result = 18;
			break;
		case DlgCamLayer.UI_2D_Top:
			result = 19;
			break;
		case DlgCamLayer.UI_3D_Top:
			result = 20;
			break;
		}
		return result;
	}

	public static int GetLayerMaskByCamLayer(DlgCamLayer cameraDepth)
	{
		int result = -1;
		switch (cameraDepth)
		{
		case DlgCamLayer.UI_2D:
			result = 65536;
			break;
		case DlgCamLayer.UI_3D:
			result = 131072;
			break;
		case DlgCamLayer.UI_3D_Viewport:
			result = 270849;
			break;
		case DlgCamLayer.UI_2D_Top:
			result = 524288;
			break;
		case DlgCamLayer.UI_3D_Top:
			result = 1048576;
			break;
		}
		return result;
	}

	public static bool IsLayerInCamLayer(int objLayer, DlgCamLayer cameraDepth)
	{
		return (objLayer & GetLayerMaskByCamLayer(cameraDepth)) > 0;
	}

	public void ChangeLayerOnShowDlg(DlgPanel panel)
	{
		SetUIDepth(panel, panel.PanelDepth);
		if (panel.PanelDepth == UIDepthType.Bottom)
		{
			return;
		}
		bool flag = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_3D_Viewport, panel);
		bool flag2 = panel.ContainsLayer(DlgCamLayer.UI_3D);
		bool flag3 = panel.ContainsLayer(DlgCamLayer.UI_3D_Viewport);
		if (flag2 || flag3)
		{
			if (flag3)
			{
				if (flag)
				{
					UELogMan.LogError("Show multi 3DViewportDlg at the same time is not allowed !");
				}
				else
				{
					List<DlgPanel> higherShowPanelsByDepth = UIManager.Instance.GetHigherShowPanelsByDepth(UIDepthType.Top);
					if (higherShowPanelsByDepth != null && higherShowPanelsByDepth.Count > 0)
					{
						for (int i = 0; i < higherShowPanelsByDepth.Count; i++)
						{
							if (higherShowPanelsByDepth[i] != null)
							{
								higherShowPanelsByDepth[i].SetTopLayer();
							}
						}
					}
					List<DlgPanel> normalTopDlgs = GetNormalTopDlgs();
					if (normalTopDlgs != null && normalTopDlgs.Count > 0)
					{
						UELogMan.LogError("UI layer warning : too complicated situation, please add some reject config in UIRejectConf.xml to solve any layer error!");
						for (int j = 0; j < normalTopDlgs.Count; j++)
						{
							if (normalTopDlgs[j] != null)
							{
								normalTopDlgs[j].SetTopLayer(false);
							}
						}
					}
				}
			}
		}
		else
		{
			if (flag)
			{
				panel.SetLayer(DlgCamLayer.UI_2D_Top);
			}
			if (panel.PanelDepth > UIDepthType.Default)
			{
				if (ExistAnyTop())
				{
					panel.SetTopLayer();
				}
			}
			else if (ExistNormalTop())
			{
				panel.SetTopLayer();
			}
		}
		SetShowCamera(null, panel);
	}

	private bool ExistNormalTop()
	{
		return ExistTopPanel(UIManager.Instance.GetShowPanelsByDepth(UIDepthType.Default));
	}

	private List<DlgPanel> GetNormalTopDlgs()
	{
		List<DlgPanel> list = new List<DlgPanel>();
		List<DlgPanel> showPanelsByDepth = UIManager.Instance.GetShowPanelsByDepth(UIDepthType.Default);
		if (showPanelsByDepth != null && showPanelsByDepth.Count > 0)
		{
			for (int i = 0; i < showPanelsByDepth.Count; i++)
			{
				if (showPanelsByDepth[i] != null && (showPanelsByDepth[i].GetLayer() == DlgCamLayer.UI_2D_Top || showPanelsByDepth[i].GetLayer() == DlgCamLayer.UI_3D_Top))
				{
					list.Add(showPanelsByDepth[i]);
				}
			}
		}
		return list;
	}

	private bool ExistTopPanel(List<DlgPanel> panels)
	{
		if (panels != null && panels.Count > 0)
		{
			for (int i = 0; i < panels.Count; i++)
			{
				if (panels[i] != null && (panels[i].GetLayer() == DlgCamLayer.UI_2D_Top || panels[i].GetLayer() == DlgCamLayer.UI_3D_Top))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool ExistAnyTop()
	{
		return ExistTopPanel(UIManager.Instance.GetAllShownPanels());
	}

	public void ChangeLayerOnHideDlg(DlgPanel panel)
	{
		SetShowCamera(panel, null);
	}

	public void SetShowCamera(DlgPanel butPanel, DlgPanel includePanel)
	{
		bool flag = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_2D, butPanel);
		bool flag2 = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_3D, butPanel);
		bool flag3 = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_3D_Viewport, butPanel);
		bool flag4 = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_2D_Top, butPanel);
		bool flag5 = UIManager.Instance.ContainsLayerBut(DlgCamLayer.UI_3D_Top, butPanel);
		if (includePanel != null)
		{
			flag |= includePanel.ContainsLayer(DlgCamLayer.UI_2D);
			flag2 |= includePanel.ContainsLayer(DlgCamLayer.UI_3D);
			flag3 |= includePanel.ContainsLayer(DlgCamLayer.UI_3D_Viewport);
			flag4 |= includePanel.ContainsLayer(DlgCamLayer.UI_2D_Top);
			flag5 |= includePanel.ContainsLayer(DlgCamLayer.UI_3D_Top);
		}
		EnableCamera(DlgCamLayer.UI_3D, flag2);
		EnableCamera(DlgCamLayer.UI_3D_Viewport, flag3);
		EnableCamera(DlgCamLayer.UI_2D_Top, flag4);
		EnableCamera(DlgCamLayer.UI_3D_Top, flag5);
	}

	private void EnableCamera(DlgCamLayer layer, bool isEanble)
	{
		Camera cameraByLayer = GetCameraByLayer(layer);
		if (cameraByLayer != null)
		{
			cameraByLayer.gameObject.SetActive(isEanble);
		}
	}

	public void Set3DCameraViewPort(Transform topLeft, Transform bottomRight)
	{
		UIViewport orAddComponent = UEMonoTools.GetOrAddComponent<UIViewport>(Camera3DViewport.gameObject);
		if (orAddComponent != null)
		{
			orAddComponent.sourceCamera = Camera2D;
			orAddComponent.topLeft = topLeft;
			orAddComponent.bottomRight = bottomRight;
		}
	}

	public void SetDlgDestory(DlgPanel dlgPanel, bool isDestory)
	{
		if (!(dlgPanel != null) || !(mCloseParent != null))
		{
			return;
		}
		if (isDestory)
		{
			dlgPanel.transform.parent = mCloseParent.transform;
			dlgPanel.transform.localPosition = Vector3.zero;
			if (dlgPanel.IsDisableIfDontClose)
			{
				dlgPanel.gameObject.SetActive(false);
			}
		}
		else
		{
			dlgPanel.transform.parent = mUIParent.transform;
			dlgPanel.transform.localPosition = Vector3.zero;
			if (dlgPanel.IsDisableIfDontClose)
			{
				dlgPanel.gameObject.SetActive(true);
			}
		}
		dlgPanel.SetRefresh(!isDestory);
	}

	public void SetDlgHide(DlgPanel dlgPanel, bool isHide)
	{
		if (dlgPanel != null && mHideParent != null)
		{
			if (isHide)
			{
				dlgPanel.transform.parent = mHideParent.transform;
				dlgPanel.transform.localPosition = Vector3.zero;
			}
			else
			{
				dlgPanel.transform.parent = mUIParent.transform;
				dlgPanel.transform.localPosition = Vector3.zero;
			}
			dlgPanel.SetRefresh(!isHide);
		}
	}

	public void SetUIAnchorTarget(UIAnchor uiAnchor)
	{
		UpdateAnchorWidgetSize();
		if (uiAnchor != null && mHorizontalAnchorWidget != null && mVerticalAnchorWidget != null)
		{
			if (uiAnchor.side == UIAnchor.Side.Bottom)
			{
				uiAnchor.container = mVerticalAnchorWidget.gameObject;
			}
			else
			{
				uiAnchor.container = mHorizontalAnchorWidget.gameObject;
			}
		}
	}
}
