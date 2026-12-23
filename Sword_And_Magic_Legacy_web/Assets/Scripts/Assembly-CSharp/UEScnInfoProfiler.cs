using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEScnInfoProfiler : UEProfilerBase
{
	private const int msgCount = 10;

	public override void OnGUI()
	{
		int num = 0;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = 19;
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.red;
		string text = "ScnInfo:\n";
		text += GetScnDataMd5();
		num = 7;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		UEProfiler.mCurDispPosX += 500;
		UEProfiler.mCurDispPosY = UEProfiler.GetDispStartPosY();
		text = GetSceneDataInfo();
		num = 9;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
	}

	protected string GetScnDataMd5()
	{
		string text = "scndatamd5: \n";
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			text += curWorld.GetScnDataMd5();
		}
		return text;
	}

	protected string GetSceneDataInfo()
	{
		if (UEEngineRoot.Scene == null)
		{
			return string.Empty;
		}
		string text = "scndata(id和套数): \n";
		for (int i = 0; i < 8; i++)
		{
			int num = 0;
			Dictionary<uint, UEScnData> scnDataDict = UEEngineRoot.Scene.GetScnDataDict((ScnDataType)i);
			string text2 = text;
			object[] obj = new object[5] { text2, null, null, null, null };
			ScnDataType scnDataType = (ScnDataType)i;
			obj[1] = scnDataType.ToString();
			obj[2] = " count: ";
			obj[3] = scnDataDict.Keys.Count;
			obj[4] = "\n";
			text = string.Concat(obj);
			Dictionary<uint, UEScnData>.Enumerator enumerator = scnDataDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (num >= 3)
				{
					text += "\n";
					num = 0;
				}
				text2 = text;
				text = text2 + " id: " + enumerator.Current.Key + " dataset: " + enumerator.Current.Value.DatSet + ",";
				num++;
			}
			text += "\n";
		}
		return text;
	}
}
