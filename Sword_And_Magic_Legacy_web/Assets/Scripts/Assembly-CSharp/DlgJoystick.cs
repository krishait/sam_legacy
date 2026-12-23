using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class DlgJoystick : DlgPanel
{
	public delegate void JoystickMoveStartHandler(DlgJoystickParam move);

	public delegate void JoystickMoveHandler(DlgJoystickParam move);

	public delegate void JoystickMoveEndHandler(DlgJoystickParam move);

	public delegate void JoystickTapHandler(DlgJoystickParam move);

	public delegate void JoystickDoubleTapHandler(DlgJoystickParam move);

	private enum MessageName
	{
		On_JoystickMoveStart = 0,
		On_JoystickMove = 1,
		On_JoystickMoveEnd = 2,
		On_JoystickTap = 3,
		On_JoystickDoubleTap = 4
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveStartHandler On_JoystickMoveStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveHandler On_JoystickMove__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveEndHandler On_JoystickMoveEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickTapHandler On_JoystickTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickDoubleTapHandler On_JoystickDoubleTap__BackingField;

	private bool mIsDynamicJoystick = true;

	public bool _hideBackgroundOnTouchEnd = true;

	public float _hideAlpha;

	public float _showAlpha = 0.2f;

	public float _hideTime = 1f;

	public UISprite _bg;

	public Transform _center;

	public Transform _button;

	public Transform _border;

	public Transform _beginMove;

	public Transform _dynamicTouchArea;

	public Transform _maxEdge;

	public Transform TouchMoveMaxPoint;

	public Transform TouchMoveMinPoint;

	private float mR;

	private float mSqrR;

	private float mSqrBeginMoveDist;

	private Vector3 mJoystickInitPos;

	private Vector3 mDynamicStartMaxPos;

	private Vector3 mMinPointScreen;

	private Vector3 mMaxPointScreen;

	private Vector3 mMinPoint;

	private Vector3 mMaxPoint;

	private int mJoystickFingerIndex = -1;

	private bool mHasJoystickFinger;

	private Vector2 mJoystickRealDir;

	private bool mIsStrated;

	private bool mIsEnable;

	public bool showDebugLine;

	public int JoystickFingerIndex
	{
		get
		{
			return mJoystickFingerIndex;
		}
		set
		{
			mJoystickFingerIndex = value;
		}
	}

	public static event JoystickMoveStartHandler On_JoystickMoveStart
	{
		add
		{
			JoystickMoveStartHandler joystickMoveStartHandler = On_JoystickMoveStart__BackingField;
			JoystickMoveStartHandler joystickMoveStartHandler2;
			do
			{
				joystickMoveStartHandler2 = joystickMoveStartHandler;
				joystickMoveStartHandler = Interlocked.CompareExchange(ref On_JoystickMoveStart__BackingField, (JoystickMoveStartHandler)Delegate.Combine(joystickMoveStartHandler2, value), joystickMoveStartHandler);
			}
			while ((object)joystickMoveStartHandler != joystickMoveStartHandler2);
		}
		remove
		{
			JoystickMoveStartHandler joystickMoveStartHandler = On_JoystickMoveStart__BackingField;
			JoystickMoveStartHandler joystickMoveStartHandler2;
			do
			{
				joystickMoveStartHandler2 = joystickMoveStartHandler;
				joystickMoveStartHandler = Interlocked.CompareExchange(ref On_JoystickMoveStart__BackingField, (JoystickMoveStartHandler)Delegate.Remove(joystickMoveStartHandler2, value), joystickMoveStartHandler);
			}
			while ((object)joystickMoveStartHandler != joystickMoveStartHandler2);
		}
	}

	public static event JoystickMoveHandler On_JoystickMove
	{
		add
		{
			JoystickMoveHandler joystickMoveHandler = On_JoystickMove__BackingField;
			JoystickMoveHandler joystickMoveHandler2;
			do
			{
				joystickMoveHandler2 = joystickMoveHandler;
				joystickMoveHandler = Interlocked.CompareExchange(ref On_JoystickMove__BackingField, (JoystickMoveHandler)Delegate.Combine(joystickMoveHandler2, value), joystickMoveHandler);
			}
			while ((object)joystickMoveHandler != joystickMoveHandler2);
		}
		remove
		{
			JoystickMoveHandler joystickMoveHandler = On_JoystickMove__BackingField;
			JoystickMoveHandler joystickMoveHandler2;
			do
			{
				joystickMoveHandler2 = joystickMoveHandler;
				joystickMoveHandler = Interlocked.CompareExchange(ref On_JoystickMove__BackingField, (JoystickMoveHandler)Delegate.Remove(joystickMoveHandler2, value), joystickMoveHandler);
			}
			while ((object)joystickMoveHandler != joystickMoveHandler2);
		}
	}

	public static event JoystickMoveEndHandler On_JoystickMoveEnd
	{
		add
		{
			JoystickMoveEndHandler joystickMoveEndHandler = On_JoystickMoveEnd__BackingField;
			JoystickMoveEndHandler joystickMoveEndHandler2;
			do
			{
				joystickMoveEndHandler2 = joystickMoveEndHandler;
				joystickMoveEndHandler = Interlocked.CompareExchange(ref On_JoystickMoveEnd__BackingField, (JoystickMoveEndHandler)Delegate.Combine(joystickMoveEndHandler2, value), joystickMoveEndHandler);
			}
			while ((object)joystickMoveEndHandler != joystickMoveEndHandler2);
		}
		remove
		{
			JoystickMoveEndHandler joystickMoveEndHandler = On_JoystickMoveEnd__BackingField;
			JoystickMoveEndHandler joystickMoveEndHandler2;
			do
			{
				joystickMoveEndHandler2 = joystickMoveEndHandler;
				joystickMoveEndHandler = Interlocked.CompareExchange(ref On_JoystickMoveEnd__BackingField, (JoystickMoveEndHandler)Delegate.Remove(joystickMoveEndHandler2, value), joystickMoveEndHandler);
			}
			while ((object)joystickMoveEndHandler != joystickMoveEndHandler2);
		}
	}

	public static event JoystickTapHandler On_JoystickTap
	{
		add
		{
			JoystickTapHandler joystickTapHandler = On_JoystickTap__BackingField;
			JoystickTapHandler joystickTapHandler2;
			do
			{
				joystickTapHandler2 = joystickTapHandler;
				joystickTapHandler = Interlocked.CompareExchange(ref On_JoystickTap__BackingField, (JoystickTapHandler)Delegate.Combine(joystickTapHandler2, value), joystickTapHandler);
			}
			while ((object)joystickTapHandler != joystickTapHandler2);
		}
		remove
		{
			JoystickTapHandler joystickTapHandler = On_JoystickTap__BackingField;
			JoystickTapHandler joystickTapHandler2;
			do
			{
				joystickTapHandler2 = joystickTapHandler;
				joystickTapHandler = Interlocked.CompareExchange(ref On_JoystickTap__BackingField, (JoystickTapHandler)Delegate.Remove(joystickTapHandler2, value), joystickTapHandler);
			}
			while ((object)joystickTapHandler != joystickTapHandler2);
		}
	}

	public static event JoystickDoubleTapHandler On_JoystickDoubleTap
	{
		add
		{
			JoystickDoubleTapHandler joystickDoubleTapHandler = On_JoystickDoubleTap__BackingField;
			JoystickDoubleTapHandler joystickDoubleTapHandler2;
			do
			{
				joystickDoubleTapHandler2 = joystickDoubleTapHandler;
				joystickDoubleTapHandler = Interlocked.CompareExchange(ref On_JoystickDoubleTap__BackingField, (JoystickDoubleTapHandler)Delegate.Combine(joystickDoubleTapHandler2, value), joystickDoubleTapHandler);
			}
			while ((object)joystickDoubleTapHandler != joystickDoubleTapHandler2);
		}
		remove
		{
			JoystickDoubleTapHandler joystickDoubleTapHandler = On_JoystickDoubleTap__BackingField;
			JoystickDoubleTapHandler joystickDoubleTapHandler2;
			do
			{
				joystickDoubleTapHandler2 = joystickDoubleTapHandler;
				joystickDoubleTapHandler = Interlocked.CompareExchange(ref On_JoystickDoubleTap__BackingField, (JoystickDoubleTapHandler)Delegate.Remove(joystickDoubleTapHandler2, value), joystickDoubleTapHandler);
			}
			while ((object)joystickDoubleTapHandler != joystickDoubleTapHandler2);
		}
	}

	public void SetEnable(bool isEnable)
	{
		mIsEnable = isEnable;
	}

	public override bool IsEnable()
	{
		return mIsEnable && IsShow();
	}

	protected override void Start()
	{
		base.Start();
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			SetDynamicJoystic(config.GameSet.joyStickFollow);
		}
		mIsStrated = true;
		mIsEnable = true;
		CacheValue();
		RefreshTouchVisibility();
	}

	private void CacheValue()
	{
		if (_center != null && _button != null && _maxEdge != null && _border != null && _beginMove != null && TouchMoveMaxPoint != null && TouchMoveMinPoint != null)
		{
			mMinPointScreen = GetWorldPos(Vector2.zero);
			mMaxPointScreen = GetWorldPos(new Vector2(Screen.width, Screen.height));
			float num = Vector3.Distance(_center.position, _maxEdge.position);
			mMinPoint = mMinPointScreen + new Vector3(num, num, 0f);
			mMaxPoint = mMaxPointScreen - new Vector3(num, num, 0f);
			if (TouchMoveMinPoint.position.x > mMinPoint.x)
			{
				mMinPoint.x = TouchMoveMinPoint.position.x;
			}
			if (TouchMoveMinPoint.position.y > mMinPoint.y)
			{
				mMinPoint.y = TouchMoveMinPoint.position.y;
			}
			if (TouchMoveMaxPoint.position.x < mMaxPoint.x)
			{
				mMaxPoint.x = TouchMoveMaxPoint.position.x;
			}
			if (TouchMoveMaxPoint.position.y < mMaxPoint.y)
			{
				mMaxPoint.y = TouchMoveMaxPoint.position.y;
			}
			mR = Vector3.Distance(_center.position, _border.position);
			mSqrR = mR * mR;
			mSqrBeginMoveDist = GetSqrDistance(_center.position, _beginMove.position);
			mJoystickInitPos = _center.position;
			mDynamicStartMaxPos = _dynamicTouchArea.transform.position;
			if (_hideBackgroundOnTouchEnd)
			{
				ShowBackground(false);
			}
		}
	}

	public void SetDynamicJoystic(bool isDynamic)
	{
		mIsDynamicJoystick = isDynamic;
	}

	public bool IsDynamicJoystic()
	{
		return mIsDynamicJoystick;
	}

	public void UpdateJoystickAxis(Vector2 touchOrMousePos)
	{
		if (_center != null && _button != null)
		{
			Vector3 worldPos = GetWorldPos(touchOrMousePos);
			Vector3 vector = worldPos - _center.position;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude > mSqrR && mIsDynamicJoystick)
			{
				Vector3 vector2 = worldPos - _button.position;
				SetCenterPos(_center.position + vector2);
				vector = worldPos - _center.position;
			}
			mJoystickRealDir = vector.normalized * Mathf.Min(vector.magnitude, mR);
			UpdateJoystickUI();
		}
	}

	public Vector3 RestrictCenterInScreen(Vector3 pos)
	{
		Vector3 result = pos;
		result.x = Mathf.Max(result.x, mMinPoint.x);
		result.x = Mathf.Min(result.x, mMaxPoint.x);
		result.y = Mathf.Max(result.y, mMinPoint.y);
		result.y = Mathf.Min(result.y, mMaxPoint.y);
		return result;
	}

	private void SetCenterPos(Vector3 pos)
	{
		if (_center != null)
		{
			_center.position = RestrictCenterInScreen(pos);
		}
	}

	public bool CanMove(Vector2 touchOrMousePos, bool useInitPos = false)
	{
		if (_center == null)
		{
			return false;
		}
		Vector3 worldPos = GetWorldPos(touchOrMousePos);
		float sqrMagnitude = (worldPos - ((!useInitPos) ? _center.position : mJoystickInitPos)).sqrMagnitude;
		if (sqrMagnitude < mSqrBeginMoveDist)
		{
			return false;
		}
		return true;
	}

	public void ResetJoystick()
	{
		if (mIsStrated)
		{
			mJoystickRealDir = Vector2.zero;
			SetCenterPos(mJoystickInitPos);
			UpdateJoystickUI();
			mHasJoystickFinger = false;
			mJoystickFingerIndex = -1;
			EasyTouchInput.ClearJoystickFinger();
			CreateEvent(MessageName.On_JoystickMoveEnd);
		}
	}

	private void UpdateJoystickUI()
	{
		if (_button != null && _center != null)
		{
			_button.position = _center.position + (Vector3)mJoystickRealDir;
		}
	}

	protected override void Update()
	{
		base.Update();
		if (mHasJoystickFinger && Input.touchCount == 0)
		{
			ResetJoystick();
		}
	}

	protected override void OnEnable()
	{
		EasyTouch.On_JoystickTouchStart += On_TouchStart;
		EasyTouch.On_JoystickTouchUp += On_TouchUp;
		EasyTouch.On_JoystickTouchDown += On_TouchDown;
		EasyTouch.On_JoystickSimpleTap += On_SimpleTap;
		EasyTouch.On_JoystickDoubleTap += On_DoubleTap;
		PCInputConfig.OnConfigChanged -= RefreshTouchVisibility;
		PCInputConfig.OnConfigChanged += RefreshTouchVisibility;
		RefreshTouchVisibility();
	}

	protected override void OnDisable()
	{
		EasyTouch.On_JoystickTouchStart -= On_TouchStart;
		EasyTouch.On_JoystickTouchUp -= On_TouchUp;
		EasyTouch.On_JoystickTouchDown -= On_TouchDown;
		EasyTouch.On_JoystickSimpleTap -= On_SimpleTap;
		EasyTouch.On_JoystickDoubleTap -= On_DoubleTap;
		PCInputConfig.OnConfigChanged -= RefreshTouchVisibility;
		ResetJoystick();
	}

	private void RefreshTouchVisibility()
	{
		bool isPC = UEPlatform.Platform.CurPlatform == UEPlatform.PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		bool hide = isPC && PCInputConfig.Instance.HideTouchControls;

		UIPanel panel = GetComponent<UIPanel>();
		if (panel != null)
		{
			panel.alpha = hide ? 0f : 1f;
		}

		if (_center != null) _center.gameObject.SetActive(!hide);
		if (_bg != null) _bg.gameObject.SetActive(!hide);
		if (_button != null) _button.gameObject.SetActive(!hide);

		Transform offset = transform.Find("Offset");
		if (offset != null)
		{
			offset.gameObject.SetActive(!hide);
		}

		// Keep marker transforms inactive so their sprites don't render duplicate joysticks
		if (_border != null) _border.gameObject.SetActive(false);
		if (_beginMove != null) _beginMove.gameObject.SetActive(false);
		if (_maxEdge != null) _maxEdge.gameObject.SetActive(false);
		if (TouchMoveMaxPoint != null) TouchMoveMaxPoint.gameObject.SetActive(false);
		if (TouchMoveMinPoint != null) TouchMoveMinPoint.gameObject.SetActive(false);
	}

	private void On_TouchStart(Gesture gesture)
	{
		bool isPC = UEPlatform.Platform.CurPlatform == UEPlatform.PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		if (isPC && PCInputConfig.Instance.HideTouchControls)
		{
			return;
		}
		if (!IsEnable() || mHasJoystickFinger)
		{
			return;
		}
		if (mIsDynamicJoystick)
		{
			if (IsTouchOnDynamicJoystickArea(gesture.position))
			{
				mHasJoystickFinger = true;
				mJoystickFingerIndex = gesture.fingerIndex;
				EasyTouchInput.SetJoystickFinger(mJoystickFingerIndex);
				if (CanMove(gesture.position))
				{
					CreateEvent(MessageName.On_JoystickMoveStart);
				}
				SetCenterPos(GetWorldPos(gesture.position));
				UpdateJoystickAxis(gesture.position);
				if (_hideBackgroundOnTouchEnd)
				{
					ShowBackground(true);
				}
			}
		}
		else if (IsTouchOnJoystickArea(gesture.position))
		{
			mHasJoystickFinger = true;
			mJoystickFingerIndex = gesture.fingerIndex;
			EasyTouchInput.SetJoystickFinger(mJoystickFingerIndex);
			if (CanMove(gesture.position))
			{
				CreateEvent(MessageName.On_JoystickMoveStart);
			}
			UpdateJoystickAxis(gesture.position);
			if (_hideBackgroundOnTouchEnd)
			{
				ShowBackground(true);
			}
		}
	}

	private void On_SimpleTap(Gesture gesture)
	{
		if (IsEnable() && mHasJoystickFinger && gesture.fingerIndex == mJoystickFingerIndex)
		{
			if (!CanMove(gesture.position, true))
			{
				CreateEvent(MessageName.On_JoystickTap);
			}
			UpdateJoystickAxis(gesture.position);
		}
	}

	private void On_DoubleTap(Gesture gesture)
	{
		if (IsEnable())
		{
		}
	}

	private void On_TouchDown(Gesture gesture)
	{
		if (IsEnable() && mHasJoystickFinger && gesture.fingerIndex == mJoystickFingerIndex)
		{
			EasyTouchInput.SetJoystickFinger(mJoystickFingerIndex);
			UpdateJoystickAxis(gesture.position);
			if (CanMove(gesture.position))
			{
				CreateEvent(MessageName.On_JoystickMove);
			}
		}
	}

	private void On_TouchUp(Gesture gesture)
	{
		if (mHasJoystickFinger && gesture.fingerIndex == mJoystickFingerIndex)
		{
			ResetJoystick();
		}
	}

	private void CreateEvent(MessageName message)
	{
		DlgJoystickParam dlgJoystickParam = new DlgJoystickParam();
		dlgJoystickParam.joystickName = base.gameObject.name;
		dlgJoystickParam.joystickAxis = mJoystickRealDir;
		dlgJoystickParam.joystick = this;
		switch (message)
		{
		case MessageName.On_JoystickMoveStart:
			if (On_JoystickMoveStart__BackingField != null)
			{
				On_JoystickMoveStart__BackingField(dlgJoystickParam);
			}
			break;
		case MessageName.On_JoystickMove:
			if (On_JoystickMove__BackingField != null)
			{
				On_JoystickMove__BackingField(dlgJoystickParam);
			}
			break;
		case MessageName.On_JoystickMoveEnd:
			if (On_JoystickMoveEnd__BackingField != null)
			{
				On_JoystickMoveEnd__BackingField(dlgJoystickParam);
				if (_hideBackgroundOnTouchEnd)
				{
					ShowBackground(false, false);
				}
			}
			break;
		case MessageName.On_JoystickTap:
			if (On_JoystickTap__BackingField != null)
			{
				On_JoystickTap__BackingField(dlgJoystickParam);
			}
			break;
		case MessageName.On_JoystickDoubleTap:
			if (On_JoystickDoubleTap__BackingField != null)
			{
				On_JoystickDoubleTap__BackingField(dlgJoystickParam);
			}
			break;
		}
	}

	private Vector3 GetWorldPos(Vector2 touchOrMousePos)
	{
		if (DlgRoot.Instance.Camera2D == null)
		{
			return Vector3.zero;
		}
		return DlgRoot.Instance.Camera2D.ScreenToWorldPoint(touchOrMousePos);
	}

	private bool IsTouchOnJoystickArea(Vector2 touchOrMousePos)
	{
		if (_center == null)
		{
			return false;
		}
		Vector3 worldPos = GetWorldPos(touchOrMousePos);
		return GetSqrDistance(worldPos, _center.position) <= mSqrR;
	}

	private float GetSqrDistance(Vector3 a, Vector3 b)
	{
		return (a - b).sqrMagnitude;
	}

	private bool IsTouchOnDynamicJoystickArea(Vector2 touchOrMousePos)
	{
		Vector3 worldPos = GetWorldPos(touchOrMousePos);
		if (worldPos.x < mDynamicStartMaxPos.x && worldPos.y < mDynamicStartMaxPos.y)
		{
			return true;
		}
		return false;
	}

	private void ShowBackground(bool isShow, bool withAnim = true)
	{
		bool isPC = UEPlatform.Platform.CurPlatform == UEPlatform.PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		if (isPC && PCInputConfig.Instance.HideTouchControls)
		{
			if (_bg != null) _bg.alpha = 0f;
			return;
		}
		if (!withAnim)
		{
			TweenAlpha orAddComponent = UEMonoTools.GetOrAddComponent<TweenAlpha>(_bg.gameObject);
			orAddComponent.enabled = false;
			_bg.alpha = ((!isShow) ? _hideAlpha : _showAlpha);
			return;
		}
		TweenAlpha orAddComponent2 = UEMonoTools.GetOrAddComponent<TweenAlpha>(_bg.gameObject);
		orAddComponent2.method = UITweener.Method.EaseOut;
		orAddComponent2.from = _bg.alpha;
		orAddComponent2.to = ((!isShow) ? _hideAlpha : _showAlpha);
		orAddComponent2.duration = _hideTime;
		orAddComponent2.ResetToBeginning();
		orAddComponent2.PlayForward();
	}

	protected override void OnEachAnchorUpdated()
	{
		base.OnEachAnchorUpdated();
		CacheValue();
	}
}
