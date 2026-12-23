using System.Collections.Generic;
using UnityEngine;

public class UEMapInfo
{
	private Vector3 mCoordinaterLD;

	private Vector3 mCoordinaterRU;

	private Vector3 mCoordinaterLU;

	private float mMapWidth;

	private float mMapHeight;

	private float mScaleX;

	private float mScaleY;

	private Vector3 mMapZero;

	private int pointSpace = 10;

	public void init(Vector3 coordinaterLD, Vector3 coordinaterRU, Vector3 coordinaterLU, float mapWidth, float mapHeight)
	{
		mCoordinaterLD = coordinaterLD;
		mCoordinaterRU = coordinaterRU;
		mCoordinaterLU = coordinaterLU;
		mMapWidth = mapWidth;
		mMapHeight = mapHeight;
		mScaleX = mapWidth / (mCoordinaterRU - mCoordinaterLU).magnitude;
		mScaleY = mapHeight / (mCoordinaterLU - mCoordinaterLD).magnitude;
		mMapZero = GetMapLocalPosByWorldPos(new Vector3(0f, 0f, 0f));
	}

	public Vector3 GetMapLocalPosByWorldPos(Vector3 worldPos)
	{
		float num = 0f;
		Vector3 result = new Vector3
		{
			z = 0f
		};
		Vector3 vector = worldPos - mCoordinaterLD;
		Vector3 onNormal = mCoordinaterLU - mCoordinaterLD;
		Vector3 vector2 = Vector3.Project(vector, onNormal);
		num = onNormal.x * vector2.x + onNormal.z * vector2.z;
		if (num > 0f)
		{
			result.y = vector2.magnitude * mScaleY - mMapHeight / 2f;
		}
		else
		{
			result.y = (0f - vector2.magnitude) * mScaleY - mMapHeight / 2f;
		}
		vector = worldPos - mCoordinaterLU;
		onNormal = mCoordinaterRU - mCoordinaterLU;
		vector2 = Vector3.Project(vector, onNormal);
		num = onNormal.x * vector2.x + onNormal.z * vector2.z;
		if (num > 0f)
		{
			result.x = vector2.magnitude * mScaleX - mMapWidth / 2f;
		}
		else
		{
			result.x = (0f - vector2.magnitude) * mScaleX - mMapWidth / 2f;
		}
		return result;
	}

	public Vector3 GetPlayerMapPos(Vector3 worldPos)
	{
		Vector3 mapLocalPosByWorldPos = GetMapLocalPosByWorldPos(worldPos);
		if (mapLocalPosByWorldPos.x < (0f - mMapWidth) / 2f)
		{
			mapLocalPosByWorldPos.x = (0f - mMapWidth) / 2f;
		}
		if (mapLocalPosByWorldPos.x > mMapWidth / 2f)
		{
			mapLocalPosByWorldPos.x = mMapWidth / 2f;
		}
		if (mapLocalPosByWorldPos.y < (0f - mMapHeight) / 2f)
		{
			mapLocalPosByWorldPos.y = (0f - mMapHeight) / 2f;
		}
		if (mapLocalPosByWorldPos.y > mMapHeight / 2f)
		{
			mapLocalPosByWorldPos.y = mMapHeight / 2f;
		}
		return mapLocalPosByWorldPos;
	}

	public Vector3 GetWorldPosByMapLocal(Vector3 localPos)
	{
		Vector3 vector = default(Vector3);
		Vector3 normalized = (mCoordinaterRU - mCoordinaterLU).normalized;
		Vector3 normalized2 = (mCoordinaterLD - mCoordinaterLU).normalized;
		float num = (localPos.x + mMapWidth / 2f) / mScaleX;
		float num2 = (mMapHeight / 2f - localPos.y) / mScaleY;
		return normalized * num + normalized2 * num2 + mCoordinaterLU;
	}

	public static Vector3 GetScreenClickPos()
	{
		Vector3 result = new Vector3(0f, 0f, 0f);
		int touchCount = Input.touchCount;
		if (touchCount > 0)
		{
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
				{
					result.x = touch.position.x;
					result.y = touch.position.y;
					return result;
				}
			}
			Vector2 touchPos = Input.GetTouch(0).position;
			result.x = touchPos.x;
			result.y = touchPos.y;
			return result;
		}
		Vector3 mousePos = ((UICamera.currentTouch != null) ? ((Vector3)UICamera.currentTouch.pos) : Input.mousePosition);
		result.x = mousePos.x;
		result.y = mousePos.y;
		return result;
	}

	public static Vector3 GetClickLocalPos(Transform trans)
	{
		Vector3 screenClickPos = GetScreenClickPos();
		Camera camera2D = DlgRoot.Instance.Camera2D;
		Vector3 position = camera2D.ScreenToWorldPoint(screenClickPos);
		return trans.InverseTransformPoint(position);
	}

	public Dictionary<int, List<Vector3>> GetPointVectors(int index, Vector3 worldpos, List<Vector3> worldPaths)
	{
		Dictionary<int, List<Vector3>> dictionary = new Dictionary<int, List<Vector3>>();
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < worldPaths.Count; i++)
		{
			list.Add(GetMapLocalPosByWorldPos(worldPaths[i]));
		}
		if (list.Count <= index || index < 0)
		{
			return null;
		}
		Vector3 vector = default(Vector3);
		Vector3 vector2 = GetPlayerMapPos(worldpos);
		for (int j = index; j < list.Count; j++)
		{
			List<Vector3> list2 = new List<Vector3>();
			vector = list[j] - vector2;
			vector.Normalize();
			if (vector.x != 0f || vector.y != 0f || vector.z != 0f)
			{
				for (; !CheckArrive(vector, vector2, list[j]); vector2 += vector * pointSpace)
				{
					list2.Add(new Vector3(vector2.x, vector2.y, vector2.z));
				}
				dictionary.Add(j, list2);
				vector2 = list[j];
			}
		}
		return dictionary;
	}

	public float GetFaceAngle(Vector3 worldVector)
	{
		Vector3 mapLocalPosByWorldPos = GetMapLocalPosByWorldPos(worldVector);
		Vector3 vector = mapLocalPosByWorldPos - mMapZero;
		float num = Vector3.Angle(vector, Vector3.up);
		if (vector.x > 0f)
		{
			num = 360f - num;
		}
		return num;
	}

	private bool CheckArrive(Vector3 normalize, Vector3 pos, Vector3 paths)
	{
		Vector3 vector = paths - pos;
		if (vector.x * normalize.x < 0f || vector.y * normalize.y < 0f || vector.y * normalize.y < 0f)
		{
			return true;
		}
		return false;
	}
}
