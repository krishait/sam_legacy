using UEEngine;
using UEObjectDef;
using UnityEngine;

public class UEObject
{
	public class BuffVisualGFX
	{
		public UEActorEntity entity;

		public long gfxID;
	}

	public enum OBJECT_CLASS
	{
		OCID_OBJECT = 0,
		OCID_PLAYER = 1,
		OCID_HOSTPLAYER = 2,
		OCID_ELSEPLAYER = 3,
		OCID_LOGINPLAYER = 4,
		OCID_SERVNPC = 5,
		OCID_MONSTERNPC = 6,
		OCID_PETNPC = 7,
		OCID_MATTER = 8,
		OCID_SUBOBJ = 9,
		OCID_COUNT = 10
	}

	public enum SpinningDir
	{
		SPINNING_LEFT = 0,
		SPINNING_RIGHT = 1
	}

	private bool mVisible = true;

	private float mObjScale = 1f;

	protected uint mResReadyFlag;

	protected UECounter mHideCounter = new UECounter();

	private Transform mTransform;

	private Vector3 mServerPos;

	private Vector3 mServerDir;

	private Quaternion mQuatStart;

	private Quaternion mQuatEnd;

	private UECounter mCntRotate;

	private bool mRotate;

	private Vector3 mTranslateStart;

	private Vector3 mTranslateEnd;

	private UECounter mCntTranslate;

	private bool mTranslate;

	private float mObjScaleStart;

	private float mObjScaleEnd;

	private UECounter mCntObjScale;

	private bool mScaleChangging;

	private UECounter mCntLockFace;

	private long mIDLockFaceTo;

	private long mIDSelTarget;

	private ObjSneakInfo mSneakInfo;

	public UEHeadDlgMan HeadDlgMan;

	private Vector3 mGroundNormal;

	private UECounter mCntPateText;

	public OBJECT_CLASS ClassID { get; set; }

	public bool BornInSight { get; set; }

	public bool InfoChange { get; set; }

	public uint BornStamp { get; set; }

	public bool DieInSight { get; set; }

	public Vector3 GroundNormal { get; set; }

	public bool UseGroundNormal { get; set; }

	public bool LockingFace
	{
		get
		{
			return !mCntLockFace.IsFull();
		}
	}

	public float TouchRadius { get; set; }

	public float DistToHost { get; protected set; }

	public float DistToHostH { get; protected set; }

	public float DistToCameraH { get; protected set; }

	public OBJECT_DIYPARAM EntityDiyParam { get; protected set; }

	public float LoadTime { get; set; }

	public bool Visible
	{
		get
		{
			return mVisible;
		}
		set
		{
			if (value != mVisible)
			{
				mVisible = value;
				UpdateShowEntity();
				UpdateHideCounter();
			}
		}
	}

	public Transform ObjTransform
	{
		get
		{
			if (mTransform == null)
			{
				mTransform = UEMonoTools.NewGameObject().transform;
				Object.DontDestroyOnLoad(mTransform.gameObject);
			}
			return mTransform;
		}
		private set
		{
		}
	}

	protected UEObject()
	{
		mCntRotate = new UECounter();
		mCntTranslate = new UECounter();
		mCntLockFace = new UECounter();
		mCntObjScale = new UECounter();
		DistToHost = 9000000f;
		DistToHostH = 9000000f;
		mGroundNormal = Vector3.up;
		mHideCounter.period = 8000u;
		mHideCounter.pause = mVisible;
		mCntPateText = new UECounter();
		mCntPateText.period = 2000u;
	}

	private void UpdateHideCounter()
	{
		if (mHideCounter != null)
		{
			mHideCounter.counter = 0u;
			if (mVisible)
			{
				mHideCounter.pause = true;
			}
			else
			{
				mHideCounter.pause = false;
			}
		}
	}

	protected virtual void OnHideCounterFull()
	{
	}

	protected virtual void CreateTextMan(Transform nametrans)
	{
		if (nametrans == null)
		{
			UEHeadDlgManPool.GetInstance().ReleaseObjHeadRef(this);
			ReleaseHeadDlgMan();
		}
		else
		{
			UEHeadDlgManPool.GetInstance().SetObjHeadRef(this, nametrans, TickPateText);
		}
	}

