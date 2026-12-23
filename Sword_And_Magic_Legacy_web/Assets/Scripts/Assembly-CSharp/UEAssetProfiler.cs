using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEAssetProfiler : UEProfilerBase
{
	public const int MaxDebugCount = 10;

	public static bool ShowAssetInfo = true;

	public override void OnGUI()
	{
		int num = 0;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = UEProfiler.GetFontSize();
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.red;
		UEDLCMan dLCMan = UEEngineRoot.ResMgr.DLCMan;
		if (dLCMan == null)
		{
			return;
		}
		string text = "DLCMan:\n";
		string text2 = text;
		text = text2 + "version: " + dLCMan.Version + "\n";
		text2 = text;
		text = text2 + "www loading count: " + UEEngineRoot.ResMgr.LoadingMan.GetDownLoadingCount() + "\n";
		text2 = text;
		text = text2 + "www wait count: " + UEEngineRoot.ResMgr.LoadingMan.GetWaitingCount() + "\n";
		text2 = text;
		text = text2 + "bundle count: " + dLCMan.BundleMap.GetCount() + "\n";
		text2 = text;
		text = text2 + "loaded assets: " + dLCMan.GetLoadedAssetCount() + "\n";
		text2 = text;
		text = text2 + "loading assets: " + UEEngineRoot.ResMgr.AssetLoadingMan.GetDownLoadingCount() + "\n";
		text2 = text;
		text = text2 + "waiting assets: " + UEEngineRoot.ResMgr.AssetLoadingMan.GetWaitingCount() + "\n";
		text2 = text;
		text = text2 + "is LoadAsync: " + dLCMan.LoadAsync + "\n";
		int num2 = 0;
		text += "res stay asset:\n";
		text += dLCMan.GetDebugStayAssetInfo();
		num = 5 + num2;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		if (!ShowAssetInfo)
		{
			return;
		}
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = UEProfiler.GetDispStartPosY();
		gUIStyle.normal.textColor = Color.white;
		List<UEBundle> notUnloadBundle = dLCMan.BundleMap.GetNotUnloadBundle();
		if (notUnloadBundle.Count > 0)
		{
			num = 1;
			text = "loaded bundle info:\n";
			text2 = text;
			text = text2 + "count: " + notUnloadBundle.Count + "\n";
			foreach (UEBundle item in notUnloadBundle)
			{
				text2 = text;
				text = text2 + item.BundleName + " requset cnt: " + item.GetReferenceCount() + "\n";
				num++;
			}
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = UEProfiler.GetDispStartPosY();
		gUIStyle.normal.textColor = Color.white;
		List<UEAsset> refAssetLst = dLCMan.GetRefAssetLst();
		if (refAssetLst.Count <= 0)
		{
			return;
		}
		num = 1;
		text = "using asset info:\n";
		text2 = text;
		text = text2 + "count: " + refAssetLst.Count + "\n";
		foreach (UEAsset item2 in refAssetLst)
		{
			text2 = text;
			text = text2 + item2.AssetName + " ref: " + item2.Reference + "\n";
			num++;
		}
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
	}
}
