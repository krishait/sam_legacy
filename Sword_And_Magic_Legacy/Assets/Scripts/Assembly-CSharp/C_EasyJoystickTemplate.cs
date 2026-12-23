using UnityEngine;

public class C_EasyJoystickTemplate : MonoBehaviour
{
	private void OnEnable()
	{
		EasyJoystick.On_JoystickTouchStart += On_JoystickTouchStart;
		EasyJoystick.On_JoystickMoveStart += On_JoystickMoveStart;
		EasyJoystick.On_JoystickMove += On_JoystickMove;
		EasyJoystick.On_JoystickMoveEnd += On_JoystickMoveEnd;
		EasyJoystick.On_JoystickTouchUp += On_JoystickTouchUp;
		EasyJoystick.On_JoystickTap += On_JoystickTap;
		EasyJoystick.On_JoystickDoubleTap += On_JoystickDoubleTap;
	}

	private void OnDisable()
	{
		EasyJoystick.On_JoystickTouchStart -= On_JoystickTouchStart;
		EasyJoystick.On_JoystickMoveStart -= On_JoystickMoveStart;
		EasyJoystick.On_JoystickMove -= On_JoystickMove;
		EasyJoystick.On_JoystickMoveEnd -= On_JoystickMoveEnd;
		EasyJoystick.On_JoystickTouchUp -= On_JoystickTouchUp;
		EasyJoystick.On_JoystickTap -= On_JoystickTap;
		EasyJoystick.On_JoystickDoubleTap -= On_JoystickDoubleTap;
	}

	private void OnDestroy()
	{
		EasyJoystick.On_JoystickTouchStart -= On_JoystickTouchStart;
		EasyJoystick.On_JoystickMoveStart -= On_JoystickMoveStart;
		EasyJoystick.On_JoystickMove -= On_JoystickMove;
		EasyJoystick.On_JoystickMoveEnd -= On_JoystickMoveEnd;
		EasyJoystick.On_JoystickTouchUp -= On_JoystickTouchUp;
		EasyJoystick.On_JoystickTap -= On_JoystickTap;
		EasyJoystick.On_JoystickDoubleTap -= On_JoystickDoubleTap;
	}

	private void On_JoystickDoubleTap(MovingJoystick move)
	{
		Debug.Log("double tap");
	}

	private void On_JoystickTap(MovingJoystick move)
	{
		Debug.Log("one tap");
	}

	private void On_JoystickTouchUp(MovingJoystick move)
	{
		Debug.Log("touch up");
	}

	private void On_JoystickMoveEnd(MovingJoystick move)
	{
		Debug.Log("move end");
	}

	private void On_JoystickMove(MovingJoystick move)
	{
		Debug.Log("move");
	}

	private void On_JoystickMoveStart(MovingJoystick move)
	{
		Debug.Log("move start");
	}

	private void On_JoystickTouchStart(MovingJoystick move)
	{
		Debug.Log("touch start");
	}
}
