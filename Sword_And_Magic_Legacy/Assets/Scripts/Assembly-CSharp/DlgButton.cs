using System;
using UEEngine;
using UnityEngine;

public class DlgButton : DlgObject
{
	[Serializable]
	public class SurroundEffectProperty
	{
		public bool AddEffectOnStart;

		public EffectSurroundType SurrondType;

		public float Speed = 1f;

		public UIWidget Target;

		public Vector3[] Vertexes;
	}

	public enum RedPointPivot
	{
		BottomLeft = 0,
		TopLeft = 1,
		TopRight = 2,
		BottomRight = 3
	}

	public enum RedPointType
	{
		None = -1,
		Warning = 0,
		Red = 1,
		Yellow = 2,
		TimeLimit = 3,
		New = 4,
		Lock = 5
	}

	[Serializable]
	public class RedPointSetting
	{
		public bool AddPointOnStart;

		public RedPointType TestType = RedPointType.Red;

		public UIWidget Target;

		public RedPointPivot Pivot = RedPointPivot.TopRight;

		public Vector3 PivotOffset;
	}

	public enum EffectSurroundType
	{
		Rect = 0,
		Circle = 1,
		Polygon = 2
	}

	public enum ButtonEvent
	{
		Click = 0,
		PressDown = 1,
		PressUp = 2,
		LongPress = 3,
		KeepPressTick = 4
	}

	[Serializable]
	public class SoundSetting
	{
		public bool EnableSound = true;

		public ButtonEvent Event;

		public string SoundName = "btn_click_default";
	}

	public delegate void ButtonDelegate();

	public delegate void ButtonDetailDelegate(bool isOnBtn);

	public delegate void ButtonLockDelegate(object data);

	public enum LockType
	{
		None = 0,
		ShowLock = 1,
		Gray = 2,
		LockAndGray = 3,
		Hide = 4
	}

	public bool WithDefaultEffect = true;

	public SelectChange[] ClickChanges;

	public SoundSetting Sound;

	public SurroundEffectProperty SurroundProperty;

	protected GameObject mEffectNode;

	private GameObject mMoveAlongNode;

	private MoveAlongBase mCurMoveAlong;

	private const string EFFECT_PATH = "Effect&UI&Prefabs&UI_TuoWei";

	private Vector3 mLastPos = Vector3.zero;

	private float mStaticTickAddedTime;

	private const float STATIC_TICK_TIME_MIN = 0.5f;

	public RedPointSetting RedPoint;

	private GameObject mRedPointNode;

	private UISprite mRedPointIcon;

	private RedPointType mRedPointType = RedPointType.None;

	private static string[] RED_POINT_ICONS = new string[6] { "chat_failed", "common_ico_update_red", "common_ico_update_gold", "common_ico_notice_timelimit", "common_ico_notice_new", "common_binditem_ico" };

	private ButtonDelegate mOnClickCallback;

	private ButtonDelegate mOnPressDownCallback;

	private ButtonDelegate mOnLongPressCallback;

	private ButtonDelegate mKeepPressTickCallback;

	private ButtonDelegate mOnPressUpCallback;

	private ButtonDetailDelegate mOnPressUpDetailCallback;

	public float LongPressTime = 1.2f;

	private float mKeepPressingTime;

	private bool mCanTrigLongpress;

	private const float PRESS_TICK_DELTA_TIME_MIN = 0.1f;

	public float PressTickDeltaTime = 0.6f;

	private float mPressTickAddedTime;

	private bool mStartPressTick;

	public bool AvoidFastClick = true;

	public float FastClickTimeMin = 0.2f;

	private float mLastClickAddedTime = 1000f;

	public bool AllowClickOnLongPress = true;

	private float mPressDownTime;

	private ButtonLockDelegate mOnLockClickCallback;

	private bool mIsLockClick;

	private object mLockData;

	private LockType mLockType;

