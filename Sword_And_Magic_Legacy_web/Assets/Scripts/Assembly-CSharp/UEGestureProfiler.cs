using System.Collections.Generic;
using UnityEngine;

public class UEGestureProfiler : UEProfilerBase
{
	private class GestureInfo
	{
		public string info;

		public Gesture gesture;
	}

	private const int MAX_REC_CNT = 40;

	private static Queue<GestureInfo> _queGesture = new Queue<GestureInfo>();

	public override void OnGUI()
	{
		string text = string.Empty;
		Queue<GestureInfo>.Enumerator enumerator = _queGesture.GetEnumerator();
		while (enumerator.MoveNext())
		{
			text += GestureToStr(enumerator.Current);
			text += "\n";
		}
		GUI.color = Color.green;
		GUI.Label(new Rect(0f, 0f, Screen.width, Screen.height), text);
	}

	public static void AddPrintGesture(string info, Gesture gesture)
	{
		GestureInfo gestureInfo = new GestureInfo();
		gestureInfo.info = info;
		gestureInfo.gesture = gesture;
		_queGesture.Enqueue(gestureInfo);
		if (_queGesture.Count > 40)
		{
			_queGesture.Dequeue();
		}
	}

	public static void ClearGesture()
	{
		_queGesture.Clear();
	}

	private string GestureToStr(GestureInfo gesInfo)
	{
		string empty = string.Empty;
		if (gesInfo == null)
		{
			return empty;
		}
		empty += gesInfo.info;
		empty = empty + " Finger:" + gesInfo.gesture.fingerIndex;
		empty = empty + " TouchCnt:" + gesInfo.gesture.touchCount;
		empty = empty + " DelCnt:" + (int)(gesInfo.gesture.deltaTime * 1000f + 0.5f);
		empty = empty + " StartPos:" + gesInfo.gesture.startPosition.ToString();
		empty = empty + " Pos:" + gesInfo.gesture.position.ToString();
		empty = empty + " DelPos:" + gesInfo.gesture.deltaPositionPerFrame.ToString();
		empty = empty + " SwepeLen:" + gesInfo.gesture.swipeLength;
		empty = empty + " SwepeVec:" + gesInfo.gesture.swipeVectorPerFrame.ToString();
		return empty + " DelPinch:" + gesInfo.gesture.deltaPinch;
	}
}
