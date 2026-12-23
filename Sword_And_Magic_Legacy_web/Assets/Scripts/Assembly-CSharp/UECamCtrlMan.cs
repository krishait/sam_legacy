using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UECamCtrlMan
{
	private UECameraCtrl mCurCamCtrl;

	private UEGameCamCtrl mGameCamCtrl;

	private UEAnimCamCtrl mAnimCamCtrl;

	private UELoginCamCtrl mLoginCamCtrl;

	private UEFreeCamCtrl mFreeCamCtrl;

	private UEHomeCamCtrl mHomeCamCtrl;

	private Transform mMainCamTrans;

	public UECamCtrlMan()
	{
		mCurCamCtrl = null;
		mGameCamCtrl = new UEGameCamCtrl();
		mAnimCamCtrl = new UEAnimCamCtrl();
		mLoginCamCtrl = new UELoginCamCtrl();
		mFreeCamCtrl = new UEFreeCamCtrl();
		mHomeCamCtrl = new UEHomeCamCtrl();
		if (UEEngineRoot.UECamera != null && UEEngineRoot.UECamera.CameraMain != null)
		{
			mMainCamTrans = UEEngineRoot.UECamera.CameraMain.transform;
		}
		else
		{
			UELogMan.LogError("main camera doesn't have a parent!");
		}
	}

	public UECameraCtrl GetCurCamera()
	{
		return mCurCamCtrl;
	}

	public UEGameCamCtrl GetCurCtrlAsGame()
	{
		return (mCurCamCtrl != mGameCamCtrl) ? null : mGameCamCtrl;
	}

	public UEAnimCamCtrl GetCurCtrlAsAnim()
	{
		return (mCurCamCtrl != mAnimCamCtrl) ? null : mAnimCamCtrl;
	}

	public UELoginCamCtrl GetCurCtrlAsLogin()
	{
		return (mCurCamCtrl != mLoginCamCtrl) ? null : mLoginCamCtrl;
	}

	public UEFreeCamCtrl GetCurCtrlAsFree()
	{
		return (mCurCamCtrl != mFreeCamCtrl) ? null : mFreeCamCtrl;
	}

	public UEHomeCamCtrl GetCurCtrlAsHome()
	{
		return (mCurCamCtrl != mHomeCamCtrl) ? null : mHomeCamCtrl;
	}

	public UEGameCamCtrl GetGameCamCtrl()
	{
		return mGameCamCtrl;
	}

	public bool ShouldHideElsePlayer()
	{
		if (GetCurCtrlAsAnim() == null)
		{
			return false;
		}
		return mAnimCamCtrl.HideElsePlayer();
	}

	public bool Tick(uint deltime)
	{
		if (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMEGAME)
		{
			if (mGameCamCtrl != null)
			{
				mGameCamCtrl.Tick(deltime);
			}
			if (mAnimCamCtrl != null)
			{
				mAnimCamCtrl.Tick(deltime);
			}
			if (mHomeCamCtrl != null)
			{
				mHomeCamCtrl.Tick(deltime);
			}
		}
		else if (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMELOGIN && mLoginCamCtrl != null)
		{
			mLoginCamCtrl.Tick(deltime);
		}
		if (mCurCamCtrl != null)
		{
			ApplyCamTrans(mCurCamCtrl.Pos, mCurCamCtrl.Dir);
		}
		if (mCurCamCtrl == mAnimCamCtrl && mAnimCamCtrl.CheckEndCamAni())
		{
			SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME);
		}
		return true;
	}

	public void SetCurCamCtrl(UECameraCtrl.CTRL_TYPE type, bool isReset = false)
	{
		UECameraCtrl uECameraCtrl = null;
		switch (type)
		{
		case UECameraCtrl.CTRL_TYPE.GAME:
			uECameraCtrl = mGameCamCtrl;
			break;
		case UECameraCtrl.CTRL_TYPE.ANIM:
			uECameraCtrl = mAnimCamCtrl;
			break;
		case UECameraCtrl.CTRL_TYPE.LOGIN:
			uECameraCtrl = mLoginCamCtrl;
			break;
		case UECameraCtrl.CTRL_TYPE.FREE:
			uECameraCtrl = mFreeCamCtrl;
			break;
		case UECameraCtrl.CTRL_TYPE.HOME:
			uECameraCtrl = mHomeCamCtrl;
			break;
		}
		if (mCurCamCtrl != uECameraCtrl)
		{
			if (mCurCamCtrl != null)
			{
				if (mCurCamCtrl == mLoginCamCtrl)
				{
					mLoginCamCtrl.EndCurWatch();
				}
				else if (mCurCamCtrl == mAnimCamCtrl)
				{
					mAnimCamCtrl.Reset();
				}
			}
			mCurCamCtrl = uECameraCtrl;
		}
		if (isReset && mCurCamCtrl != null)
		{
			mCurCamCtrl.Reset();
		}
	}

	public bool ProcessMessage(UEMsg msg)
	{
		switch (msg.id)
		{
		case 300:
			OnMsgRotate(msg);
			break;
		case 301:
			OnMsgZooming(msg);
			break;
		case 302:
			OnMsgQuickRecover(msg);
			break;
		case 303:
			OnMsgCamerePush(msg);
			break;
		case 304:
			OnMsgCamereHomeMove(msg);
			break;
		}
		return true;
	}

	public void PlayCamAnimation(List<string> lstani, UEObject obj = null, bool reset = false, bool showcover = false, bool hideelse = false)
	{
		SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.ANIM);
		UEAnimCamCtrl curCtrlAsAnim = GetCurCtrlAsAnim();
		if (curCtrlAsAnim != null)
		{
			curCtrlAsAnim.PlayCamAnimation(lstani, obj, reset, showcover, hideelse);
		}
	}

	public void StopCamAnimation()
	{
		UEAnimCamCtrl curCtrlAsAnim = GetCurCtrlAsAnim();
		if (curCtrlAsAnim != null)
		{
			curCtrlAsAnim.Reset();
		}
	}

	private void OnMsgRotate(UEMsg msg)
	{
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan == null || !pKWatchMan.PKWatchOn)
		{
			DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
			if (dialog == null || !dialog.IsShow())
			{
				return;
			}
		}
		if (GetCurCtrlAsGame() != null)
		{
			mGameCamCtrl.OnCamRotate(msg);
		}
		else if (GetCurCtrlAsFree() != null)
		{
			mFreeCamCtrl.OnCamRotate(msg);
		}
		else if (GetCurCtrlAsHome() != null)
		{
			mHomeCamCtrl.OnCamRotate(msg);
		}
	}

	private void OnMsgZooming(UEMsg msg)
	{
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (!(dialog == null) && dialog.IsShow() && GetCurCtrlAsGame() != null)
		{
			mGameCamCtrl.OnCamZooming(msg);
		}
	}

	private void OnMsgQuickRecover(UEMsg msg)
	{
		mGameCamCtrl.OnQuickRecover(msg.param1 != 0, msg.param2 != 0);
	}

	private void OnMsgCamerePush(UEMsg msg)
	{
		mFreeCamCtrl.OnCameraPush(msg);
	}

	private void OnMsgCamereHomeMove(UEMsg msg)
	{
		mHomeCamCtrl.OnCameraPush(msg);
	}

	private void ApplyCamTrans(Vector3 pos, Vector3 dir)
	{
		if (mMainCamTrans != null)
		{
			mMainCamTrans.position = pos;
			mMainCamTrans.forward = dir;
			if (UEEngineRoot.UECamera.ShakeComp != null && UEEngineRoot.UECamera.ShakeComp.Enable)
			{
				Vector3 position = mMainCamTrans.position;
				Vector3 end = UEEngineRoot.UECamera.Camera.transform.position;
				float fraction = 1f;
				UECollision.CameraTrace(position, end - position, ref end, ref fraction);
				UEEngineRoot.UECamera.Camera.transform.position = end;
			}
		}
	}

	public void OnJumpToInstance()
	{
		UEGlobal.GetCamCtrlMan().StopCamAnimation();
		UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME);
		UEGlobal.GetCamCtrlMan().GetGameCamCtrl().Reset();
	}
}
