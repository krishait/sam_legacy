using UEEngine;
using UENPCDef;
using UnityEngine;

public class UEServant
{
	public class SurroundInfo
	{
		public enum STATE
		{
			IDLE = 0,
			CHASE = 1,
			TRICK1 = 2,
			TRICK2 = 3,
			TRICK3 = 4,
			TRICK4 = 5,
			TRICK5 = 6,
			TRICK6 = 7
		}

		public const float OFFSET_Y = 2.4f;

		public readonly Vector3 ROTATE_VECTOR = new Vector3(-1.5f, 0f, 0f);

		public STATE CurState;

		public Vector3 CurPos = Vector3.zero;

		public Vector3 CurDir = Vector3.forward;

		public uint StateCnt;

		public uint IdleAllowCnt;

		public float Speed;

		public float SpeedMax = 20f;

		public float Acceleration = 15f;

		public void Reset()
		{
			CurState = STATE.IDLE;
			CurPos = Vector3.zero;
			CurDir = Vector3.forward;
			StateCnt = 0u;
			IdleAllowCnt = 0u;
			Speed = 0f;
		}
	}

	public class TrailingInfo
	{
		public enum STATE
		{
			STAND = 0,
			IDLE = 1,
			MOVE = 2
		}

		public const float RIGHT_OFFSET = 1f;

		public const float FORCE_DRAG_DIST = 20f;

		public const float STAND_DIST_MIN = 0.5f;

		public const float STAND_DIST_MAX = 1f;

		public const float REACH_DIST_ERROR = 0.3f;

		public const float DEST_UPDATE_INTERVAL = 200f;

		public const float MOVE_SPEED_STANDARD = 3.5f;

		public const float MOVE_SPEED_MIN = 5f;

		public const float MOVE_SPEED_MAX = 50f;

		public STATE CurState;

		public uint StateCnt;

		public uint IdleAllowCnt;

		public float Speed;

		public Vector3 DestPos = Vector3.zero;

		public bool StopDest;

		public void Reset()
		{
			CurState = STATE.STAND;
			StateCnt = 0u;
			IdleAllowCnt = 3000u;
			Speed = 0f;
			DestPos = Vector3.zero;
			StopDest = false;
		}
	}

	public class FloatInfo
	{
		public enum STATE
		{
			HOVER = 0,
			IDLE = 1,
			MOVE = 2
		}

		public const float FORCE_DRAG_DIST = 20f;

		public const float OFF_FOOT_HEIGHT = 2f;

		public const float OFF_HEAD_HEIGHT = 0.5f;

		public const float HOVER_DIST_MIN = 0.5f;

		public const float HOVER_DIST_MAX = 1f;

		public const float REACH_DIST_ERROR = 0.3f;

		public const float MOVE_SPEED_STANDARD = 3.5f;

		public const float MOVE_SPEED_MIN = 5f;

		public const float MOVE_SPEED_MAX = 50f;

		public STATE CurState;

		public uint StateCnt;

		public uint IdleAllowCnt;

		public float Speed;

		public Vector3 DestPos = Vector3.zero;

		public bool StopDest;

		public void Reset()
		{
			CurState = STATE.HOVER;
			StateCnt = 0u;
			IdleAllowCnt = 3000u;
			Speed = 0f;
			DestPos = Vector3.zero;
			StopDest = false;
		}
	}

	private const float POS_RANDOM_RANGE_MIN = 1f;

	private const float POS_RANDOM_RANGE_MAX = 3f;

	private UEActorEntity mServantEntity;

	private UEPlayer mMasterPlayer;

	private Quaternion mQuatStart;

	private Quaternion mQuatEnd;

	private UECounter mCntRotate;

	private bool mRotate;

	private Vector3 mTranslateStart;

	private Vector3 mTranslateEnd;

	private UECounter mCntTranslate;

	private bool mTranslate;

	private SurroundInfo mSurroundInfo;

	private TrailingInfo mTrailingInfo;

