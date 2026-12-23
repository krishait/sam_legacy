using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class EasyTouch : MonoBehaviour
{
	public delegate void TouchCancelHandler(Gesture gesture);

	public delegate void Cancel2FingersHandler(Gesture gesture);

	public delegate void TouchStartHandler(Gesture gesture);

	public delegate void TouchDownHandler(Gesture gesture);

	public delegate void TouchUpHandler(Gesture gesture);

	public delegate void SimpleTapHandler(Gesture gesture);

	public delegate void DoubleTapHandler(Gesture gesture);

	public delegate void LongTapStartHandler(Gesture gesture);

	public delegate void LongTapHandler(Gesture gesture);

	public delegate void LongTapEndHandler(Gesture gesture);

	public delegate void DragStartHandler(Gesture gesture);

	public delegate void DragHandler(Gesture gesture);

	public delegate void DragEndHandler(Gesture gesture);

	public delegate void SwipeStartHandler(Gesture gesture);

	public delegate void SwipeHandler(Gesture gesture);

	public delegate void SwipeEndHandler(Gesture gesture);

	public delegate void TouchStart2FingersHandler(Gesture gesture);

	public delegate void TouchDown2FingersHandler(Gesture gesture);

	public delegate void TouchUp2FingersHandler(Gesture gesture);

	public delegate void SimpleTap2FingersHandler(Gesture gesture);

	public delegate void DoubleTap2FingersHandler(Gesture gesture);

	public delegate void LongTapStart2FingersHandler(Gesture gesture);

	public delegate void LongTap2FingersHandler(Gesture gesture);

	public delegate void LongTapEnd2FingersHandler(Gesture gesture);

	public delegate void TwistHandler(Gesture gesture);

	public delegate void TwistEndHandler(Gesture gesture);

	public delegate void PinchInHandler(Gesture gesture);

	public delegate void PinchOutHandler(Gesture gesture);

	public delegate void PinchEndHandler(Gesture gesture);

	public delegate void DragStart2FingersHandler(Gesture gesture);

	public delegate void Drag2FingersHandler(Gesture gesture);

	public delegate void DragEnd2FingersHandler(Gesture gesture);

	public delegate void SwipeStart2FingersHandler(Gesture gesture);

	public delegate void Swipe2FingersHandler(Gesture gesture);

	public delegate void SwipeEnd2FingersHandler(Gesture gesture);

	public delegate void EasyTouchIsReadyHandler();

	public delegate bool GetCustomPickGameObject(ref Finger finger, bool twoFinger);

	public enum GestureType
	{
		Tap = 0,
		Drag = 1,
		Swipe = 2,
		None = 3,
		LongTap = 4,
		Pinch = 5,
		Twist = 6,
		Cancel = 7,
		Acquisition = 8
	}

	public enum SwipeType
	{
		None = 0,
		Left = 1,
		Right = 2,
		Up = 3,
		Down = 4,
		Other = 5
	}

	public enum PickedType
	{
		None = 0,
		UI = 1,
		Custom = 2
	}

	private enum EventName
	{
		None = 0,
		On_Cancel = 1,
		On_Cancel2Fingers = 2,
		On_TouchStart = 3,
		On_TouchDown = 4,
		On_TouchUp = 5,
		On_SimpleTap = 6,
		On_DoubleTap = 7,
		On_LongTapStart = 8,
		On_LongTap = 9,
		On_LongTapEnd = 10,
		On_DragStart = 11,
		On_Drag = 12,
		On_DragEnd = 13,
		On_SwipeStart = 14,
		On_Swipe = 15,
		On_SwipeEnd = 16,
		On_TouchStart2Fingers = 17,
		On_TouchDown2Fingers = 18,
		On_TouchUp2Fingers = 19,
		On_SimpleTap2Fingers = 20,
		On_DoubleTap2Fingers = 21,
		On_LongTapStart2Fingers = 22,
		On_LongTap2Fingers = 23,
		On_LongTapEnd2Fingers = 24,
		On_Twist = 25,
		On_TwistEnd = 26,
		On_PinchIn = 27,
		On_PinchOut = 28,
		On_PinchEnd = 29,
		On_DragStart2Fingers = 30,
		On_Drag2Fingers = 31,
		On_DragEnd2Fingers = 32,
		On_SwipeStart2Fingers = 33,
		On_Swipe2Fingers = 34,
		On_SwipeEnd2Fingers = 35,
		On_EasyTouchIsReady = 36
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchStartHandler On_JoystickTouchStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchUpHandler On_JoystickTouchUp__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchDownHandler On_JoystickTouchDown__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SimpleTapHandler On_JoystickSimpleTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DoubleTapHandler On_JoystickDoubleTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchCancelHandler On_Cancel__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Cancel2FingersHandler On_Cancel2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchStartHandler On_TouchStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchDownHandler On_TouchDown__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchUpHandler On_TouchUp__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SimpleTapHandler On_SimpleTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DoubleTapHandler On_DoubleTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTapStartHandler On_LongTapStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTapHandler On_LongTap__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTapEndHandler On_LongTapEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DragStartHandler On_DragStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DragHandler On_Drag__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DragEndHandler On_DragEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SwipeStartHandler On_SwipeStart__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SwipeHandler On_Swipe__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SwipeEndHandler On_SwipeEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchStart2FingersHandler On_TouchStart2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchDown2FingersHandler On_TouchDown2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TouchUp2FingersHandler On_TouchUp2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SimpleTap2FingersHandler On_SimpleTap2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DoubleTap2FingersHandler On_DoubleTap2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTapStart2FingersHandler On_LongTapStart2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTap2FingersHandler On_LongTap2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static LongTapEnd2FingersHandler On_LongTapEnd2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TwistHandler On_Twist__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static TwistEndHandler On_TwistEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static PinchInHandler On_PinchIn__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static PinchOutHandler On_PinchOut__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static PinchEndHandler On_PinchEnd__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DragStart2FingersHandler On_DragStart2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Drag2FingersHandler On_Drag2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static DragEnd2FingersHandler On_DragEnd2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SwipeStart2FingersHandler On_SwipeStart2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Swipe2FingersHandler On_Swipe2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static SwipeEnd2FingersHandler On_SwipeEnd2Fingers__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static EasyTouchIsReadyHandler On_EasyTouchIsReady__BackingField;

	public static EasyTouch instance;

	public bool enable = true;

	public bool enableRemote;

	public bool useBroadcastMessage = true;

	public GameObject receiverObject;

	public bool isExtension;

	public bool enable2FingersGesture = true;

	public bool enableTwist = true;

	public bool enablePinch = true;

	public List<ECamera> touchCameras = new List<ECamera>();

	public bool autoSelect;

	public GetCustomPickGameObject customPickHandler;

	public LayerMask pickableLayers;

	public bool enable2D;

	public LayerMask pickableLayers2D;

	public float StationnaryTolerance = 25f;

	public float longTapTime = 1f;

	public float swipeTolerance = 0.85f;

	public float minPinchLength;

	public float minTwistAngle = 1f;

	public bool enabledNGuiMode;

	public LayerMask nGUILayers;

	public List<Camera> nGUICameras = new List<Camera>();

	private bool isStartHoverNGUI;

	public List<Rect> reservedAreas = new List<Rect>();

	public List<Rect> reservedVirtualAreas = new List<Rect>();

	public List<Rect> reservedGuiAreas = new List<Rect>();

	public bool enableReservedArea = true;

	public KeyCode twistKey = KeyCode.LeftAlt;

	public KeyCode swipeKey = KeyCode.LeftControl;

	public bool showGeneral = true;

	public bool showSelect = true;

	public bool showGesture = true;

	public bool showTwoFinger = true;

	public bool showSecondFinger = true;

	private EasyTouchInput input;

	private GestureType complexCurrentGesture = GestureType.None;

	private GestureType oldGesture = GestureType.None;

	private float _startTimeAction;

	private float _joystickStartTimeAction;

	private Finger[] fingers = new Finger[10];

	private Finger[] joystickFingers = new Finger[10];

	private GameObject pickObject2Finger;

	private GameObject oldPickObject2Finger;

	public Texture secondFingerTexture;

	private Vector2 startPosition2Finger;

	private int twoFinger0;

	private int twoFinger1;

	private Vector2 oldStartPosition2Finger;

	private float oldFingerDistance;

	private bool twoFingerDragStart;

	private bool twoFingerSwipeStart;

	private int oldTouchCount;

	private Finger[] tmpArray = new Finger[10];

	public static event TouchStartHandler On_JoystickTouchStart
	{
		add
		{
			TouchStartHandler touchStartHandler = On_JoystickTouchStart__BackingField;
			TouchStartHandler touchStartHandler2;
			do
			{
				touchStartHandler2 = touchStartHandler;
				touchStartHandler = Interlocked.CompareExchange(ref On_JoystickTouchStart__BackingField, (TouchStartHandler)Delegate.Combine(touchStartHandler2, value), touchStartHandler);
			}
			while ((object)touchStartHandler != touchStartHandler2);
		}
		remove
		{
			TouchStartHandler touchStartHandler = On_JoystickTouchStart__BackingField;
			TouchStartHandler touchStartHandler2;
			do
			{
				touchStartHandler2 = touchStartHandler;
				touchStartHandler = Interlocked.CompareExchange(ref On_JoystickTouchStart__BackingField, (TouchStartHandler)Delegate.Remove(touchStartHandler2, value), touchStartHandler);
			}
			while ((object)touchStartHandler != touchStartHandler2);
		}
	}

	public static event TouchUpHandler On_JoystickTouchUp
	{
		add
		{
			TouchUpHandler touchUpHandler = On_JoystickTouchUp__BackingField;
			TouchUpHandler touchUpHandler2;
			do
			{
				touchUpHandler2 = touchUpHandler;
				touchUpHandler = Interlocked.CompareExchange(ref On_JoystickTouchUp__BackingField, (TouchUpHandler)Delegate.Combine(touchUpHandler2, value), touchUpHandler);
			}
			while ((object)touchUpHandler != touchUpHandler2);
		}
		remove
		{
			TouchUpHandler touchUpHandler = On_JoystickTouchUp__BackingField;
			TouchUpHandler touchUpHandler2;
			do
			{
				touchUpHandler2 = touchUpHandler;
				touchUpHandler = Interlocked.CompareExchange(ref On_JoystickTouchUp__BackingField, (TouchUpHandler)Delegate.Remove(touchUpHandler2, value), touchUpHandler);
			}
			while ((object)touchUpHandler != touchUpHandler2);
		}
	}

	public static event TouchDownHandler On_JoystickTouchDown
	{
		add
		{
			TouchDownHandler touchDownHandler = On_JoystickTouchDown__BackingField;
			TouchDownHandler touchDownHandler2;
			do
			{
				touchDownHandler2 = touchDownHandler;
				touchDownHandler = Interlocked.CompareExchange(ref On_JoystickTouchDown__BackingField, (TouchDownHandler)Delegate.Combine(touchDownHandler2, value), touchDownHandler);
			}
			while ((object)touchDownHandler != touchDownHandler2);
		}
		remove
		{
			TouchDownHandler touchDownHandler = On_JoystickTouchDown__BackingField;
			TouchDownHandler touchDownHandler2;
			do
			{
				touchDownHandler2 = touchDownHandler;
				touchDownHandler = Interlocked.CompareExchange(ref On_JoystickTouchDown__BackingField, (TouchDownHandler)Delegate.Remove(touchDownHandler2, value), touchDownHandler);
			}
			while ((object)touchDownHandler != touchDownHandler2);
		}
	}

	public static event SimpleTapHandler On_JoystickSimpleTap
	{
		add
		{
			SimpleTapHandler simpleTapHandler = On_JoystickSimpleTap__BackingField;
			SimpleTapHandler simpleTapHandler2;
			do
			{
				simpleTapHandler2 = simpleTapHandler;
				simpleTapHandler = Interlocked.CompareExchange(ref On_JoystickSimpleTap__BackingField, (SimpleTapHandler)Delegate.Combine(simpleTapHandler2, value), simpleTapHandler);
			}
			while ((object)simpleTapHandler != simpleTapHandler2);
		}
		remove
		{
			SimpleTapHandler simpleTapHandler = On_JoystickSimpleTap__BackingField;
			SimpleTapHandler simpleTapHandler2;
			do
			{
				simpleTapHandler2 = simpleTapHandler;
				simpleTapHandler = Interlocked.CompareExchange(ref On_JoystickSimpleTap__BackingField, (SimpleTapHandler)Delegate.Remove(simpleTapHandler2, value), simpleTapHandler);
			}
			while ((object)simpleTapHandler != simpleTapHandler2);
		}
	}

	public static event DoubleTapHandler On_JoystickDoubleTap
	{
		add
		{
			DoubleTapHandler doubleTapHandler = On_JoystickDoubleTap__BackingField;
			DoubleTapHandler doubleTapHandler2;
			do
			{
				doubleTapHandler2 = doubleTapHandler;
				doubleTapHandler = Interlocked.CompareExchange(ref On_JoystickDoubleTap__BackingField, (DoubleTapHandler)Delegate.Combine(doubleTapHandler2, value), doubleTapHandler);
			}
			while ((object)doubleTapHandler != doubleTapHandler2);
		}
		remove
		{
			DoubleTapHandler doubleTapHandler = On_JoystickDoubleTap__BackingField;
			DoubleTapHandler doubleTapHandler2;
			do
			{
				doubleTapHandler2 = doubleTapHandler;
				doubleTapHandler = Interlocked.CompareExchange(ref On_JoystickDoubleTap__BackingField, (DoubleTapHandler)Delegate.Remove(doubleTapHandler2, value), doubleTapHandler);
			}
			while ((object)doubleTapHandler != doubleTapHandler2);
		}
	}

	public static event TouchCancelHandler On_Cancel
	{
		add
		{
			TouchCancelHandler touchCancelHandler = On_Cancel__BackingField;
			TouchCancelHandler touchCancelHandler2;
			do
			{
				touchCancelHandler2 = touchCancelHandler;
				touchCancelHandler = Interlocked.CompareExchange(ref On_Cancel__BackingField, (TouchCancelHandler)Delegate.Combine(touchCancelHandler2, value), touchCancelHandler);
			}
			while ((object)touchCancelHandler != touchCancelHandler2);
		}
		remove
		{
			TouchCancelHandler touchCancelHandler = On_Cancel__BackingField;
			TouchCancelHandler touchCancelHandler2;
			do
			{
				touchCancelHandler2 = touchCancelHandler;
				touchCancelHandler = Interlocked.CompareExchange(ref On_Cancel__BackingField, (TouchCancelHandler)Delegate.Remove(touchCancelHandler2, value), touchCancelHandler);
			}
			while ((object)touchCancelHandler != touchCancelHandler2);
		}
	}

	public static event Cancel2FingersHandler On_Cancel2Fingers
	{
		add
		{
			Cancel2FingersHandler cancel2FingersHandler = On_Cancel2Fingers__BackingField;
			Cancel2FingersHandler cancel2FingersHandler2;
			do
			{
				cancel2FingersHandler2 = cancel2FingersHandler;
				cancel2FingersHandler = Interlocked.CompareExchange(ref On_Cancel2Fingers__BackingField, (Cancel2FingersHandler)Delegate.Combine(cancel2FingersHandler2, value), cancel2FingersHandler);
			}
			while ((object)cancel2FingersHandler != cancel2FingersHandler2);
		}
		remove
		{
			Cancel2FingersHandler cancel2FingersHandler = On_Cancel2Fingers__BackingField;
			Cancel2FingersHandler cancel2FingersHandler2;
			do
			{
				cancel2FingersHandler2 = cancel2FingersHandler;
				cancel2FingersHandler = Interlocked.CompareExchange(ref On_Cancel2Fingers__BackingField, (Cancel2FingersHandler)Delegate.Remove(cancel2FingersHandler2, value), cancel2FingersHandler);
			}
			while ((object)cancel2FingersHandler != cancel2FingersHandler2);
		}
	}

	public static event TouchStartHandler On_TouchStart
	{
		add
		{
			TouchStartHandler touchStartHandler = On_TouchStart__BackingField;
			TouchStartHandler touchStartHandler2;
			do
			{
				touchStartHandler2 = touchStartHandler;
				touchStartHandler = Interlocked.CompareExchange(ref On_TouchStart__BackingField, (TouchStartHandler)Delegate.Combine(touchStartHandler2, value), touchStartHandler);
			}
			while ((object)touchStartHandler != touchStartHandler2);
		}
		remove
		{
			TouchStartHandler touchStartHandler = On_TouchStart__BackingField;
			TouchStartHandler touchStartHandler2;
			do
			{
				touchStartHandler2 = touchStartHandler;
				touchStartHandler = Interlocked.CompareExchange(ref On_TouchStart__BackingField, (TouchStartHandler)Delegate.Remove(touchStartHandler2, value), touchStartHandler);
			}
			while ((object)touchStartHandler != touchStartHandler2);
		}
	}

	public static event TouchDownHandler On_TouchDown
	{
		add
		{
			TouchDownHandler touchDownHandler = On_TouchDown__BackingField;
			TouchDownHandler touchDownHandler2;
			do
			{
				touchDownHandler2 = touchDownHandler;
				touchDownHandler = Interlocked.CompareExchange(ref On_TouchDown__BackingField, (TouchDownHandler)Delegate.Combine(touchDownHandler2, value), touchDownHandler);
			}
			while ((object)touchDownHandler != touchDownHandler2);
		}
		remove
		{
			TouchDownHandler touchDownHandler = On_TouchDown__BackingField;
			TouchDownHandler touchDownHandler2;
			do
			{
				touchDownHandler2 = touchDownHandler;
				touchDownHandler = Interlocked.CompareExchange(ref On_TouchDown__BackingField, (TouchDownHandler)Delegate.Remove(touchDownHandler2, value), touchDownHandler);
			}
			while ((object)touchDownHandler != touchDownHandler2);
		}
	}

	public static event TouchUpHandler On_TouchUp
	{
		add
		{
			TouchUpHandler touchUpHandler = On_TouchUp__BackingField;
			TouchUpHandler touchUpHandler2;
			do
			{
				touchUpHandler2 = touchUpHandler;
				touchUpHandler = Interlocked.CompareExchange(ref On_TouchUp__BackingField, (TouchUpHandler)Delegate.Combine(touchUpHandler2, value), touchUpHandler);
			}
			while ((object)touchUpHandler != touchUpHandler2);
		}
		remove
		{
			TouchUpHandler touchUpHandler = On_TouchUp__BackingField;
			TouchUpHandler touchUpHandler2;
			do
			{
				touchUpHandler2 = touchUpHandler;
				touchUpHandler = Interlocked.CompareExchange(ref On_TouchUp__BackingField, (TouchUpHandler)Delegate.Remove(touchUpHandler2, value), touchUpHandler);
			}
			while ((object)touchUpHandler != touchUpHandler2);
		}
	}

	public static event SimpleTapHandler On_SimpleTap
	{
		add
		{
			SimpleTapHandler simpleTapHandler = On_SimpleTap__BackingField;
			SimpleTapHandler simpleTapHandler2;
			do
			{
				simpleTapHandler2 = simpleTapHandler;
				simpleTapHandler = Interlocked.CompareExchange(ref On_SimpleTap__BackingField, (SimpleTapHandler)Delegate.Combine(simpleTapHandler2, value), simpleTapHandler);
			}
			while ((object)simpleTapHandler != simpleTapHandler2);
		}
		remove
		{
			SimpleTapHandler simpleTapHandler = On_SimpleTap__BackingField;
			SimpleTapHandler simpleTapHandler2;
			do
			{
				simpleTapHandler2 = simpleTapHandler;
				simpleTapHandler = Interlocked.CompareExchange(ref On_SimpleTap__BackingField, (SimpleTapHandler)Delegate.Remove(simpleTapHandler2, value), simpleTapHandler);
			}
			while ((object)simpleTapHandler != simpleTapHandler2);
		}
	}

	public static event DoubleTapHandler On_DoubleTap
	{
		add
		{
			DoubleTapHandler doubleTapHandler = On_DoubleTap__BackingField;
			DoubleTapHandler doubleTapHandler2;
			do
			{
				doubleTapHandler2 = doubleTapHandler;
				doubleTapHandler = Interlocked.CompareExchange(ref On_DoubleTap__BackingField, (DoubleTapHandler)Delegate.Combine(doubleTapHandler2, value), doubleTapHandler);
			}
			while ((object)doubleTapHandler != doubleTapHandler2);
		}
		remove
		{
			DoubleTapHandler doubleTapHandler = On_DoubleTap__BackingField;
			DoubleTapHandler doubleTapHandler2;
			do
			{
				doubleTapHandler2 = doubleTapHandler;
				doubleTapHandler = Interlocked.CompareExchange(ref On_DoubleTap__BackingField, (DoubleTapHandler)Delegate.Remove(doubleTapHandler2, value), doubleTapHandler);
			}
			while ((object)doubleTapHandler != doubleTapHandler2);
		}
	}

	public static event LongTapStartHandler On_LongTapStart
	{
		add
		{
			LongTapStartHandler longTapStartHandler = On_LongTapStart__BackingField;
			LongTapStartHandler longTapStartHandler2;
			do
			{
				longTapStartHandler2 = longTapStartHandler;
				longTapStartHandler = Interlocked.CompareExchange(ref On_LongTapStart__BackingField, (LongTapStartHandler)Delegate.Combine(longTapStartHandler2, value), longTapStartHandler);
			}
			while ((object)longTapStartHandler != longTapStartHandler2);
		}
		remove
		{
			LongTapStartHandler longTapStartHandler = On_LongTapStart__BackingField;
			LongTapStartHandler longTapStartHandler2;
			do
			{
				longTapStartHandler2 = longTapStartHandler;
				longTapStartHandler = Interlocked.CompareExchange(ref On_LongTapStart__BackingField, (LongTapStartHandler)Delegate.Remove(longTapStartHandler2, value), longTapStartHandler);
			}
			while ((object)longTapStartHandler != longTapStartHandler2);
		}
	}

	public static event LongTapHandler On_LongTap
	{
		add
		{
			LongTapHandler longTapHandler = On_LongTap__BackingField;
			LongTapHandler longTapHandler2;
			do
			{
				longTapHandler2 = longTapHandler;
				longTapHandler = Interlocked.CompareExchange(ref On_LongTap__BackingField, (LongTapHandler)Delegate.Combine(longTapHandler2, value), longTapHandler);
			}
			while ((object)longTapHandler != longTapHandler2);
		}
		remove
		{
			LongTapHandler longTapHandler = On_LongTap__BackingField;
			LongTapHandler longTapHandler2;
			do
			{
				longTapHandler2 = longTapHandler;
				longTapHandler = Interlocked.CompareExchange(ref On_LongTap__BackingField, (LongTapHandler)Delegate.Remove(longTapHandler2, value), longTapHandler);
			}
			while ((object)longTapHandler != longTapHandler2);
		}
	}

	public static event LongTapEndHandler On_LongTapEnd
	{
		add
		{
			LongTapEndHandler longTapEndHandler = On_LongTapEnd__BackingField;
			LongTapEndHandler longTapEndHandler2;
			do
			{
				longTapEndHandler2 = longTapEndHandler;
				longTapEndHandler = Interlocked.CompareExchange(ref On_LongTapEnd__BackingField, (LongTapEndHandler)Delegate.Combine(longTapEndHandler2, value), longTapEndHandler);
			}
			while ((object)longTapEndHandler != longTapEndHandler2);
		}
		remove
		{
			LongTapEndHandler longTapEndHandler = On_LongTapEnd__BackingField;
			LongTapEndHandler longTapEndHandler2;
			do
			{
				longTapEndHandler2 = longTapEndHandler;
				longTapEndHandler = Interlocked.CompareExchange(ref On_LongTapEnd__BackingField, (LongTapEndHandler)Delegate.Remove(longTapEndHandler2, value), longTapEndHandler);
			}
			while ((object)longTapEndHandler != longTapEndHandler2);
		}
	}

	public static event DragStartHandler On_DragStart
	{
		add
		{
			DragStartHandler dragStartHandler = On_DragStart__BackingField;
			DragStartHandler dragStartHandler2;
			do
			{
				dragStartHandler2 = dragStartHandler;
				dragStartHandler = Interlocked.CompareExchange(ref On_DragStart__BackingField, (DragStartHandler)Delegate.Combine(dragStartHandler2, value), dragStartHandler);
			}
			while ((object)dragStartHandler != dragStartHandler2);
		}
		remove
		{
			DragStartHandler dragStartHandler = On_DragStart__BackingField;
			DragStartHandler dragStartHandler2;
			do
			{
				dragStartHandler2 = dragStartHandler;
				dragStartHandler = Interlocked.CompareExchange(ref On_DragStart__BackingField, (DragStartHandler)Delegate.Remove(dragStartHandler2, value), dragStartHandler);
			}
			while ((object)dragStartHandler != dragStartHandler2);
		}
	}

	public static event DragHandler On_Drag
	{
		add
		{
			DragHandler dragHandler = On_Drag__BackingField;
			DragHandler dragHandler2;
			do
			{
				dragHandler2 = dragHandler;
				dragHandler = Interlocked.CompareExchange(ref On_Drag__BackingField, (DragHandler)Delegate.Combine(dragHandler2, value), dragHandler);
			}
			while ((object)dragHandler != dragHandler2);
		}
		remove
		{
			DragHandler dragHandler = On_Drag__BackingField;
			DragHandler dragHandler2;
			do
			{
				dragHandler2 = dragHandler;
				dragHandler = Interlocked.CompareExchange(ref On_Drag__BackingField, (DragHandler)Delegate.Remove(dragHandler2, value), dragHandler);
			}
			while ((object)dragHandler != dragHandler2);
		}
	}

	public static event DragEndHandler On_DragEnd
	{
		add
		{
			DragEndHandler dragEndHandler = On_DragEnd__BackingField;
			DragEndHandler dragEndHandler2;
			do
			{
				dragEndHandler2 = dragEndHandler;
				dragEndHandler = Interlocked.CompareExchange(ref On_DragEnd__BackingField, (DragEndHandler)Delegate.Combine(dragEndHandler2, value), dragEndHandler);
			}
			while ((object)dragEndHandler != dragEndHandler2);
		}
		remove
		{
			DragEndHandler dragEndHandler = On_DragEnd__BackingField;
			DragEndHandler dragEndHandler2;
			do
			{
				dragEndHandler2 = dragEndHandler;
				dragEndHandler = Interlocked.CompareExchange(ref On_DragEnd__BackingField, (DragEndHandler)Delegate.Remove(dragEndHandler2, value), dragEndHandler);
			}
			while ((object)dragEndHandler != dragEndHandler2);
		}
	}

	public static event SwipeStartHandler On_SwipeStart
	{
		add
		{
			SwipeStartHandler swipeStartHandler = On_SwipeStart__BackingField;
			SwipeStartHandler swipeStartHandler2;
			do
			{
				swipeStartHandler2 = swipeStartHandler;
				swipeStartHandler = Interlocked.CompareExchange(ref On_SwipeStart__BackingField, (SwipeStartHandler)Delegate.Combine(swipeStartHandler2, value), swipeStartHandler);
			}
			while ((object)swipeStartHandler != swipeStartHandler2);
		}
		remove
		{
			SwipeStartHandler swipeStartHandler = On_SwipeStart__BackingField;
			SwipeStartHandler swipeStartHandler2;
			do
			{
				swipeStartHandler2 = swipeStartHandler;
				swipeStartHandler = Interlocked.CompareExchange(ref On_SwipeStart__BackingField, (SwipeStartHandler)Delegate.Remove(swipeStartHandler2, value), swipeStartHandler);
			}
			while ((object)swipeStartHandler != swipeStartHandler2);
		}
	}

	public static event SwipeHandler On_Swipe
	{
		add
		{
			SwipeHandler swipeHandler = On_Swipe__BackingField;
			SwipeHandler swipeHandler2;
			do
			{
				swipeHandler2 = swipeHandler;
				swipeHandler = Interlocked.CompareExchange(ref On_Swipe__BackingField, (SwipeHandler)Delegate.Combine(swipeHandler2, value), swipeHandler);
			}
			while ((object)swipeHandler != swipeHandler2);
		}
		remove
		{
			SwipeHandler swipeHandler = On_Swipe__BackingField;
			SwipeHandler swipeHandler2;
			do
			{
				swipeHandler2 = swipeHandler;
				swipeHandler = Interlocked.CompareExchange(ref On_Swipe__BackingField, (SwipeHandler)Delegate.Remove(swipeHandler2, value), swipeHandler);
			}
			while ((object)swipeHandler != swipeHandler2);
		}
	}

	public static event SwipeEndHandler On_SwipeEnd
	{
		add
		{
			SwipeEndHandler swipeEndHandler = On_SwipeEnd__BackingField;
			SwipeEndHandler swipeEndHandler2;
			do
			{
				swipeEndHandler2 = swipeEndHandler;
				swipeEndHandler = Interlocked.CompareExchange(ref On_SwipeEnd__BackingField, (SwipeEndHandler)Delegate.Combine(swipeEndHandler2, value), swipeEndHandler);
			}
			while ((object)swipeEndHandler != swipeEndHandler2);
		}
		remove
		{
			SwipeEndHandler swipeEndHandler = On_SwipeEnd__BackingField;
			SwipeEndHandler swipeEndHandler2;
			do
			{
				swipeEndHandler2 = swipeEndHandler;
				swipeEndHandler = Interlocked.CompareExchange(ref On_SwipeEnd__BackingField, (SwipeEndHandler)Delegate.Remove(swipeEndHandler2, value), swipeEndHandler);
			}
			while ((object)swipeEndHandler != swipeEndHandler2);
		}
	}

	public static event TouchStart2FingersHandler On_TouchStart2Fingers
	{
		add
		{
			TouchStart2FingersHandler touchStart2FingersHandler = On_TouchStart2Fingers__BackingField;
			TouchStart2FingersHandler touchStart2FingersHandler2;
			do
			{
				touchStart2FingersHandler2 = touchStart2FingersHandler;
				touchStart2FingersHandler = Interlocked.CompareExchange(ref On_TouchStart2Fingers__BackingField, (TouchStart2FingersHandler)Delegate.Combine(touchStart2FingersHandler2, value), touchStart2FingersHandler);
			}
			while ((object)touchStart2FingersHandler != touchStart2FingersHandler2);
		}
		remove
		{
			TouchStart2FingersHandler touchStart2FingersHandler = On_TouchStart2Fingers__BackingField;
			TouchStart2FingersHandler touchStart2FingersHandler2;
			do
			{
				touchStart2FingersHandler2 = touchStart2FingersHandler;
				touchStart2FingersHandler = Interlocked.CompareExchange(ref On_TouchStart2Fingers__BackingField, (TouchStart2FingersHandler)Delegate.Remove(touchStart2FingersHandler2, value), touchStart2FingersHandler);
			}
			while ((object)touchStart2FingersHandler != touchStart2FingersHandler2);
		}
	}

	public static event TouchDown2FingersHandler On_TouchDown2Fingers
	{
		add
		{
			TouchDown2FingersHandler touchDown2FingersHandler = On_TouchDown2Fingers__BackingField;
			TouchDown2FingersHandler touchDown2FingersHandler2;
			do
			{
				touchDown2FingersHandler2 = touchDown2FingersHandler;
				touchDown2FingersHandler = Interlocked.CompareExchange(ref On_TouchDown2Fingers__BackingField, (TouchDown2FingersHandler)Delegate.Combine(touchDown2FingersHandler2, value), touchDown2FingersHandler);
			}
			while ((object)touchDown2FingersHandler != touchDown2FingersHandler2);
		}
		remove
		{
			TouchDown2FingersHandler touchDown2FingersHandler = On_TouchDown2Fingers__BackingField;
			TouchDown2FingersHandler touchDown2FingersHandler2;
			do
			{
				touchDown2FingersHandler2 = touchDown2FingersHandler;
				touchDown2FingersHandler = Interlocked.CompareExchange(ref On_TouchDown2Fingers__BackingField, (TouchDown2FingersHandler)Delegate.Remove(touchDown2FingersHandler2, value), touchDown2FingersHandler);
			}
			while ((object)touchDown2FingersHandler != touchDown2FingersHandler2);
		}
	}

	public static event TouchUp2FingersHandler On_TouchUp2Fingers
	{
		add
		{
			TouchUp2FingersHandler touchUp2FingersHandler = On_TouchUp2Fingers__BackingField;
			TouchUp2FingersHandler touchUp2FingersHandler2;
			do
			{
				touchUp2FingersHandler2 = touchUp2FingersHandler;
				touchUp2FingersHandler = Interlocked.CompareExchange(ref On_TouchUp2Fingers__BackingField, (TouchUp2FingersHandler)Delegate.Combine(touchUp2FingersHandler2, value), touchUp2FingersHandler);
			}
			while ((object)touchUp2FingersHandler != touchUp2FingersHandler2);
		}
		remove
		{
			TouchUp2FingersHandler touchUp2FingersHandler = On_TouchUp2Fingers__BackingField;
			TouchUp2FingersHandler touchUp2FingersHandler2;
			do
			{
				touchUp2FingersHandler2 = touchUp2FingersHandler;
				touchUp2FingersHandler = Interlocked.CompareExchange(ref On_TouchUp2Fingers__BackingField, (TouchUp2FingersHandler)Delegate.Remove(touchUp2FingersHandler2, value), touchUp2FingersHandler);
			}
			while ((object)touchUp2FingersHandler != touchUp2FingersHandler2);
		}
	}

	public static event SimpleTap2FingersHandler On_SimpleTap2Fingers
	{
		add
		{
			SimpleTap2FingersHandler simpleTap2FingersHandler = On_SimpleTap2Fingers__BackingField;
			SimpleTap2FingersHandler simpleTap2FingersHandler2;
			do
			{
				simpleTap2FingersHandler2 = simpleTap2FingersHandler;
				simpleTap2FingersHandler = Interlocked.CompareExchange(ref On_SimpleTap2Fingers__BackingField, (SimpleTap2FingersHandler)Delegate.Combine(simpleTap2FingersHandler2, value), simpleTap2FingersHandler);
			}
			while ((object)simpleTap2FingersHandler != simpleTap2FingersHandler2);
		}
		remove
		{
			SimpleTap2FingersHandler simpleTap2FingersHandler = On_SimpleTap2Fingers__BackingField;
			SimpleTap2FingersHandler simpleTap2FingersHandler2;
			do
			{
				simpleTap2FingersHandler2 = simpleTap2FingersHandler;
				simpleTap2FingersHandler = Interlocked.CompareExchange(ref On_SimpleTap2Fingers__BackingField, (SimpleTap2FingersHandler)Delegate.Remove(simpleTap2FingersHandler2, value), simpleTap2FingersHandler);
			}
			while ((object)simpleTap2FingersHandler != simpleTap2FingersHandler2);
		}
	}

	public static event DoubleTap2FingersHandler On_DoubleTap2Fingers
	{
		add
		{
			DoubleTap2FingersHandler doubleTap2FingersHandler = On_DoubleTap2Fingers__BackingField;
			DoubleTap2FingersHandler doubleTap2FingersHandler2;
			do
			{
				doubleTap2FingersHandler2 = doubleTap2FingersHandler;
				doubleTap2FingersHandler = Interlocked.CompareExchange(ref On_DoubleTap2Fingers__BackingField, (DoubleTap2FingersHandler)Delegate.Combine(doubleTap2FingersHandler2, value), doubleTap2FingersHandler);
			}
			while ((object)doubleTap2FingersHandler != doubleTap2FingersHandler2);
		}
		remove
		{
			DoubleTap2FingersHandler doubleTap2FingersHandler = On_DoubleTap2Fingers__BackingField;
			DoubleTap2FingersHandler doubleTap2FingersHandler2;
			do
			{
				doubleTap2FingersHandler2 = doubleTap2FingersHandler;
				doubleTap2FingersHandler = Interlocked.CompareExchange(ref On_DoubleTap2Fingers__BackingField, (DoubleTap2FingersHandler)Delegate.Remove(doubleTap2FingersHandler2, value), doubleTap2FingersHandler);
			}
			while ((object)doubleTap2FingersHandler != doubleTap2FingersHandler2);
		}
	}

	public static event LongTapStart2FingersHandler On_LongTapStart2Fingers
	{
		add
		{
			LongTapStart2FingersHandler longTapStart2FingersHandler = On_LongTapStart2Fingers__BackingField;
			LongTapStart2FingersHandler longTapStart2FingersHandler2;
			do
			{
				longTapStart2FingersHandler2 = longTapStart2FingersHandler;
				longTapStart2FingersHandler = Interlocked.CompareExchange(ref On_LongTapStart2Fingers__BackingField, (LongTapStart2FingersHandler)Delegate.Combine(longTapStart2FingersHandler2, value), longTapStart2FingersHandler);
			}
			while ((object)longTapStart2FingersHandler != longTapStart2FingersHandler2);
		}
		remove
		{
			LongTapStart2FingersHandler longTapStart2FingersHandler = On_LongTapStart2Fingers__BackingField;
			LongTapStart2FingersHandler longTapStart2FingersHandler2;
			do
			{
				longTapStart2FingersHandler2 = longTapStart2FingersHandler;
				longTapStart2FingersHandler = Interlocked.CompareExchange(ref On_LongTapStart2Fingers__BackingField, (LongTapStart2FingersHandler)Delegate.Remove(longTapStart2FingersHandler2, value), longTapStart2FingersHandler);
			}
			while ((object)longTapStart2FingersHandler != longTapStart2FingersHandler2);
		}
	}

	public static event LongTap2FingersHandler On_LongTap2Fingers
	{
		add
		{
			LongTap2FingersHandler longTap2FingersHandler = On_LongTap2Fingers__BackingField;
			LongTap2FingersHandler longTap2FingersHandler2;
			do
			{
				longTap2FingersHandler2 = longTap2FingersHandler;
				longTap2FingersHandler = Interlocked.CompareExchange(ref On_LongTap2Fingers__BackingField, (LongTap2FingersHandler)Delegate.Combine(longTap2FingersHandler2, value), longTap2FingersHandler);
			}
			while ((object)longTap2FingersHandler != longTap2FingersHandler2);
		}
		remove
		{
			LongTap2FingersHandler longTap2FingersHandler = On_LongTap2Fingers__BackingField;
			LongTap2FingersHandler longTap2FingersHandler2;
			do
			{
				longTap2FingersHandler2 = longTap2FingersHandler;
				longTap2FingersHandler = Interlocked.CompareExchange(ref On_LongTap2Fingers__BackingField, (LongTap2FingersHandler)Delegate.Remove(longTap2FingersHandler2, value), longTap2FingersHandler);
			}
			while ((object)longTap2FingersHandler != longTap2FingersHandler2);
		}
	}

	public static event LongTapEnd2FingersHandler On_LongTapEnd2Fingers
	{
		add
		{
			LongTapEnd2FingersHandler longTapEnd2FingersHandler = On_LongTapEnd2Fingers__BackingField;
			LongTapEnd2FingersHandler longTapEnd2FingersHandler2;
			do
			{
				longTapEnd2FingersHandler2 = longTapEnd2FingersHandler;
				longTapEnd2FingersHandler = Interlocked.CompareExchange(ref On_LongTapEnd2Fingers__BackingField, (LongTapEnd2FingersHandler)Delegate.Combine(longTapEnd2FingersHandler2, value), longTapEnd2FingersHandler);
			}
			while ((object)longTapEnd2FingersHandler != longTapEnd2FingersHandler2);
		}
		remove
		{
			LongTapEnd2FingersHandler longTapEnd2FingersHandler = On_LongTapEnd2Fingers__BackingField;
			LongTapEnd2FingersHandler longTapEnd2FingersHandler2;
			do
			{
				longTapEnd2FingersHandler2 = longTapEnd2FingersHandler;
				longTapEnd2FingersHandler = Interlocked.CompareExchange(ref On_LongTapEnd2Fingers__BackingField, (LongTapEnd2FingersHandler)Delegate.Remove(longTapEnd2FingersHandler2, value), longTapEnd2FingersHandler);
			}
			while ((object)longTapEnd2FingersHandler != longTapEnd2FingersHandler2);
		}
	}

	public static event TwistHandler On_Twist
	{
		add
		{
			TwistHandler twistHandler = On_Twist__BackingField;
			TwistHandler twistHandler2;
			do
			{
				twistHandler2 = twistHandler;
				twistHandler = Interlocked.CompareExchange(ref On_Twist__BackingField, (TwistHandler)Delegate.Combine(twistHandler2, value), twistHandler);
			}
			while ((object)twistHandler != twistHandler2);
		}
		remove
		{
			TwistHandler twistHandler = On_Twist__BackingField;
			TwistHandler twistHandler2;
			do
			{
				twistHandler2 = twistHandler;
				twistHandler = Interlocked.CompareExchange(ref On_Twist__BackingField, (TwistHandler)Delegate.Remove(twistHandler2, value), twistHandler);
			}
			while ((object)twistHandler != twistHandler2);
		}
	}

	public static event TwistEndHandler On_TwistEnd
	{
		add
		{
			TwistEndHandler twistEndHandler = On_TwistEnd__BackingField;
			TwistEndHandler twistEndHandler2;
			do
			{
				twistEndHandler2 = twistEndHandler;
				twistEndHandler = Interlocked.CompareExchange(ref On_TwistEnd__BackingField, (TwistEndHandler)Delegate.Combine(twistEndHandler2, value), twistEndHandler);
			}
			while ((object)twistEndHandler != twistEndHandler2);
		}
		remove
		{
			TwistEndHandler twistEndHandler = On_TwistEnd__BackingField;
			TwistEndHandler twistEndHandler2;
			do
			{
				twistEndHandler2 = twistEndHandler;
				twistEndHandler = Interlocked.CompareExchange(ref On_TwistEnd__BackingField, (TwistEndHandler)Delegate.Remove(twistEndHandler2, value), twistEndHandler);
			}
			while ((object)twistEndHandler != twistEndHandler2);
		}
	}

	public static event PinchInHandler On_PinchIn
	{
		add
		{
			PinchInHandler pinchInHandler = On_PinchIn__BackingField;
			PinchInHandler pinchInHandler2;
			do
			{
				pinchInHandler2 = pinchInHandler;
				pinchInHandler = Interlocked.CompareExchange(ref On_PinchIn__BackingField, (PinchInHandler)Delegate.Combine(pinchInHandler2, value), pinchInHandler);
			}
			while ((object)pinchInHandler != pinchInHandler2);
		}
		remove
		{
			PinchInHandler pinchInHandler = On_PinchIn__BackingField;
			PinchInHandler pinchInHandler2;
			do
			{
				pinchInHandler2 = pinchInHandler;
				pinchInHandler = Interlocked.CompareExchange(ref On_PinchIn__BackingField, (PinchInHandler)Delegate.Remove(pinchInHandler2, value), pinchInHandler);
			}
			while ((object)pinchInHandler != pinchInHandler2);
		}
	}

	public static event PinchOutHandler On_PinchOut
	{
		add
		{
			PinchOutHandler pinchOutHandler = On_PinchOut__BackingField;
			PinchOutHandler pinchOutHandler2;
			do
			{
				pinchOutHandler2 = pinchOutHandler;
				pinchOutHandler = Interlocked.CompareExchange(ref On_PinchOut__BackingField, (PinchOutHandler)Delegate.Combine(pinchOutHandler2, value), pinchOutHandler);
			}
			while ((object)pinchOutHandler != pinchOutHandler2);
		}
		remove
		{
			PinchOutHandler pinchOutHandler = On_PinchOut__BackingField;
			PinchOutHandler pinchOutHandler2;
			do
			{
				pinchOutHandler2 = pinchOutHandler;
				pinchOutHandler = Interlocked.CompareExchange(ref On_PinchOut__BackingField, (PinchOutHandler)Delegate.Remove(pinchOutHandler2, value), pinchOutHandler);
			}
			while ((object)pinchOutHandler != pinchOutHandler2);
		}
	}

	public static event PinchEndHandler On_PinchEnd
	{
		add
		{
			PinchEndHandler pinchEndHandler = On_PinchEnd__BackingField;
			PinchEndHandler pinchEndHandler2;
			do
			{
				pinchEndHandler2 = pinchEndHandler;
				pinchEndHandler = Interlocked.CompareExchange(ref On_PinchEnd__BackingField, (PinchEndHandler)Delegate.Combine(pinchEndHandler2, value), pinchEndHandler);
			}
			while ((object)pinchEndHandler != pinchEndHandler2);
		}
		remove
		{
			PinchEndHandler pinchEndHandler = On_PinchEnd__BackingField;
			PinchEndHandler pinchEndHandler2;
			do
			{
				pinchEndHandler2 = pinchEndHandler;
				pinchEndHandler = Interlocked.CompareExchange(ref On_PinchEnd__BackingField, (PinchEndHandler)Delegate.Remove(pinchEndHandler2, value), pinchEndHandler);
			}
			while ((object)pinchEndHandler != pinchEndHandler2);
		}
	}

	public static event DragStart2FingersHandler On_DragStart2Fingers
	{
		add
		{
			DragStart2FingersHandler dragStart2FingersHandler = On_DragStart2Fingers__BackingField;
			DragStart2FingersHandler dragStart2FingersHandler2;
			do
			{
				dragStart2FingersHandler2 = dragStart2FingersHandler;
				dragStart2FingersHandler = Interlocked.CompareExchange(ref On_DragStart2Fingers__BackingField, (DragStart2FingersHandler)Delegate.Combine(dragStart2FingersHandler2, value), dragStart2FingersHandler);
			}
			while ((object)dragStart2FingersHandler != dragStart2FingersHandler2);
		}
		remove
		{
			DragStart2FingersHandler dragStart2FingersHandler = On_DragStart2Fingers__BackingField;
			DragStart2FingersHandler dragStart2FingersHandler2;
			do
			{
				dragStart2FingersHandler2 = dragStart2FingersHandler;
				dragStart2FingersHandler = Interlocked.CompareExchange(ref On_DragStart2Fingers__BackingField, (DragStart2FingersHandler)Delegate.Remove(dragStart2FingersHandler2, value), dragStart2FingersHandler);
			}
			while ((object)dragStart2FingersHandler != dragStart2FingersHandler2);
		}
	}

	public static event Drag2FingersHandler On_Drag2Fingers
	{
		add
		{
			Drag2FingersHandler drag2FingersHandler = On_Drag2Fingers__BackingField;
			Drag2FingersHandler drag2FingersHandler2;
			do
			{
				drag2FingersHandler2 = drag2FingersHandler;
				drag2FingersHandler = Interlocked.CompareExchange(ref On_Drag2Fingers__BackingField, (Drag2FingersHandler)Delegate.Combine(drag2FingersHandler2, value), drag2FingersHandler);
			}
			while ((object)drag2FingersHandler != drag2FingersHandler2);
		}
		remove
		{
			Drag2FingersHandler drag2FingersHandler = On_Drag2Fingers__BackingField;
			Drag2FingersHandler drag2FingersHandler2;
			do
			{
				drag2FingersHandler2 = drag2FingersHandler;
				drag2FingersHandler = Interlocked.CompareExchange(ref On_Drag2Fingers__BackingField, (Drag2FingersHandler)Delegate.Remove(drag2FingersHandler2, value), drag2FingersHandler);
			}
			while ((object)drag2FingersHandler != drag2FingersHandler2);
		}
	}

	public static event DragEnd2FingersHandler On_DragEnd2Fingers
	{
		add
		{
			DragEnd2FingersHandler dragEnd2FingersHandler = On_DragEnd2Fingers__BackingField;
			DragEnd2FingersHandler dragEnd2FingersHandler2;
			do
			{
				dragEnd2FingersHandler2 = dragEnd2FingersHandler;
				dragEnd2FingersHandler = Interlocked.CompareExchange(ref On_DragEnd2Fingers__BackingField, (DragEnd2FingersHandler)Delegate.Combine(dragEnd2FingersHandler2, value), dragEnd2FingersHandler);
			}
			while ((object)dragEnd2FingersHandler != dragEnd2FingersHandler2);
		}
		remove
		{
			DragEnd2FingersHandler dragEnd2FingersHandler = On_DragEnd2Fingers__BackingField;
			DragEnd2FingersHandler dragEnd2FingersHandler2;
			do
			{
				dragEnd2FingersHandler2 = dragEnd2FingersHandler;
				dragEnd2FingersHandler = Interlocked.CompareExchange(ref On_DragEnd2Fingers__BackingField, (DragEnd2FingersHandler)Delegate.Remove(dragEnd2FingersHandler2, value), dragEnd2FingersHandler);
			}
			while ((object)dragEnd2FingersHandler != dragEnd2FingersHandler2);
		}
	}

	public static event SwipeStart2FingersHandler On_SwipeStart2Fingers
	{
		add
		{
			SwipeStart2FingersHandler swipeStart2FingersHandler = On_SwipeStart2Fingers__BackingField;
			SwipeStart2FingersHandler swipeStart2FingersHandler2;
			do
			{
				swipeStart2FingersHandler2 = swipeStart2FingersHandler;
				swipeStart2FingersHandler = Interlocked.CompareExchange(ref On_SwipeStart2Fingers__BackingField, (SwipeStart2FingersHandler)Delegate.Combine(swipeStart2FingersHandler2, value), swipeStart2FingersHandler);
			}
			while ((object)swipeStart2FingersHandler != swipeStart2FingersHandler2);
		}
		remove
		{
			SwipeStart2FingersHandler swipeStart2FingersHandler = On_SwipeStart2Fingers__BackingField;
			SwipeStart2FingersHandler swipeStart2FingersHandler2;
			do
			{
				swipeStart2FingersHandler2 = swipeStart2FingersHandler;
				swipeStart2FingersHandler = Interlocked.CompareExchange(ref On_SwipeStart2Fingers__BackingField, (SwipeStart2FingersHandler)Delegate.Remove(swipeStart2FingersHandler2, value), swipeStart2FingersHandler);
			}
			while ((object)swipeStart2FingersHandler != swipeStart2FingersHandler2);
		}
	}

	public static event Swipe2FingersHandler On_Swipe2Fingers
	{
		add
		{
			Swipe2FingersHandler swipe2FingersHandler = On_Swipe2Fingers__BackingField;
			Swipe2FingersHandler swipe2FingersHandler2;
			do
			{
				swipe2FingersHandler2 = swipe2FingersHandler;
				swipe2FingersHandler = Interlocked.CompareExchange(ref On_Swipe2Fingers__BackingField, (Swipe2FingersHandler)Delegate.Combine(swipe2FingersHandler2, value), swipe2FingersHandler);
			}
			while ((object)swipe2FingersHandler != swipe2FingersHandler2);
		}
		remove
		{
			Swipe2FingersHandler swipe2FingersHandler = On_Swipe2Fingers__BackingField;
			Swipe2FingersHandler swipe2FingersHandler2;
			do
			{
				swipe2FingersHandler2 = swipe2FingersHandler;
				swipe2FingersHandler = Interlocked.CompareExchange(ref On_Swipe2Fingers__BackingField, (Swipe2FingersHandler)Delegate.Remove(swipe2FingersHandler2, value), swipe2FingersHandler);
			}
			while ((object)swipe2FingersHandler != swipe2FingersHandler2);
		}
	}

	public static event SwipeEnd2FingersHandler On_SwipeEnd2Fingers
	{
		add
		{
			SwipeEnd2FingersHandler swipeEnd2FingersHandler = On_SwipeEnd2Fingers__BackingField;
			SwipeEnd2FingersHandler swipeEnd2FingersHandler2;
			do
			{
				swipeEnd2FingersHandler2 = swipeEnd2FingersHandler;
				swipeEnd2FingersHandler = Interlocked.CompareExchange(ref On_SwipeEnd2Fingers__BackingField, (SwipeEnd2FingersHandler)Delegate.Combine(swipeEnd2FingersHandler2, value), swipeEnd2FingersHandler);
			}
			while ((object)swipeEnd2FingersHandler != swipeEnd2FingersHandler2);
		}
		remove
		{
			SwipeEnd2FingersHandler swipeEnd2FingersHandler = On_SwipeEnd2Fingers__BackingField;
			SwipeEnd2FingersHandler swipeEnd2FingersHandler2;
			do
			{
				swipeEnd2FingersHandler2 = swipeEnd2FingersHandler;
				swipeEnd2FingersHandler = Interlocked.CompareExchange(ref On_SwipeEnd2Fingers__BackingField, (SwipeEnd2FingersHandler)Delegate.Remove(swipeEnd2FingersHandler2, value), swipeEnd2FingersHandler);
			}
			while ((object)swipeEnd2FingersHandler != swipeEnd2FingersHandler2);
		}
	}

	public static event EasyTouchIsReadyHandler On_EasyTouchIsReady
	{
		add
		{
			EasyTouchIsReadyHandler easyTouchIsReadyHandler = On_EasyTouchIsReady__BackingField;
			EasyTouchIsReadyHandler easyTouchIsReadyHandler2;
			do
			{
				easyTouchIsReadyHandler2 = easyTouchIsReadyHandler;
				easyTouchIsReadyHandler = Interlocked.CompareExchange(ref On_EasyTouchIsReady__BackingField, (EasyTouchIsReadyHandler)Delegate.Combine(easyTouchIsReadyHandler2, value), easyTouchIsReadyHandler);
			}
			while ((object)easyTouchIsReadyHandler != easyTouchIsReadyHandler2);
		}
		remove
		{
			EasyTouchIsReadyHandler easyTouchIsReadyHandler = On_EasyTouchIsReady__BackingField;
			EasyTouchIsReadyHandler easyTouchIsReadyHandler2;
			do
			{
				easyTouchIsReadyHandler2 = easyTouchIsReadyHandler;
				easyTouchIsReadyHandler = Interlocked.CompareExchange(ref On_EasyTouchIsReady__BackingField, (EasyTouchIsReadyHandler)Delegate.Remove(easyTouchIsReadyHandler2, value), easyTouchIsReadyHandler);
			}
			while ((object)easyTouchIsReadyHandler != easyTouchIsReadyHandler2);
		}
	}

	public EasyTouch()
	{
		enable = true;
		useBroadcastMessage = false;
		enable2FingersGesture = true;
		enableTwist = true;
		enablePinch = true;
		autoSelect = false;
		customPickHandler = null;
		StationnaryTolerance = 25f;
		longTapTime = 1f;
		swipeTolerance = 0.85f;
		minPinchLength = 0f;
		minTwistAngle = 1f;
	}

	private void OnEnable()
	{
		if (Application.isPlaying && Application.isEditor)
		{
			InitEasyTouch();
		}
	}

	private void Start()
	{
		int num = touchCameras.FindIndex((ECamera c) => c.camera == Camera.main);
		if (num < 0)
		{
			touchCameras.Add(new ECamera(Camera.main, false));
		}
		InitEasyTouch();
		RaiseReadyEvent();
	}

	private void InitEasyTouch()
	{
		input = new EasyTouchInput();
		if (instance == null)
		{
			instance = this;
		}
	}

	private void OnDrawGizmos()
	{
	}

	private void Update()
	{
		if (enable && instance == this)
		{
			UpdateJoystick();
			UpdateEasyTouch();
		}
	}

	private void UpdateJoystick()
	{
		int touchCount = input.TouchCount(true);
		UpdateTouches(true, touchCount, true);
		for (int i = 0; i < 10; i++)
		{
			if (joystickFingers[i] != null)
			{
				OneFinger(i, true);
			}
		}
	}

	private void UpdateEasyTouch()
	{
		int num = input.TouchCount(false);
		if (oldTouchCount == 2 && num != 2 && num > 0)
		{
			CreateGesture2Finger(EventName.On_Cancel2Fingers, Vector2.zero, Vector2.zero, Vector2.zero, 0f, SwipeType.None, 0f, Vector2.zero, 0f, 0f, 0f);
		}
		UpdateTouches(true, num, false);
		oldPickObject2Finger = pickObject2Finger;
		if (enable2FingersGesture)
		{
			if (num == 2)
			{
				TwoFinger();
			}
			else
			{
				complexCurrentGesture = GestureType.None;
				pickObject2Finger = null;
				twoFingerSwipeStart = false;
				twoFingerDragStart = false;
			}
		}
		for (int i = 0; i < 10; i++)
		{
			if (fingers[i] != null)
			{
				OneFinger(i, false);
			}
		}
		oldTouchCount = num;
	}

	private void UpdateTouches(bool realTouch, int touchCount, bool isJoystick)
	{
		Finger[] array = ((!isJoystick) ? fingers : joystickFingers);
		array.CopyTo(tmpArray, 0);
		if (realTouch || enableRemote)
		{
			ResetTouches(isJoystick);
			for (int i = 0; i < touchCount; i++)
			{
				if (array == null)
				{
					break;
				}
				if (i >= array.Length)
				{
					break;
				}
				Touch touch = EasyTouchInput.GetTouch(i, isJoystick);
				for (int j = 0; j < 10; j++)
				{
					if (array[i] != null)
					{
						break;
					}
					if (tmpArray[j] != null && tmpArray[j].fingerIndex == touch.fingerId)
					{
						array[i] = tmpArray[j];
					}
				}
				bool isNew = (array[i] == null);
				if (isNew)
				{
					array[i] = new Finger();
					array[i].fingerIndex = touch.fingerId;
					array[i].gesture = GestureType.None;
					array[i].phase = TouchPhase.Began;
				}
				else
				{
					array[i].phase = touch.phase;
				}
				array[i].position = touch.position;
				if (isNew || touch.phase == TouchPhase.Began || !array[i].hasPrevTouchPosition)
				{
					array[i].deltaPosition = Vector2.zero;
					array[i].prevTouchPosition = touch.position;
					array[i].hasPrevTouchPosition = true;
				}
				else
				{
					array[i].deltaPosition = touch.position - array[i].prevTouchPosition;
					array[i].prevTouchPosition = touch.position;
				}
				float dt = (Time.deltaTime > 0f) ? Time.deltaTime : 0.016f;
				array[i].deltaTime = dt;
				array[i].deltaTimeFrame = dt;
				array[i].tapCount = touch.tapCount;
				array[i].touchCount = touchCount;
			}
		}
		else
		{
			for (int k = 0; k < touchCount; k++)
			{
				array[k] = input.GetMouseTouch(k, array[k], isJoystick);
				array[k].touchCount = touchCount;
			}
		}
	}

	private void ResetTouches(bool isJoystick)
	{
		Finger[] array = ((!isJoystick) ? fingers : joystickFingers);
		for (int i = 0; i < 10; i++)
		{
			array[i] = null;
		}
	}

	private void OneFinger(int fingerIndex, bool isJoystick)
	{
		Finger[] array = ((!isJoystick) ? fingers : joystickFingers);
		float num = 0f;
		if (array[fingerIndex].gesture == GestureType.None)
		{
			if (isJoystick)
			{
				_joystickStartTimeAction = Time.realtimeSinceStartup;
			}
			else
			{
				_startTimeAction = Time.realtimeSinceStartup;
			}
			array[fingerIndex].gesture = GestureType.Acquisition;
			array[fingerIndex].startPosition = array[fingerIndex].position;
			GetPickedGameObject(ref array[fingerIndex]);
			CreateGesture(fingerIndex, EventName.On_TouchStart, array[fingerIndex], 0f, SwipeType.None, 0f, Vector2.zero, isJoystick);
		}
		num = ((!isJoystick) ? (Time.realtimeSinceStartup - _startTimeAction) : (Time.realtimeSinceStartup - _joystickStartTimeAction));
		if (array[fingerIndex].phase == TouchPhase.Canceled)
		{
			array[fingerIndex].gesture = GestureType.Cancel;
		}
		if (array[fingerIndex].phase != TouchPhase.Ended && array[fingerIndex].phase != TouchPhase.Canceled)
		{
			if (array[fingerIndex].phase == TouchPhase.Stationary && num >= longTapTime && array[fingerIndex].gesture == GestureType.Acquisition)
			{
				array[fingerIndex].gesture = GestureType.LongTap;
				CreateGesture(fingerIndex, EventName.On_LongTapStart, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
			}
			if ((array[fingerIndex].gesture == GestureType.Acquisition || array[fingerIndex].gesture == GestureType.LongTap) && !FingerInTolerance(array[fingerIndex]))
			{
				if (array[fingerIndex].gesture == GestureType.LongTap)
				{
					array[fingerIndex].gesture = GestureType.Cancel;
					CreateGesture(fingerIndex, EventName.On_LongTapEnd, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
					array[fingerIndex].gesture = GestureType.None;
				}
				else if ((bool)array[fingerIndex].pickedObject)
				{
					array[fingerIndex].gesture = GestureType.Drag;
					CreateGesture(fingerIndex, EventName.On_DragStart, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				}
				else
				{
					array[fingerIndex].gesture = GestureType.Swipe;
					CreateGesture(fingerIndex, EventName.On_SwipeStart, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				}
			}
			EventName eventName = EventName.None;
			switch (array[fingerIndex].gesture)
			{
			case GestureType.LongTap:
				eventName = EventName.On_LongTap;
				break;
			case GestureType.Drag:
				eventName = EventName.On_Drag;
				break;
			case GestureType.Swipe:
				eventName = EventName.On_Swipe;
				break;
			}
			SwipeType swipe = SwipeType.None;
			if (eventName != EventName.None)
			{
				swipe = GetSwipe(new Vector2(0f, 0f), array[fingerIndex].deltaPosition);
				CreateGesture(fingerIndex, eventName, array[fingerIndex], num, swipe, 0f, array[fingerIndex].deltaPosition, isJoystick);
			}
			CreateGesture(fingerIndex, EventName.On_TouchDown, array[fingerIndex], num, swipe, 0f, array[fingerIndex].deltaPosition, isJoystick);
			return;
		}
		bool flag = true;
		switch (array[fingerIndex].gesture)
		{
		case GestureType.Acquisition:
		{
			if (FingerInTolerance(array[fingerIndex]))
			{
				if (array[fingerIndex].tapCount < 2)
				{
					CreateGesture(fingerIndex, EventName.On_SimpleTap, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				}
				else
				{
					CreateGesture(fingerIndex, EventName.On_DoubleTap, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				}
				break;
			}
			SwipeType swipe2 = GetSwipe(new Vector2(0f, 0f), array[fingerIndex].deltaPosition);
			if ((bool)array[fingerIndex].pickedObject)
			{
				CreateGesture(fingerIndex, EventName.On_DragStart, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				CreateGesture(fingerIndex, EventName.On_Drag, array[fingerIndex], num, swipe2, 0f, array[fingerIndex].deltaPosition, isJoystick);
				CreateGesture(fingerIndex, EventName.On_DragEnd, array[fingerIndex], num, GetSwipe(array[fingerIndex].startPosition, array[fingerIndex].position), (array[fingerIndex].startPosition - array[fingerIndex].position).magnitude, array[fingerIndex].position - array[fingerIndex].startPosition, isJoystick);
			}
			else
			{
				CreateGesture(fingerIndex, EventName.On_SwipeStart, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
				CreateGesture(fingerIndex, EventName.On_Swipe, array[fingerIndex], num, swipe2, 0f, array[fingerIndex].deltaPosition, isJoystick);
				CreateGesture(fingerIndex, EventName.On_SwipeEnd, array[fingerIndex], num, GetSwipe(array[fingerIndex].startPosition, array[fingerIndex].position), (array[fingerIndex].position - array[fingerIndex].startPosition).magnitude, array[fingerIndex].position - array[fingerIndex].startPosition, isJoystick);
			}
			break;
		}
		case GestureType.LongTap:
			CreateGesture(fingerIndex, EventName.On_LongTapEnd, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
			break;
		case GestureType.Drag:
			CreateGesture(fingerIndex, EventName.On_DragEnd, array[fingerIndex], num, GetSwipe(array[fingerIndex].startPosition, array[fingerIndex].position), (array[fingerIndex].startPosition - array[fingerIndex].position).magnitude, array[fingerIndex].position - array[fingerIndex].startPosition, isJoystick);
			break;
		case GestureType.Swipe:
			CreateGesture(fingerIndex, EventName.On_SwipeEnd, array[fingerIndex], num, GetSwipe(array[fingerIndex].startPosition, array[fingerIndex].position), (array[fingerIndex].position - array[fingerIndex].startPosition).magnitude, array[fingerIndex].position - array[fingerIndex].startPosition, isJoystick);
			break;
		case GestureType.Cancel:
			CreateGesture(fingerIndex, EventName.On_Cancel, array[fingerIndex], 0f, SwipeType.None, 0f, Vector2.zero, isJoystick);
			break;
		}
		if (flag)
		{
			CreateGesture(fingerIndex, EventName.On_TouchUp, array[fingerIndex], num, SwipeType.None, 0f, Vector2.zero, isJoystick);
			array[fingerIndex] = null;
		}
	}

	private void CreateGesture(int touchIndex, EventName message, Finger finger, float actionTime, SwipeType swipe, float swipeLength, Vector2 swipeVector, bool isJoystick)
	{
		Finger[] array = ((!isJoystick) ? fingers : joystickFingers);
		if (array != null && array[touchIndex] != null)
		{
			Gesture gesture = new Gesture();
			gesture.fingerIndex = finger.fingerIndex;
			gesture.touchCount = finger.touchCount;
			gesture.startPosition = finger.startPosition;
			gesture.position = finger.position;
			gesture.deltaPosition = finger.deltaPosition;
			gesture.actionTime = actionTime;
			gesture.deltaTime = finger.deltaTime;
			gesture.deltaTimeFrame = finger.deltaTimeFrame;
			gesture.swipe = swipe;
			gesture.swipeLength = swipeLength;
			gesture.swipeVector = swipeVector;
			gesture.deltaPinch = 0f;
			gesture.twistAngle = 0f;
			gesture.pickObject = finger.pickedObject;
			gesture.otherReceiver = receiverObject;
			gesture.isHoverReservedArea = IsTouchReservedArea(touchIndex, isJoystick);
			gesture.pickedObjType = array[touchIndex].pickedObjType;
			gesture.pickCamera = finger.pickedCamera;
			gesture.isGuiCamera = finger.isGuiCamera;
			if (useBroadcastMessage)
			{
				SendGesture(message, gesture);
			}
			if (!useBroadcastMessage || isExtension)
			{
				RaiseEvent(message, gesture, isJoystick);
			}
		}
	}

	private void SendGesture(EventName message, Gesture gesture)
	{
		if (useBroadcastMessage)
		{
			if (receiverObject != null && receiverObject != gesture.pickObject)
			{
				receiverObject.SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
			}
			if ((bool)gesture.pickObject)
			{
				gesture.pickObject.SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	private void TwoFinger()
	{
		float actionTime = 0f;
		bool flag = false;
		Vector2 zero = Vector2.zero;
		Vector2 zero2 = Vector2.zero;
		float num = 0f;
		if (complexCurrentGesture == GestureType.None)
		{
			twoFinger0 = GetTwoFinger(-1);
			twoFinger1 = GetTwoFinger(twoFinger0);
			_startTimeAction = Time.realtimeSinceStartup;
			complexCurrentGesture = GestureType.Tap;
			fingers[twoFinger0].complexStartPosition = fingers[twoFinger0].position;
			fingers[twoFinger1].complexStartPosition = fingers[twoFinger1].position;
			fingers[twoFinger0].oldPosition = fingers[twoFinger0].position;
			fingers[twoFinger1].oldPosition = fingers[twoFinger1].position;
			oldFingerDistance = Mathf.Abs(Vector2.Distance(fingers[twoFinger0].position, fingers[twoFinger1].position));
			startPosition2Finger = new Vector2((fingers[twoFinger0].position.x + fingers[twoFinger1].position.x) / 2f, (fingers[twoFinger0].position.y + fingers[twoFinger1].position.y) / 2f);
			oldStartPosition2Finger = startPosition2Finger;
			zero2 = Vector2.zero;
			if (GetPickedGameObject(ref fingers[twoFinger0], true))
			{
				GetPickedGameObject(ref fingers[twoFinger1], true);
				if (fingers[twoFinger0].pickedObject != fingers[twoFinger1].pickedObject)
				{
					pickObject2Finger = null;
					fingers[twoFinger0].pickedObject = null;
					fingers[twoFinger1].pickedObject = null;
					fingers[twoFinger0].pickedObjType = PickedType.None;
					fingers[twoFinger1].pickedObjType = PickedType.None;
					fingers[twoFinger0].isGuiCamera = false;
					fingers[twoFinger1].isGuiCamera = false;
					fingers[twoFinger0].pickedCamera = null;
					fingers[twoFinger1].pickedCamera = null;
				}
				else
				{
					pickObject2Finger = fingers[twoFinger0].pickedObject;
				}
			}
			else
			{
				pickObject2Finger = null;
			}
			CreateGesture2Finger(EventName.On_TouchStart2Fingers, startPosition2Finger, startPosition2Finger, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, 0f, 0f, oldFingerDistance);
		}
		actionTime = Time.realtimeSinceStartup - _startTimeAction;
		zero = new Vector2((fingers[twoFinger0].position.x + fingers[twoFinger1].position.x) / 2f, (fingers[twoFinger0].position.y + fingers[twoFinger1].position.y) / 2f);
		zero2 = zero - oldStartPosition2Finger;
		num = Mathf.Abs(Vector2.Distance(fingers[twoFinger0].position, fingers[twoFinger1].position));
		if (fingers[twoFinger0].phase == TouchPhase.Canceled || fingers[twoFinger1].phase == TouchPhase.Canceled)
		{
			complexCurrentGesture = GestureType.Cancel;
		}
		if (fingers[twoFinger0].phase != TouchPhase.Ended && fingers[twoFinger1].phase != TouchPhase.Ended && complexCurrentGesture != GestureType.Cancel)
		{
			if (complexCurrentGesture == GestureType.Tap && actionTime >= longTapTime && FingerInTolerance(fingers[twoFinger0]) && FingerInTolerance(fingers[twoFinger1]))
			{
				complexCurrentGesture = GestureType.LongTap;
				CreateGesture2Finger(EventName.On_LongTapStart2Fingers, startPosition2Finger, zero, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, 0f, 0f, num);
			}
			if (!FingerInTolerance(fingers[twoFinger0]) || !FingerInTolerance(fingers[twoFinger1]))
			{
				flag = true;
			}
			if (flag)
			{
				float num2 = Vector2.Dot(fingers[twoFinger0].deltaPosition.normalized, fingers[twoFinger1].deltaPosition.normalized);
				if (enablePinch && num != oldFingerDistance)
				{
					if (Mathf.Abs(num - oldFingerDistance) >= minPinchLength)
					{
						complexCurrentGesture = GestureType.Pinch;
					}
					if (complexCurrentGesture == GestureType.Pinch)
					{
						if (num < oldFingerDistance)
						{
							if (oldGesture != GestureType.Pinch)
							{
								CreateStateEnd2Fingers(oldGesture, startPosition2Finger, zero, zero2, actionTime, false, num);
								_startTimeAction = Time.realtimeSinceStartup;
							}
							CreateGesture2Finger(EventName.On_PinchIn, startPosition2Finger, zero, zero2, actionTime, GetSwipe(fingers[twoFinger0].complexStartPosition, fingers[twoFinger0].position), 0f, Vector2.zero, 0f, Mathf.Abs(num - oldFingerDistance), num);
							complexCurrentGesture = GestureType.Pinch;
						}
						else if (num > oldFingerDistance)
						{
							if (oldGesture != GestureType.Pinch)
							{
								CreateStateEnd2Fingers(oldGesture, startPosition2Finger, zero, zero2, actionTime, false, num);
								_startTimeAction = Time.realtimeSinceStartup;
							}
							CreateGesture2Finger(EventName.On_PinchOut, startPosition2Finger, zero, zero2, actionTime, GetSwipe(fingers[twoFinger0].complexStartPosition, fingers[twoFinger0].position), 0f, Vector2.zero, 0f, Mathf.Abs(num - oldFingerDistance), num);
							complexCurrentGesture = GestureType.Pinch;
						}
					}
				}
				if (enableTwist)
				{
					if (Mathf.Abs(TwistAngle()) > minTwistAngle)
					{
						if (complexCurrentGesture != GestureType.Twist)
						{
							CreateStateEnd2Fingers(complexCurrentGesture, startPosition2Finger, zero, zero2, actionTime, false, num);
							_startTimeAction = Time.realtimeSinceStartup;
						}
						complexCurrentGesture = GestureType.Twist;
					}
					if (complexCurrentGesture == GestureType.Twist)
					{
						CreateGesture2Finger(EventName.On_Twist, startPosition2Finger, zero, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, TwistAngle(), 0f, num);
					}
					fingers[twoFinger0].oldPosition = fingers[twoFinger0].position;
					fingers[twoFinger1].oldPosition = fingers[twoFinger1].position;
				}
				if (num2 > 0f)
				{
					if ((bool)pickObject2Finger && !twoFingerDragStart)
					{
						if (complexCurrentGesture != GestureType.Tap)
						{
							CreateStateEnd2Fingers(complexCurrentGesture, startPosition2Finger, zero, zero2, actionTime, false, num);
							_startTimeAction = Time.realtimeSinceStartup;
						}
						CreateGesture2Finger(EventName.On_DragStart2Fingers, startPosition2Finger, zero, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, 0f, 0f, num);
						twoFingerDragStart = true;
					}
					else if (!pickObject2Finger && !twoFingerSwipeStart)
					{
						if (complexCurrentGesture != GestureType.Tap)
						{
							CreateStateEnd2Fingers(complexCurrentGesture, startPosition2Finger, zero, zero2, actionTime, false, num);
							_startTimeAction = Time.realtimeSinceStartup;
						}
						CreateGesture2Finger(EventName.On_SwipeStart2Fingers, startPosition2Finger, zero, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, 0f, 0f, num);
						twoFingerSwipeStart = true;
					}
				}
				else if (num2 < 0f)
				{
					twoFingerDragStart = false;
					twoFingerSwipeStart = false;
				}
				if (twoFingerDragStart)
				{
					CreateGesture2Finger(EventName.On_Drag2Fingers, startPosition2Finger, zero, zero2, actionTime, GetSwipe(oldStartPosition2Finger, zero), 0f, zero2, 0f, 0f, num);
				}
				if (twoFingerSwipeStart)
				{
					CreateGesture2Finger(EventName.On_Swipe2Fingers, startPosition2Finger, zero, zero2, actionTime, GetSwipe(oldStartPosition2Finger, zero), 0f, zero2, 0f, 0f, num);
				}
			}
			else if (complexCurrentGesture == GestureType.LongTap)
			{
				CreateGesture2Finger(EventName.On_LongTap2Fingers, startPosition2Finger, zero, zero2, actionTime, SwipeType.None, 0f, Vector2.zero, 0f, 0f, num);
			}
			CreateGesture2Finger(EventName.On_TouchDown2Fingers, startPosition2Finger, zero, zero2, actionTime, GetSwipe(oldStartPosition2Finger, zero), 0f, zero2, 0f, 0f, num);
			oldFingerDistance = num;
			oldStartPosition2Finger = zero;
			oldGesture = complexCurrentGesture;
		}
		else
		{
			CreateStateEnd2Fingers(complexCurrentGesture, startPosition2Finger, zero, zero2, actionTime, true, num);
			complexCurrentGesture = GestureType.None;
			pickObject2Finger = null;
			twoFingerSwipeStart = false;
			twoFingerDragStart = false;
		}
	}

	private int GetTwoFinger(int index)
	{
		int i = index + 1;
		bool flag = false;
		for (; i < 10; i++)
		{
			if (flag)
			{
				break;
			}
			if (fingers[i] != null && i >= index)
			{
				flag = true;
			}
		}
		return i - 1;
	}

	private void CreateStateEnd2Fingers(GestureType gesture, Vector2 startPosition, Vector2 position, Vector2 deltaPosition, float time, bool realEnd, float fingerDistance)
	{
		switch (gesture)
		{
		case GestureType.Tap:
			if (fingers[twoFinger0].tapCount < 2 && fingers[twoFinger1].tapCount < 2)
			{
				CreateGesture2Finger(EventName.On_SimpleTap2Fingers, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
			}
			else
			{
				CreateGesture2Finger(EventName.On_DoubleTap2Fingers, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
			}
			break;
		case GestureType.LongTap:
			CreateGesture2Finger(EventName.On_LongTapEnd2Fingers, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
			break;
		case GestureType.Pinch:
			CreateGesture2Finger(EventName.On_PinchEnd, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
			break;
		case GestureType.Twist:
			CreateGesture2Finger(EventName.On_TwistEnd, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
			break;
		}
		if (realEnd)
		{
			if (twoFingerDragStart)
			{
				CreateGesture2Finger(EventName.On_DragEnd2Fingers, startPosition, position, deltaPosition, time, GetSwipe(startPosition, position), (position - startPosition).magnitude, position - startPosition, 0f, 0f, fingerDistance);
			}
			if (twoFingerSwipeStart)
			{
				CreateGesture2Finger(EventName.On_SwipeEnd2Fingers, startPosition, position, deltaPosition, time, GetSwipe(startPosition, position), (position - startPosition).magnitude, position - startPosition, 0f, 0f, fingerDistance);
			}
			CreateGesture2Finger(EventName.On_TouchUp2Fingers, startPosition, position, deltaPosition, time, SwipeType.None, 0f, Vector2.zero, 0f, 0f, fingerDistance);
		}
	}

	private void CreateGesture2Finger(EventName message, Vector2 startPosition, Vector2 position, Vector2 deltaPosition, float actionTime, SwipeType swipe, float swipeLength, Vector2 swipeVector, float twist, float pinch, float twoDistance)
	{
		if (fingers != null && fingers.Length >= 2 && fingers[twoFinger0] != null && fingers[twoFinger1] != null)
		{
			Gesture gesture = new Gesture();
			gesture.touchCount = 2;
			gesture.fingerIndex = -1;
			gesture.startPosition = startPosition;
			gesture.position = position;
			gesture.deltaPosition = deltaPosition;
			gesture.actionTime = actionTime;
			if (fingers[twoFinger0] != null)
			{
				gesture.deltaTime = fingers[twoFinger0].deltaTime;
				gesture.deltaTimeFrame = fingers[twoFinger0].deltaTimeFrame;
			}
			else if (fingers[twoFinger1] != null)
			{
				gesture.deltaTime = fingers[twoFinger1].deltaTime;
				gesture.deltaTimeFrame = fingers[twoFinger1].deltaTimeFrame;
			}
			else
			{
				gesture.deltaTime = 0f;
				gesture.deltaTimeFrame = 0f;
			}
			gesture.swipe = swipe;
			gesture.swipeLength = swipeLength;
			gesture.swipeVector = swipeVector;
			gesture.deltaPinch = pinch;
			gesture.twistAngle = twist;
			gesture.twoFingerDistance = twoDistance;
			if (fingers[twoFinger0] != null)
			{
				gesture.pickCamera = fingers[twoFinger0].pickedCamera;
				gesture.isGuiCamera = fingers[twoFinger0].isGuiCamera;
			}
			else if (fingers[twoFinger1] != null)
			{
				gesture.pickCamera = fingers[twoFinger1].pickedCamera;
				gesture.isGuiCamera = fingers[twoFinger1].isGuiCamera;
			}
			if (message != EventName.On_Cancel2Fingers)
			{
				gesture.pickObject = pickObject2Finger;
			}
			else
			{
				gesture.pickObject = oldPickObject2Finger;
			}
			gesture.otherReceiver = receiverObject;
			if (fingers[twoFinger0] != null)
			{
				gesture.isHoverReservedArea = IsTouchReservedArea(twoFinger0, false);
			}
			if (fingers[twoFinger1] != null)
			{
				gesture.isHoverReservedArea = gesture.isHoverReservedArea || IsTouchReservedArea(twoFinger1, false);
			}
			gesture.pickedObjType = ((fingers[twoFinger0].pickedObjType == PickedType.None) ? fingers[twoFinger1].pickedObjType : fingers[twoFinger0].pickedObjType);
			if (useBroadcastMessage)
			{
				SendGesture2Finger(message, gesture);
			}
			else
			{
				RaiseEvent(message, gesture, false);
			}
		}
	}

	private void SendGesture2Finger(EventName message, Gesture gesture)
	{
		if (receiverObject != null && receiverObject != gesture.pickObject)
		{
			receiverObject.SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
		}
		if (gesture.pickObject != null)
		{
			gesture.pickObject.SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			SendMessage(message.ToString(), gesture, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void RaiseReadyEvent()
	{
		if (useBroadcastMessage)
		{
			if (receiverObject != null)
			{
				base.gameObject.SendMessage("On_EasyTouchIsReady", SendMessageOptions.DontRequireReceiver);
			}
		}
		else if (On_EasyTouchIsReady__BackingField != null)
		{
			On_EasyTouchIsReady__BackingField();
		}
	}

	private void RaiseEvent(EventName evnt, Gesture gesture, bool isJoysticEvent)
	{
		if (isJoysticEvent)
		{
			switch (evnt)
			{
			case EventName.On_TouchStart:
				if (On_JoystickTouchStart__BackingField != null)
				{
					On_JoystickTouchStart__BackingField(gesture);
				}
				break;
			case EventName.On_TouchDown:
				if (On_JoystickTouchDown__BackingField != null)
				{
					On_JoystickTouchDown__BackingField(gesture);
				}
				break;
			case EventName.On_TouchUp:
				if (On_JoystickTouchUp__BackingField != null)
				{
					On_JoystickTouchUp__BackingField(gesture);
				}
				break;
			case EventName.On_SimpleTap:
				if (On_JoystickSimpleTap__BackingField != null)
				{
					On_JoystickSimpleTap__BackingField(gesture);
				}
				break;
			case EventName.On_DoubleTap:
				if (On_JoystickDoubleTap__BackingField != null)
				{
					On_JoystickDoubleTap__BackingField(gesture);
				}
				break;
			}
			return;
		}
		switch (evnt)
		{
		case EventName.On_Cancel:
			if (On_Cancel__BackingField != null)
			{
				On_Cancel__BackingField(gesture);
			}
			break;
		case EventName.On_Cancel2Fingers:
			if (On_Cancel2Fingers__BackingField != null)
			{
				On_Cancel2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_TouchStart:
			if (On_TouchStart__BackingField != null)
			{
				On_TouchStart__BackingField(gesture);
			}
			break;
		case EventName.On_TouchDown:
			if (On_TouchDown__BackingField != null)
			{
				On_TouchDown__BackingField(gesture);
			}
			break;
		case EventName.On_TouchUp:
			if (On_TouchUp__BackingField != null)
			{
				On_TouchUp__BackingField(gesture);
			}
			break;
		case EventName.On_SimpleTap:
			if (On_SimpleTap__BackingField != null)
			{
				On_SimpleTap__BackingField(gesture);
			}
			break;
		case EventName.On_DoubleTap:
			if (On_DoubleTap__BackingField != null)
			{
				On_DoubleTap__BackingField(gesture);
			}
			break;
		case EventName.On_LongTapStart:
			if (On_LongTapStart__BackingField != null)
			{
				On_LongTapStart__BackingField(gesture);
			}
			break;
		case EventName.On_LongTap:
			if (On_LongTap__BackingField != null)
			{
				On_LongTap__BackingField(gesture);
			}
			break;
		case EventName.On_LongTapEnd:
			if (On_LongTapEnd__BackingField != null)
			{
				On_LongTapEnd__BackingField(gesture);
			}
			break;
		case EventName.On_DragStart:
			if (On_DragStart__BackingField != null)
			{
				On_DragStart__BackingField(gesture);
			}
			break;
		case EventName.On_Drag:
			if (On_Drag__BackingField != null)
			{
				On_Drag__BackingField(gesture);
			}
			break;
		case EventName.On_DragEnd:
			if (On_DragEnd__BackingField != null)
			{
				On_DragEnd__BackingField(gesture);
			}
			break;
		case EventName.On_SwipeStart:
			if (On_SwipeStart__BackingField != null)
			{
				On_SwipeStart__BackingField(gesture);
			}
			break;
		case EventName.On_Swipe:
			if (On_Swipe__BackingField != null)
			{
				On_Swipe__BackingField(gesture);
			}
			break;
		case EventName.On_SwipeEnd:
			if (On_SwipeEnd__BackingField != null)
			{
				On_SwipeEnd__BackingField(gesture);
			}
			break;
		case EventName.On_TouchStart2Fingers:
			if (On_TouchStart2Fingers__BackingField != null)
			{
				On_TouchStart2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_TouchDown2Fingers:
			if (On_TouchDown2Fingers__BackingField != null)
			{
				On_TouchDown2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_TouchUp2Fingers:
			if (On_TouchUp2Fingers__BackingField != null)
			{
				On_TouchUp2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_SimpleTap2Fingers:
			if (On_SimpleTap2Fingers__BackingField != null)
			{
				On_SimpleTap2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_DoubleTap2Fingers:
			if (On_DoubleTap2Fingers__BackingField != null)
			{
				On_DoubleTap2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_LongTapStart2Fingers:
			if (On_LongTapStart2Fingers__BackingField != null)
			{
				On_LongTapStart2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_LongTap2Fingers:
			if (On_LongTap2Fingers__BackingField != null)
			{
				On_LongTap2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_LongTapEnd2Fingers:
			if (On_LongTapEnd2Fingers__BackingField != null)
			{
				On_LongTapEnd2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_Twist:
			if (On_Twist__BackingField != null)
			{
				On_Twist__BackingField(gesture);
			}
			break;
		case EventName.On_TwistEnd:
			if (On_TwistEnd__BackingField != null)
			{
				On_TwistEnd__BackingField(gesture);
			}
			break;
		case EventName.On_PinchIn:
			if (On_PinchIn__BackingField != null)
			{
				On_PinchIn__BackingField(gesture);
			}
			break;
		case EventName.On_PinchOut:
			if (On_PinchOut__BackingField != null)
			{
				On_PinchOut__BackingField(gesture);
			}
			break;
		case EventName.On_PinchEnd:
			if (On_PinchEnd__BackingField != null)
			{
				On_PinchEnd__BackingField(gesture);
			}
			break;
		case EventName.On_DragStart2Fingers:
			if (On_DragStart2Fingers__BackingField != null)
			{
				On_DragStart2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_Drag2Fingers:
			if (On_Drag2Fingers__BackingField != null)
			{
				On_Drag2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_DragEnd2Fingers:
			if (On_DragEnd2Fingers__BackingField != null)
			{
				On_DragEnd2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_SwipeStart2Fingers:
			if (On_SwipeStart2Fingers__BackingField != null)
			{
				On_SwipeStart2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_Swipe2Fingers:
			if (On_Swipe2Fingers__BackingField != null)
			{
				On_Swipe2Fingers__BackingField(gesture);
			}
			break;
		case EventName.On_SwipeEnd2Fingers:
			if (On_SwipeEnd2Fingers__BackingField != null)
			{
				On_SwipeEnd2Fingers__BackingField(gesture);
			}
			break;
		}
	}

	private bool GetPickedGameObject(ref Finger finger, bool twoFinger = false)
	{
		bool flag = false;
		if (enabledNGuiMode)
		{
			LayerMask layerMask = nGUILayers;
			int num = 0;
			while (!flag && num < nGUICameras.Count)
			{
				if (nGUICameras[num] == null || fingers == null)
				{
					flag = false;
					continue;
				}
				if (nGUICameras[num].gameObject.activeSelf)
				{
					Vector3 position = ((!twoFinger) ? finger.startPosition : finger.complexStartPosition);
					Ray ray = nGUICameras[num].ScreenPointToRay(position);
					RaycastHit hitInfo;
					flag = Physics.Raycast(ray, out hitInfo, float.MaxValue, layerMask);
					if (hitInfo.collider != null)
					{
						finger.pickedObject = hitInfo.collider.gameObject;
					}
				}
				num++;
			}
			if (flag)
			{
				finger.pickedObjType = PickedType.UI;
			}
		}
		if (!flag && customPickHandler != null)
		{
			flag = customPickHandler(ref finger, twoFinger);
			if (flag)
			{
				finger.pickedObjType = PickedType.Custom;
			}
		}
		return flag;
	}

	private SwipeType GetSwipe(Vector2 start, Vector2 end)
	{
		Vector2 normalized = (end - start).normalized;
		if (Mathf.Abs(normalized.y) > Mathf.Abs(normalized.x))
		{
			if (Vector2.Dot(normalized, Vector2.up) >= swipeTolerance)
			{
				return SwipeType.Up;
			}
			if (Vector2.Dot(normalized, -Vector2.up) >= swipeTolerance)
			{
				return SwipeType.Down;
			}
		}
		else
		{
			if (Vector2.Dot(normalized, Vector2.right) >= swipeTolerance)
			{
				return SwipeType.Right;
			}
			if (Vector2.Dot(normalized, -Vector2.right) >= swipeTolerance)
			{
				return SwipeType.Left;
			}
		}
		return SwipeType.Other;
	}

	private bool FingerInTolerance(Finger finger)
	{
		if ((finger.position - finger.startPosition).sqrMagnitude <= StationnaryTolerance * StationnaryTolerance)
		{
			return true;
		}
		return false;
	}

	private float DeltaAngle(Vector2 start, Vector2 end)
	{
		float y = start.x * end.y - start.y * end.x;
		return Mathf.Atan2(y, Vector2.Dot(start, end));
	}

	private float TwistAngle()
	{
		Vector2 end = fingers[twoFinger0].position - fingers[twoFinger1].position;
		Vector2 start = fingers[twoFinger0].oldPosition - fingers[twoFinger1].oldPosition;
		return 57.29578f * DeltaAngle(start, end);
	}

	private bool IsTouchReservedArea(int touchIndex, bool isJoystick)
	{
		Finger[] array = ((!isJoystick) ? fingers : joystickFingers);
		bool flag = false;
		if (enableReservedArea)
		{
			int num = 0;
			Rect rect = new Rect(0f, 0f, 0f, 0f);
			while (!flag && num < reservedAreas.Count)
			{
				flag = reservedAreas[num].Contains(array[touchIndex].position);
				num++;
			}
			num = 0;
			while (!flag && num < reservedGuiAreas.Count)
			{
				rect = new Rect(reservedGuiAreas[num].x, (float)Screen.height - reservedGuiAreas[num].y - reservedGuiAreas[num].height, reservedGuiAreas[num].width, reservedGuiAreas[num].height);
				flag = rect.Contains(array[touchIndex].position);
				num++;
			}
			num = 0;
			while (!flag && num < reservedVirtualAreas.Count)
			{
				rect = VirtualScreen.GetRealRect(reservedVirtualAreas[num]);
				flag = new Rect(rect.x, (float)Screen.height - rect.y - rect.height, rect.width, rect.height).Contains(array[touchIndex].position);
				num++;
			}
		}
		return flag;
	}

	private Finger GetFinger(int finderId)
	{
		int i = 0;
		Finger finger = null;
		for (; i < 10; i++)
		{
			if (finger != null)
			{
				break;
			}
			if (fingers[i] != null && fingers[i].fingerIndex == finderId)
			{
				finger = fingers[i];
			}
		}
		return finger;
	}

	public static void SetEnabled(bool enable)
	{
		instance.enable = enable;
		if (enable)
		{
			instance.ResetTouches(true);
			instance.ResetTouches(false);
		}
	}

	public static bool GetEnabled()
	{
		return instance.enable;
	}

	public static int GetTouchCount(bool isJoystick = false)
	{
		if (instance != null)
		{
			return instance.input.TouchCount(isJoystick);
		}
		return 0;
	}

	public static void SetCamera(Camera cam, bool guiCam = false)
	{
		instance.touchCameras.Add(new ECamera(cam, guiCam));
	}

	public static Camera GetCamera(int index = 0)
	{
		if (index < instance.touchCameras.Count)
		{
			return instance.touchCameras[index].camera;
		}
		return null;
	}

	public static void SetEnable2FingersGesture(bool enable)
	{
		instance.enable2FingersGesture = enable;
	}

	public static bool GetEnable2FingersGesture()
	{
		return instance.enable2FingersGesture;
	}

	public static void SetEnableTwist(bool enable)
	{
		instance.enableTwist = enable;
	}

	public static bool GetEnableTwist()
	{
		return instance.enableTwist;
	}

	public static void SetEnablePinch(bool enable)
	{
		instance.enablePinch = enable;
	}

	public static bool GetEnablePinch()
	{
		return instance.enablePinch;
	}

	public static void SetEnableAutoSelect(bool enable)
	{
		instance.autoSelect = enable;
	}

	public static bool GetEnableAutoSelect()
	{
		return instance.autoSelect;
	}

	public static void SetCustomPickHandler(GetCustomPickGameObject handler)
	{
		instance.customPickHandler = handler;
	}

	public static void SetOtherReceiverObject(GameObject receiver)
	{
		instance.receiverObject = receiver;
	}

	public static GameObject GetOtherReceiverObject()
	{
		return instance.receiverObject;
	}

	public static void SetStationnaryTolerance(float tolerance)
	{
		instance.StationnaryTolerance = tolerance;
	}

	public static float GetStationnaryTolerance()
	{
		return instance.StationnaryTolerance;
	}

	public static void SetlongTapTime(float time)
	{
		instance.longTapTime = time;
	}

	public static float GetlongTapTime()
	{
		return instance.longTapTime;
	}

	public static void SetSwipeTolerance(float tolerance)
	{
		instance.swipeTolerance = tolerance;
	}

	public static float GetSwipeTolerance()
	{
		return instance.swipeTolerance;
	}

	public static void SetMinPinchLength(float length)
	{
		instance.minPinchLength = length;
	}

	public static float GetMinPinchLength()
	{
		return instance.minPinchLength;
	}

	public static void SetMinTwistAngle(float angle)
	{
		instance.minTwistAngle = angle;
	}

	public static float GetMinTwistAngle()
	{
		return instance.minTwistAngle;
	}

	public static GameObject GetCurrentPickedObject(int fingerIndex)
	{
		Finger finger = instance.GetFinger(fingerIndex);
		if (instance.GetPickedGameObject(ref finger))
		{
			return finger.pickedObject;
		}
		return null;
	}

	public static bool IsRectUnderTouch(Rect rect, bool guiRect = false)
	{
		bool flag = false;
		for (int i = 0; i < 10; i++)
		{
			if (instance.fingers[i] != null)
			{
				if (guiRect)
				{
					rect = new Rect(rect.x, (float)Screen.height - rect.y - rect.height, rect.width, rect.height);
				}
				flag = rect.Contains(instance.fingers[i].position);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public static Vector2 GetFingerPosition(int fingerIndex)
	{
		if (instance != null && instance.fingers != null)
		{
			Finger finger = instance.GetFinger(fingerIndex);
			if (finger == null)
			{
				return Vector2.zero;
			}
			return finger.position;
		}
		return Vector2.zero;
	}

	public static bool GetIsReservedArea()
	{
		if ((bool)instance)
		{
			return instance.enableReservedArea;
		}
		return false;
	}

	public static void SetIsReservedArea(bool enable)
	{
		instance.enableReservedArea = enable;
	}

	public static void AddReservedArea(Rect rec)
	{
		if ((bool)instance)
		{
			instance.reservedAreas.Add(rec);
		}
	}

	public static void AddReservedGuiArea(Rect rec)
	{
		if ((bool)instance)
		{
			instance.reservedGuiAreas.Add(rec);
		}
	}

	public static void RemoveReservedArea(Rect rec)
	{
		if ((bool)instance)
		{
			instance.reservedAreas.Remove(rec);
		}
	}

	public static void RemoveReservedGuiArea(Rect rec)
	{
		if ((bool)instance)
		{
			instance.reservedGuiAreas.Remove(rec);
		}
	}

	public static void ResetTouch(int fingerIndex)
	{
		if ((bool)instance)
		{
			instance.GetFinger(fingerIndex).gesture = GestureType.None;
		}
	}

	public static void SetPickableLayer(LayerMask mask)
	{
		if ((bool)instance)
		{
			instance.pickableLayers = mask;
		}
	}

	public static LayerMask GetPickableLayer()
	{
		return instance.pickableLayers;
	}
}