	public void LockClick(bool isLock, LockType lockType)
	{
		mIsLockClick = isLock;
		mLockType = lockType;
		if (mLockType == LockType.ShowLock)
		{
			ShowRedPoint(true, RedPointType.Lock);
		}
		else if (mLockType == LockType.Gray)
		{
			SetGray(true);
		}
		else if (mLockType == LockType.LockAndGray)
		{
			ShowRedPoint(true, RedPointType.Lock);
			SetGray(true);
		}
		else if (mLockType == LockType.Hide)
		{
			Show(false);
		}
	}

	public void UnlockClick(bool isLock)
	{
		mIsLockClick = isLock;
		if (mLockType == LockType.ShowLock)
		{
			ShowRedPoint(false, RedPointType.Lock);
		}
		else if (mLockType == LockType.Gray)
		{
			SetGray(false);
		}
		else if (mLockType == LockType.LockAndGray)
		{
			ShowRedPoint(false, RedPointType.Lock);
			SetGray(false);
		}
		else if (mLockType == LockType.Hide)
		{
			Show(true);
		}
		mLockType = LockType.None;
	}

	public void SetOnClickLockCallback(ButtonLockDelegate callback, object data)
	{
		mOnLockClickCallback = callback;
		mLockData = data;
	}

	public void SetOnClickCallback(ButtonDelegate callback)
	{
		mOnClickCallback = callback;
	}

	public ButtonDelegate GetOnClickCallback()
	{
		return mOnClickCallback;
	}

	public void SetOnPressDownCallback(ButtonDelegate callback)
	{
		mOnPressDownCallback = callback;
	}

	public ButtonDelegate GetOnPressDownCallback()
	{
		return mOnPressDownCallback;
	}

	public void SetOnPressUpCallback(ButtonDetailDelegate callback)
	{
		mOnPressUpDetailCallback = callback;
	}

	public void SetOnPressUpCallback(ButtonDelegate callback)
	{
		mOnPressUpCallback = callback;
	}

	public ButtonDelegate GetOnPressUpCallback()
	{
		return mOnPressUpCallback;
	}

	public ButtonDetailDelegate GetOnPressUpDetailCallback()
	{
		return mOnPressUpDetailCallback;
	}

	public void SetOnLongPressCallback(ButtonDelegate callback)
	{
		mOnLongPressCallback = callback;
	}

	public ButtonDelegate GetOnLongPressCallback()
	{
		return mOnLongPressCallback;
	}

	public void SetKeepPressTickCallback(ButtonDelegate callback)
	{
		mKeepPressTickCallback = callback;
	}

	public ButtonDelegate GetKeepPressTickCallback()
	{
		return mKeepPressTickCallback;
	}

	protected virtual void OnClick()
	{
		if (AvoidFastClick)
		{
			if (mLastClickAddedTime <= FastClickTimeMin)
			{
				return;
			}
			mLastClickAddedTime = 0f;
		}
		if (!AllowClickOnLongPress && mPressDownTime >= LongPressTime)
		{
			return;
		}
		SendEvent(ButtonEvent.Click);
		if (!mIsLockClick)
		{
			if (mOnClickCallback != null)
			{
				mOnClickCallback();
			}
		}
		else if (mOnLockClickCallback != null)
		{
			mOnLockClickCallback(mLockData);
		}
		UIManager.Instance.SendButtonEvent(UIManager.UIGestureType.Click, this);
	}

	protected virtual void OnPressDown()
	{
		SendEvent(ButtonEvent.PressDown);
		if (mOnPressDownCallback != null)
		{
			mOnPressDownCallback();
			UIManager.Instance.SendButtonEvent(UIManager.UIGestureType.PressDown, this);
		}
	}

	protected virtual void OnPressUp(bool isOnBtn)
	{
		SendEvent(ButtonEvent.PressUp);
		bool flag = false;
		if (mOnPressUpDetailCallback != null)
		{
			mOnPressUpDetailCallback(isOnBtn);
			flag = true;
		}
		if (mOnPressUpCallback != null)
		{
			mOnPressUpCallback();
			flag = true;
		}
		if (flag)
		{
			UIManager.Instance.SendButtonEvent(UIManager.UIGestureType.PressUp, this);
		}
	}

