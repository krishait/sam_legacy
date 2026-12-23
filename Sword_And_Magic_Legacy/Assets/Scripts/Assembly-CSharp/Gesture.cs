using UnityEngine;

public class Gesture
{
	public int fingerIndex;

	public int touchCount;

	public Vector2 startPosition;

	public Vector2 position;

	public Vector2 deltaPosition;

	public float actionTime;

	public float deltaTime;

	public float deltaTimeFrame;

	public EasyTouch.SwipeType swipe;

	public float swipeLength;

	public Vector2 swipeVector;

	public float deltaPinch;

	public float twistAngle;

	public float twoFingerDistance;

	public GameObject pickObject;

	public Camera pickCamera;

	public bool isGuiCamera;

	public GameObject otherReceiver;

	public bool isHoverReservedArea;

	public EasyTouch.PickedType pickedObjType;

	public Vector2 deltaPositionPerFrame
	{
		get
		{
			if (deltaTime == 0f)
			{
				return deltaPosition;
			}
			return deltaPosition * deltaTimeFrame / deltaTime;
		}
	}

	public Vector2 swipeVectorPerFrame
	{
		get
		{
			if (deltaTime == 0f)
			{
				return swipeVector;
			}
			return swipeVector * deltaTimeFrame / deltaTime;
		}
	}

	public Vector3 GetTouchToWordlPoint(float z, bool worldZ = false)
	{
		if (!worldZ)
		{
			return Camera.main.ScreenToWorldPoint(new Vector3(position.x, position.y, z));
		}
		return Camera.main.ScreenToWorldPoint(new Vector3(position.x, position.y, z - Camera.main.transform.position.z));
	}

	public float GetSwipeOrDragAngle()
	{
		return Mathf.Atan2(swipeVector.normalized.y, swipeVector.normalized.x) * 57.29578f;
	}

	public bool IsInRect(Rect rect, bool guiRect = false)
	{
		if (guiRect)
		{
			rect = new Rect(rect.x, (float)Screen.height - rect.y - rect.height, rect.width, rect.height);
		}
		return rect.Contains(position);
	}

	public Vector2 NormalizedPosition()
	{
		return new Vector2(100f / (float)Screen.width * position.x / 100f, 100f / (float)Screen.height * position.y / 100f);
	}
}
