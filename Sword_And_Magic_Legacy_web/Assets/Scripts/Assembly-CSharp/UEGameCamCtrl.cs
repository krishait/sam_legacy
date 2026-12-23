using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEGameCamCtrl : UECameraCtrl
{
	public class RecoverParam
	{
		public bool isValid;

		public float mPitchDes;

		public float mDistanceDes;
	}

	public class LockParam
	{
		public UEObject target;

		public Vector3 pos = UEGlobal.INVALID_POS;

		public UECounter cnt = new UECounter();

		public LockParam()
		{
			Reset();
		}

		public bool IsActive()
		{
			return (target != null || pos != UEGlobal.INVALID_POS) && !cnt.pause && !cnt.IsFull();
		}

		public void Reset()
		{
			target = null;
			pos = UEGlobal.INVALID_POS;
			cnt.pause = true;
			cnt.Reset();
		}

		public bool GetLookPos(ref Vector3 lookPos)
		{
			if (IsActive())
			{
				if (target != null)
				{
					UEActorEntity activeEntity = target.GetActiveEntity();
					if (activeEntity == null)
					{
						lookPos = target.GetPos();
						return true;
					}
					Transform modelTransform = activeEntity.GetModelTransform("LOOK");
					if (modelTransform != null)
					{
						lookPos = modelTransform.position;
						return true;
					}
				}
				else if (pos != UEGlobal.INVALID_POS)
				{
					lookPos = pos;
					return true;
				}
			}
			return false;
		}
	}

	private bool mIsQuickRecover;

	private bool mIsAutoSetCamForFight;

	private bool mIsLimitedByHostBuff;

	private bool mIsRecover;

	private float mDistanceDes = 6f;

	private float mDistanceCur = 6f;

	private float mPitchDes = 15f;

	private float mPitch = 15f;

	private float mYawDes;

	private float mYaw;

	private bool mIsManualTruning;

	private uint mAutoOrientMask = 1u;

	private Vector3 mViewPos = Vector3.zero;

	private float mQuickRecoverSpeed = 720f;

	private float mSkillCtrlCamOffsetSpeed = 70f;

	private const float _cameraOffsetSpeed = 6f;

	private const float _camMinPitchSpeed = 20f;

	private const float _camMaxPitchSpeed = 90f;

	private const float _camMinYawSpeed = 0f;

	private const float _camMaxYawSpeed = 60f;

	private const float _maxDistance = 12f;

	private const float _minDistance = 2.5f;

	private const float _followCamSpeedMin = 5f;

	private const float _zoomDistanceRate = 0.5f;

	private const float _lookHeight = 1.8f;

	private const float _minMovePitchAngle = 0f;

	private const float _maxMovePitchAngleHigh = 45f;

	private const float _maxMovePitchAngleLow = 15f;

	private RecoverParam _RecoverParam;

	private LockParam _lockParam;

	private bool mIsLockCamForFight;

	private UEClientSpecialConf mClientConfig;

	public float CurOffset
	{
		get
		{
			return mDistanceCur;
		}
	}

	public float CurPitchDeg
	{
		get
		{
			return mPitch;
		}
	}

	private float LockCamSpeed
	{
		get
		{
			if (mClientConfig == null)
			{
				return 360f;
			}
			return mClientConfig.LockCamSpeed;
		}
		set
		{
		}
	}

	private float LockCamDrgee
	{
		get
		{
			if (mClientConfig == null)
			{
				return 15f;
			}
			return mClientConfig.LockCamDrgee;
		}
		set
		{
		}
	}

	private float LockLimitCircular
	{
		get
		{
			if (mClientConfig == null)
			{
				return 3f;
			}
			return mClientConfig.LockLimitCircular;
		}
		set
		{
		}
	}

	private float LockTransMax
	{
		get
		{
			if (mClientConfig == null)
			{
				return 1f;
			}
			return mClientConfig.LockTransMax;
		}
		set
		{
		}
	}

	public UEGameCamCtrl()
	{
		base.CtrlType = CTRL_TYPE.GAME;
		_RecoverParam = new RecoverParam();
		_lockParam = new LockParam();
	}

	public override void Tick(uint deltime)
	{
		if (mClientConfig == null)
		{
			mClientConfig = UEGlobal.GetClientSpecialConf();
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (_lockParam != null && !_lockParam.cnt.pause && _lockParam.cnt.IncCounter(deltime))
		{
			_lockParam.cnt.pause = true;
			_lockParam.cnt.Reset();
			if (!mIsLimitedByHostBuff)
			{
				Recover();
			}
		}
		UpdateCameraCtrlInfo();
		UpdateAutoOrientFlag();
		UpdateCameraOrientation(deltime);
		UpdateCameraLookAtPos(deltime);
		UpdateCameraOffset(deltime);
	}

	private void UpdateCameraOrientation(uint deltime)
	{
		float num = (float)deltime * 0.001f;
		if ((mAutoOrientMask & 1) != 0)
		{
			float num2 = ClipDegreeDiff(mPitchDes - mPitch);
			float num3 = GetCamPitchSpeed(num2) * num;
			if (num2 > num3)
			{
				mPitch += num3;
			}
			else if (num2 < 0f - num3)
			{
				mPitch -= num3;
			}
			else
			{
				mPitch = mPitchDes;
			}
		}
		if ((mAutoOrientMask & 2) != 0)
		{
			if (mIsLockCamForFight)
			{
				SetYawDesForLockCam();
			}
			float num4 = ClipDegreeDiff(mYawDes - mYaw);
			float num5 = GetCamYawSpeed(num4) * num;
			if (num4 > num5)
			{
				mYaw += num5;
			}
			else if (num4 < 0f - num5)
			{
				mYaw -= num5;
			}
			else
			{
				mYaw = mYawDes;
			}
		}
		if (mPitch == mPitchDes)
		{
			if (mIsRecover)
			{
				mIsRecover = false;
			}
			if (mYaw == mYawDes && mIsQuickRecover)
			{
				mIsQuickRecover = false;
			}
		}
		Quaternion quaternion = Quaternion.Euler(mPitch, mYaw, 0f);
		SetDir(quaternion * Vector3.forward);
	}

	private void UpdateCameraOffset(uint deltime)
	{
		float num = (float)deltime * 0.001f;
		float num2 = GetCamOffsetSpeed() * num;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			float realMaxDistance = GetRealMaxDistance();
			if (!mIsLimitedByHostBuff)
			{
				mDistanceDes = Mathf.Clamp(mDistanceDes, 2.5f, realMaxDistance);
				if (hostPlayer.FSM != null && UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill)
				{
					mDistanceDes = hostPlayer.FSM.SkillVisual.SetCamDist(mDistanceDes, realMaxDistance, 2.5f);
				}
			}
		}
		float fraction = 1f;
		Vector3 end = base.Pos;
		if (mDistanceDes > mDistanceCur)
		{
			if (mDistanceCur + num2 >= mDistanceDes)
			{
				mDistanceCur = mDistanceDes;
			}
			else
			{
				mDistanceCur += num2;
			}
		}
		else if (mDistanceCur - num2 <= mDistanceDes)
		{
			mDistanceCur = mDistanceDes;
		}
		else
		{
			mDistanceCur -= num2;
		}
		if (UECollision.CameraTrace(mViewPos, (0f - mDistanceDes) * base.Dir, ref end, ref fraction))
		{
			mDistanceCur = mDistanceDes * fraction;
		}
		end = mViewPos - mDistanceCur * base.Dir;
		SetPos(end);
	}

	private void UpdateCameraLookAtPos(uint deltime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.mFirstInited)
		{
			float num = (float)deltime * 0.001f;
			float num2 = Mathf.Max(5f, hostPlayer.GetMoveSpeed() * 1.5f);
			float num3 = 5f;
			Vector3 pos = hostPlayer.GetPos();
			UEObject uEObject = UEGlobal.GetObject(hostPlayer.GetSelTarget());
			pos.y += 1.8f;
			Vector3 vector = pos - mViewPos;
			float magnitude = vector.magnitude;
			float num4 = num * num2;
			if (magnitude > num3 || magnitude < num4)
			{
				mViewPos = pos;
			}
			else
			{
				mViewPos += vector * num4;
			}
		}
	}

	private void UpdateAutoOrientFlag()
	{
		bool flag = false;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && (hostPlayer.IsMoving() || (hostPlayer.FSM != null && hostPlayer.FSM.SkillVisual.IsControlCamFace()) || mIsQuickRecover || mIsAutoSetCamForFight || mIsRecover || IsLockFaceToPos() || UEGlobal.GetGame().Config.GameSet.isGameCam2DMode || mIsLockCamForFight))
		{
			flag = true;
		}
		if (flag)
		{
			if (!mIsManualTruning || IsLockFaceToPos())
			{
				mAutoOrientMask |= 3u;
			}
			return;
		}
		mAutoOrientMask &= 4294967293u;
		if (mIsLimitedByHostBuff && !mIsManualTruning)
		{
			mAutoOrientMask |= 1u;
		}
	}

	private void UpdateCameraCtrlInfo()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		bool flag = false;
		List<BuffInfo> lstBuffInfo = hostPlayer.LstBuffInfo;
		SkillExpTypes.SKILL_BUFF sKILL_BUFF = null;
		if (lstBuffInfo != null && lstBuffInfo.Count > 0)
		{
			for (int i = 0; i < lstBuffInfo.Count; i++)
			{
				sKILL_BUFF = UEBuff.GetBuffById(lstBuffInfo[i].id);
				if (sKILL_BUFF != null && sKILL_BUFF.doModifyCam)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag != mIsLimitedByHostBuff)
		{
			if (flag)
			{
				SaveRecoverData();
			}
			else
			{
				Recover();
			}
		}
		mIsLimitedByHostBuff = flag;
		if (mIsLimitedByHostBuff)
		{
			mIsQuickRecover = false;
			mIsRecover = false;
			if (sKILL_BUFF != null)
			{
				mDistanceDes = sKILL_BUFF.camDistance;
				mPitchDes = Mathf.Clamp(mPitchDes, sKILL_BUFF.camPitchMin, sKILL_BUFF.camPitchMax);
			}
		}
		if (UEGlobal.GetGame().Config.GameSet.isGameCam2DMode)
		{
			mIsAutoSetCamForFight = false;
			mIsRecover = false;
			mIsLockCamForFight = false;
		}
		if (mIsLockCamForFight && !hostPlayer.Fighting)
		{
			mIsLockCamForFight = false;
		}
		if (!mIsQuickRecover)
		{
			SetCameraFollowDest();
		}
	}

	private void SetCameraFollowDest()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (IsLockFaceToPos())
		{
			Vector3 lookPos = UEGlobal.INVALID_POS;
			if (_lockParam.GetLookPos(ref lookPos))
			{
				Vector3 vector = lookPos - hostPlayer.GetPos();
				Vector3 vector2 = vector;
				vector2.y = 0f;
				mPitchDes = Vector3.Angle(vector2, vector);
				if (vector.y > 0f)
				{
					mPitchDes = 0f - mPitchDes;
				}
				mYawDes = Vector3.Angle(Vector3.forward, vector2);
				if (vector2.x < 0f)
				{
					mYawDes = 0f - mYawDes;
				}
			}
			else
			{
				_lockParam.Reset();
				Recover();
			}
		}
		else if (UEGlobal.GetGame().Config.GameSet.isGameCam2DMode && !mIsLimitedByHostBuff)
		{
			mPitchDes = 35f;
		}
		else
		{
			if (!UEGlobal.GetConfig().GameSet.modifyJoystickCam)
			{
				return;
			}
			UEObject uEObject = UEGlobal.GetObject(hostPlayer.GetSelTarget());
			if (uEObject == null || (mIsAutoSetCamForFight && uEObject != null && uEObject.IsCanBeSeenByTheMainCam()))
			{
				mIsAutoSetCamForFight = false;
			}
			if (mIsAutoSetCamForFight || mIsLockCamForFight)
			{
				return;
			}
			float num = 0f;
			if (!mIsLimitedByHostBuff && !mIsRecover)
			{
				mPitchDes = GetMovePitchDest(ref mDistanceCur);
			}
			Vector3 dir = hostPlayer.GetDir();
			if (hostPlayer.IsMoving())
			{
				if (hostPlayer.LockingFace)
				{
					return;
				}
				dir = hostPlayer.GetPos() - hostPlayer.MoveCtrl.LastPos;
				if (dir == Vector3.zero)
				{
					dir = hostPlayer.GetDir();
				}
			}
			else
			{
				dir = hostPlayer.GetDir();
			}
			mYawDes = Vector3.Angle(Vector3.forward, dir);
			if (dir.x < 0f)
			{
				mYawDes = 0f - mYawDes;
			}
		}
	}

	private void Recover()
	{
		if (_RecoverParam != null && _RecoverParam.isValid)
		{
			mPitchDes = _RecoverParam.mPitchDes;
			mDistanceDes = _RecoverParam.mDistanceDes;
			_RecoverParam.isValid = false;
			mIsRecover = true;
		}
	}

	private void SaveRecoverData()
	{
		if (IsLockFaceToPos() || mIsLimitedByHostBuff)
		{
			if (_RecoverParam != null)
			{
				_RecoverParam.isValid = true;
				_RecoverParam.mPitchDes = 15f;
				_RecoverParam.mDistanceDes = 7f;
			}
		}
		else if (_RecoverParam != null)
		{
			_RecoverParam.mPitchDes = mPitchDes;
			_RecoverParam.mDistanceDes = mDistanceDes;
			_RecoverParam.isValid = true;
		}
	}

	private float GetCamYawSpeed(float fYawDiff)
	{
		if (mIsQuickRecover)
		{
			return mQuickRecoverSpeed;
		}
		if (mIsLockCamForFight)
		{
			if (mClientConfig != null)
			{
				return mClientConfig.LockCamSpeed;
			}
			return LockCamSpeed;
		}
		if (IsLockFaceToPos())
		{
			return 60f * Mathf.Abs(ClipDegreeDiff(mYawDes) - ClipDegreeDiff(mYaw)) / 180f;
		}
		fYawDiff = ClipDegreeDiff(fYawDiff);
		float num = 1f - Mathf.Abs(Mathf.Abs(fYawDiff) - 90f) / 90f;
		float num2 = 60f * num;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.FSM != null && hostPlayer.FSM.SkillVisual.IsControlCamFace())
		{
			num2 *= 10f;
		}
		return num2;
	}

	private float ClipDegreeDiff(float fYawDiff)
	{
		while (fYawDiff > 180f)
		{
			fYawDiff -= 360f;
		}
		while (fYawDiff < -180f)
		{
			fYawDiff += 360f;
		}
		if (Mathf.Abs(fYawDiff) < 0.01f)
		{
			return 0f;
		}
		return fYawDiff;
	}

	private float GetCamOffsetSpeed()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.FSM != null && hostPlayer.FSM.SkillVisual.IsCtrlCamDist())
		{
			return mSkillCtrlCamOffsetSpeed;
		}
		return 6f;
	}

	private float GetCamPitchSpeed(float fPitchDiff)
	{
		if (mIsQuickRecover)
		{
			return mQuickRecoverSpeed;
		}
		if (IsLockFaceToPos())
		{
			return 90f * Mathf.Abs(mPitchDes - mPitch) / 180f * 0.5f;
		}
		fPitchDiff = ClipDegreeDiff(fPitchDiff);
		float num = Mathf.Abs(fPitchDiff) / 180f;
		return 20f + 70f * num;
	}

	private float GetMovePitchDest(ref float distance)
	{
		distance = Mathf.Clamp(distance, 2.5f, GetRealMaxDistance());
		float num = (distance - 2.5f) / (GetRealMaxDistance() - 2.5f);
		return Mathf.Clamp(mPitch, 0f, Mathf.Max(15f, 45f * num));
	}

	private float ClipPitchDegree(ref float pitch)
	{
		pitch = Mathf.Clamp(pitch, -89f, 60f);
		return pitch;
	}

	private float GetZoomDistanceRate()
	{
		return 0.5f / UEMainFrame.Get().ScreenScale;
	}

	public float GetRealMaxDistance()
	{
		float num = 1f;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			num = hostPlayer.GetObjScale();
			if (hostPlayer.FSM.GetCurStateAs_PathMove() != null)
			{
				num *= 1.5f;
			}
		}
		return 2.5f + num * 9.5f;
	}

	public float GetDestYaw()
	{
		return mYawDes;
	}

	public float GetDestPitch()
	{
		return mPitchDes;
	}

	public float GetDestDistance()
	{
		return mDistanceDes;
	}

	public void SetGameCamParam(float desDis, float desYaw, float desPitch)
	{
		mDistanceDes = desDis;
		mYawDes = desYaw;
		mPitchDes = desPitch;
	}

	private bool IsLockFaceToPos()
	{
		return _lockParam != null && _lockParam.IsActive();
	}

	public void OnCamRotate(UEMsg msg)
	{
		if (UEGlobal.GetConfig().DebugSet.showState)
		{
			UELogMan.LogError("on game cam rotate!");
		}
		if (IsLockFaceToPos())
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.InQTEState)
		{
			return;
		}
		if ((msg.param3 != 0) ? true : false)
		{
			mIsManualTruning = false;
			return;
		}
		mIsLockCamForFight = false;
		mIsQuickRecover = false;
		mIsAutoSetCamForFight = false;
		mIsRecover = false;
		mAutoOrientMask = 0u;
		mIsManualTruning = true;
		float num = msg.param1;
		float num2 = msg.param2;
		mYaw += num * GetDegreePixcelRatioWidth();
		mYaw = ClipYawDegree(mYaw);
		mYawDes = mYaw;
		if (mIsLimitedByHostBuff)
		{
			mPitch -= num2 * GetDegreePixcelRatioHeight();
			List<BuffInfo> lstBuffInfo = hostPlayer.LstBuffInfo;
			if (lstBuffInfo != null)
			{
				for (int i = 0; i < lstBuffInfo.Count; i++)
				{
					SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(lstBuffInfo[i].id);
					if (buffById != null && buffById.doModifyCam)
					{
						mPitch = Mathf.Clamp(mPitch, buffById.camPitchMin, buffById.camPitchMax);
						break;
					}
				}
			}
			mPitchDes = mPitch;
		}
		else if (!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode)
		{
			mPitch -= num2 * GetDegreePixcelRatioHeight();
			mPitch = ClipPitchDegree(ref mPitch);
			mPitchDes = mPitch;
		}
		if (UEGlobal.GetConfig().DebugSet.showState)
		{
			UELogMan.LogError("on game cam rotate end , pitch = " + mPitch + " yaw = " + mYaw);
		}
	}

	public void OnCamZooming(UEMsg msg)
	{
		if (!mIsLimitedByHostBuff)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null || !hostPlayer.InQTEState)
			{
				mIsQuickRecover = false;
				mIsRecover = false;
				mAutoOrientMask &= 4294967294u;
				mDistanceCur += UEMathUtil.Fix16ToFloat(msg.param1) * GetZoomDistanceRate();
				mDistanceCur = Mathf.Clamp(mDistanceCur, 2.5f, GetRealMaxDistance());
				mDistanceDes = mDistanceCur;
			}
		}
	}

	public void OnQuickRecover(bool directRecover, bool recoverDis = true)
	{
		if (IsLockFaceToPos())
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.InQTEState)
		{
			return;
		}
		if (!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode)
		{
			if (recoverDis)
			{
				mDistanceDes = GetRealMaxDistance() * 0.5f;
			}
			mPitchDes = 10f;
		}
		SetCameraFollowDest();
		if (UEGlobal.GetGame().Config.GameSet.isGameCam2DMode || !UEGlobal.GetConfig().GameSet.modifyJoystickCam)
		{
			Vector3 dir = hostPlayer.GetDir();
			mYawDes = Vector3.Angle(Vector3.forward, dir);
			if (dir.x < 0f)
			{
				mYawDes = 0f - mYawDes;
			}
		}
		if (directRecover)
		{
			if (recoverDis)
			{
				mDistanceCur = mDistanceDes;
			}
			mYaw = mYawDes;
			mPitch = mPitchDes;
		}
		else
		{
			mIsQuickRecover = true;
			mIsRecover = false;
		}
	}

	public void LockFaceToPos(uint timeInMilliSec, Vector3 pos, UEObject target = null)
	{
		if (_lockParam != null && (pos != UEGlobal.INVALID_POS || target != null))
		{
			_lockParam.target = target;
			if (_lockParam.target == null)
			{
				_lockParam.pos = pos;
			}
			else
			{
				_lockParam.pos = UEGlobal.INVALID_POS;
			}
			_lockParam.cnt.pause = false;
			_lockParam.cnt.period = timeInMilliSec;
			_lockParam.cnt.Reset();
			SaveRecoverData();
		}
	}

	private void ResetLockFack()
	{
		if (_lockParam != null)
		{
			_lockParam.Reset();
		}
	}

	public void AutoSetGameCamForFight()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			switch (config.GameSet.FightCamType)
			{
			case UEConfig.CameraCtrlTypeForFight.ShowInScreen:
				RotateCamForFight();
				break;
			case UEConfig.CameraCtrlTypeForFight.Lock:
				LockCamForFight();
				break;
			}
		}
	}

	private void RotateCamForFight()
	{
		if (UEGlobal.GetGame().Config.GameSet.isGameCam2DMode || IsLockFaceToPos())
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.FSM == null || hostPlayer.FSM.SkillVisual.IsControlCamFace())
		{
			return;
		}
		UEObject uEObject = UEGlobal.GetObject(hostPlayer.GetSelTarget());
		if (uEObject == null || uEObject.IsCanBeSeenByTheMainCam())
		{
			return;
		}
		Vector3 dir = UEGlobal.INVALID_POS;
		hostPlayer.Get3DDirToTarget(ref dir);
		if (!(dir == UEGlobal.INVALID_POS))
		{
			dir.y = 0f;
			mYawDes = Vector3.Angle(Vector3.forward, dir);
			if (dir.x < 0f)
			{
				mYawDes = 0f - mYawDes;
			}
			mIsAutoSetCamForFight = true;
		}
	}

	private void LockCamForFight()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.FSM != null && !hostPlayer.FSM.SkillVisual.IsControlCamFace())
		{
			UEObject uEObject = UEGlobal.GetObject(hostPlayer.GetSelTarget());
			if (uEObject != null)
			{
				mIsLockCamForFight = true;
			}
		}
	}

	private void SetYawDesForLockCam()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.FSM == null || hostPlayer.FSM.SkillVisual.IsControlCamFace())
		{
			return;
		}
		UEObject uEObject = UEGlobal.GetObject(hostPlayer.GetSelTarget());
		if (uEObject == null || !(uEObject.DistToHost >= LockLimitCircular))
		{
			return;
		}
		Vector3 dir = UEGlobal.INVALID_POS;
		hostPlayer.Get3DDirToTarget(ref dir);
		if (!(dir == UEGlobal.INVALID_POS))
		{
			dir.y = 0f;
			float num = Vector3.Angle(new Vector3(0f, 0f, 1f), dir);
			if (dir.x < 0f)
			{
				num = 0f - num;
			}
			num -= LockCamDrgee;
			mYawDes = num;
		}
	}

	public void Set2DMode(bool yesOrNo)
	{
		if (!IsLockFaceToPos())
		{
			UEConfig config = UEGlobal.GetConfig();
			if (config != null && config.GameSet.isGameCam2DMode != yesOrNo)
			{
				config.GameSet.isGameCam2DMode = yesOrNo;
				config.SaveGameConfigs(true);
			}
			if (!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode)
			{
				OnQuickRecover(false);
			}
			else
			{
				mDistanceDes = GetRealMaxDistance();
				mYawDes = mYaw;
			}
			DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
			if (dialog != null)
			{
				dialog.UpdateViewLabel();
			}
		}
	}

	public override bool Reset()
	{
		base.Reset();
		ResetLockFack();
		return true;
	}

	public void DirectLookAtTarget()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		Vector3 dir = UEGlobal.INVALID_POS;
		hostPlayer.GetHDirToSelTarget(ref dir);
		if (dir != UEGlobal.INVALID_POS)
		{
			mYawDes = Vector3.Angle(Vector3.forward, dir);
			if (dir.x < 0f)
			{
				mYawDes = 0f - mYawDes;
			}
			mYaw = mYawDes;
		}
	}
}
