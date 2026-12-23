using UnityEngine;

public class EasyTouchInput
{
	public static int JoystickFingerIndex = -1;

	public static bool HasJoystickFinger = false;

	private static int sEndedJoystickFingerId = -1;

	private static int sEndedJoystickFrame = -1;

	public static void SetJoystickFinger(int fingerId)
	{
		JoystickFingerIndex = fingerId;
		HasJoystickFinger = true;
	}

	public static void ClearJoystickFinger()
	{
		if (HasJoystickFinger)
		{
			sEndedJoystickFingerId = JoystickFingerIndex;
			sEndedJoystickFrame = Time.frameCount;
		}
		JoystickFingerIndex = -1;
		HasJoystickFinger = false;
	}

	public static bool IsExcludedJoystickFinger(int fingerId)
	{
		if (HasJoystickFinger && fingerId == JoystickFingerIndex)
		{
			return true;
		}
		if (sEndedJoystickFrame == Time.frameCount && fingerId == sEndedJoystickFingerId)
		{
			return true;
		}
		return false;
	}

	private Vector2[] joystickOldMousePosition = new Vector2[2];

	private int[] joystickTapCount = new int[2];

	private float[] joystickStartActionTime = new float[2];

	private float[] joystickDeltaTime = new float[2];

	private float[] joystickTapeTime = new float[2];

	private Vector2[] oldMousePosition = new Vector2[2];

	private int[] tapCount = new int[2];

	private float[] startActionTime = new float[2];

	private float[] deltaTime = new float[2];

	private float[] tapeTime = new float[2];

	private bool bComplex;

	private Vector2 deltaFingerPosition;

	private Vector2 oldFinger2Position;

	private Vector2 complexCenter;

	public int TouchCount(bool isJoystick)
	{
		return getTouchCount(true, isJoystick);
	}