	protected virtual void OnLongPress()
	{
		SendEvent(ButtonEvent.LongPress);
		if (mOnLongPressCallback != null)
		{
			mOnLongPressCallback();
			UIManager.Instance.SendButtonEvent(UIManager.UIGestureType.LongPress, this);
		}
	}

	protected virtual void OnKeepPressTick()
	{
		SendEvent(ButtonEvent.KeepPressTick);
		if (mKeepPressTickCallback != null)
		{
			mKeepPressTickCallback();
			UIManager.Instance.SendButtonEvent(UIManager.UIGestureType.KeepPressTick, this);
		}
	}

	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			OnPressDown();
			mCanTrigLongpress = true;
			mKeepPressingTime = 0f;
			mPressDownTime = 0f;
		}
		else
		{
			OnPressUp(UICamera.currentTouch != null && UICamera.currentTouch.current == base.gameObject);
			ClearLongPressState();
		}
		if (WithDefaultEffect)
		{
			SetHighlight(pressed);
		}
		SetClickChanges(pressed);
	}

	public void SimulateClick()
	{
		OnClick();
	}

	public void SimulatePressDown()
	{
		OnPressDown();
	}

	public void SimulatePressUp(bool isOnBtn)
	{
		OnPressUp(isOnBtn);
	}

	public void SimulateLongPress()
	{
		OnLongPress();
	}

	protected override void Start()
	{
		base.Start();
		if (SurroundProperty != null && SurroundProperty.AddEffectOnStart)
		{
			ShowSurroundEffect(true);
		}
		if (RedPoint != null && RedPoint.AddPointOnStart)
		{
			ShowRedPoint(true, RedPoint.TestType);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		mPressDownTime += Time.deltaTime;
		if (AvoidFastClick)
		{
			mLastClickAddedTime += Time.deltaTime;
		}
		if (mCanTrigLongpress)
		{
			mKeepPressingTime += Time.deltaTime;
			if (mKeepPressingTime >= LongPressTime)
			{
				OnLongPress();
				OnKeepPressTick();
				mKeepPressingTime = 0f;
				mCanTrigLongpress = false;
				mStartPressTick = true;
				mPressTickAddedTime = 0f;
			}
		}
		if (PressTickDeltaTime >= 0.1f)
		{
			if (mStartPressTick)
			{
				mPressTickAddedTime += Time.deltaTime;
				if (mPressTickAddedTime > PressTickDeltaTime)
				{
					OnKeepPressTick();
					mPressTickAddedTime = 0f;
				}
			}
		}
		else
		{
			Debug.LogError("PressTickDeltaTime < PRESS_TICK_DELTA_TIME_MIN : " + 0.1f);
		}
		if (!(mCurMoveAlong != null))
		{
			return;
		}
		if (mLastPos == base.transform.position)
		{
			mStaticTickAddedTime += Time.deltaTime;
			if (mStaticTickAddedTime > 0.5f)
			{
				mCurMoveAlong.Show(true);
			}
		}
		else if (mLastPos == Vector3.zero)
		{
			mCurMoveAlong.Show(true);
		}
		else
		{
			mStaticTickAddedTime = 0f;
			mCurMoveAlong.Show(false);
		}
		mLastPos = base.transform.position;
	}

	private void ClearLongPressState()
	{
		mKeepPressingTime = 0f;
		mCanTrigLongpress = false;
		mStartPressTick = false;
		mPressTickAddedTime = 0f;
	}

	private void ClearHighlightState()
	{
		if (WithDefaultEffect && IsHighlight())
		{
			SetHighlight(false);
		}
	}

	public override void Hide()
	{
		base.Hide();
		ClearLongPressState();
		ClearHighlightState();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ClearLongPressState();
		ClearHighlightState();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		ClearLongPressState();
		ClearHighlightState();
	}

	protected override void OnApplicationFocus(bool focus)
	{
		base.OnApplicationFocus(focus);
		ClearLongPressState();
		ClearHighlightState();
	}

	public void ShowSurroundEffect(bool isShow)
	{
		if (SurroundProperty == null)
		{
			return;
		}
		if (SurroundProperty.Target == null)
		{
			SurroundProperty.Target = GetComponent<UIWidget>();
		}
		if (SurroundProperty.Target == null)
		{
			return;
		}
		if (mCurMoveAlong == null)
		{
			mCurMoveAlong = CreateMoveAlong();
			mCurMoveAlong.MoveOnStart = false;
		}
		if (!(mCurMoveAlong == null))
		{
			ShowEffectNode(isShow);
			if (isShow)
			{
				mCurMoveAlong.StartMove();
			}
			else
			{
				mCurMoveAlong.StopMove();
			}
		}
	}

	public bool HasEffect()
	{
		return mEffectNode != null;
	}

	public void ShowEffectNode(bool isShow)
	{
		if (mEffectNode != null)
		{
			mEffectNode.SetActive(isShow);
		}
	}

	private MoveAlongBase CreateMoveAlong()
	{
		if (SurroundProperty == null || SurroundProperty.Target == null)
		{
			return null;
		}
		if (mMoveAlongNode == null)
		{
			Transform transform = SurroundProperty.Target.transform.Find("EffectNode/MoveAlongNode");
			if (transform != null)
			{
				mMoveAlongNode = transform.gameObject;
				if (transform.parent != null)
				{
					mEffectNode = transform.parent.gameObject;
				}
			}
			else
			{
				mEffectNode = UEMonoTools.NewGameObject("EffectNode");
				UEMonoTools.SetChildIdentity(SurroundProperty.Target.gameObject, mEffectNode);
				mMoveAlongNode = UEMonoTools.NewGameObject("MoveAlongNode");
				UEMonoTools.SetChildIdentity(mEffectNode, mMoveAlongNode);
			}
			if (mMoveAlongNode != null)
			{
				UIManager.Instance.AddEffect("Effect&UI&Prefabs&UI_TuoWei", mMoveAlongNode.transform);
			}
		}
		if (SurroundProperty.SurrondType == EffectSurroundType.Rect)
		{
			MoveAlongPolygon orAddComponent = UEMonoTools.GetOrAddComponent<MoveAlongPolygon>(mMoveAlongNode);
			orAddComponent.IsLocal = true;
			orAddComponent.InitVertexes(SurroundProperty.Target.localCorners);
			orAddComponent.Speed = SurroundProperty.Speed;
			return orAddComponent;
		}
		if (SurroundProperty.SurrondType == EffectSurroundType.Circle)
		{
			MoveAlongCircle orAddComponent2 = UEMonoTools.GetOrAddComponent<MoveAlongCircle>(mMoveAlongNode);
			orAddComponent2.IsLocal = true;
			float y = (SurroundProperty.Target.localCorners[1] - SurroundProperty.Target.localCorners[0]).y;
			float x = (SurroundProperty.Target.localCorners[3] - SurroundProperty.Target.localCorners[0]).x;
			orAddComponent2.R = Mathf.Max(x, y) * 0.5f;
			orAddComponent2.Center = Vector3.zero;
			orAddComponent2.Speed = SurroundProperty.Speed;
			return orAddComponent2;
		}
		if (SurroundProperty.SurrondType == EffectSurroundType.Polygon)
		{
			MoveAlongPolygon orAddComponent3 = UEMonoTools.GetOrAddComponent<MoveAlongPolygon>(mMoveAlongNode);
			orAddComponent3.IsLocal = true;
			orAddComponent3.InitVertexes(SurroundProperty.Vertexes);
			orAddComponent3.Speed = SurroundProperty.Speed;
			return orAddComponent3;
		}
		return null;
	}

	public void ShowRedPoint(bool isShow, RedPointType type = RedPointType.Red)
	{
		if (mIsLockClick && type != RedPointType.Lock)
		{
			return;
		}
		CheckRedPointTarget();
		if (RedPoint.Target == null)
		{
			return;
		}
		if (mRedPointNode == null)
		{
			mRedPointNode = CreateRedPoint();
		}
		if (mRedPointNode == null)
		{
			return;
		}
		if (mRedPointIcon != null && mRedPointType != type)
		{
			mRedPointType = type;
			UEUITools.SetSpriteName(mRedPointIcon, GetRedPointIcon(mRedPointType), UEUITools.SpriteSetType.Always);
			if (mIsLockClick)
			{
				if (type == RedPointType.Lock && isShow)
				{
					mRedPointIcon.SetGray(true);
				}
				else
				{
					mRedPointIcon.SetGray(false);
				}
			}
			else
			{
				mRedPointIcon.SetGray(false);
			}
		}
		mRedPointNode.SetActive(isShow);
	}

	public RedPointType GetRedPointType()
	{
		return mRedPointType;
	}

	public bool IsRedPointNodeShow()
	{
		if (mRedPointNode != null)
		{
			return mRedPointNode.activeSelf;
		}
		return false;
	}

	private string GetRedPointIcon(RedPointType redPointType)
	{
		if (redPointType >= RedPointType.Warning && (int)redPointType < RED_POINT_ICONS.Length)
		{
			return RED_POINT_ICONS[(int)redPointType];
		}
		return string.Empty;
	}

	private void CheckRedPointTarget()
	{
		if (RedPoint.Target == null)
		{
			RedPoint.Target = GetComponent<UIWidget>();
		}
		if (RedPoint.Target == null)
		{
			UELogMan.LogError("CheckRedPoint Warning : please attach a target(Sprite/Label/Texture/Widget) to RedPoint.Target!: " + UEUITools.GetHierarchy(base.gameObject));
			RedPoint.Target = GetComponentInChildren<UIWidget>();
		}
		if (RedPoint.Target == null)
		{
			UELogMan.LogError("Add red point error, RedPoint.Target == null : " + UEUITools.GetHierarchy(base.gameObject));
		}
	}

	private GameObject CreateRedPoint()
	{
		if (RedPoint == null || RedPoint.Target == null)
		{
			return null;
		}
		if (mRedPointNode == null)
		{
			mRedPointNode = UEMonoTools.NewGameObject("RedPointNode");
			mRedPointIcon = UEMonoTools.GetOrAddComponent<UISprite>(mRedPointNode);
			if (mRedPointIcon != null)
			{
				mRedPointIcon.depth = GetWidgetMaxDepth() + 1;
			}
			UEMonoTools.SetChildIdentity(RedPoint.Target.gameObject, mRedPointNode);
			mRedPointNode.transform.localPosition = GetRedPointLocalPos();
		}
		return mRedPointNode;
	}

	public Transform GetRedPointParent()
	{
		if (RedPoint != null)
		{
			CheckRedPointTarget();
			if (RedPoint.Target != null)
			{
				return RedPoint.Target.transform;
			}
		}
		return null;
	}

	public Vector3 GetRedPointLocalPos()
	{
		if (RedPoint != null)
		{
			CheckRedPointTarget();
			if (RedPoint.Target != null && RedPoint.Target.localCorners != null)
			{
				int pivot = (int)RedPoint.Pivot;
				if (pivot >= 0 && pivot < RedPoint.Target.localCorners.Length)
				{
					return RedPoint.Target.localCorners[pivot] + RedPoint.PivotOffset;
				}
			}
		}
		return Vector3.zero;
	}

	protected void SetClickChanges(bool isChange)
	{
		if (ClickChanges == null)
		{
			return;
		}
		for (int i = 0; i < ClickChanges.Length; i++)
		{
			if (ClickChanges[i] != null)
			{
				ClickChanges[i].Select(isChange);
			}
		}
	}

	protected void SendEvent(ButtonEvent btnEvent)
	{
		if (Sound != null && Sound.EnableSound && Sound.Event == btnEvent && !string.IsNullOrEmpty(Sound.SoundName))
		{
			UIManager.Instance.PlaySound(Sound.SoundName);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mOnClickCallback = null;
		mOnPressDownCallback = null;
		mOnLongPressCallback = null;
		mKeepPressTickCallback = null;
		mOnPressUpCallback = null;
		mOnPressUpDetailCallback = null;
		mOnLockClickCallback = null;
	}
}