	public bool IsPlayer()
	{
		return ClassID == OBJECT_CLASS.OCID_PLAYER || ClassID == OBJECT_CLASS.OCID_HOSTPLAYER || ClassID == OBJECT_CLASS.OCID_ELSEPLAYER || ClassID == OBJECT_CLASS.OCID_LOGINPLAYER;
	}

	public bool IsHostPlayer()
	{
		return ClassID == OBJECT_CLASS.OCID_HOSTPLAYER;
	}

	public bool IsElsePlayer()
	{
		return ClassID == OBJECT_CLASS.OCID_ELSEPLAYER;
	}

	public bool IsLoginPlayer()
	{
		return ClassID == OBJECT_CLASS.OCID_LOGINPLAYER;
	}

	public bool IsNPC()
	{
		return ClassID == OBJECT_CLASS.OCID_SERVNPC || ClassID == OBJECT_CLASS.OCID_MONSTERNPC;
	}

	public bool IsServerNPC()
	{
		return ClassID == OBJECT_CLASS.OCID_SERVNPC;
	}

	public bool IsMonsterNPC()
	{
		return ClassID == OBJECT_CLASS.OCID_MONSTERNPC;
	}

	public bool IsPetNPC()
	{
		return ClassID == OBJECT_CLASS.OCID_PETNPC;
	}

	public bool IsMatter()
	{
		return ClassID == OBJECT_CLASS.OCID_MATTER;
	}

	public bool IsSubObj()
	{
		return ClassID == OBJECT_CLASS.OCID_SUBOBJ;
	}

	public virtual void Release()
	{
		ClearResReadyFlag();
		if (mTransform != null)
		{
			UEMonoTools.Destroy(mTransform.gameObject);
		}
		UEHeadDlgManPool.GetInstance().ReleaseObjHeadRef(this);
		ReleaseHeadDlgMan();
	}

	public virtual void ReleaseHeadDlgMan()
	{
		if (HeadDlgMan != null)
		{
			HeadDlgMan.Close();
			HeadDlgMan = null;
		}
	}

	public virtual bool IsHide()
	{
		return false;
	}

	public virtual bool IsDead()
	{
		if (IsElsePlayer() && UEGlobal.GetCamCtrlMan() != null)
		{
			return UEGlobal.GetCamCtrlMan().ShouldHideElsePlayer();
		}
		return false;
	}

	public Vector3 GetPos()
	{
		return ObjTransform.position;
	}

	public Vector3 GetDir()
	{
		return ObjTransform.forward;
	}

	public Vector3 GetUp()
	{
		return ObjTransform.up;
	}

	public Vector3 GetRight()
	{
		return ObjTransform.right;
	}

	public float GetObjScale()
	{
		return mObjScale;
	}

	public void SetParent(Transform parent)
	{
		if (!(null == parent))
		{
			ObjTransform.parent = parent;
		}
	}

