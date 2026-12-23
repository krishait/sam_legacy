using System;
using UEEngine;
using UnityEngine;

public class UEInputHandlers
{
	public bool NeverMove = true;

	private static float mEdgeTanValue = -1f;

	public void Register()
	{
		DlgJoystick.On_JoystickMoveStart += On_JoystickMoveStart;
		DlgJoystick.On_JoystickMove += On_JoystickMove;
		DlgJoystick.On_JoystickMoveEnd += On_JoystickMoveEnd;
		DlgJoystick.On_JoystickTap += On_JoystickTap;
		EasyTouch.On_Cancel += On_Cancel;
		EasyTouch.On_TouchStart += On_TouchStart;
		EasyTouch.On_TouchDown += On_TouchDown;
		EasyTouch.On_TouchUp += On_TouchUp;
		EasyTouch.On_SimpleTap += On_SimpleTap;
		EasyTouch.On_DoubleTap += On_DoubleTap;
		EasyTouch.On_LongTapStart += On_LongTapStart;
		EasyTouch.On_LongTap += On_LongTap;
		EasyTouch.On_LongTapEnd += On_LongTapEnd;
		EasyTouch.On_DragStart += On_DragStart;
		EasyTouch.On_Drag += On_Drag;
		EasyTouch.On_DragEnd += On_DragEnd;
		EasyTouch.On_SwipeStart += On_SwipeStart;
		EasyTouch.On_Swipe += On_Swipe;
		EasyTouch.On_SwipeEnd += On_SwipeEnd;
		EasyTouch.On_PinchIn += On_PinchIn;
		EasyTouch.On_PinchOut += On_PinchOut;
		EasyTouch.On_PinchEnd += On_PinchEnd;
		EasyTouch.On_SwipeStart2Fingers += On_SwipStart2Fingers;
		EasyTouch.On_Swipe2Fingers += On_Swip2Fingers;
		EasyTouch.On_SwipeEnd2Fingers += On_SwipEnd2Fingers;
		UIManager uIMan = UEGlobal.GetUIMan();
		uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Combine(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
	}

	public void UnRegister()
	{
		DlgJoystick.On_JoystickMoveStart -= On_JoystickMoveStart;
		DlgJoystick.On_JoystickMove -= On_JoystickMove;
		DlgJoystick.On_JoystickMoveEnd -= On_JoystickMoveEnd;
		DlgJoystick.On_JoystickTap -= On_JoystickTap;
		EasyTouch.On_Cancel -= On_Cancel;
		EasyTouch.On_TouchStart -= On_TouchStart;
		EasyTouch.On_TouchDown -= On_TouchDown;
		EasyTouch.On_TouchUp -= On_TouchUp;
		EasyTouch.On_SimpleTap -= On_SimpleTap;
		EasyTouch.On_DoubleTap -= On_DoubleTap;
		EasyTouch.On_LongTapStart -= On_LongTapStart;
		EasyTouch.On_LongTap -= On_LongTap;
		EasyTouch.On_LongTapEnd -= On_LongTapEnd;
		EasyTouch.On_DragStart -= On_DragStart;
		EasyTouch.On_Drag -= On_Drag;
		EasyTouch.On_DragEnd -= On_DragEnd;
		EasyTouch.On_SwipeStart -= On_SwipeStart;
		EasyTouch.On_Swipe -= On_Swipe;
		EasyTouch.On_SwipeEnd -= On_SwipeEnd;
		EasyTouch.On_PinchIn -= On_PinchIn;
		EasyTouch.On_PinchOut -= On_PinchOut;
		EasyTouch.On_PinchEnd -= On_PinchEnd;
		EasyTouch.On_SwipeStart2Fingers -= On_SwipStart2Fingers;
		EasyTouch.On_Swipe2Fingers -= On_Swip2Fingers;
		EasyTouch.On_SwipeEnd2Fingers -= On_SwipEnd2Fingers;
		UIManager uIMan = UEGlobal.GetUIMan();
		uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Remove(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
	}

	private bool ShouldBlockInput()
	{
		UECamCtrlMan camCtrlMan = UEGlobal.GetGameRun().CamCtrlMan;
		if (camCtrlMan != null && camCtrlMan.GetCurCtrlAsAnim() != null)
		{
			return true;
		}
		return false;
	}

	private void On_JoystickTap(DlgJoystickParam move)
	{
		if (!ShouldBlockInput())
		{
			Vector2 joystickAxis = move.joystickAxis;
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null)
			{
				gameRun.PostMessage(302, 0);
			}
		}
	}

	private void On_JoystickMoveStart(DlgJoystickParam move)
	{
		if (!ShouldBlockInput())
		{
			PushMove(move);
		}
	}

	private void PushMove(DlgJoystickParam move)
	{
		if (!ShouldBlockInput())
		{
			PushMove(move.joystickAxis.x, move.joystickAxis.y);
		}
	}

	public void PushMove(float x, float y)
	{
		NeverMove = false;
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null)
		{
			return;
		}
		if (UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
		{
			gameRun.PostMessage(304, 0, UEMathUtil.FloatToFix16(x), UEMathUtil.FloatToFix16(y));
			return;
		}
		gameRun.PostMessage(200, 0, UEMathUtil.FloatToFix16(x), UEMathUtil.FloatToFix16(y));
		if (UEGlobal.GetUEHangUpTick() != null)
		{
			UEGlobal.GetUEHangUpTick().ResetCounter();
		}
	}

	private void On_JoystickMove(DlgJoystickParam move)
	{
		if (!ShouldBlockInput())
		{
			DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
			if (dialog != null)
			{
				UEGlobal.GetUIMan().SendGestureEvent(UIManager.UIGestureType.JoystickMove, dialog.gameObject);
			}
			PushMove(move);
		}
	}

	private void On_JoystickMoveEnd(DlgJoystickParam move)
	{
		if (!ShouldBlockInput())
		{
			PushMove(move);
		}
	}

	private void On_Cancel(Gesture gesture)
	{
	}

	private void On_TouchStart(Gesture gesture)
	{
		if (gesture != null)
		{
			DlgTouchScreen.ShowTouchPos(gesture.position);
		}
		if (UEGlobal.GetUEHangUpTick() != null)
		{
			UEGlobal.GetUEHangUpTick().ResetCounter();
		}
	}

	private void On_TouchDown(Gesture gesture)
	{
	}

	private void On_TouchUp(Gesture gesture)
	{
	}

	private void On_SimpleTap(Gesture gesture)
	{
		if (ShouldBlockInput() || gesture.pickedObjType == EasyTouch.PickedType.UI)
		{
			return;
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null)
		{
			return;
		}
		if (gesture.touchCount >= 3)
		{
			gameRun.PostMessage(100, 0);
		}
		else if (gesture.touchCount == 1)
		{
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				gameRun.PostMessage(400, 0, UEMathUtil.FloatToFix16(gesture.position.x), UEMathUtil.FloatToFix16(gesture.position.y));
			}
			if (UEGlobal.GetCamCtrlMan() == null || UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() == null)
			{
				gameRun.PostMessage(209, 0, UEMathUtil.FloatToFix16(gesture.position.x), UEMathUtil.FloatToFix16(gesture.position.y));
			}
		}
	}