	private int getTouchCount(bool realTouch, bool isJoystick)
	{
		int num = 0;
		if (realTouch || EasyTouch.instance.enableRemote)
		{
			if (isJoystick)
			{
				return Input.touchCount;
			}
			int total = Input.touchCount;
			for (int k = 0; k < total; k++)
			{
				if (!IsExcludedJoystickFinger(Input.GetTouch(k).fingerId))
				{
					num++;
				}
			}
			return num;
		}
		if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
		{
			num = 1;
			if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(EasyTouch.instance.twistKey) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(EasyTouch.instance.swipeKey))
			{
				num = 2;
			}
			if (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(EasyTouch.instance.twistKey) || Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyUp(EasyTouch.instance.swipeKey))
			{
				num = 2;
			}
		}
		if (!isJoystick && HasJoystickFinger)
		{
			num = Mathf.Max(0, num - 1);
		}
		return num;
	}

	public static Touch GetTouch(int index, bool isJoystick)
	{
		if (isJoystick)
		{
			return Input.GetTouch(index);
		}
		int total = Input.touchCount;
		int seen = 0;
		for (int k = 0; k < total; k++)
		{
			Touch t = Input.GetTouch(k);
			if (IsExcludedJoystickFinger(t.fingerId))
			{
				continue;
			}
			if (seen == index)
			{
				return t;
			}
			seen++;
		}
		return Input.GetTouch(Mathf.Clamp(index, 0, Mathf.Max(0, total - 1)));
	}

	public Finger GetMouseTouch(int fingerIndex, Finger myFinger, bool isJoystick)
	{
		Vector2[] array = ((!isJoystick) ? oldMousePosition : joystickOldMousePosition);
		int[] array2 = ((!isJoystick) ? tapCount : joystickTapCount);
		float[] array3 = ((!isJoystick) ? startActionTime : joystickStartActionTime);
		float[] array4 = ((!isJoystick) ? deltaTime : joystickDeltaTime);
		float[] array5 = ((!isJoystick) ? tapeTime : joystickTapeTime);
		Finger finger;
		if (myFinger != null)
		{
			finger = myFinger;
		}
		else
		{
			finger = new Finger();
			finger.gesture = EasyTouch.GestureType.None;
		}
		if (fingerIndex == 1 && (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(EasyTouch.instance.twistKey) || Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyUp(EasyTouch.instance.swipeKey)))
		{
			finger.fingerIndex = fingerIndex;
			finger.position = oldFinger2Position;
			finger.deltaPosition = finger.position - oldFinger2Position;
			finger.tapCount = array2[fingerIndex];
			finger.deltaTime = Time.realtimeSinceStartup - array4[fingerIndex];
			finger.phase = TouchPhase.Ended;
			return finger;
		}
		if (Input.GetMouseButton(0))
		{
			finger.fingerIndex = fingerIndex;
			finger.position = GetPointerPosition(fingerIndex);
			if ((double)(Time.realtimeSinceStartup - array5[fingerIndex]) > 0.5)
			{
				array2[fingerIndex] = 0;
			}
			if (Input.GetMouseButtonDown(0) || (fingerIndex == 1 && (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(EasyTouch.instance.twistKey) || Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(EasyTouch.instance.swipeKey))))
			{
				finger.position = GetPointerPosition(fingerIndex);
				finger.deltaPosition = Vector2.zero;
				array2[fingerIndex]++;
				finger.tapCount = array2[fingerIndex];
				array3[fingerIndex] = Time.realtimeSinceStartup;
				array4[fingerIndex] = array3[fingerIndex];
				finger.deltaTime = 0f;
				finger.phase = TouchPhase.Began;
				if (fingerIndex == 1)
				{
					oldFinger2Position = finger.position;
				}
				else
				{
					array[fingerIndex] = finger.position;
				}
				if (array2[fingerIndex] == 1)
				{
					array5[fingerIndex] = Time.realtimeSinceStartup;
				}
				return finger;
			}
			finger.deltaPosition = finger.position - array[fingerIndex];
			finger.tapCount = array2[fingerIndex];
			finger.deltaTime = Time.realtimeSinceStartup - array4[fingerIndex];
			finger.deltaTimeFrame = finger.deltaTime;
			if (finger.deltaPosition.sqrMagnitude < 1f)
			{
				finger.phase = TouchPhase.Stationary;
			}
			else
			{
				finger.phase = TouchPhase.Moved;
			}
			array[fingerIndex] = finger.position;
			array4[fingerIndex] = Time.realtimeSinceStartup;
			return finger;
		}
		if (Input.GetMouseButtonUp(0))
		{
			finger.fingerIndex = fingerIndex;
			finger.position = GetPointerPosition(fingerIndex);
			finger.deltaPosition = finger.position - array[fingerIndex];
			finger.tapCount = array2[fingerIndex];
			finger.deltaTime = Time.realtimeSinceStartup - array4[fingerIndex];
			finger.deltaTimeFrame = finger.deltaTime;
			finger.phase = TouchPhase.Ended;
			array[fingerIndex] = finger.position;
			return finger;
		}
		return null;
	}

	public Vector2 GetSecondFingerPosition()
	{
		Vector2 result = new Vector2(-1f, -1f);
		if ((Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(EasyTouch.instance.twistKey)) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(EasyTouch.instance.swipeKey)))
		{
			if (!bComplex)
			{
				bComplex = true;
				deltaFingerPosition = (Vector2)Input.mousePosition - oldFinger2Position;
			}
			return GetComplex2finger();
		}
		if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(EasyTouch.instance.twistKey))
		{
			result = GetPinchTwist2Finger();
			bComplex = false;
			return result;
		}
		if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(EasyTouch.instance.swipeKey))
		{
			result = GetComplex2finger();
			bComplex = false;
			return result;
		}
		return result;
	}

	private Vector2 GetPointerPosition(int index)
	{
		if (index == 0)
		{
			return Input.mousePosition;
		}
		return GetSecondFingerPosition();
	}

	private Vector2 GetPinchTwist2Finger()
	{
		Vector2 result = default(Vector2);
		if (complexCenter == Vector2.zero)
		{
			result.x = (float)Screen.width / 2f - (Input.mousePosition.x - (float)Screen.width / 2f);
			result.y = (float)Screen.height / 2f - (Input.mousePosition.y - (float)Screen.height / 2f);
		}
		else
		{
			result.x = complexCenter.x - (Input.mousePosition.x - complexCenter.x);
			result.y = complexCenter.y - (Input.mousePosition.y - complexCenter.y);
		}
		oldFinger2Position = result;
		return result;
	}

	private Vector2 GetComplex2finger()
	{
		Vector2 result = default(Vector2);
		result.x = Input.mousePosition.x - deltaFingerPosition.x;
		result.y = Input.mousePosition.y - deltaFingerPosition.y;
		complexCenter = new Vector2((Input.mousePosition.x + result.x) / 2f, (Input.mousePosition.y + result.y) / 2f);
		oldFinger2Position = result;
		return result;
	}
}
