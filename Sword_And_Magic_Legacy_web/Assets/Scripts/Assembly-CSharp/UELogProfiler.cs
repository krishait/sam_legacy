using UnityEngine;

public class UELogProfiler : UEProfilerBase
{
	private const int MAX_LOG_NUM = 30;

	private string[] mArrLogs;

	private int mCurIndex;

	public UELogProfiler()
	{
		mArrLogs = new string[30];
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		int num = 0;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = UEProfiler.GetFontSize();
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.yellow;
		string text = string.Empty;
		int num2 = mCurIndex - 1;
		for (int i = 0; i < 30; i++)
		{
			if (num2 < 0)
			{
				num2 += 30;
			}
			if (string.IsNullOrEmpty(mArrLogs[num2]))
			{
				break;
			}
			text = text + mArrLogs[num2] + "\n";
			num++;
			num2--;
		}
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
	}

	public void AddLog(string log)
	{
		mArrLogs[mCurIndex] = log;
		mCurIndex++;
		mCurIndex %= 30;
	}
}
