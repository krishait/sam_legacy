using System.Collections.Generic;
using UEEngine;
using UENPCDef;
using UnityEngine;

public class UEFollowing : UEObject
{
	public class TrailingInfo
	{
		public enum STATE
		{
			STAND = 0,
			IDLE = 1,
			MOVE = 2
		}

		public const float FORCE_DRAG_DIST = 30f;

		public const float OFFSET_DIST_MIN = 0.5f;

		public const float REACH_DIST_ERROR = 0.3f;

		public const float DEST_UPDATE_INTERVAL = 200f;

		public const float MOVE_SPEED_MIN = 0.2f;

		public const float MOVE_SPEED_MAX = 25f;

		public const float MOVE_SPEED_STANDARD = 5.5f;

		public const float RIGHT_OFFSET = 1.5f;

		public STATE CurState;

		public float Radius = 1f;

		public uint StateCnt;

		public uint IdleAllowCnt;

		public float Speed;

		public float DestUpdateCnt = 200f;

		public Vector3 DestPos = Vector3.zero;

		public float StandDist
		{
			get
			{
				return Radius + 0.5f;
			}
		}

		public void Reset()
		{
			CurState = STATE.STAND;
			StateCnt = 0u;
			IdleAllowCnt = 3000u;
			Speed = 0f;
			DestUpdateCnt = 200f;
			DestPos = Vector3.zero;
		}
	}

	private const float POS_RANDOM_RANGE_MIN = 1f;

	private const float POS_RANDOM_RANGE_MAX = 3f;

	private UEActorEntity mFollowingEntity;

	private UEPlayer mMasterPlayer;

	private TrailingInfo mTrailingInfo;

	private ObjectMoveCD mMoveCD;

	private string mFollowName;

	private Dictionary<int, int> mDictShowInst = new Dictionary<int, int>();

	public FOLLOWING_CONFIG DataConf { get; private set; }

	public UEFollowing()
	{
		mTrailingInfo = new TrailingInfo();
		mMoveCD = new ObjectMoveCD();
	}