	private FloatInfo mFloatInfo;

	public SERVANT_SHAPE_CONFIG ShapeConf { get; private set; }

	public bool Visible
	{
		get
		{
			return mServantEntity != null && mServantEntity.Visible;
		}
		set
		{
			if (mServantEntity != null && mServantEntity.Visible != value)
			{
				mServantEntity.Visible = value;
			}
		}
	}

	public UEServant()
	{
		mCntRotate = new UECounter();
		mCntTranslate = new UECounter();
		mSurroundInfo = new SurroundInfo();
		mTrailingInfo = new TrailingInfo();
		mFloatInfo = new FloatInfo();
	}

	public uint GetShapeID()
	{
		return (ShapeConf != null) ? ShapeConf.id : 0u;
	}

	public Vector3 GetPos()
	{
		return (mServantEntity == null) ? Vector3.zero : mServantEntity.Position;
	}

	public Vector3 GetDir()
	{
		return (mServantEntity == null) ? Vector3.up : mServantEntity.Direction;
	}

	public void SetDestDir(Vector3 dir, Vector3 up, uint time = 0u)
	{
		if (!(dir == Vector3.zero) && mServantEntity != null)
		{
			if (time == 0)
			{
				mServantEntity.Rotation.SetLookRotation(dir, up);
				return;
			}
			mCntRotate.period = time;
			mCntRotate.Reset();
			mQuatStart = mServantEntity.Rotation;
			mQuatEnd.SetLookRotation(dir, up);
			mRotate = true;
		}
	}

	public void SetDestPos(Vector3 pos, uint time = 0u)
	{
		if (mServantEntity != null)
		{
			if (time == 0)
			{
				mServantEntity.Position = pos;
				return;
			}
			mCntTranslate.period = time;
			mCntTranslate.Reset();
			mTranslateStart = mServantEntity.Position;
			mTranslateEnd = pos;
			mTranslate = true;
		}
	}