	public virtual void Tick(uint deltime)
	{
		if (mRotate)
		{
			mCntRotate.IncCounter(deltime);
			if (!mCntRotate.IsFull())
			{
				float t = (float)mCntRotate.counter / (float)mCntRotate.period;
				Quaternion quaternion = Quaternion.Slerp(mQuatStart, mQuatEnd, t);
				SetDir(quaternion * Vector3.forward, quaternion * Vector3.up);
			}
			else
			{
				SetDir(mQuatEnd * Vector3.forward, mQuatEnd * Vector3.up);
				mRotate = false;
			}
		}
		if (mTranslate)
		{
			mCntTranslate.IncCounter(deltime);
			if (!mCntTranslate.IsFull())
			{
				float t2 = (float)mCntTranslate.counter / (float)mCntTranslate.period;
				SetPos(Vector3.Lerp(mTranslateStart, mTranslateEnd, t2));
			}
			else
			{
				SetPos(mTranslateEnd);
				mTranslate = false;
			}
		}
		if (!mCntLockFace.IsFull())
		{
			UEObject uEObject = UEGlobal.GetObject(mIDLockFaceTo);
			if (uEObject == null || IsDead())
			{
				mIDLockFaceTo = 0L;
				mCntLockFace.Reset(true);
			}
			else
			{
				if (uEObject.IsDead() && mCntLockFace.period - mCntLockFace.counter >= 1000)
				{
					mCntLockFace.period = mCntLockFace.counter + 1000;
				}
				Vector3 vector = ((!uEObject.IsHostPlayer()) ? uEObject.GetServerPos() : uEObject.GetPos());
				Vector3 dir = vector - GetPos();
				dir.y = 0f;
				dir.Normalize();
				SetDestDir(dir, 500u);
				mCntLockFace.IncCounter(deltime);
			}
		}
		if (mSneakInfo != null && !mSneakInfo.CntSneak.IsFull())
		{
			mSneakInfo.DestTrans = GetSneakDestTrans();
			if (mSneakInfo.CntSneak.IncCounter(deltime))
			{
				mSneakInfo.CurTrans = mSneakInfo.DestTrans;
			}
			else
			{
				float num = mSneakInfo.DestTrans - mSneakInfo.CurTrans;
				float num2 = mSneakInfo.CntSneak.period - mSneakInfo.CntSneak.counter + deltime;
				mSneakInfo.CurTrans += num2 * (float)deltime / num2;
				UEMathUtil.Clamp(ref mSneakInfo.CurTrans, 0f, 1f);
			}
			SetTransparent(mSneakInfo.CurTrans);
		}
		if (mScaleChangging)
		{
			mCntObjScale.IncCounter(deltime);
			if (!mCntObjScale.IsFull())
			{
				float t3 = (float)mCntObjScale.counter / (float)mCntObjScale.period;
				SetObjScale(Mathf.Lerp(mObjScaleStart, mObjScaleEnd, t3));
			}
			else
			{
				SetObjScale(mObjScaleEnd);
				mScaleChangging = false;
			}
		}
		if (mCntPateText != null)
		{
			mCntPateText.IncCounter(deltime);
			if (mCntPateText.IsFull())
			{
				TickPateText();
				mCntPateText.Reset();
			}
		}
		mGroundNormal = mGroundNormal * 0.85f + GroundNormal * 0.15f;
		mGroundNormal.Normalize();
		if (mHideCounter != null)
		{
			mHideCounter.IncCounter(deltime);
			if (mHideCounter.IsFull())
			{
				OnHideCounterFull();
				mHideCounter.pause = true;
				mHideCounter.counter = 0u;
			}
		}
	}

	public void ResetGroundNormal(Vector3 normal)
	{
		if (normal == Vector3.zero)
		{
			normal = Vector3.up;
		}
		else
		{
			normal.Normalize();
		}
		GroundNormal = normal;
		mGroundNormal = normal;
	}

	public virtual void SetDestDir(Vector3 dir, uint time = 100u)
	{
		SetDestDir(dir, Vector3.up, time);
	}

	public virtual void SetDestDir(Vector3 dir, Vector3 up, uint time = 100u)
	{
		if (!(dir == Vector3.zero))
		{
			if (time == 0)
			{
				SetDir(dir, up);
				mRotate = false;
				return;
			}
			mCntRotate.period = time;
			mCntRotate.Reset();
			mQuatStart = ObjTransform.rotation;
			mQuatEnd.SetLookRotation(dir, up);
			mRotate = true;
		}
	}

	public virtual void SetDir(Vector3 dir)
	{
		SetDir(dir, Vector3.up);
	}

	public virtual void SetDir(Vector3 dir, Vector3 up)
	{
		if (dir == Vector3.zero)
		{
			return;
		}
		if (UseGroundNormal)
		{
			Vector3 vector = Vector3.Cross(Vector3.up, dir);
			up = mGroundNormal - Vector3.Dot(mGroundNormal, vector) * vector;
			up.Normalize();
			dir = Vector3.Cross(vector, up);
			dir.Normalize();
			if (dir.Equals(Vector3.zero))
			{
				return;
			}
		}
		ObjTransform.rotation = Quaternion.LookRotation(dir, up);
	}

	public virtual void SetServerDir(Vector3 dir)
	{
		mServerDir = dir;
	}

	public virtual Vector3 GetServerDir()
	{
		return mServerDir;
	}

	public virtual void SetServerPos(Vector3 pos)
	{
		mServerPos = pos;
	}

	public virtual Vector3 GetServerPos()
	{
		return mServerPos;
	}

	public virtual void SetPos(Vector3 pos)
	{
		ObjTransform.position = pos;
	}

	public virtual void SetDestPos(Vector3 pos, uint time = 100u)
	{
		if (time == 0)
		{
			SetPos(pos);
			mTranslate = false;
			return;
		}
		mCntTranslate.period = time;
		mCntTranslate.Reset();
		mTranslateStart = ObjTransform.position;
		mTranslateEnd = pos;
		mTranslate = true;
	}

