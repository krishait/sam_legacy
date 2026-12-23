using System.Collections.Generic;
using UnityEngine;

// Extra PC keys: Enter opens chat, Esc closes things step by step, Alt+Z hides the interface.
public static class SamPcHotkeys
{
	private static int sFocusChatFrames;

	private static bool sInputFocusedLastFrame;

	private static bool sUiHidden;

	private static List<Camera> sHiddenCameras = new List<Camera>();

	public static bool UiHidden
	{
		get
		{
			return sUiHidden;
		}
	}

	private static bool IsPC()
	{
		return !Application.isMobilePlatform;
	}

	// Called every frame from UEKeybordInput.Tick before its "typing in chat" early return.
	public static void Tick()
	{
		if (!IsPC())
		{
			return;
		}
		bool alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
		if (alt && Input.GetKeyDown(KeyCode.Z) && !UICamera.inputHasFocus)
		{
			SetUiHidden(!sUiHidden);
		}
		bool inputFocused = UICamera.inputHasFocus;
		if (!inputFocused && !sInputFocusedLastFrame && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
		{
			OpenChat();
		}
		sInputFocusedLastFrame = inputFocused;
		if (sFocusChatFrames > 0)
		{
			sFocusChatFrames--;
			DlgChatInput chatInput = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
			if (chatInput != null && chatInput.IsShow())
			{
				chatInput.FocusInput(true);
				sFocusChatFrames = 0;
			}
		}
	}

	private static void OpenChat()
	{
		if (sUiHidden)
		{
			SetUiHidden(false);
		}
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan == null)
		{
			return;
		}
		DlgChatInput chatInput = UEGlobal.GetUIMan().GetDialog<DlgChatInput>();
		if (chatInput == null || !chatInput.IsShow())
		{
			// Same as clicking the mini chat on the main screen.
			if (UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
			{
				DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
				if (dlgChatMain != null)
				{
					dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
				}
			}
			else
			{
				chatMan.OpenLastSelectChannel();
			}
		}
		// The input may appear a few frames later.
		sFocusChatFrames = 30;
	}

	// Called from UEMainFrame on Esc before the quit dialog. Returns true if Esc was used.
	public static bool HandleEscape()
	{
		if (!IsPC())
		{
			return false;
		}
		if (DlgPCKeySetting.IsRebinding)
		{
			return true;
		}
		if (sUiHidden)
		{
			SetUiHidden(false);
			return true;
		}
		if (SamServantSlots.IsOpen)
		{
			SamServantSlots.Close();
			return true;
		}
		if (UICamera.inputHasFocus || sInputFocusedLastFrame)
		{
			UICamera.selectedObject = null;
			sInputFocusedLastFrame = false;
			return true;
		}
		DlgPanel topWindow = GetTopWindow();
		if (topWindow != null)
		{
			topWindow.Close();
			return true;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.GetSelTarget() > 0)
		{
			hostPlayer.UNSelectTarget();
			return true;
		}
		return false;
	}

	// Topmost shown window (dialogs with the dimmed background, plus chat), by UIPanel depth.
	private static DlgPanel GetTopWindow()
	{
		List<DlgPanel> panels = UIManager.Instance.GetAllShownPanels();
		if (panels == null)
		{
			return null;
		}
		DlgPanel best = null;
		int bestDepth = int.MinValue;
		for (int i = 0; i < panels.Count; i++)
		{
			DlgPanel panel = panels[i];
			if (panel == null || panel.IsClosed() || panel is DlgQuitGame)
			{
				continue;
			}
			if (!panel._withBackground && !(panel is DlgChatMain))
			{
				continue;
			}
			int depth = (panel.Panel != null) ? panel.Panel.depth : 0;
			if (best == null || depth > bestDepth)
			{
				best = panel;
				bestDepth = depth;
			}
		}
		return best;
	}

	public static void SetUiHidden(bool hidden)
	{
		if (hidden == sUiHidden)
		{
			return;
		}
		sUiHidden = hidden;
		if (hidden)
		{
			sHiddenCameras.Clear();
			Camera[] cameras = Camera.allCameras;
			for (int i = 0; i < cameras.Length; i++)
			{
				if (cameras[i] != null && cameras[i].enabled && cameras[i].GetComponent<UICamera>() != null)
				{
					cameras[i].enabled = false;
					sHiddenCameras.Add(cameras[i]);
				}
			}
			return;
		}
		for (int j = 0; j < sHiddenCameras.Count; j++)
		{
			if (sHiddenCameras[j] != null)
			{
				sHiddenCameras[j].enabled = true;
			}
		}
		sHiddenCameras.Clear();
	}
}
