using System;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UEEngine;
using UnityEngine;

namespace UEPlatform
{
	public static class SamWebBootProgress
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")]
		private static extern void SamWebBoot_SetProgress(int stage, float progress01, int loadedCount, int totalCount);

		[DllImport("__Internal")]
		private static extern void SamWebBoot_Hide();

		private static bool sHidden;
		private static bool sFirstLoginFinished;
		private static int sPostFinishFrames;
		private static float sPostFinishTime;
		private static float sMaxProgress;
		private static int sLastSentStage = -1;
		private static int sLastSentDone = -1;
		private static int sLastSentTotal = -1;
		private static float sLastSentProgress = -1f;
		private static float sLastSendTime = -10f;
		private static bool sGameInitYieldDone;
		private static bool sEnteringGameInit;
		private static float sSceneStartTime;

		private static bool IsSplashDone()
		{
			return UnityEngine.Rendering.SplashScreen.isFinished || Time.realtimeSinceStartup > 7f;
		}

		private static void PushProgressIfReady(int stage, float progress01, int done, int total, bool force)
		{
			if (sHidden || !IsSplashDone())
			{
				return;
			}
			float p = Mathf.Max(sMaxProgress, Mathf.Clamp01(progress01));
			sMaxProgress = p;
			float now = Time.realtimeSinceStartup;
			bool changed = stage != sLastSentStage
				|| done != sLastSentDone
				|| total != sLastSentTotal
				|| Mathf.Abs(p - sLastSentProgress) >= 0.005f
				|| (now - sLastSendTime) >= 0.2f
				|| sLastSentStage < 0;
			if (!force && !changed)
			{
				return;
			}
			sLastSentStage = stage;
			sLastSentDone = done;
			sLastSentTotal = total;
			sLastSentProgress = p;
			sLastSendTime = now;
			try
			{
				SamWebBoot_SetProgress(stage, p, done, total);
			}
			catch { }
		}
#endif

		public static bool ShouldYieldBeforeGameInit()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (sHidden || sGameInitYieldDone)
			{
				return false;
			}
			sGameInitYieldDone = true;
			sEnteringGameInit = true;
			PushProgressIfReady(3, 0.68f, 0, 0, true);
			return true;
#else
			return false;
#endif
		}

		public static void Tick(UEMainFrame mainFrame)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (sHidden || mainFrame == null)
			{
				return;
			}
			if (mainFrame.ClientState == UEMainFrame.CLIENT_STATE.GAMEGAME)
			{
				ForceHide();
				return;
			}
			if (!IsSplashDone())
			{
				return;
			}
			if (sFirstLoginFinished)
			{
				PushProgressIfReady(5, 1f, 0, 0, false);
				sPostFinishFrames++;
				UIManager uiMan = UEGlobal.GetUIMan();
				bool hasLoginUi = uiMan != null && (uiMan.GetDialog<DlgNotice>() != null || uiMan.GetDialog<DlgLogin>() != null);
				if (sPostFinishFrames >= 3 && (hasLoginUi || (Time.realtimeSinceStartup - sPostFinishTime) >= 0.9f))
				{
					ForceHide();
				}
				return;
			}

			int stage = 1;
			float p = 0.02f;
			int done = 0;
			int total = 0;

			if (mainFrame.ClientState == UEMainFrame.CLIENT_STATE.GAMEINIT)
			{
				if (sEnteringGameInit)
				{
					stage = 3;
					p = 0.68f;
				}
				else if (UEEngineRoot.ResMgr != null && UEEngineRoot.ResMgr.DLCMan != null)
				{
					int dlcStage;
					float subP;
					UEEngineRoot.ResMgr.DLCMan.GetBootLoadProgress(out dlcStage, out done, out total, out subP);
					if (dlcStage == 1)
					{
						stage = 1;
						p = subP * 0.10f;
					}
					else
					{
						stage = 2;
						p = 0.10f + subP * 0.55f;
					}
				}
			}
			else if (mainFrame.ClientState == UEMainFrame.CLIENT_STATE.GAMELOGIN)
			{
				if (mainFrame.Game == null)
				{
					stage = 3;
					p = 0.68f;
				}
				else
				{
					if (sSceneStartTime <= 0f)
					{
						sSceneStartTime = Time.realtimeSinceStartup;
					}
					float sp = 0f;
					if (UEEngineRoot.ResMgr != null && UEEngineRoot.ResMgr.DLCMan != null && UEEngineRoot.ResMgr.DLCMan.CompressedSceneAssetMan != null)
					{
						sp = UEEngineRoot.ResMgr.DLCMan.CompressedSceneAssetMan.GetSceneLoadProgress();
					}
					float crawl = (sp <= 0.001f) ? Mathf.Min(0.12f, (Time.realtimeSinceStartup - sSceneStartTime) * 0.015f) : 0f;
					stage = 4;
					p = 0.72f + (Mathf.Clamp01(sp) * 0.25f) + crawl;
				}
			}

			p = Mathf.Clamp(p, 0.01f, 0.98f);
			PushProgressIfReady(stage, p, done, total, false);
#endif
		}

		public static void MarkFirstLoginFinished()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (sHidden)
			{
				return;
			}
			sFirstLoginFinished = true;
			sPostFinishFrames = 0;
			sPostFinishTime = Time.realtimeSinceStartup;
			PushProgressIfReady(5, 1f, 0, 0, true);
#endif
		}

		public static void ForceHide()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (sHidden)
			{
				return;
			}
			sHidden = true;
			try
			{
				SamWebBoot_Hide();
			}
			catch { }
#endif
		}
	}
}