	public void SetFollowing(uint id, UEPlayer player)
	{
		if (DataConf != null)
		{
			if (DataConf.id == id)
			{
				return;
			}
			Release();
		}
		DATA_TYPE dt;
		DataConf = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_CONFIG, out dt) as FOLLOWING_CONFIG;
		if (DataConf == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(DataConf.show_inst_id))
		{
			string[] array = DataConf.show_inst_id.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				int result = 0;
				if (int.TryParse(array[i], out result))
				{
					mDictShowInst[result] = result;
				}
			}
		}
		mMasterPlayer = player;
		if (mMasterPlayer != null)
		{
			if (mFollowingEntity == null)
			{
				mFollowingEntity = UEEngineRoot.Scene.AddActor("Following");
			}
			mFollowingEntity.OnLoadResource = OnFollowingLoaded;
			mFollowingEntity.PathName = UEGlobal.GetDataMan().GetPathByID(DataConf.model_path);
			mFollowingEntity.Load();
			mTrailingInfo.Reset();
			mTrailingInfo.Radius = DataConf.radius;
			base.UseGroundNormal = DataConf.stand_mode == 0;
		}
	}

	protected void OnFollowingLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType != UEMODEL_TYPE.ENTITY || !param.IsAllLoaded)
		{
			return;
		}
		if (DataConf == null || mMasterPlayer == null)
		{
			Release();
			return;
		}
		mFollowingEntity.Parent = base.ObjTransform.transform;
		if (mMasterPlayer.IsHostPlayer())
		{
			base.ObjTransform.gameObject.name = "HOST_FOLLOWING";
		}
		else if (mMasterPlayer.IsElsePlayer() && mMasterPlayer.PlayerMan != null && mMasterPlayer.PlayerMan.FollowingParent != null)
		{
			base.ObjTransform.gameObject.name = string.Format("{0}{1}", "FOLLOWING_", mMasterPlayer.Name);
			SetParent(mMasterPlayer.PlayerMan.FollowingParent.transform);
		}
		Transform modelTransform = mFollowingEntity.GetModelTransform("NAME");
		CreateTextMan(modelTransform);
		if (HeadDlgMan != null)
		{
			string text = string.Format(UEGlobal.GetString("WHOS_WHOM"), mMasterPlayer.Name, DataConf.name);
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, text);
			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, UEUtility.GetQualityColor32(DataConf.quality));
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, true);
		}
		Vector3 followPos = GetFollowPos();
		followPos -= mMasterPlayer.GetDir() * mTrailingInfo.StandDist;
		SetPos(followPos);
		SetDir(mMasterPlayer.GetDir());
		PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, 0f);
	}

	public void UpdateVisible()
	{
		if (UEGlobal.GetCurWorld() == null)
		{
			base.Visible = false;
		}
		else if (DataConf.show_type == 1 && (mDictShowInst == null || !mDictShowInst.ContainsKey(UEGlobal.GetCurWorld().InstanceID)))
		{
			base.Visible = false;
		}
		else if (mMasterPlayer == null || DataConf == null)
		{
			base.Visible = false;
		}
		else if (!mMasterPlayer.Visible)
		{
			base.Visible = false;
		}
		else if (mMasterPlayer.PathMoveTID != 0)
		{
			base.Visible = false;
		}
		else if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
		{
			base.Visible = false;
		}
		else
		{
			base.Visible = true;
		}
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		if (mFollowingEntity != null && mFollowingEntity.Visible != base.Visible)
		{
			mFollowingEntity.Visible = base.Visible;
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mFollowingEntity != null && DataConf != null)
		{
			UpdateVisible();
			TickTrailingFollow(deltime);
		}
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (!(HeadDlgMan != null))
		{
			return;
		}
		HeadDlgMan.ShowAll(base.Visible);
		if (DataConf != null && mMasterPlayer != null)
		{
			if (string.IsNullOrEmpty(mFollowName))
			{
				mFollowName = string.Format(UEGlobal.GetString("WHOS_WHOM"), mMasterPlayer.Name, DataConf.name);
			}
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, mFollowName);
			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, UEUtility.GetQualityColor32(DataConf.quality));
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, true);
		}
	}

	private Vector3 MoveStep(Vector3 dir, float speed, float time, bool tracegnd = true)
	{
		Vector3 vector = dir;
		if (speed < 0f)
		{
			vector = -dir;
			speed = 0f - speed;
		}
		mMoveCD.Pos = GetPos();
		mMoveCD.Dir = dir;
		mMoveCD.Velocity = speed;
		mMoveCD.TimeSec = time;
		mMoveCD.TraceGnd = tracegnd;
		UECollision.ObjectGroundMove(mMoveCD);
		Vector3 pos = mMoveCD.Pos;
		base.GroundNormal = mMoveCD.Normal;
		return pos;
	}

	private void TickTrailingFollow(uint deltime)
	{
		if (mTrailingInfo == null || mMasterPlayer == null || mFollowingEntity == null || !mFollowingEntity.IsLoaded())
		{
			return;
		}
		mTrailingInfo.DestUpdateCnt += deltime;
		if (mTrailingInfo.DestUpdateCnt >= 200f)
		{
			mTrailingInfo.DestUpdateCnt = 0f;
			mTrailingInfo.DestPos = GetTargetPos();
		}
		mTrailingInfo.StateCnt += deltime;
		Vector3 pos = GetPos();
		Vector3 vec = mTrailingInfo.DestPos - pos;
		float num = UEMathUtil.Normalize(ref vec);
		if (num > 30f)
		{
			SetPos(mTrailingInfo.DestPos);
			SetDir(vec, Vector3.up);
			mTrailingInfo.Reset();
			mFollowingEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
		}
		else if (mTrailingInfo.CurState == TrailingInfo.STATE.STAND)
		{
			if (mTrailingInfo.IdleAllowCnt == 0)
			{
				mTrailingInfo.IdleAllowCnt = (uint)(1000 + Random.Range(0, 10000));
			}
			if (num > mTrailingInfo.StandDist)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.MOVE;
				mTrailingInfo.StateCnt = 0u;
			}
			else if (mTrailingInfo.StateCnt >= mTrailingInfo.IdleAllowCnt)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.IDLE;
				mTrailingInfo.StateCnt = 0u;
			}
			if (DataConf.drive_mode == 0)
			{
				PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, 0f);
			}
			else
			{
				PlayAction(NPC_ACTION.ACT_STAND, true);
			}
		}
		else if (mTrailingInfo.CurState == TrailingInfo.STATE.IDLE)
		{
			mTrailingInfo.CurState = TrailingInfo.STATE.STAND;
			mTrailingInfo.IdleAllowCnt = 0u;
			mTrailingInfo.StateCnt = 0u;
			if (DataConf.drive_mode == 0)
			{
				PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, 0f);
				return;
			}
			NPC_ACTION act = ((Random.Range(0, 100) < 50) ? NPC_ACTION.ACT_IDLE1 : NPC_ACTION.ACT_IDLE2);
			PlayAction(act);
			PlayAction(NPC_ACTION.ACT_STAND, true);
		}
		else
		{
			if (mTrailingInfo.CurState != TrailingInfo.STATE.MOVE)
			{
				return;
			}
			if (num <= 0.3f)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.STAND;
				mTrailingInfo.IdleAllowCnt = 0u;
				mTrailingInfo.StateCnt = 0u;
				mTrailingInfo.DestPos = pos;
				if (DataConf.drive_mode != 0)
				{
					mFollowingEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
				}
				return;
			}
			mTrailingInfo.Speed = 0.2f + 24.8f * num / 30f;
			float num2 = (float)deltime * 0.001f;
			Vector3 vector = MoveStep(vec, mTrailingInfo.Speed, num2);
			float num3 = UEMathUtil.MagnitudeH(vector - pos);
			if (mTrailingInfo.Speed * num2 > num || num3 >= num)
			{
				mTrailingInfo.CurState = TrailingInfo.STATE.STAND;
				mTrailingInfo.IdleAllowCnt = 0u;
				mTrailingInfo.StateCnt = 0u;
				mTrailingInfo.DestPos = pos;
			}
			else
			{
				SetPos(vector);
				float speedratio = mTrailingInfo.Speed / 5.5f;
				PlayAction(NPC_ACTION.ACT_RUN, false, false, 0f, speedratio);
			}
			Vector3 dir = vec;
			dir.y = 0f;
			dir.Normalize();
			SetDestDir(dir, Vector3.up);
		}
	}

	private Vector3 GetFollowPos()
	{
		if (mMasterPlayer == null || mMasterPlayer.PlayerEntity == null)
		{
			return Vector3.zero;
		}
		return mMasterPlayer.GetPos() + mMasterPlayer.GetRight() * 1.5f;
	}

	private Vector3 GetTargetPos()
	{
		if (mMasterPlayer == null || mMasterPlayer.PlayerEntity == null)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		Vector3 vec = GetFollowPos() - GetPos();
		vec.y = 0f;
		float num = UEMathUtil.Normalize(ref vec);
		if (num <= mTrailingInfo.StandDist)
		{
			zero = GetPos();
		}
		else
		{
			zero = GetFollowPos() - vec * mTrailingInfo.StandDist;
			zero.y = UECollision.VertRayTraceEnvHeight(zero);
		}
		return zero;
	}

	public override void Release()
	{
		DataConf = null;
		if (UEEngineRoot.Scene != null)
		{
			UEEngineRoot.Scene.DelEntity(mFollowingEntity);
		}
		mFollowingEntity = null;
		mFollowName = string.Empty;
		base.Release();
	}

	private void PlayAction(NPC_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (DataConf == null || mFollowingEntity == null)
		{
			return;
		}
		string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(act);
		if (!string.IsNullOrEmpty(nPCActionName))
		{
			if (!restart && mFollowingEntity.IsActionPlaying(nPCActionName))
			{
				mFollowingEntity.ResetActionAnimSpeed(nPCActionName, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(nPCActionName);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mFollowingEntity, param, queue);
		}
	}

	public override void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		if (mFollowingEntity != null && mMasterPlayer != null && !string.IsNullOrEmpty(actname))
		{
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.effectlv = ((!mMasterPlayer.IsHostPlayer()) ? EffectLV.LESS : EffectLV.NORMAL);
			UEObjectUtil.EntityPlayQueueAction(mFollowingEntity, param);
		}
	}
}
