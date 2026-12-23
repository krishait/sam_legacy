using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEAnimCamCtrl : UECameraCtrl
{
	private Queue<UECamAnimPlay> mQueAnimation = new Queue<UECamAnimPlay>();

	private UECamAnimPlay mCurCameraAni;

	public UEAnimCamCtrl()
	{
		base.CtrlType = CTRL_TYPE.ANIM;
	}

	public override bool Reset()
	{
		base.Reset();
		ShowCamCover(false);
		mQueAnimation.Clear();
		if (mCurCameraAni != null)
		{
			mCurCameraAni.StopAnim();
			mCurCameraAni.Reset();
			mCurCameraAni = null;
		}
		return true;
	}

	public override void Tick(uint deltime)
	{
		GameObject cameraMain = UEEngineRoot.UECamera.CameraMain;
		if (cameraMain == null)
		{
			return;
		}
		if (mCurCameraAni != null)
		{
			if (mCurCameraAni.IsAnimPlaying())
			{
				Vector3 pos = base.Pos;
				Vector3 dir = base.Dir;
				mCurCameraAni.GetCamPosDir(ref pos, ref dir);
				SetPos(pos);
				SetDir(dir);
				return;
			}
			mCurCameraAni = null;
			ShowCamCover(false);
		}
		if (mQueAnimation.Count > 0)
		{
			mCurCameraAni = mQueAnimation.Dequeue();
			mCurCameraAni.PlayAnim();
			ShowCamCover(mCurCameraAni.ShowCoverDlg);
		}
	}

	public bool CheckEndCamAni()
	{
		if (mCurCameraAni == null)
		{
			return true;
		}
		return false;
	}

	public bool HideElsePlayer()
	{
		return mCurCameraAni != null && mCurCameraAni.HideElsePlayer;
	}

	public void ShowCamCover(bool show)
	{
		if (show)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgCameraMove>();
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgCameraMove>();
		}
	}

	public void PlayCamAnimation(List<string> lstAni, UEObject obj = null, bool reset = false, bool showcover = false, bool hideelse = false)
	{
		if (lstAni != null && lstAni.Count > 0)
		{
			if (reset)
			{
				Reset();
			}
			for (int i = 0; i < lstAni.Count; i++)
			{
				UECamAnimPlay uECamAnimPlay = new UECamAnimPlay();
				uECamAnimPlay.AnimPathName = lstAni[i];
				uECamAnimPlay.RelativeObject = obj;
				uECamAnimPlay.ShowCoverDlg = showcover;
				uECamAnimPlay.HideElsePlayer = hideelse;
				mQueAnimation.Enqueue(uECamAnimPlay);
				UEEngineRoot.ResMgr.PreloadAsset(lstAni[i]);
			}
			GameObject cameraMain = UEEngineRoot.UECamera.CameraMain;
			if (!(cameraMain == null))
			{
				SetPos(cameraMain.transform.position);
				SetDir(cameraMain.transform.forward);
			}
		}
	}

	public void StopCurAnim()
	{
		if (mCurCameraAni != null)
		{
			mCurCameraAni.StopAnim();
		}
	}
}