	private Vector3 CalcInitPos(Vector3 playerpos, SERVANT_SHAPE_CONFIG.FOLLOW_TYPE followtype)
	{
		Vector3 vector = playerpos;
		if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING)
		{
			float num = Random.Range(0.5f, 1f);
			vector += Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up) * Vector3.forward * num;
			vector.y = UECollision.VertRayTraceEnvHeight(vector);
		}
		else if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.FLOAT)
		{
			float num2 = Random.Range(0.5f, 1f);
			vector += Quaternion.AngleAxis(Random.Range(0, 360), Vector3.up) * Vector3.forward * num2;
			vector.y += 2f;
		}
		else
		{
			vector.y += 2.5f;
			vector.z++;
		}
		return vector;
	}

	public void SetServant(uint id, UEPlayer player)
	{
		if (ShapeConf != null)
		{
			if (ShapeConf.id == id)
			{
				return;
			}
			Release();
		}
		DATA_TYPE dt;
		ShapeConf = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_SHAPE_CONFIG;
		if (ShapeConf == null)
		{
			return;
		}
		mMasterPlayer = player;
		if (mMasterPlayer == null)
		{
			return;
		}
		if (mServantEntity == null)
		{
			if (mMasterPlayer.IsHostPlayer())
			{
				mServantEntity = UEEngineRoot.Scene.AddActor("HOST_SERVANT");
			}
			else
			{
				mServantEntity = UEEngineRoot.Scene.AddActor(string.Format("{0}{1}", "SERVANT_", mMasterPlayer.Name));
			}
		}
		mServantEntity.OnLoadResource = OnServantLoaded;
		mServantEntity.PathName = UEGlobal.GetDataMan().GetPathByID(ShapeConf.model_path);
		mServantEntity.Load();
		mSurroundInfo.Reset();
		mTrailingInfo.Reset();
		mFloatInfo.Reset();
	}

	public uint GetActiveSkillID()
	{
		if (ShapeConf == null)
		{
			return 0u;
		}
		return ShapeConf.luck_skill_id;
	}

	protected void OnServantLoaded(UEEntityMessageParam param)
	{
		if (ShapeConf == null || mMasterPlayer == null)
		{
			Release();
			return;
		}
		if (mMasterPlayer.IsElsePlayer() && mMasterPlayer.PlayerMan != null && mMasterPlayer.PlayerMan.ServantParent != null)
		{
			mServantEntity.Parent = mMasterPlayer.PlayerMan.ServantParent.transform;
		}
		Vector3 vector = CalcInitPos(mMasterPlayer.GetPos(), ShapeConf.follow_type);
		mServantEntity.Position = vector;
		if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.SURROUND)
		{
			mSurroundInfo.CurPos = vector;
		}
		else
		{
			PlayAction(NPC_ACTION.ACT_STAND, false, true);
		}
	}

	public void UpdateVisible()
	{
		if (mMasterPlayer == null || ShapeConf == null)
		{
			Visible = false;
		}
		else if (!mMasterPlayer.Visible)
		{
			Visible = false;
		}
		else if (mMasterPlayer.ChangedShapeConf != null && mMasterPlayer.ChangedShapeConf.is_unsummon_pet != 0)
		{
			Visible = false;
		}
		else if (mMasterPlayer.PathMoveTID != 0 && mMasterPlayer.PathMoveType != 0 && ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING)
		{
			Visible = false;
		}
		else if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
		{
			Visible = false;
		}
		else
		{
			Visible = true;
		}
	}

	public void Tick(uint deltime)
	{
		if (mServantEntity != null && ShapeConf != null)
		{
			UpdateVisible();
			TickPosDirTrans(deltime);
			if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.SURROUND)
			{
				TickSurroundFollow(deltime);
			}
			else if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING)
			{
				TickTrailingFollow(deltime);
			}
			else if (ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.FLOAT)
			{
				TickFloatFollow(deltime);
			}
		}
	}

	private void TickPosDirTrans(uint deltime)
	{
		if (mServantEntity == null)
		{
			return;
		}
		if (mRotate)
		{
			mCntRotate.IncCounter(deltime);
			if (!mCntRotate.IsFull())
			{
				float t = (float)mCntRotate.counter / (float)mCntRotate.period;
				mServantEntity.Rotation = Quaternion.Slerp(mQuatStart, mQuatEnd, t);
			}
			else
			{
				mServantEntity.Rotation = mQuatEnd;
				mRotate = false;
			}
		}
		if (mTranslate)
		{
			mCntTranslate.IncCounter(deltime);
			if (!mCntTranslate.IsFull())
			{
				float t2 = (float)mCntTranslate.counter / (float)mCntTranslate.period;
				mServantEntity.Position = Vector3.Lerp(mTranslateStart, mTranslateEnd, t2);
			}
			else
			{
				mServantEntity.Position = mTranslateEnd;
				mTranslate = false;
			}
		}
	}

	private void TickSurroundFollow(uint deltime)
	{
		if (mSurroundInfo == null || mServantEntity == null || !mServantEntity.IsLoaded())
		{
			return;
		}
		Vector3 vector = GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.SURROUND);
		float num = (float)deltime * 0.001f;
		mSurroundInfo.StateCnt += deltime;
		if (mMasterPlayer.IsMoving())
		{
			if (mSurroundInfo.CurState != SurroundInfo.STATE.CHASE)
			{
				mSurroundInfo.CurState = SurroundInfo.STATE.CHASE;
				mSurroundInfo.StateCnt = 0u;
			}
			vector += mMasterPlayer.GetMoveDir() * 3f;
		}
		else if (mSurroundInfo.CurState == SurroundInfo.STATE.IDLE)
		{
			if (mSurroundInfo.StateCnt > mSurroundInfo.IdleAllowCnt)
			{
				mSurroundInfo.CurState = (SurroundInfo.STATE)(2 + Random.Range(0, 6));
				mSurroundInfo.StateCnt = 0u;
			}
		}
		else if (mSurroundInfo.CurState >= SurroundInfo.STATE.TRICK1 && mSurroundInfo.CurState <= SurroundInfo.STATE.TRICK6)
		{
			if (mSurroundInfo.StateCnt > 5000)
			{
				mSurroundInfo.CurState = SurroundInfo.STATE.CHASE;
				mSurroundInfo.StateCnt = 0u;
			}
			else
			{
				float angle = UEMathUtil.RadianToDegree((float)mSurroundInfo.StateCnt * 0.002f);
				float num2 = (float)mSurroundInfo.StateCnt * 0.0005f;
				if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK1)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y += num2 - 2.6f;
				}
				else if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK2)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y -= num2;
				}
				else if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK3)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y -= 1.5f;
				}
				if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK4)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y += num2 - 2.6f;
				}
				else if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK5)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y -= num2;
				}
				else if (mSurroundInfo.CurState == SurroundInfo.STATE.TRICK6)
				{
					vector = mMasterPlayer.GetPos();
					vector.y += 2.4f;
					vector += Quaternion.AngleAxis(angle, Vector3.up) * mSurroundInfo.ROTATE_VECTOR;
					vector.y -= 1.5f;
				}
			}
		}
		Vector3 vec = vector - mSurroundInfo.CurPos;
		float num3 = UEMathUtil.Normalize(ref vec);
		if (mSurroundInfo.CurState == SurroundInfo.STATE.CHASE || mSurroundInfo.CurState == SurroundInfo.STATE.IDLE)
		{
			if (num3 > 20f)
			{
				mSurroundInfo.CurPos = vector - vec * 10f;
				mSurroundInfo.Speed = 0f;
			}
			else if (num3 > 5f)
			{
				if (mSurroundInfo.Speed < mSurroundInfo.SpeedMax)
				{
					mSurroundInfo.Speed += num * mSurroundInfo.Acceleration;
				}
				UEMathUtil.ClampFloor(ref mSurroundInfo.Speed, num3);
			}
			else if (num3 > 0.3f || mSurroundInfo.Speed > 0.5f)
			{
				if (mSurroundInfo.Speed > 0f)
				{
					mSurroundInfo.Speed -= num * mSurroundInfo.Acceleration;
				}
				UEMathUtil.ClampFloor(ref mSurroundInfo.Speed, num3);
			}
			else if (num3 > 0.05f)
			{
				mSurroundInfo.Speed = 0f;
				mSurroundInfo.CurPos += vec * 0.3f * num;
				vec = mMasterPlayer.GetDir();
				if (mSurroundInfo.CurState != SurroundInfo.STATE.IDLE)
				{
					mSurroundInfo.CurState = SurroundInfo.STATE.IDLE;
					mSurroundInfo.StateCnt = 0u;
					mSurroundInfo.IdleAllowCnt = (uint)(1000 + Random.Range(0, 10000));
				}
			}
		}
		else if (mSurroundInfo.CurState >= SurroundInfo.STATE.TRICK1 && mSurroundInfo.CurState <= SurroundInfo.STATE.TRICK6)
		{
			if (num3 > 20f)
			{
				mSurroundInfo.CurState = SurroundInfo.STATE.CHASE;
				mSurroundInfo.StateCnt = 0u;
			}
			else if (num3 > 0.5f)
			{
				UEMathUtil.ClampFloor(ref mSurroundInfo.Speed, num3);
			}
			else if (num3 > 0.3f)
			{
				if (mSurroundInfo.Speed > 0f)
				{
					mSurroundInfo.Speed -= num * mSurroundInfo.Acceleration;
				}
				UEMathUtil.ClampFloor(ref mSurroundInfo.Speed, num3);
			}
			else if (num3 > 0.05f)
			{
				mSurroundInfo.Speed = 0f;
				mSurroundInfo.CurPos += vec * 0.3f * num;
				vec = mMasterPlayer.GetDir();
				mSurroundInfo.CurState = SurroundInfo.STATE.IDLE;
				mSurroundInfo.StateCnt = 0u;
				mSurroundInfo.IdleAllowCnt = (uint)(1000 + Random.Range(0, 10000));
			}
		}
		mSurroundInfo.CurDir += vec * (num3 + 1f) * 0.1f;
		mSurroundInfo.CurDir.Normalize();
		mSurroundInfo.CurPos += mSurroundInfo.Speed * num * mSurroundInfo.CurDir;
		SetDestPos(mSurroundInfo.CurPos);
		Vector3 curDir = mSurroundInfo.CurDir;
		curDir.y = 0f;
		curDir.Normalize();
		SetDestDir(curDir, Vector3.up);
	}

	private void TickTrailingFollow(uint deltime)
	{
		if (mTrailingInfo == null || mMasterPlayer == null || mServantEntity == null || !mServantEntity.IsLoaded())
		{
			return;
		}
		if (mMasterPlayer.IsMoving())
		{
			mTrailingInfo.DestPos = GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING);
			mTrailingInfo.StopDest = false;
		}
		else if (!mTrailingInfo.StopDest)
		{
			mTrailingInfo.DestPos = GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING, true);
			mTrailingInfo.StopDest = true;
		}
		mTrailingInfo.StateCnt += deltime;
		Vector3 vec = mTrailingInfo.DestPos - GetPos();
		float num = UEMathUtil.Normalize(ref vec);
		if (num > 20f)
		{
			SetDestPos(mTrailingInfo.DestPos);
			SetDestDir(vec, Vector3.up);
			mTrailingInfo.Reset();
			mServantEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
		}
		else if (mTrailingInfo.CurState == TrailingInfo.STATE.STAND)
		{
			if (mTrailingInfo.IdleAllowCnt == 0)
			{
				mTrailingInfo.IdleAllowCnt = (uint)(1000 + Random.Range(0, 10000));
			}
			if (num > 1f)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.MOVE;
				mTrailingInfo.StateCnt = 0u;
			}
			else if (mTrailingInfo.StateCnt >= mTrailingInfo.IdleAllowCnt)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.IDLE;
				mTrailingInfo.StateCnt = 0u;
			}
			PlayAction(NPC_ACTION.ACT_STAND, true);
		}
		else if (mTrailingInfo.CurState == TrailingInfo.STATE.IDLE)
		{
			mTrailingInfo.CurState = TrailingInfo.STATE.STAND;
			mTrailingInfo.IdleAllowCnt = 0u;
			mTrailingInfo.StateCnt = 0u;
			NPC_ACTION act = ((Random.Range(0, 100) < 50) ? NPC_ACTION.ACT_IDLE1 : NPC_ACTION.ACT_IDLE2);
			PlayAction(act);
			PlayAction(NPC_ACTION.ACT_STAND, true);
		}
		else if (mTrailingInfo.CurState == TrailingInfo.STATE.MOVE)
		{
			if (num <= 0.3f)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.STAND;
				mTrailingInfo.IdleAllowCnt = 0u;
				mTrailingInfo.StateCnt = 0u;
				mTrailingInfo.DestPos = GetPos();
				mServantEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
				return;
			}
			mTrailingInfo.Speed = 5f + 45f * (num - 1f) / 20f;
			float num2 = (float)deltime * 0.001f;
			Vector3 vector = GetPos() + vec * num2 * mTrailingInfo.Speed;
			vector.y = UECollision.VertRayTraceEnvHeight(vector);
			SetDestPos(vector);
			Vector3 dir = vec;
			dir.y = 0f;
			dir.Normalize();
			SetDestDir(dir, Vector3.up, 100u);
			float val = mTrailingInfo.Speed / 3.5f;
			UEMathUtil.ClampFloor(ref val, 0.5f);
			PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, val);
		}
	}

	private void TickFloatFollow(uint deltime)
	{
		if (mFloatInfo == null || mMasterPlayer == null || mServantEntity == null || !mServantEntity.IsLoaded())
		{
			return;
		}
		if (mMasterPlayer.IsMoving())
		{
			mFloatInfo.DestPos = GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.FLOAT);
			mFloatInfo.StopDest = false;
		}
		else if (!mFloatInfo.StopDest)
		{
			mFloatInfo.DestPos = GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.FLOAT, true);
			mFloatInfo.StopDest = true;
		}
		mFloatInfo.StateCnt += deltime;
		Vector3 vec = mFloatInfo.DestPos - GetPos();
		float num = UEMathUtil.Normalize(ref vec);
		if (num > 20f)
		{
			SetDestPos(mFloatInfo.DestPos);
			SetDestDir(vec, Vector3.up);
			mFloatInfo.Reset();
			mServantEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
		}
		else if (mFloatInfo.CurState == FloatInfo.STATE.HOVER)
		{
			if (mFloatInfo.IdleAllowCnt == 0)
			{
				mFloatInfo.IdleAllowCnt = (uint)(1000 + Random.Range(0, 10000));
			}
			if (num > 1f)
			{
				mFloatInfo.CurState = FloatInfo.STATE.MOVE;
				mFloatInfo.StateCnt = 0u;
			}
			else if (mFloatInfo.StateCnt >= mFloatInfo.IdleAllowCnt)
			{
				mFloatInfo.CurState = FloatInfo.STATE.IDLE;
				mFloatInfo.StateCnt = 0u;
			}
			PlayAction(NPC_ACTION.ACT_STAND, true);
		}
		else if (mFloatInfo.CurState == FloatInfo.STATE.IDLE)
		{
			mFloatInfo.CurState = FloatInfo.STATE.HOVER;
			mFloatInfo.IdleAllowCnt = 0u;
			mFloatInfo.StateCnt = 0u;
			NPC_ACTION act = ((Random.Range(0, 100) < 50) ? NPC_ACTION.ACT_IDLE1 : NPC_ACTION.ACT_IDLE2);
			PlayAction(act);
			PlayAction(NPC_ACTION.ACT_STAND, true);
		}
		else if (mFloatInfo.CurState == FloatInfo.STATE.MOVE)
		{
			if (num <= 0.3f)
			{
				mFloatInfo.CurState = FloatInfo.STATE.HOVER;
				mFloatInfo.IdleAllowCnt = 0u;
				mFloatInfo.StateCnt = 0u;
				mFloatInfo.DestPos = GetPos();
				mServantEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
				return;
			}
			mFloatInfo.Speed = 5f + 45f * (num - 1f) / 20f;
			float num2 = (float)deltime * 0.001f;
			Vector3 pos = GetPos() + vec * num2 * mFloatInfo.Speed;
			SetDestPos(pos);
			Vector3 dir = vec;
			dir.y = 0f;
			dir.Normalize();
			SetDestDir(dir, Vector3.up, 100u);
			float val = mFloatInfo.Speed / 3.5f;
			UEMathUtil.ClampFloor(ref val, 0.5f);
			PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, val);
		}
	}

	private Vector3 GetTargetPos(SERVANT_SHAPE_CONFIG.FOLLOW_TYPE followtype, bool random = false)
	{
		if (mMasterPlayer == null || mMasterPlayer.PlayerEntity == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = Vector3.zero;
		switch (followtype)
		{
		case SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.SURROUND:
		{
			Transform modelTransform3 = mMasterPlayer.PlayerEntity.GetModelTransform("Bip001 Head");
			vector = ((!(modelTransform3 != null)) ? (mMasterPlayer.GetPos() + mMasterPlayer.ObjTransform.localToWorldMatrix.MultiplyVector(new Vector3(-0.4f, 2.4f, -0.4f))) : (modelTransform3.position + mMasterPlayer.ObjTransform.localToWorldMatrix.MultiplyVector(new Vector3(-0.4f, 0.4f, 0.4f))));
			break;
		}
		case SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.TRAILING:
		{
			Vector3 vec2 = mMasterPlayer.GetPos() + 1f * mMasterPlayer.GetRight() - GetPos();
			vec2.y = 0f;
			float num3 = UEMathUtil.Normalize(ref vec2);
			if (!random)
			{
				vector = mMasterPlayer.GetPos() + 1f * mMasterPlayer.GetRight() - vec2 * 1f;
				vector.y = UECollision.VertRayTraceEnvHeight(vector);
				break;
			}
			float num4 = Random.Range(0f, 0.5f);
			Vector3 vector3 = Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.up) * vec2;
			vector = mMasterPlayer.GetPos() + 1f * mMasterPlayer.GetRight() - vector3 * num4;
			vector.y = UECollision.VertRayTraceEnvHeight(vector);
			break;
		}
		case SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.FLOAT:
		{
			Vector3 vec = mMasterPlayer.GetPos() + 0.5f * mMasterPlayer.GetRight() - GetPos();
			vec.y = 0f;
			float num = UEMathUtil.Normalize(ref vec);
			if (!random)
			{
				Transform modelTransform = mMasterPlayer.PlayerEntity.GetModelTransform("Bip001 Head");
				if (modelTransform != null)
				{
					vector = modelTransform.position + 0.5f * mMasterPlayer.GetRight() - vec * 1f;
					vector.y += 0.5f;
				}
				else
				{
					vector = mMasterPlayer.GetPos() + 0.5f * mMasterPlayer.GetRight() - vec * 1f;
					vector.y += 2f;
				}
				break;
			}
			float num2 = Random.Range(0.5f, 1f);
			Vector3 vector2 = Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.up) * vec;
			Transform modelTransform2 = mMasterPlayer.PlayerEntity.GetModelTransform("Bip001 Head");
			if (modelTransform2 != null)
			{
				vector = modelTransform2.position + 0.5f * mMasterPlayer.GetRight() - vec * num2;
				vector.y += 0.5f;
			}
			else
			{
				vector = mMasterPlayer.GetPos() + 0.5f * mMasterPlayer.GetRight() - vec * num2;
				vector.y += 2f;
			}
			break;
		}
		}
		return vector;
	}

	public void Release()
	{
		ShapeConf = null;
		if (UEEngineRoot.Scene != null)
		{
			UEEngineRoot.Scene.DelEntity(mServantEntity);
		}
		mServantEntity = null;
	}

	private void PlayAction(NPC_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (ShapeConf == null || ShapeConf.follow_type == SERVANT_SHAPE_CONFIG.FOLLOW_TYPE.SURROUND || mServantEntity == null)
		{
			return;
		}
		string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(act);
		if (!string.IsNullOrEmpty(nPCActionName))
		{
			if (!restart && mServantEntity.IsActionPlaying(nPCActionName))
			{
				mServantEntity.ResetActionAnimSpeed(nPCActionName, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(nPCActionName);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mServantEntity, param, queue);
		}
	}

	public void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		if (mServantEntity != null && mMasterPlayer != null && !string.IsNullOrEmpty(actname))
		{
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.effectlv = ((!mMasterPlayer.IsHostPlayer()) ? EffectLV.LESS : EffectLV.NORMAL);
			UEObjectUtil.EntityPlayQueueAction(mServantEntity, param);
		}
	}

	public void OnServantLevelUpgrade()
	{
		DlgTip3DMan dlgTip3DMan = UEGlobal.GetUIMan().OpenDialog<DlgTip3DMan>();
		if (dlgTip3DMan != null && dlgTip3DMan.IsShow() && mServantEntity != null)
		{
			Transform transform = mServantEntity.GetTransform("NAME");
			if (transform != null)
			{
				dlgTip3DMan.ShowServantUpgradeTip(transform.position);
			}
		}
	}
}
