using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEKeybordInput
{
	private Vector2 moveVec;
	private bool mIsActionCamActive = false;
	private float mVoiceKeyDownTime = -1f;
	private bool mVoiceLongDone = false;
	private const float VOICE_HOLD_TIME = 0.4f;
	private float mServantKeyDownTime = -1f;
	private bool mServantKeyLong = false;
	private const float SERVANT_HOLD_TIME = 0.4f;
	private float mTargetKeyDownTime = -1f;
	private bool mTargetKeyLong = false;
	private const float TARGET_HOLD_TIME = 0.4f;

	// Keyboard controls are read on PC, WebGL builds and in the editor.
	public static bool IsPCInput()
	{
#if !UNITY_STANDALONE && !UNITY_EDITOR && !UNITY_WEBGL
		return false;
#else
		return Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
#endif
	}

	// Tutorial steps that wait for taps on a skill button (attack guide after character creation etc.):
	// pressing that skill's key counts as a tap, the same gesture event the button itself sends.
	private static void NotifyHelpHintSkillKey(DlgMainSkill skillDlg, int skillBtnId, bool down)
	{
		UEHelpHintMan helpMan = UEGlobal.GetHelpHintMan();
		if (helpMan == null || helpMan.CloseTrans == null || skillDlg._btns == null || skillBtnId >= skillDlg._btns.Length || skillDlg._btns[skillBtnId] == null)
		{
			return;
		}
		var info = helpMan.GetCurHelpInfo();
		if (info == null)
		{
			return;
		}
		Transform btn = skillDlg._btns[skillBtnId].transform;
		Transform close = helpMan.CloseTrans;
		if (close != btn && !close.IsChildOf(btn))
		{
			return;
		}
		UIManager.UIGestureType type = (UIManager.UIGestureType)info.GestureType;
		bool match = down ? (type == UIManager.UIGestureType.Click || type == UIManager.UIGestureType.PressDown) : type == UIManager.UIGestureType.PressUp;
		if (match)
		{
			UEGlobal.GetUIMan().SendGestureEvent(type, close.gameObject);
		}
	}

	private bool mLeftClickPending = false;
	private Vector2 mLeftClickPos;
	private float mLeftClickTime;
	private const float CLICK_MAX_TIME = 0.6f;

	private bool mHomeDragPending = false;
	private bool mHomeDragActive = false;
	private Vector2 mHomeDragStartPos;
	private Vector2 mLastHomeDragPos;
	private const float HOME_DRAG_MIN_MOVE = 6f;

	// Left-drag selected furniture in DlgHomeDecoration (posts 402/403 just like EasyTouch On_Drag/On_DragEnd).
	private void HandleHomeFurnitureDrag(UEGameRun gameRun)
	{
		if (gameRun == null || gameRun.InputHandler == null || Input.touchCount > 0 || Cursor.lockState != CursorLockMode.None || Input.GetMouseButton(1))
		{
			if (mHomeDragActive && gameRun != null && gameRun.InputHandler != null)
			{
				gameRun.InputHandler.OnMouseHomeDragEnd(Input.mousePosition);
			}
			mHomeDragPending = false;
			mHomeDragActive = false;
			return;
		}
		Vector2 pos = Input.mousePosition;
		if (Input.GetMouseButtonDown(0))
		{
			mHomeDragPending = gameRun.InputHandler.CanDragSelectedHomeFurniture(pos);
			mHomeDragActive = false;
			mHomeDragStartPos = pos;
		}
		if (!mHomeDragPending)
		{
			return;
		}
		if (Input.GetMouseButtonUp(0) || !Input.GetMouseButton(0))
		{
			if (mHomeDragActive)
			{
				gameRun.InputHandler.OnMouseHomeDragEnd(pos);
			}
			mHomeDragPending = false;
			mHomeDragActive = false;
			return;
		}
		if (!mHomeDragActive)
		{
			if ((pos - mHomeDragStartPos).sqrMagnitude >= HOME_DRAG_MIN_MOVE * HOME_DRAG_MIN_MOVE)
			{
				mHomeDragActive = true;
				mLeftClickPending = false;
				mLastHomeDragPos = pos;
				gameRun.InputHandler.OnMouseHomeDrag(pos);
			}
		}
		else if (pos != mLastHomeDragPos)
		{
			mLastHomeDragPos = pos;
			gameRun.InputHandler.OnMouseHomeDrag(pos);
		}
	}

	// Short left click (no drag, free cursor, no RMB, not a real touch) -> tap at the cursor.
	private void HandleLeftClickSelect(UEGameRun gameRun)
	{
		if (Input.touchCount > 0 || Cursor.lockState != CursorLockMode.None || Input.GetMouseButton(1))
		{
			mLeftClickPending = false;
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			mLeftClickPending = true;
			mLeftClickPos = Input.mousePosition;
			mLeftClickTime = Time.unscaledTime;
		}
		if (!mLeftClickPending || !Input.GetMouseButtonUp(0))
		{
			return;
		}
		mLeftClickPending = false;
		Vector2 pos = Input.mousePosition;
		float maxMove = Mathf.Max(8f, Screen.height * 0.015f);
		if (Time.unscaledTime - mLeftClickTime > CLICK_MAX_TIME || (pos - mLeftClickPos).sqrMagnitude > maxMove * maxMove)
		{
			return;
		}
		if (gameRun != null && gameRun.InputHandler != null)
		{
			gameRun.InputHandler.OnMouseClick(pos);
		}
	}

	public void Tick(uint deltime)
	{
#if !UNITY_STANDALONE && !UNITY_EDITOR && !UNITY_WEBGL
		return;
#endif
		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		if (!isPC)
		{
			return;
		}

		PCInputConfig config = PCInputConfig.Instance;
		UEGameRun gameRun = UEGlobal.GetGameRun();

		// Enter = chat, Alt+Z = hide interface (Esc is handled in UEMainFrame)
		SamPcHotkeys.Tick();

		// If player is typing in any NGUI text input, ignore keyboard shortcuts
		if (UICamera.inputHasFocus)
		{
			return;
		}

		// --- Free Camera Mode (Debug / Cinematic) ---
		if (UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsFree() != null)
		{
			uint num = 0u;
			if (Input.GetKey(KeyCode.W)) num |= 1;
			else if (Input.GetKey(KeyCode.S)) num |= 2;
			if (Input.GetKey(KeyCode.A)) num |= 4;
			else if (Input.GetKey(KeyCode.D)) num |= 8;
			if (Input.GetKey(KeyCode.E)) num |= 0x10;
			else if (Input.GetKey(KeyCode.C)) num |= 0x20;

			if (gameRun != null)
			{
				gameRun.PostMessage(303, 0, (int)num);
			}
			return;
		}

		// --- Action Camera Toggle Mode (~ by default) ---
		if (Input.GetKeyDown(config.KeyActionCamToggle))
		{
			mIsActionCamActive = !mIsActionCamActive;
			if (!mIsActionCamActive)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}

		// --- Camera Rotation (Hybrid: MMO Hold RMB or Action Cam Toggle) ---
		bool isHomeDecorating = UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null;
		bool shouldRotateCamera = false;
		bool isEndRotate = false;
		bool isInActionCam = !isHomeDecorating && ((config.CameraMode == PCCameraMode.Action_Toggle) || mIsActionCamActive);

		if (Input.touchCount > 0)
		{
			if (Cursor.lockState == CursorLockMode.Locked)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}
		else
		{
			if (isHomeDecorating && !Input.GetMouseButton(1) && Cursor.lockState != CursorLockMode.None)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}

			if (isInActionCam)
			{
				// In Action Cam mode, holding Left or Right Alt temporarily unlocks cursor for UI interaction
				if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
				{
					if (Cursor.lockState != CursorLockMode.None)
					{
						Cursor.lockState = CursorLockMode.None;
						Cursor.visible = true;
					}
				}
				else
				{
					if (Cursor.lockState != CursorLockMode.Locked)
					{
						Cursor.lockState = CursorLockMode.Locked;
						Cursor.visible = false;
					}
					shouldRotateCamera = true;
				}
			}
			else
			{
				// MMO Mode: Hold RMB to rotate camera, release to free cursor for UI
				if (Input.GetMouseButtonDown(1))
				{
					Cursor.lockState = CursorLockMode.Locked;
					Cursor.visible = false;
				}
				if (Input.GetMouseButton(1))
				{
					shouldRotateCamera = true;
				}
				if (Input.GetMouseButtonUp(1))
				{
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
					isEndRotate = true;
				}
			}
		}

		if (shouldRotateCamera && gameRun != null)
		{
			float mouseX = Input.GetAxis("Mouse X");
			float mouseY = Input.GetAxis("Mouse Y");
			if (config.InvertMouseY)
			{
				mouseY = -mouseY;
			}

			float deltaX = mouseX * 14f * config.MouseSensitivityX;
			float deltaY = mouseY * 14f * config.MouseSensitivityY;

			if (Mathf.Abs(deltaX) > 0.001f || Mathf.Abs(deltaY) > 0.001f)
			{
				gameRun.PostMessage(300, 0, (int)deltaX, (int)deltaY, 0);
			}
		}
		else if (isEndRotate && gameRun != null)
		{
			gameRun.PostMessage(300, 0, 0, 0, 1);
		}

		// --- Mouse Scroll Wheel: Camera Zoom ---
		float scroll = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Abs(scroll) > 0.005f && gameRun != null)
		{
			// Forward scroll zooms in (negative distance change)
			float zoomDelta = -scroll * 12f;
			gameRun.PostMessage(301, 0, UEMathUtil.FloatToFix16(zoomDelta));
		}

		// --- Middle Mouse Button: Quick Align Behind Character ---
		if (Input.GetMouseButtonDown(2) && gameRun != null)
		{
			gameRun.PostMessage(302, 0);
		}

		// --- Home Decoration: drag selected furniture with LMB ---
		HandleHomeFurnitureDrag(gameRun);

		// --- Left Click: select target (same as a touch tap; EasyTouch ignores the mouse) ---
		HandleLeftClickSelect(gameRun);

		// --- Target Switch (Tab by default): tap = next target, hold = list of all targets, tap while open = close ---
		if (Input.GetKeyDown(config.KeyTargetSwitch))
		{
			if (SamTargetList.IsOpen)
			{
				SamTargetList.Close();
				mTargetKeyDownTime = -1f;
			}
			else
			{
				mTargetKeyDownTime = Time.unscaledTime;
				mTargetKeyLong = false;
			}
		}
		if (mTargetKeyDownTime >= 0f)
		{
			if (Input.GetKey(config.KeyTargetSwitch))
			{
				if (!mTargetKeyLong && Time.unscaledTime - mTargetKeyDownTime >= TARGET_HOLD_TIME)
				{
					mTargetKeyLong = true;
					SamTargetList.Open();
				}
			}
			else
			{
				if (!mTargetKeyLong && gameRun != null)
				{
					gameRun.PostMessage(204, 0);
				}
				mTargetKeyDownTime = -1f;
				mTargetKeyLong = false;
			}
		}

		// --- Combat & Skills ---
		DlgMainSkill skillDlg = UEGlobal.GetUIMan().GetDialog<DlgMainSkill>();
		if (skillDlg != null && skillDlg.IsShow())
		{
			// Normal Attack: Key or Left Click when cursor locked in Action Cam
			bool attackDown = Input.GetKeyDown(config.KeyNormalAttack);
			bool attackUp = Input.GetKeyUp(config.KeyNormalAttack);

			if (isInActionCam && Cursor.lockState == CursorLockMode.Locked)
			{
				if (Input.GetMouseButtonDown(0)) attackDown = true;
				if (Input.GetMouseButtonUp(0)) attackUp = true;
			}

			if (attackDown) { skillDlg.TriggerPressSkill(0); NotifyHelpHintSkillKey(skillDlg, 0, true); }
			if (attackUp) { skillDlg.TriggerReleaseSkill(0); NotifyHelpHintSkillKey(skillDlg, 0, false); }

			// Class Skills 1 to 4 (while the companion slots are open these keys pick slot 1..4 instead)
			bool slotsOpen = SamServantSlots.IsOpen;
			if (Input.GetKeyDown(config.KeySkill1)) { if (slotsOpen) SamServantSlots.SelectSlot(0); else { skillDlg.TriggerPressSkill(1); NotifyHelpHintSkillKey(skillDlg, 1, true); } }
			if (Input.GetKeyUp(config.KeySkill1)) { skillDlg.TriggerReleaseSkill(1); NotifyHelpHintSkillKey(skillDlg, 1, false); }

			if (Input.GetKeyDown(config.KeySkill2)) { if (slotsOpen) SamServantSlots.SelectSlot(1); else { skillDlg.TriggerPressSkill(2); NotifyHelpHintSkillKey(skillDlg, 2, true); } }
			if (Input.GetKeyUp(config.KeySkill2)) { skillDlg.TriggerReleaseSkill(2); NotifyHelpHintSkillKey(skillDlg, 2, false); }

			if (Input.GetKeyDown(config.KeySkill3)) { if (slotsOpen) SamServantSlots.SelectSlot(2); else { skillDlg.TriggerPressSkill(3); NotifyHelpHintSkillKey(skillDlg, 3, true); } }
			if (Input.GetKeyUp(config.KeySkill3)) { skillDlg.TriggerReleaseSkill(3); NotifyHelpHintSkillKey(skillDlg, 3, false); }

			if (Input.GetKeyDown(config.KeySkill4)) { if (slotsOpen) SamServantSlots.SelectSlot(3); else { skillDlg.TriggerPressSkill(4); NotifyHelpHintSkillKey(skillDlg, 4, true); } }
			if (Input.GetKeyUp(config.KeySkill4)) { skillDlg.TriggerReleaseSkill(4); NotifyHelpHintSkillKey(skillDlg, 4, false); }

			// Servant Skill: tap = cast, hold = open companion slots, tap again while open = close
			if (Input.GetKeyDown(config.KeyServantSkill))
			{
				if (slotsOpen)
				{
					SamServantSlots.Close();
				}
				else
				{
					mServantKeyDownTime = Time.unscaledTime;
					mServantKeyLong = false;
				}
			}
			if (mServantKeyDownTime >= 0f)
			{
				if (Input.GetKey(config.KeyServantSkill))
				{
					if (!mServantKeyLong && Time.unscaledTime - mServantKeyDownTime >= SERVANT_HOLD_TIME)
					{
						mServantKeyLong = true;
						skillDlg.OpenServantSlots();
					}
				}
				else
				{
					if (!mServantKeyLong)
					{
						skillDlg.TriggerPressSkill(5);
						skillDlg.TriggerReleaseSkill(5);
					}
					mServantKeyDownTime = -1f;
					mServantKeyLong = false;
				}
			}

		}

		// --- Mount / Dismount ---
		if (Input.GetKeyDown(config.KeyMount))
		{
			DlgMain mainDlg = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (mainDlg != null && mainDlg.IsShow())
			{
				mainDlg.MountBtnOnClick();
			}
		}

		// --- Auto-Fight Bot ---
		if (Input.GetKeyDown(config.KeyAutoFight))
		{
			DlgMain mainDlg = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (mainDlg != null && mainDlg.IsShow())
			{
				mainDlg.ChangeRobotState();
			}
		}

		// --- Bag / Inventory ---
		if (Input.GetKeyDown(config.KeyBag))
		{
			DlgMain mainDlg = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (mainDlg != null && mainDlg.IsShow())
			{
				mainDlg.BagBtnOnClick();
			}
		}

		// --- Map ---
		if (Input.GetKeyDown(config.KeyMap))
		{
			DlgMain mainDlg = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (mainDlg != null && mainDlg.IsShow())
			{
				mainDlg.MapButtonOnClick();
			}
		}

		// --- Quest tracker: auto-run to the top quest ---
		if (Input.GetKeyDown(config.KeyQuest))
		{
			DlgMainTask taskDlg = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
			if (taskDlg != null)
			{
				taskDlg.ActivateTopTask();
			}
		}

		// --- Voice button: short press = next channel, hold = record, release = send ---
		DlgMainSendVoice voiceDlg = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
		if (voiceDlg != null)
		{
			bool voiceHeld = Input.GetKey(config.KeyVoice);
			if (mVoiceKeyDownTime < 0f && Input.GetKeyDown(config.KeyVoice) && voiceDlg.IsShow() && !voiceDlg.IsRecording())
			{
				mVoiceKeyDownTime = Time.unscaledTime;
				mVoiceLongDone = false;
			}
			if (mVoiceKeyDownTime >= 0f)
			{
				if (voiceHeld)
				{
					if (!mVoiceLongDone && Time.unscaledTime - mVoiceKeyDownTime >= VOICE_HOLD_TIME)
					{
						mVoiceLongDone = true;
						voiceDlg.LongPressCallBack();
					}
				}
				else
				{
					if (voiceDlg.IsRecording())
					{
						voiceDlg.PressUpCallBack(true);
					}
					else if (!mVoiceLongDone)
					{
						voiceDlg.SwitchChannel();
					}
					mVoiceKeyDownTime = -1f;
					mVoiceLongDone = false;
				}
			}
		}

		// --- Character Movement (W, A, S, D) ---
		if (!CanMove())
		{
			return;
		}

		if (Input.GetKey(KeyCode.W))
		{
			if (moveVec.y == 0f) moveVec.y = 1f;
		}
		else if (moveVec.y == 1f)
		{
			moveVec.y = 0f;
		}

		if (Input.GetKey(KeyCode.S))
		{
			if (moveVec.y == 0f) moveVec.y = -1f;
		}
		else if (moveVec.y == -1f)
		{
			moveVec.y = 0f;
		}

		if (Input.GetKey(KeyCode.A))
		{
			if (moveVec.x == 0f) moveVec.x = -1f;
		}
		else if (moveVec.x == -1f)
		{
			moveVec.x = 0f;
		}

		if (Input.GetKey(KeyCode.D))
		{
			if (moveVec.x == 0f) moveVec.x = 1f;
		}
		else if (moveVec.x == 1f)
		{
			moveVec.x = 0f;
		}

		if (moveVec != Vector2.zero && UEGlobal.GetGameRun() != null)
		{
			// Same gesture event the touch joystick sends while dragged: the movement tutorial
			// (DlgGuidMoving after character creation) waits for it, otherwise it never completes on PC.
			DlgJoystick joystickDlg = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
			if (joystickDlg != null)
			{
				UEGlobal.GetUIMan().SendGestureEvent(UIManager.UIGestureType.JoystickMove, joystickDlg.gameObject);
			}
			UEGlobal.GetGameRun().InputHandler.PushMove(moveVec.x, moveVec.y);
		}
	}

	private bool CanMove()
	{
		if (UEMainFrame.Get() == null)
		{
			return false;
		}
		if (UEMainFrame.Get().ClientState != UEMainFrame.CLIENT_STATE.GAMEGAME)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() == null)
		{
			return false;
		}
		if (!UEMainFrame.Get().AppFocused)
		{
			return false;
		}
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan == null || !pKWatchMan.PKWatchOn)
		{
			DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
			if (dialog == null || !dialog.IsShow())
			{
				return false;
			}
		}
		DlgConsole dialog2 = UEGlobal.GetUIMan().GetDialog<DlgConsole>();
		if (dialog2 != null && dialog2.IsShow() && dialog2.input.isSelected)
		{
			return false;
		}
		return true;
	}
}