	public virtual void SetObjScale(float scale)
	{
		if (mObjScale != scale)
		{
			mObjScale = scale;
			OnObjScaleChanged();
		}
	}

	public virtual void SetDestObjScale(float scale, uint time = 200u)
	{
		if (time == 0)
		{
			SetObjScale(scale);
			mScaleChangging = false;
			return;
		}
		mCntObjScale.period = time;
		mCntObjScale.Reset();
		mObjScaleStart = mObjScale;
		mObjScaleEnd = scale;
		mScaleChangging = true;
	}

	public virtual void LockFaceTo(long idTarget, uint time = 6000u)
	{
		if (idTarget <= 0 || time == 0)
		{
			mIDLockFaceTo = 0L;
			mCntLockFace.Reset(true);
		}
		else
		{
			mCntLockFace.period = time;
			mCntLockFace.Reset();
			mIDLockFaceTo = idTarget;
		}
	}

	public virtual bool IsInViewFrustum()
	{
		return true;
	}

	public virtual bool CanSelect()
	{
		return true;
	}

	public virtual void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
	}

	public virtual void StopLayerAction(UEACTIONLAYER layer)
	{
	}

	public virtual void StopAllLayerAction()
	{
	}

	public virtual void StopActionExceptDeath()
	{
	}

	public virtual void SetSelTarget(long id)
	{
		mIDSelTarget = id;
	}

	public virtual long GetSelTarget()
	{
		return mIDSelTarget;
	}

	public virtual bool RayTrace(UERayTrace pTraceInfo)
	{
		return false;
	}

	public virtual void OnSelected()
	{
	}

	public virtual void OnUnSelected()
	{
	}

	public virtual bool IsDying()
	{
		return false;
	}

	public virtual UEActorEntity GetActiveEntity(bool noride = false)
	{
		return null;
	}

	protected virtual void OnObjScaleChanged()
	{
	}

	public virtual Color32 GetNameColor()
	{
		return UEUtility.GetObjectNameColor(0);
	}

	protected void CalculateDist()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		Vector3 pos = GetPos();
		if (hostPlayer != null)
		{
			Vector3 vec = pos - hostPlayer.GetPos();
			DistToHost = UEMathUtil.Magnitude(vec);
			DistToHostH = UEMathUtil.MagnitudeH(vec);
		}
		DistToCameraH = UEMathUtil.MagnitudeH(UEEngineRoot.UECamera.Position - pos);
	}

	public virtual void GetHDirToSelTarget(ref Vector3 dir)
	{
	}

	public virtual void SetTransparent(float trans)
	{
	}

	public virtual float GetSneakDestTrans()
	{
		if (mSneakInfo != null && mSneakInfo.Sneak)
		{
			return 1f;
		}
		return 0f;
	}

	public bool IsCompleteSneak()
	{
		if (mSneakInfo != null && mSneakInfo.Sneak && mSneakInfo.CurTrans == 1f && mSneakInfo.CntSneak.IsFull())
		{
			return true;
		}
		return false;
	}

	public void SetSneak(bool sneak, uint time = 2000u)
	{
		if (mSneakInfo == null)
		{
			mSneakInfo = new ObjSneakInfo();
		}
		mSneakInfo.Sneak = sneak;
		if (time == 0)
		{
			mSneakInfo.DestTrans = GetSneakDestTrans();
			mSneakInfo.CurTrans = mSneakInfo.DestTrans;
			mSneakInfo.CntSneak.Reset(true);
		}
		else if (mSneakInfo.CntSneak.period != time || mSneakInfo.DestTrans != GetSneakDestTrans())
		{
			mSneakInfo.CntSneak.period = time;
			mSneakInfo.CntSneak.Reset();
		}
	}

	public void PopInfo(string str, int chatSkinID = -1)
	{
		if (HeadDlgMan != null)
		{
			UEHeadDlgSpeak uEHeadDlgSpeak = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Speak) as UEHeadDlgSpeak;
			uEHeadDlgSpeak.Speak(str, chatSkinID);
		}
	}

	public UISprite AddHeadSP(string spName, bool isLeft = true, UIAtlas atlas = null)
	{
		if (HeadDlgMan != null)
		{
			UEHeadDlgName uEHeadDlgName = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Name) as UEHeadDlgName;
			return uEHeadDlgName.AddHeadSP(spName, isLeft, atlas);
		}
		return null;
	}

	public void DeleteHeadSp(UISprite sp)
	{
		if (HeadDlgMan != null)
		{
			UEHeadDlgName uEHeadDlgName = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Name) as UEHeadDlgName;
			uEHeadDlgName.DeleteHeadSp(sp);
		}
	}

	protected virtual void UpdateShowEntity()
	{
		TickPateText();
	}

	public virtual void ChangeShape(uint tid)
	{
	}

	protected virtual void TickPateText()
	{
		if (HeadDlgMan != null)
		{
			if (UEGlobal.GetConfig().DebugSet.showPos && UEGlobal.GetCurWorld() != null)
			{
				float groundHeight = UEGlobal.GetCurWorld().GetGroundHeight(GetPos());
				string text = string.Format("POS:{0} GH:{1}", GetPos().ToString("R"), groundHeight.ToString("R"));
				HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Pos, text);
			}
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.ID, UEGlobal.GetConfig().DebugSet.showID);
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Pos, UEGlobal.GetConfig().DebugSet.showPos);
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.State, UEGlobal.GetConfig().DebugSet.showState);
			UpdatePateName();
		}
	}

	protected virtual void UpdatePateName()
	{
	}

	public virtual void SetGrayEffect(bool flag)
	{
	}

	public bool IsSpinning(ref SpinningDir spinningDir, ref float angleDiff)
	{
		if (mRotate)
		{
			float fixedAngle = GetFixedAngle(mQuatStart.eulerAngles.y);
			float fixedAngle2 = GetFixedAngle(mQuatEnd.eulerAngles.y);
			angleDiff = Mathf.Abs(fixedAngle2 - fixedAngle);
			if (angleDiff <= 5f)
			{
				return false;
			}
			if (fixedAngle2 > fixedAngle)
			{
				spinningDir = SpinningDir.SPINNING_RIGHT;
				if (angleDiff > 180f)
				{
					spinningDir = SpinningDir.SPINNING_LEFT;
				}
			}
			else
			{
				spinningDir = SpinningDir.SPINNING_LEFT;
				if (angleDiff > 180f)
				{
					spinningDir = SpinningDir.SPINNING_RIGHT;
				}
			}
			if (angleDiff > 180f)
			{
				angleDiff = 360f - angleDiff;
			}
			return true;
		}
		return false;
	}

	private float GetFixedAngle(float angle)
	{
		while (angle < 0f)
		{
			angle += 360f;
		}
		while (angle > 360f)
		{
			angle -= 360f;
		}
		return angle;
	}

	public void SetUseGroundNormal(bool flag)
	{
		if (UseGroundNormal != flag)
		{
			UseGroundNormal = flag;
			if (UseGroundNormal)
			{
				SetDir(GetDir(), GetUp());
				return;
			}
			Vector3 rhs = Vector3.Cross(GetDir(), Vector3.up);
			Vector3 normalized = Vector3.Cross(Vector3.up, rhs).normalized;
			SetDir(normalized, Vector3.up);
		}
	}

	public bool IsCanBeSeenByTheMainCam(float xOffset = 0f, float yOffset = 0f)
	{
		Camera camera = UEEngineRoot.UECamera.Camera;
		if (camera == null)
		{
			return false;
		}
		Vector3 position = GetPos();
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null && activeEntity.Model != null)
		{
			Transform modelTransform = activeEntity.GetModelTransform("HH_shenti");
			if (modelTransform != null)
			{
				position = modelTransform.position;
			}
		}
		Vector3 vector = camera.WorldToScreenPoint(position);
		if (vector.z < 0f)
		{
			return false;
		}
		if (vector.x < 0f - xOffset || vector.x > (float)Screen.width + xOffset || vector.y < 0f - yOffset || vector.y > (float)Screen.height + yOffset)
		{
			return false;
		}
		return true;
	}

	public void SetResReadyFlag(UEMODEL_TYPE restype)
	{
		mResReadyFlag |= (uint)(1 << (int)restype);
	}

	public void RemoveResReadyFlag(UEMODEL_TYPE restype)
	{
		mResReadyFlag &= (uint)(~(1 << (int)restype));
	}

	public void ClearResReadyFlag()
	{
		mResReadyFlag = 0u;
	}

	public bool IsResReady(UEMODEL_TYPE restype)
	{
		return (mResReadyFlag & (uint)(1 << (int)restype)) != 0;
	}

	public virtual bool BrushTrace(BrushTraceInfo info)
	{
		return false;
	}
}
