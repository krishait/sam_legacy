using UEEngine;
using UnityEngine;

public class UEFPSProfiler : UEProfilerBase
{
	public override void Update()
	{
	}

	public override void OnGUI()
	{
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = UEProfiler.GetFontSize();
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.yellow;
		string text = "FPS:" + UEEngineRoot.RealTime.FPS.ToString("f2");
		GUI.Label(new Rect(0f, 0f, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight()), text, gUIStyle);
	}
}
