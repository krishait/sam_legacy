using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class EasyJoystick : MonoBehaviour
{
	public delegate void JoystickMoveStartHandler(MovingJoystick move);

	public delegate void JoystickMoveHandler(MovingJoystick move);

	public delegate void JoystickMoveEndHandler(MovingJoystick move);

	public delegate void JoystickTouchStartHandler(MovingJoystick move);

	public delegate void JoystickTapHandler(MovingJoystick move);

	public delegate void JoystickDoubleTapHandler(MovingJoystick move);

	public delegate void JoystickTouchUpHandler(MovingJoystick move);

	public enum JoystickAnchor
	{
		None = 0,
		UpperLeft = 1,
		UpperCenter = 2,
		UpperRight = 3,
		MiddleLeft = 4,
		MiddleCenter = 5,
		MiddleRight = 6,
		LowerLeft = 7,
		LowerCenter = 8,
		LowerRight = 9
	}

	public enum PropertiesInfluenced
	{
		Rotate = 0,
		RotateLocal = 1,
		Translate = 2,
		TranslateLocal = 3,
		Scale = 4
	}

	public enum AxisInfluenced
	{
		X = 0,
		Y = 1,
		Z = 2,
		XYZ = 3
	}

	public enum DynamicArea
	{
		FullScreen = 0,
		Left = 1,
		Right = 2,
		Top = 3,
		Bottom = 4,
		TopLeft = 5,
		TopRight = 6,
		BottomLeft = 7,
		BottomRight = 8
	}

	public enum InteractionType
	{
		Direct = 0,
		Include = 1,
		EventNotification = 2,
		DirectAndEvent = 3
	}

	public enum Broadcast
	{
		SendMessage = 0,
		SendMessageUpwards = 1,
		BroadcastMessage = 2
	}

	private enum MessageName
	{
		On_JoystickMoveStart = 0,
		On_JoystickTouchStart = 1,
		On_JoystickTouchUp = 2,
		On_JoystickMove = 3,
		On_JoystickMoveEnd = 4,
		On_JoystickTap = 5,
		On_JoystickDoubleTap = 6
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveStartHandler On_JoystickMoveStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveHandler On_JoystickMove__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickMoveEndHandler On_JoystickMoveEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickTouchStartHandler On_JoystickTouchStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickTapHandler On_JoystickTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickDoubleTapHandler On_JoystickDoubleTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static JoystickTouchUpHandler On_JoystickTouchUp__BackingField;

	private Vector2 joystickAxis;

	private Vector2 joystickTouch;

	private Vector2 joystickValue;

	public bool enable = true;

	public bool visible = true;

	public bool isActivated = true;

	public bool showDebugRadius;

	public bool selected;

	public bool useFixedUpdate;

	public bool isUseGuiLayout = true;

	[SerializeField]
	private bool dynamicJoystick;

	public DynamicArea area;

	[SerializeField]
	private JoystickAnchor joyAnchor = JoystickAnchor.LowerLeft;

	[SerializeField]
	private Vector2 joystickPositionOffset = Vector2.zero;

	[SerializeField]
	private float zoneRadius = 100f;

	[SerializeField]
	private float touchSize = 30f;

	public float deadZone = 20f;

	[SerializeField]
	private bool restrictArea;

	public bool resetFingerExit;

	[SerializeField]
	private InteractionType interaction;

	public bool useBroadcast;

	public Broadcast messageMode;

	public GameObject receiverGameObject;

	public Vector2 speed;

	public bool enableXaxis = true;

	[SerializeField]
	private Transform xAxisTransform;

	public CharacterController xAxisCharacterController;

	public float xAxisGravity;

	[SerializeField]
	private PropertiesInfluenced xTI;

	public AxisInfluenced xAI;

	public bool inverseXAxis;

	public bool enableXClamp;

	public float clampXMax;

	public float clampXMin;

	public bool enableXAutoStab;

	[SerializeField]
	private float thresholdX = 0.01f;

	[SerializeField]
	private float stabSpeedX = 20f;

	public bool enableYaxis = true;

	[SerializeField]
	private Transform yAxisTransform;

	public CharacterController yAxisCharacterController;

	public float yAxisGravity;

	[SerializeField]
	private PropertiesInfluenced yTI;

	public AxisInfluenced yAI;

	public bool inverseYAxis;

	public bool enableYClamp;

	public float clampYMax;

	public float clampYMin;

	public bool enableYAutoStab;

	[SerializeField]
	private float thresholdY = 0.01f;

	[SerializeField]
	private float stabSpeedY = 20f;

	public bool enableSmoothing;

	[SerializeField]
	public Vector2 smoothing = new Vector2(2f, 2f);

	public bool enableInertia;

	[SerializeField]
	public Vector2 inertia = new Vector2(100f, 100f);

	public int guiDepth;

	public bool showZone = true;

	public bool showTouch = true;

	public bool showDeadZone = true;

	public Texture areaTexture;

	public Color areaColor = Color.white;

	public Texture touchTexture;

	public Color touchColor = Color.white;

	public Texture deadTexture;

	public bool showProperties = true;

	public bool showInteraction;

	public bool showAppearance;

	public bool showPosition = true;

	private Vector2 joystickCenter;

	private Rect areaRect;

	private Rect deadRect;

	private Vector2 anchorPosition = Vector2.zero;

	private bool virtualJoystick = true;

	private int joystickIndex = -1;

	private float touchSizeCoef;

	private bool sendEnd = true;

	private float startXLocalAngle;

	private float startYLocalAngle;

	public Vector2 JoystickAxis
	{
		get
		{
			return joystickAxis;
		}
	}

	public Vector2 JoystickTouch
	{
		get
		{
			return new Vector2(joystickTouch.x / zoneRadius, joystickTouch.y / zoneRadius);
		}
		set
		{
			float x = Mathf.Clamp(value.x, -1f, 1f) * zoneRadius;
			float y = Mathf.Clamp(value.y, -1f, 1f) * zoneRadius;
			joystickTouch = new Vector2(x, y);
		}
	}

	public Vector2 JoystickValue
	{
		get
		{
			return joystickValue;
		}
	}

	public bool DynamicJoystick
	{
		get
		{
			return dynamicJoystick;
		}
		set
		{
			if (!Application.isPlaying)
			{
				joystickIndex = -1;
				dynamicJoystick = value;
				if (dynamicJoystick)
				{
					virtualJoystick = false;
					return;
				}
				virtualJoystick = true;
				joystickCenter = joystickPositionOffset;
			}
		}
	}

	public JoystickAnchor JoyAnchor
	{
		get
		{
			return joyAnchor;
		}
		set
		{
			joyAnchor = value;
			ComputeJoystickAnchor(joyAnchor);
		}
	}

	public Vector2 JoystickPositionOffset
	{
		get
		{
			return joystickPositionOffset;
		}
		set
		{
			joystickPositionOffset = value;
			joystickCenter = joystickPositionOffset;
			ComputeJoystickAnchor(joyAnchor);
		}
	}

	public float ZoneRadius
	{
		get
		{
			return zoneRadius;
		}
		set
		{
			zoneRadius = value;
			ComputeJoystickAnchor(joyAnchor);
		}
	}

	public float TouchSize
	{
		get
		{
			return touchSize;
		}
		set
		{
			touchSize = value;
			if (touchSize > zoneRadius / 2f && restrictArea)
			{
				touchSize = zoneRadius / 2f;
			}
			ComputeJoystickAnchor(joyAnchor);
		}
	}

	public bool RestrictArea
	{
		get
		{
			return restrictArea;
		}
		set
		{
			restrictArea = value;
			if (restrictArea)
			{
				touchSizeCoef = touchSize;
			}
			else
			{
				touchSizeCoef = 0f;
			}
			ComputeJoystickAnchor(joyAnchor);
		}
	}

	public InteractionType Interaction
	{
		get
		{
			return interaction;
		}
		set
		{
			interaction = value;
			if (interaction == InteractionType.Direct || interaction == InteractionType.Include)
			{
				useBroadcast = false;
			}
		}
	}

	public Transform XAxisTransform
	{
		get
		{
			return xAxisTransform;
		}
		set
		{
			xAxisTransform = value;
			if (xAxisTransform != null)
			{
				xAxisCharacterController = xAxisTransform.GetComponent<CharacterController>();
				return;
			}
			xAxisCharacterController = null;
			xAxisGravity = 0f;
		}
	}

	public PropertiesInfluenced XTI
	{
		get
		{
			return xTI;
		}
		set
		{
			xTI = value;
			if (xTI != PropertiesInfluenced.RotateLocal)
			{
				enableXAutoStab = false;
				enableXClamp = false;
			}
		}
	}

	public float ThresholdX
	{
		get
		{
			return thresholdX;
		}
		set
		{
			if (value <= 0f)
			{
				thresholdX = value * -1f;
			}
			else
			{
				thresholdX = value;
			}
		}
	}

	public float StabSpeedX
	{
		get
		{
			return stabSpeedX;
		}
		set
		{
			if (value <= 0f)
			{
				stabSpeedX = value * -1f;
			}
			else
			{
				stabSpeedX = value;
			}
		}
	}

	public Transform YAxisTransform
	{
		get
		{
			return yAxisTransform;
		}
		set
		{
			yAxisTransform = value;
			if (yAxisTransform != null)
			{
				yAxisCharacterController = yAxisTransform.GetComponent<CharacterController>();
				return;
			}
			yAxisCharacterController = null;
			yAxisGravity = 0f;
		}
	}

	public PropertiesInfluenced YTI
	{
		get
		{
			return yTI;
		}
		set
		{
			yTI = value;
			if (yTI != PropertiesInfluenced.RotateLocal)
			{
				enableYAutoStab = false;
				enableYClamp = false;
			}
		}
	}

	public float ThresholdY
	{
		get
		{
			return thresholdY;
		}
		set
		{
			if (value <= 0f)
			{
				thresholdY = value * -1f;
			}
			else
			{
				thresholdY = value;
			}
		}
	}

	public float StabSpeedY
	{
		get
		{
			return stabSpeedY;
		}
		set
		{
			if (value <= 0f)
			{
				stabSpeedY = value * -1f;
			}
			else
			{
				stabSpeedY = value;
			}
		}
	}

	public Vector2 Smoothing
	{
		get
		{
			return smoothing;
		}
		set
		{
			smoothing = value;
			if (smoothing.x < 0f)
			{
				smoothing.x = 0f;
			}
			if (smoothing.y < 0f)
			{
				smoothing.y = 0f;
			}
		}
	}

	public Vector2 Inertia
	{
		get
		{
			return inertia;
		}
		set
		{
			inertia = value;
			if (inertia.x <= 0f)
			{
				inertia.x = 1f;
			}
			if (inertia.y <= 0f)
			{
				inertia.y = 1f;
			}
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

	public static event JoystickTouchStartHandler On_JoystickTouchStart
	{
		add
		{
			JoystickTouchStartHandler joystickTouchStartHandler = On_JoystickTouchStart__BackingField;
			JoystickTouchStartHandler joystickTouchStartHandler2;
			do
			{
				joystickTouchStartHandler2 = joystickTouchStartHandler;
				joystickTouchStartHandler = Interlocked.CompareExchange(ref On_JoystickTouchStart__BackingField, (JoystickTouchStartHandler)Delegate.Combine(joystickTouchStartHandler2, value), joystickTouchStartHandler);
			}
			while ((object)joystickTouchStartHandler != joystickTouchStartHandler2);
		}
		remove
		{
			JoystickTouchStartHandler joystickTouchStartHandler = On_JoystickTouchStart__BackingField;
			JoystickTouchStartHandler joystickTouchStartHandler2;
			do
			{
				joystickTouchStartHandler2 = joystickTouchStartHandler;
				joystickTouchStartHandler = Interlocked.CompareExchange(ref On_JoystickTouchStart__BackingField, (JoystickTouchStartHandler)Delegate.Remove(joystickTouchStartHandler2, value), joystickTouchStartHandler);
			}
			while ((object)joystickTouchStartHandler != joystickTouchStartHandler2);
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

	public static event JoystickTouchUpHandler On_JoystickTouchUp
	{
		add
		{
			JoystickTouchUpHandler joystickTouchUpHandler = On_JoystickTouchUp__BackingField;
			JoystickTouchUpHandler joystickTouchUpHandler2;
			do
			{
				joystickTouchUpHandler2 = joystickTouchUpHandler;
				joystickTouchUpHandler = Interlocked.CompareExchange(ref On_JoystickTouchUp__BackingField, (JoystickTouchUpHandler)Delegate.Combine(joystickTouchUpHandler2, value), joystickTouchUpHandler);
			}
			while ((object)joystickTouchUpHandler != joystickTouchUpHandler2);
		}
		remove
		{
			JoystickTouchUpHandler joystickTouchUpHandler = On_JoystickTouchUp__BackingField;
			JoystickTouchUpHandler joystickTouchUpHandler2;
			do
			{
				joystickTouchUpHandler2 = joystickTouchUpHandler;
				joystickTouchUpHandler = Interlocked.CompareExchange(ref On_JoystickTouchUp__BackingField, (JoystickTouchUpHandler)Delegate.Remove(joystickTouchUpHandler2, value), joystickTouchUpHandler);
			}
			while ((object)joystickTouchUpHandler != joystickTouchUpHandler2);
		}
	}

	private void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
	{
		joystickIndex = -1;
	}

	private void OnEnable()
	{
		EasyTouch.On_JoystickTouchStart += On_TouchStart;
		EasyTouch.On_JoystickTouchUp += On_TouchUp;
		EasyTouch.On_JoystickTouchDown += On_TouchDown;
		EasyTouch.On_JoystickSimpleTap += On_SimpleTap;
		EasyTouch.On_JoystickDoubleTap += On_DoubleTap;
		SceneManager.sceneLoaded += OnLevelFinishedLoading;
	}

	private void OnDisable()
	{
		EasyTouch.On_JoystickTouchStart -= On_TouchStart;
		EasyTouch.On_JoystickTouchUp -= On_TouchUp;
		EasyTouch.On_JoystickTouchDown -= On_TouchDown;
		EasyTouch.On_JoystickSimpleTap -= On_SimpleTap;
		EasyTouch.On_JoystickDoubleTap -= On_DoubleTap;
		SceneManager.sceneLoaded -= OnLevelFinishedLoading;
		if (Application.isPlaying && EasyTouch.instance != null)
		{
			EasyTouch.instance.reservedVirtualAreas.Remove(areaRect);
		}
	}

	private void OnDestroy()
	{
		EasyTouch.On_JoystickTouchStart -= On_TouchStart;
		EasyTouch.On_JoystickTouchUp -= On_TouchUp;
		EasyTouch.On_JoystickTouchDown -= On_TouchDown;
		EasyTouch.On_JoystickSimpleTap -= On_SimpleTap;
		EasyTouch.On_JoystickDoubleTap -= On_DoubleTap;
		if (Application.isPlaying && EasyTouch.instance != null)
		{
			EasyTouch.instance.reservedVirtualAreas.Remove(areaRect);
		}
	}

	private void Start()
	{
		if (!dynamicJoystick)
		{
			joystickCenter = joystickPositionOffset;
			ComputeJoystickAnchor(joyAnchor);
			virtualJoystick = true;
		}
		else
		{
			virtualJoystick = false;
		}
		VirtualScreen.ComputeVirtualScreen();
		startXLocalAngle = GetStartAutoStabAngle(xAxisTransform, xAI);
		startYLocalAngle = GetStartAutoStabAngle(yAxisTransform, yAI);
	}

	private void Update()
	{
		if (!useFixedUpdate && enable)
		{
			UpdateJoystick();
		}
	}

	private void FixedUpdate()
	{
		if (useFixedUpdate && enable)
		{
			UpdateJoystick();
		}
	}

	private void UpdateJoystick()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (EasyTouch.GetTouchCount(true) == 0)
		{
			joystickIndex = -1;
			if (dynamicJoystick)
			{
				virtualJoystick = false;
			}
		}
		if (!isActivated)
		{
			return;
		}
		if (joystickIndex == -1 || (joystickAxis == Vector2.zero && joystickIndex > -1))
		{
			if (enableXAutoStab)
			{
				DoAutoStabilisation(xAxisTransform, xAI, thresholdX, stabSpeedX, startXLocalAngle);
			}
			if (enableYAutoStab)
			{
				DoAutoStabilisation(yAxisTransform, yAI, thresholdY, stabSpeedY, startYLocalAngle);
			}
		}
		if (!dynamicJoystick)
		{
			joystickCenter = joystickPositionOffset;
		}
		if (joystickIndex == -1)
		{
			if (!enableSmoothing)
			{
				joystickTouch = Vector2.zero;
			}
			else if ((double)joystickTouch.sqrMagnitude > 0.0001)
			{
				joystickTouch = new Vector2(joystickTouch.x - joystickTouch.x * smoothing.x * Time.deltaTime, joystickTouch.y - joystickTouch.y * smoothing.y * Time.deltaTime);
			}
			else
			{
				joystickTouch = Vector2.zero;
			}
		}
		Vector2 vector = new Vector2(joystickAxis.x, joystickAxis.y);
		float num = ComputeDeadZone();
		joystickAxis = new Vector2(joystickTouch.x * num, joystickTouch.y * num);
		if (inverseXAxis)
		{
			joystickAxis.x *= -1f;
		}
		if (inverseYAxis)
		{
			joystickAxis.y *= -1f;
		}
		Vector2 vector2 = new Vector2(speed.x * joystickAxis.x, speed.y * joystickAxis.y);
		if (enableInertia)
		{
			Vector2 vector3 = vector2 - joystickValue;
			vector3.x /= inertia.x;
			vector3.y /= inertia.y;
			joystickValue += vector3;
		}
		else
		{
			joystickValue = vector2;
		}
		if (vector == Vector2.zero && joystickAxis != Vector2.zero && interaction != InteractionType.Direct && interaction != InteractionType.Include)
		{
			CreateEvent(MessageName.On_JoystickMoveStart);
		}
		UpdateGravity();
		if (joystickAxis != Vector2.zero)
		{
			sendEnd = false;
			switch (interaction)
			{
			case InteractionType.Direct:
				UpdateDirect();
				break;
			case InteractionType.EventNotification:
				CreateEvent(MessageName.On_JoystickMove);
				break;
			case InteractionType.DirectAndEvent:
				UpdateDirect();
				CreateEvent(MessageName.On_JoystickMove);
				break;
			}
		}
		else if (!sendEnd)
		{
			CreateEvent(MessageName.On_JoystickMoveEnd);
			sendEnd = true;
		}
	}

	private void OnGUI()
	{
		if (enable && visible)
		{
			GUI.depth = guiDepth;
			base.useGUILayout = isUseGuiLayout;
			if (dynamicJoystick && Application.isEditor && !Application.isPlaying)
			{
				switch (area)
				{
				case DynamicArea.Bottom:
					ComputeJoystickAnchor(JoystickAnchor.LowerCenter);
					break;
				case DynamicArea.BottomLeft:
					ComputeJoystickAnchor(JoystickAnchor.LowerLeft);
					break;
				case DynamicArea.BottomRight:
					ComputeJoystickAnchor(JoystickAnchor.LowerRight);
					break;
				case DynamicArea.FullScreen:
					ComputeJoystickAnchor(JoystickAnchor.MiddleCenter);
					break;
				case DynamicArea.Left:
					ComputeJoystickAnchor(JoystickAnchor.MiddleLeft);
					break;
				case DynamicArea.Right:
					ComputeJoystickAnchor(JoystickAnchor.MiddleRight);
					break;
				case DynamicArea.Top:
					ComputeJoystickAnchor(JoystickAnchor.UpperCenter);
					break;
				case DynamicArea.TopLeft:
					ComputeJoystickAnchor(JoystickAnchor.UpperLeft);
					break;
				case DynamicArea.TopRight:
					ComputeJoystickAnchor(JoystickAnchor.UpperRight);
					break;
				}
			}
			if (Application.isEditor && !Application.isPlaying)
			{
				VirtualScreen.ComputeVirtualScreen();
				ComputeJoystickAnchor(joyAnchor);
			}
			VirtualScreen.SetGuiScaleMatrix();
			if ((showZone && areaTexture != null && !dynamicJoystick) || (showZone && dynamicJoystick && virtualJoystick && areaTexture != null) || (dynamicJoystick && Application.isEditor && !Application.isPlaying))
			{
				if (isActivated)
				{
					GUI.color = areaColor;
					if (Application.isPlaying && !dynamicJoystick)
					{
						EasyTouch.instance.reservedVirtualAreas.Remove(areaRect);
						EasyTouch.instance.reservedVirtualAreas.Add(areaRect);
					}
				}
				else
				{
					GUI.color = new Color(areaColor.r, areaColor.g, areaColor.b, 0.2f);
					if (Application.isPlaying && !dynamicJoystick)
					{
						EasyTouch.instance.reservedVirtualAreas.Remove(areaRect);
					}
				}
				if (showDebugRadius && Application.isEditor && selected && !Application.isPlaying)
				{
					GUI.Box(areaRect, string.Empty);
				}
				GUI.DrawTexture(areaRect, areaTexture, ScaleMode.StretchToFill, true);
			}
			if ((showTouch && touchTexture != null && !dynamicJoystick) || (showTouch && dynamicJoystick && virtualJoystick && touchTexture != null) || (dynamicJoystick && Application.isEditor && !Application.isPlaying))
			{
				if (isActivated)
				{
					GUI.color = touchColor;
				}
				else
				{
					GUI.color = new Color(touchColor.r, touchColor.g, touchColor.b, 0.2f);
				}
				GUI.DrawTexture(new Rect(anchorPosition.x + joystickCenter.x + (joystickTouch.x - touchSize), anchorPosition.y + joystickCenter.y - (joystickTouch.y + touchSize), touchSize * 2f, touchSize * 2f), touchTexture, ScaleMode.ScaleToFit, true);
			}
			if ((showDeadZone && deadTexture != null && !dynamicJoystick) || (showDeadZone && dynamicJoystick && virtualJoystick && deadTexture != null) || (dynamicJoystick && Application.isEditor && !Application.isPlaying))
			{
				GUI.DrawTexture(deadRect, deadTexture, ScaleMode.ScaleToFit, true);
			}
			GUI.color = Color.white;
		}
		else if (Application.isPlaying)
		{
			EasyTouch.instance.reservedVirtualAreas.Remove(areaRect);
		}
	}

	private void OnDrawGizmos()
	{
	}

	private void CreateEvent(MessageName message)
	{
		MovingJoystick movingJoystick = new MovingJoystick();
		movingJoystick.joystickName = base.gameObject.name;
		movingJoystick.joystickAxis = joystickAxis;
		movingJoystick.joystickValue = joystickValue;
		movingJoystick.joystick = this;
		if (!useBroadcast)
		{
			switch (message)
			{
			case MessageName.On_JoystickMoveStart:
				if (On_JoystickMoveStart__BackingField != null)
				{
					On_JoystickMoveStart__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickMove:
				if (On_JoystickMove__BackingField != null)
				{
					On_JoystickMove__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickMoveEnd:
				if (On_JoystickMoveEnd__BackingField != null)
				{
					On_JoystickMoveEnd__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickTouchStart:
				if (On_JoystickTouchStart__BackingField != null)
				{
					EasyTouchInput.JoystickFingerIndex = joystickIndex;
					On_JoystickTouchStart__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickTap:
				if (On_JoystickTap__BackingField != null)
				{
					On_JoystickTap__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickDoubleTap:
				if (On_JoystickDoubleTap__BackingField != null)
				{
					On_JoystickDoubleTap__BackingField(movingJoystick);
				}
				break;
			case MessageName.On_JoystickTouchUp:
				if (On_JoystickTouchUp__BackingField != null)
				{
					EasyTouchInput.JoystickFingerIndex = -1;
					On_JoystickTouchUp__BackingField(movingJoystick);
				}
				break;
			}
		}
		else
		{
			if (!useBroadcast)
			{
				return;
			}
			if (receiverGameObject != null)
			{
				switch (messageMode)
				{
				case Broadcast.BroadcastMessage:
					receiverGameObject.BroadcastMessage(message.ToString(), movingJoystick, SendMessageOptions.DontRequireReceiver);
					break;
				case Broadcast.SendMessage:
					receiverGameObject.SendMessage(message.ToString(), movingJoystick, SendMessageOptions.DontRequireReceiver);
					break;
				case Broadcast.SendMessageUpwards:
					receiverGameObject.SendMessageUpwards(message.ToString(), movingJoystick, SendMessageOptions.DontRequireReceiver);
					break;
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Joystick : " + base.gameObject.name + " : you must setup receiver gameobject");
			}
		}
	}

	private void UpdateDirect()
	{
		if (xAxisTransform != null)
		{
			Vector3 influencedAxis = GetInfluencedAxis(xAI);
			DoActionDirect(xAxisTransform, xTI, influencedAxis, joystickValue.x, xAxisCharacterController);
			if (enableXClamp && xTI == PropertiesInfluenced.RotateLocal)
			{
				DoAngleLimitation(xAxisTransform, xAI, clampXMin, clampXMax, startXLocalAngle);
			}
		}
		if (YAxisTransform != null)
		{
			Vector3 influencedAxis2 = GetInfluencedAxis(yAI);
			DoActionDirect(yAxisTransform, yTI, influencedAxis2, joystickValue.y, yAxisCharacterController);
			if (enableYClamp && yTI == PropertiesInfluenced.RotateLocal)
			{
				DoAngleLimitation(yAxisTransform, yAI, clampYMin, clampYMax, startYLocalAngle);
			}
		}
	}

	private void UpdateGravity()
	{
		if (joystickAxis == Vector2.zero)
		{
			if (xAxisCharacterController != null && xAxisGravity > 0f)
			{
				xAxisCharacterController.Move(Vector3.down * xAxisGravity * Time.deltaTime);
			}
			if (yAxisCharacterController != null && yAxisGravity > 0f)
			{
				yAxisCharacterController.Move(Vector3.down * yAxisGravity * Time.deltaTime);
			}
		}
	}

	private Vector3 GetInfluencedAxis(AxisInfluenced axisInfluenced)
	{
		Vector3 result = Vector3.zero;
		switch (axisInfluenced)
		{
		case AxisInfluenced.X:
			result = Vector3.right;
			break;
		case AxisInfluenced.Y:
			result = Vector3.up;
			break;
		case AxisInfluenced.Z:
			result = Vector3.forward;
			break;
		case AxisInfluenced.XYZ:
			result = Vector3.one;
			break;
		}
		return result;
	}

	private void DoActionDirect(Transform axisTransform, PropertiesInfluenced inlfuencedProperty, Vector3 axis, float sensibility, CharacterController charact)
	{
		switch (inlfuencedProperty)
		{
		case PropertiesInfluenced.Rotate:
			axisTransform.Rotate(axis * sensibility * Time.deltaTime, Space.World);
			break;
		case PropertiesInfluenced.RotateLocal:
			axisTransform.Rotate(axis * sensibility * Time.deltaTime, Space.Self);
			break;
		case PropertiesInfluenced.Translate:
		{
			if (charact == null)
			{
				axisTransform.Translate(axis * sensibility * Time.deltaTime, Space.World);
				break;
			}
			Vector3 vector2 = new Vector3(axis.x, axis.y, axis.z);
			vector2.y = 0f - (yAxisGravity + xAxisGravity);
			charact.Move(vector2 * sensibility * Time.deltaTime);
			break;
		}
		case PropertiesInfluenced.TranslateLocal:
		{
			if (charact == null)
			{
				axisTransform.Translate(axis * sensibility * Time.deltaTime, Space.Self);
				break;
			}
			Vector3 vector = charact.transform.TransformDirection(axis) * sensibility;
			vector.y = 0f - (yAxisGravity + xAxisGravity);
			charact.Move(vector * Time.deltaTime);
			break;
		}
		case PropertiesInfluenced.Scale:
			axisTransform.localScale += axis * sensibility * Time.deltaTime;
			break;
		}
	}

	private void DoAngleLimitation(Transform axisTransform, AxisInfluenced axisInfluenced, float clampMin, float clampMax, float startAngle)
	{
		float num = 0f;
		switch (axisInfluenced)
		{
		case AxisInfluenced.X:
			num = axisTransform.localRotation.eulerAngles.x;
			break;
		case AxisInfluenced.Y:
			num = axisTransform.localRotation.eulerAngles.y;
			break;
		case AxisInfluenced.Z:
			num = axisTransform.localRotation.eulerAngles.z;
			break;
		}
		if (num <= 360f && num >= 180f)
		{
			num -= 360f;
		}
		num = Mathf.Clamp(num, 0f - clampMax, clampMin);
		switch (axisInfluenced)
		{
		case AxisInfluenced.X:
			axisTransform.localEulerAngles = new Vector3(num, axisTransform.localEulerAngles.y, axisTransform.localEulerAngles.z);
			break;
		case AxisInfluenced.Y:
			axisTransform.localEulerAngles = new Vector3(axisTransform.localEulerAngles.x, num, axisTransform.localEulerAngles.z);
			break;
		case AxisInfluenced.Z:
			axisTransform.localEulerAngles = new Vector3(axisTransform.localEulerAngles.x, axisTransform.localEulerAngles.y, num);
			break;
		}
	}

	private void DoAutoStabilisation(Transform axisTransform, AxisInfluenced axisInfluenced, float threshold, float speed, float startAngle)
	{
		float num = 0f;
		switch (axisInfluenced)
		{
		case AxisInfluenced.X:
			num = axisTransform.localRotation.eulerAngles.x;
			break;
		case AxisInfluenced.Y:
			num = axisTransform.localRotation.eulerAngles.y;
			break;
		case AxisInfluenced.Z:
			num = axisTransform.localRotation.eulerAngles.z;
			break;
		}
		if (num <= 360f && num >= 180f)
		{
			num -= 360f;
		}
		if (num > startAngle - threshold || num < startAngle + threshold)
		{
			float num2 = 0f;
			Vector3 euler = Vector3.zero;
			if (num > startAngle - threshold)
			{
				num2 = num + speed / 100f * Mathf.Abs(num - startAngle) * Time.deltaTime * -1f;
			}
			if (num < startAngle + threshold)
			{
				num2 = num + speed / 100f * Mathf.Abs(num - startAngle) * Time.deltaTime;
			}
			switch (axisInfluenced)
			{
			case AxisInfluenced.X:
				euler = new Vector3(num2, axisTransform.localRotation.eulerAngles.y, axisTransform.localRotation.eulerAngles.z);
				break;
			case AxisInfluenced.Y:
				euler = new Vector3(axisTransform.localRotation.eulerAngles.x, num2, axisTransform.localRotation.eulerAngles.z);
				break;
			case AxisInfluenced.Z:
				euler = new Vector3(axisTransform.localRotation.eulerAngles.x, axisTransform.localRotation.eulerAngles.y, num2);
				break;
			}
			axisTransform.localRotation = Quaternion.Euler(euler);
		}
	}

	private float GetStartAutoStabAngle(Transform axisTransform, AxisInfluenced axisInfluenced)
	{
		float num = 0f;
		if (axisTransform != null)
		{
			switch (axisInfluenced)
			{
			case AxisInfluenced.X:
				num = axisTransform.localRotation.eulerAngles.x;
				break;
			case AxisInfluenced.Y:
				num = axisTransform.localRotation.eulerAngles.y;
				break;
			case AxisInfluenced.Z:
				num = axisTransform.localRotation.eulerAngles.z;
				break;
			}
			if (num <= 360f && num >= 180f)
			{
				num -= 360f;
			}
		}
		return num;
	}

	private float ComputeDeadZone()
	{
		float num = 0f;
		float num2 = Mathf.Max(joystickTouch.magnitude, 0.1f);
		if (restrictArea)
		{
			return Mathf.Max(num2 - deadZone, 0f) / (zoneRadius - touchSize - deadZone) / num2;
		}
		return Mathf.Max(num2 - deadZone, 0f) / (zoneRadius - deadZone) / num2;
	}

	public void ComputeJoystickAnchor()
	{
		ComputeJoystickAnchor(joyAnchor);
	}

	private void ComputeJoystickAnchor(JoystickAnchor anchor)
	{
		float num = 0f;
		if (!restrictArea)
		{
			num = touchSize;
		}
		switch (anchor)
		{
		case JoystickAnchor.UpperLeft:
			anchorPosition = new Vector2(zoneRadius + num, zoneRadius + num);
			break;
		case JoystickAnchor.UpperCenter:
			anchorPosition = new Vector2(VirtualScreen.width / 2f, zoneRadius + num);
			break;
		case JoystickAnchor.UpperRight:
			anchorPosition = new Vector2(VirtualScreen.width - zoneRadius - num, zoneRadius + num);
			break;
		case JoystickAnchor.MiddleLeft:
			anchorPosition = new Vector2(zoneRadius + num, VirtualScreen.height / 2f);
			break;
		case JoystickAnchor.MiddleCenter:
			anchorPosition = new Vector2(VirtualScreen.width / 2f, VirtualScreen.height / 2f);
			break;
		case JoystickAnchor.MiddleRight:
			anchorPosition = new Vector2(VirtualScreen.width - zoneRadius - num, VirtualScreen.height / 2f);
			break;
		case JoystickAnchor.LowerLeft:
			anchorPosition = new Vector2(zoneRadius + num, VirtualScreen.height - zoneRadius - num);
			break;
		case JoystickAnchor.LowerCenter:
			anchorPosition = new Vector2(VirtualScreen.width / 2f, VirtualScreen.height - zoneRadius - num);
			break;
		case JoystickAnchor.LowerRight:
			anchorPosition = new Vector2(VirtualScreen.width - zoneRadius - num, VirtualScreen.height - zoneRadius - num);
			break;
		case JoystickAnchor.None:
			anchorPosition = Vector2.zero;
			break;
		}
		areaRect = new Rect(anchorPosition.x + joystickCenter.x - zoneRadius, anchorPosition.y + joystickCenter.y - zoneRadius, zoneRadius * 2f, zoneRadius * 2f);
		deadRect = new Rect(anchorPosition.x + joystickCenter.x - deadZone, anchorPosition.y + joystickCenter.y - deadZone, deadZone * 2f, deadZone * 2f);
	}

	private void On_TouchStart(Gesture gesture)
	{
		if (!visible || ((gesture.isHoverReservedArea || !dynamicJoystick) && dynamicJoystick) || !isActivated)
		{
			return;
		}
		if (!dynamicJoystick)
		{
			Vector2 vector = new Vector2((anchorPosition.x + joystickCenter.x) * VirtualScreen.xRatio, (VirtualScreen.height - anchorPosition.y - joystickCenter.y) * VirtualScreen.yRatio);
			if ((gesture.position - vector).sqrMagnitude < zoneRadius * VirtualScreen.xRatio * (zoneRadius * VirtualScreen.xRatio))
			{
				joystickIndex = gesture.fingerIndex;
				CreateEvent(MessageName.On_JoystickTouchStart);
			}
		}
		else
		{
			if (virtualJoystick)
			{
				return;
			}
			switch (area)
			{
			case DynamicArea.FullScreen:
				virtualJoystick = true;
				break;
			case DynamicArea.Bottom:
				if (gesture.position.y < (float)(Screen.height / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.Top:
				if (gesture.position.y > (float)(Screen.height / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.Right:
				if (gesture.position.x > (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.Left:
				if (gesture.position.x < (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.TopRight:
				if (gesture.position.y > (float)(Screen.height / 2) && gesture.position.x > (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.TopLeft:
				if (gesture.position.y > (float)(Screen.height / 2) && gesture.position.x < (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.BottomRight:
				if (gesture.position.y < (float)(Screen.height / 2) && gesture.position.x > (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			case DynamicArea.BottomLeft:
				if (gesture.position.y < (float)(Screen.height / 2) && gesture.position.x < (float)(Screen.width / 2))
				{
					virtualJoystick = true;
				}
				break;
			}
			if (virtualJoystick)
			{
				joystickCenter = new Vector2(gesture.position.x / VirtualScreen.xRatio, VirtualScreen.height - gesture.position.y / VirtualScreen.yRatio);
				JoyAnchor = JoystickAnchor.None;
				joystickIndex = gesture.fingerIndex;
			}
		}
	}

	private void On_SimpleTap(Gesture gesture)
	{
		if (visible && ((!gesture.isHoverReservedArea && dynamicJoystick) || !dynamicJoystick) && isActivated && gesture.fingerIndex == joystickIndex)
		{
			CreateEvent(MessageName.On_JoystickTap);
		}
	}

	private void On_DoubleTap(Gesture gesture)
	{
		if (visible && ((!gesture.isHoverReservedArea && dynamicJoystick) || !dynamicJoystick) && isActivated && gesture.fingerIndex == joystickIndex)
		{
			CreateEvent(MessageName.On_JoystickDoubleTap);
		}
	}

	private void On_TouchDown(Gesture gesture)
	{
		if (!visible || ((gesture.isHoverReservedArea || !dynamicJoystick) && dynamicJoystick) || !isActivated)
		{
			return;
		}
		Vector2 vector = new Vector2((anchorPosition.x + joystickCenter.x) * VirtualScreen.xRatio, (VirtualScreen.height - (anchorPosition.y + joystickCenter.y)) * VirtualScreen.yRatio);
		if (gesture.fingerIndex != joystickIndex)
		{
			return;
		}
		if (((gesture.position - vector).sqrMagnitude < zoneRadius * VirtualScreen.xRatio * (zoneRadius * VirtualScreen.xRatio) && resetFingerExit) || !resetFingerExit)
		{
			joystickTouch = new Vector2(gesture.position.x, gesture.position.y) - vector;
			joystickTouch = new Vector2(joystickTouch.x / VirtualScreen.xRatio, joystickTouch.y / VirtualScreen.yRatio);
			if (!enableXaxis)
			{
				joystickTouch.x = 0f;
			}
			if (!enableYaxis)
			{
				joystickTouch.y = 0f;
			}
			if ((joystickTouch / (zoneRadius - touchSizeCoef)).sqrMagnitude > 1f)
			{
				joystickTouch.Normalize();
				joystickTouch *= zoneRadius - touchSizeCoef;
			}
		}
		else
		{
			On_TouchUp(gesture);
		}
	}

	private void On_TouchUp(Gesture gesture)
	{
		if (visible && gesture.fingerIndex == joystickIndex)
		{
			joystickIndex = -1;
			if (dynamicJoystick)
			{
				virtualJoystick = false;
			}
			CreateEvent(MessageName.On_JoystickTouchUp);
		}
	}

	public void On_Manual(Vector2 movement)
	{
		if (!isActivated)
		{
			return;
		}
		if (movement != Vector2.zero)
		{
			if (!virtualJoystick)
			{
				virtualJoystick = true;
				CreateEvent(MessageName.On_JoystickTouchStart);
			}
			joystickIndex = 0;
			joystickTouch.x = movement.x * (areaRect.width / 2f);
			joystickTouch.y = movement.y * (areaRect.height / 2f);
		}
		else if (virtualJoystick)
		{
			virtualJoystick = false;
			joystickIndex = -1;
			CreateEvent(MessageName.On_JoystickTouchUp);
		}
	}
}
