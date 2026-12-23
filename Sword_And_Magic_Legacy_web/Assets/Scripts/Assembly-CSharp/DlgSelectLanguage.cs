using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;
using Update;

public class DlgSelectLanguage : DlgPanel
{
	public DlgGridView GridLanguages;

	public DlgButton BtnOK;

	public UILabel LabOKText;

	private List<LANGUAGE> mLstLanguage;

	// Opened from the login screen: OK saves the language and restarts the game instead of continuing the update flow.
	private bool mFromLogin;

#if UNITY_WEBGL && !UNITY_EDITOR
	[System.Runtime.InteropServices.DllImport("__Internal")]
	private static extern void SamWeb_ReloadPage();
#endif

	public override void OnCreate()
	{
		base.OnCreate();
		mLstLanguage = UELanguage.Get().GetSupportLanguages();
		if (mLstLanguage != null && mLstLanguage.Count > 0)
		{
			if (GridLanguages != null)
			{
				GridLanguages.Init(mLstLanguage.Count, OnCreateLanguageCell, OnSelectLanguageCell);
				GridLanguages.UpdateView();
				GridLanguages.SelectCell(0);
			}
			if (BtnOK != null)
			{
				BtnOK.SetOnClickCallback(OnButtonOKClick);
			}
		}
	}

	public void OpenFromLogin()
	{
		mFromLogin = true;
		if (GridLanguages != null && mLstLanguage != null)
		{
			int index = mLstLanguage.IndexOf(UELanguage.Get().GetCurLanguage());
			if (index >= 0)
			{
				GridLanguages.SelectCell(index);
			}
		}
		ChangeDepth(UIDepthType.Top);
		Show();
	}

	private void OnCreateLanguageCell(DlgGridCell item, int index)
	{
		if (mLstLanguage != null && index >= 0 && index < mLstLanguage.Count)
		{
			LANGUAGE lan = mLstLanguage[index];
			UILabel cellComponent = item.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = UELanguage.Get().GetLanguageName(lan);
			}
		}
	}

	private void OnSelectLanguageCell(DlgGridCell item, int index)
	{
		if (mLstLanguage != null && index >= 0 && index < mLstLanguage.Count)
		{
			LANGUAGE lan = mLstLanguage[index];
			if (LabOKText != null)
			{
				LabOKText.text = UELanguage.Get().GetOKText(lan);
			}
		}
	}

	private void OnButtonOKClick()
	{
		Close();
		if (mLstLanguage != null && !(GridLanguages == null))
		{
			LANGUAGE curLanguage = LANGUAGE.def;
			if (GridLanguages.CurSelectlIndex >= 0 && GridLanguages.CurSelectlIndex < mLstLanguage.Count)
			{
				curLanguage = mLstLanguage[GridLanguages.CurSelectlIndex];
			}
			if (mFromLogin)
			{
				if (curLanguage != LANGUAGE.def && curLanguage != UELanguage.Get().GetCurLanguage())
				{
					UELanguage.Get().SetCurLanguage(curLanguage);
					PlayerPrefs.Save();
					RestartGame();
				}
				return;
			}
			UELanguage.Get().SetCurLanguage(curLanguage);
			UEUpdate.Get().SetUpdateState(UPDATE_STATE.STATE_CHECK_SKIP_GRAB);
		}
	}

	// Texts for the current language are loaded once at startup, so a new language needs a fresh start.
	private static void RestartGame()
	{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
		SamWeb_ReloadPage();
#elif UNITY_ANDROID
		try
		{
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent"))
			using (AndroidJavaClass runtimeClass = new AndroidJavaClass("java.lang.Runtime"))
			{
				AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
				AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("getPackageManager");
				AndroidJavaObject launchIntent = packageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", activity.Call<string>("getPackageName"));
				AndroidJavaObject component = launchIntent.Call<AndroidJavaObject>("getComponent");
				AndroidJavaObject restartIntent = intentClass.CallStatic<AndroidJavaObject>("makeRestartActivityTask", component);
				activity.Call("startActivity", restartIntent);
				activity.Call("finish");
				runtimeClass.CallStatic<AndroidJavaObject>("getRuntime").Call("exit", 0);
			}
		}
		catch (Exception e)
		{
			UELogMan.LogError("RestartGame: " + e.Message);
			Application.Quit();
		}
#elif UNITY_STANDALONE
		try
		{
			System.Diagnostics.Process.Start(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
		}
		catch (Exception e)
		{
			UELogMan.LogError("RestartGame: " + e.Message);
		}
		Application.Quit();
#else
		Application.Quit();
#endif
	}
}