	// PC: EasyTouch reads only real touches, so a short left mouse click is fed here
	// as a one-finger tap (same target selection / homeland logic as On_SimpleTap).
	public void OnMouseClick(Vector2 pos)
	{
		Gesture gesture = new Gesture();
		gesture.touchCount = 1;
		gesture.position = pos;
		gesture.startPosition = pos;
		gesture.pickedObjType = (IsNGuiAt(pos) ? EasyTouch.PickedType.UI : EasyTouch.PickedType.None);
		On_SimpleTap(gesture);
	}

	public bool CanDragSelectedHomeFurniture(Vector2 pos)
	{
		if (ShouldBlockInput() || IsNGuiAt(pos))
		{
			return false;
		}
		if (UEGlobal.GetCamCtrlMan() == null || UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() == null)
		{
			return false;
		}
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan == null || homeCellMan.GetCurrentSelectFurniture() == null || homeCellMan.GetCurrentSelectFurniture().ObjTransform == null)
		{
			return false;
		}
		Finger finger = new Finger();
		finger.startPosition = pos;
		return UEHomeCellMan.PickCurSelectedFurniture(ref finger, false);
	}

	public void OnMouseHomeDrag(Vector2 pos)
	{
		PostHomeFurnitureDragMsg(402, pos);
	}

	public void OnMouseHomeDragEnd(Vector2 pos)
	{
		PostHomeFurnitureDragMsg(403, pos);
	}

	private void PostHomeFurnitureDragMsg(int msgId, Vector2 pos)
	{
		if (ShouldBlockInput())
		{
			return;
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null && UEGlobal.GetHomeCellMan() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture().ObjTransform != null)
		{
			gameRun.PostMessage(msgId, 0, UEMathUtil.FloatToFix16(pos.x), UEMathUtil.FloatToFix16(pos.y));
		}
	}

	// Same NGUI check EasyTouch uses to mark a tap as PickedType.UI.
	private static bool IsNGuiAt(Vector2 pos)
	{
		EasyTouch et = EasyTouch.instance;
		if (et == null || !et.enabledNGuiMode || et.nGUICameras == null)
		{
			return UICamera.isOverUI;
		}
		for (int i = 0; i < et.nGUICameras.Count; i++)
		{
			Camera cam = et.nGUICameras[i];
			if (cam != null && cam.gameObject.activeSelf && Physics.Raycast(cam.ScreenPointToRay(pos), float.MaxValue, et.nGUILayers))
			{
				return true;
			}
		}
		return false;
	}

	private void On_DoubleTap(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_LongTapStart(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_LongTap(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_LongTapEnd(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_DragStart(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_Drag(Gesture gesture)
	{
		if (UEGlobal.GetHomeCellMan() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture().ObjTransform != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture().ObjTransform.gameObject == gesture.pickObject)
		{
			PostHomeFurnitureDragMsg(402, gesture.position);
		}
	}

	private void On_DragEnd(Gesture gesture)
	{
		if (UEGlobal.GetHomeCellMan() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture() != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture().ObjTransform != null && UEGlobal.GetHomeCellMan().GetCurrentSelectFurniture().ObjTransform.gameObject == gesture.pickObject)
		{
			PostHomeFurnitureDragMsg(403, gesture.position);
		}
	}

	private void On_SwipeStart(Gesture gesture)
	{
		// EasyTouch.OneFinger fires On_Swipe on the same frame as On_SwipeStart,
		// so skip rotating here to avoid doubling rotation on the first swipe frame.
	}

	private void On_Swipe(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
			CameraRotate(gesture, false);
		}
	}

	private void On_SwipeEnd(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
			CameraRotate(gesture, true);
		}
	}

	private void CameraRotate(Gesture gesture, bool isEnd)
	{
		if (ShouldBlockInput() || gesture.touchCount != 1)
		{
			return;
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config != null && config.GameSet.isGameCam2DMode && !config.GameSet.modify2dViewCam)
		{
			return;
		}
		if (gesture.pickedObjType == EasyTouch.PickedType.UI && gesture.pickObject != null)
		{
			DlgChatOutputMini dlgChatOutputMini = NGUITools.FindInParents<DlgChatOutputMini>(gesture.pickObject);
			if (dlgChatOutputMini == null)
			{
				return;
			}
		}
		Vector2 deltaPositionPerFrame = gesture.deltaPositionPerFrame;
		if (!isEnd)
		{
			if (deltaPositionPerFrame.sqrMagnitude < 0.0001f)
			{
				return;
			}
			float maxDeltaX = Mathf.Max(60f, (float)Screen.width * 0.35f);
			float maxDeltaY = Mathf.Max(60f, (float)Screen.height * 0.35f);
			deltaPositionPerFrame.x = Mathf.Clamp(deltaPositionPerFrame.x, 0f - maxDeltaX, maxDeltaX);
			deltaPositionPerFrame.y = Mathf.Clamp(deltaPositionPerFrame.y, 0f - maxDeltaY, maxDeltaY);
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null)
		{
			deltaPositionPerFrame = HandleRotateDeltaPos(deltaPositionPerFrame);
			gameRun.PostMessage(300, 0, (int)deltaPositionPerFrame.x, (int)deltaPositionPerFrame.y, isEnd ? 1 : 0);
		}
		UEGlobal.GetUIMan().SendGestureEvent(UIManager.UIGestureType.CameraRotaion, null);
	}

	private static float GetEdgeTanValue()
	{
		if (mEdgeTanValue < 0f)
		{
			int num = 45;
			if (UEGlobal.GetClientSpecialConf() != null)
			{
				num = UEGlobal.GetClientSpecialConf().CamRotateDegree;
			}
			mEdgeTanValue = Mathf.Tan(UEMathUtil.DegreeToRadian(num));
		}
		return mEdgeTanValue;
	}

	private Vector2 HandleRotateDeltaPos(Vector2 delPos)
	{
		if (delPos.x == 0f || delPos.y == 0f)
		{
			return delPos;
		}
		float num = Mathf.Abs(delPos.x);
		float num2 = Mathf.Abs(delPos.y);
		float edgeTanValue = GetEdgeTanValue();
		if (num >= num2)
		{
			if (num2 / num < edgeTanValue)
			{
				delPos.y = 0f;
			}
		}
		else if (num / num2 > edgeTanValue)
		{
			delPos.x = 0f;
		}
		return delPos;
	}

	private void On_PinchIn(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
			CameraZoom(gesture, true);
		}
	}

	private void On_PinchOut(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
			CameraZoom(gesture, false);
		}
	}

	private void On_PinchEnd(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
			CameraZoom(gesture, true);
		}
	}

	private void CameraZoom(Gesture gesture, bool isZoomIn)
	{
		if (!ShouldBlockInput() && gesture.pickedObjType != EasyTouch.PickedType.UI && gesture.touchCount == 2)
		{
			float num = gesture.deltaPinch * Time.deltaTime;
			num *= (float)(isZoomIn ? 1 : (-1));
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null)
			{
				gameRun.PostMessage(301, 0, UEMathUtil.FloatToFix16(num));
			}
		}
	}

	private void On_SwipStart2Fingers(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_Swip2Fingers(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void On_SwipEnd2Fingers(Gesture gesture)
	{
		if (!ShouldBlockInput())
		{
		}
	}

	private void UIGestureInput(UIManager.UIGestureType type, GameObject go)
	{
		if (UEGlobal.GetXmlConfigMan() == null)
		{
			return;
		}
		UEUIEventConf config = UEGlobal.GetXmlConfigMan().GetConfig<UEUIEventConf>(UEXmlConfigMan.ConfigType.UEUIEventConf);
		if (config == null || !config.CanSendEvent(type))
		{
			return;
		}
		bool flag = false;
		int num = -1;
		if (go != null)
		{
			string hierarchy = UEUITools.GetHierarchy(go);
			num = config.GetIDByPath(hierarchy);
			if (num > 0)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			UEC2SCmd.UIOpenEventNotify(type, num, UICamera.lastTouchPosition);
		}
	}
}
