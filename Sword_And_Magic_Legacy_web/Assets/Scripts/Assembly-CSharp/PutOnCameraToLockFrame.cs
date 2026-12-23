using UnityEngine;

public class PutOnCameraToLockFrame : MonoBehaviour
{
	public int frameCount = 30;

	private float _updateInterval = 0.5f;

	private float _lastTimeRec;

	private int _frameCnt;

	private float _fps;

	private void Awake()
	{
		Application.targetFrameRate = frameCount;
	}

	private void Update()
	{
		_frameCnt++;
		if (Time.realtimeSinceStartup > _lastTimeRec + _updateInterval)
		{
			_fps = (float)_frameCnt / (Time.realtimeSinceStartup - _lastTimeRec);
			_frameCnt = 0;
			_lastTimeRec = Time.realtimeSinceStartup;
		}
	}

	private void OnGUI()
	{
		string text = "FPS:" + _fps.ToString("f2");
		GUI.color = new Color(1f, 1f, 0f);
		GUI.Label(new Rect(0f, 300f, 300f, 50f), text);
	}
}
