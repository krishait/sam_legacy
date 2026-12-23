using UEEngine;
using UnityEngine;

public class UELoginCamCtrl : UECameraCtrl
{
	public enum WATCH_STATE
	{
		FIXED = 0,
		CHANGE_POS = 1,
		PLAY_ANIM = 2
	}

	public class WatchParam
	{
		public Vector3 CamPos;

		public Vector3 CamDir;

		public UECamAnimPlay CamAnim;
	}

	private WATCH_STATE mWatchState;

	private UECounter mCntTrans;

	private WatchParam mCurWatch;

	private bool mPrintFirstFrameInfo;

	public UELoginCamCtrl()
	{
		base.CtrlType = CTRL_TYPE.LOGIN;
		mCntTrans = new UECounter();
		mCntTrans.period = 500u;
		mCntTrans.Reset();
	}

	public override bool Reset()
	{
		bool result = base.Reset();
		UELoginRoleConf loginConf = UELogin.Get().LoginConf;
		if (loginConf != null && loginConf.GetSelectRoleInfo() != null)
		{
			FixPosDir(loginConf.GetSelectRoleInfo().camPos, loginConf.GetSelectRoleInfo().camDir);
		}
		return result;
	}

	public void FixPosDir(Vector3 pos, Vector3 dir)
	{
		EndCurWatch();
		SetDestPos(pos);
		SetDestDir(dir);
		mWatchState = WATCH_STATE.FIXED;
	}

	public void EndCurWatch()
	{
		if (mCurWatch != null)
		{
			mWatchState = WATCH_STATE.FIXED;
			if (mCurWatch.CamAnim != null)
			{
				mCurWatch.CamAnim.StopAnim();
			}
		}
	}

	public void StartWatch(WatchParam param)
	{
		EndCurWatch();
		if (param != null)
		{
			mCurWatch = param;
			mCntTrans.Reset();
			SetDestPos(mCurWatch.CamPos, mCntTrans.period);
			SetDestDir(mCurWatch.CamDir, mCntTrans.period);
			mWatchState = WATCH_STATE.CHANGE_POS;
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mCurWatch == null)
		{
			return;
		}
		if (mWatchState == WATCH_STATE.CHANGE_POS)
		{
			if (mCntTrans.IncCounter(deltime))
			{
				mWatchState = WATCH_STATE.PLAY_ANIM;
				if (mCurWatch.CamAnim != null)
				{
					mCurWatch.CamAnim.PlayAnim(true);
				}
			}
		}
		else
		{
			if (mWatchState != WATCH_STATE.PLAY_ANIM)
			{
				return;
			}
			if (mCurWatch.CamAnim == null || !mCurWatch.CamAnim.IsAnimPlaying())
			{
				mWatchState = WATCH_STATE.FIXED;
				return;
			}
			Vector3 pos = base.Pos;
			Vector3 dir = base.Dir;
			mCurWatch.CamAnim.GetCamPosDir(ref pos, ref dir);
			SetPos(pos);
			SetDir(dir);
			if (mPrintFirstFrameInfo)
			{
				UELogMan.LogMsg("CamInitPos: " + pos.ToString("f4"));
				UELogMan.LogMsg("CamInitRotRot: " + Quaternion.FromToRotation(Vector3.forward, dir).eulerAngles.ToString("f4"));
				mPrintFirstFrameInfo = false;
			}
		}
	}
}
