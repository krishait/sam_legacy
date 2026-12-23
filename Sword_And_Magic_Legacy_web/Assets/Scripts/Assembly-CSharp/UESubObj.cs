using System.Collections.Generic;
using UEEngine;
using UEObjectDef;
using UnityEngine;

public class UESubObj : UEObject
{
	public class SUBOBJ_INFO
	{
		public long ownerID;

		public long targetID;

		public Vector3 initPos;

		public Vector3 dir;

		public float initSpeed;

		public float livedTime;

		public uint tidWeapon;

		public int midWeapon;

		public int weaponReinforceLvl;

		public Vector3 linearCurPos;

		public float equalVelPlayTime;

		public float linearCurSpeed;

		public float linearMoveDist;

		public Vector3 circleCenter;

		public float circleInitAngleSpeed;

		public float circleInitRadius;

		public float circleInitYaw;

		public float circleCurAngleSpeed;

		public float circleMoveAngle;
	}

	public enum COMEBACK_TYPE
	{
		STAY = 0,
		TO_OWNER = 1,
		REFRESH_TARGET = 2
	}

	public enum DISAPPEAR_NODE
	{
		SDN_NONE = 0,
		SDN_ARRIVE_DEST = 1,
		SDN_ARRIVE_RET_POS = 2,
		SDN_AFTER_COLLIDE = 3,
		SDN_AFTER_REMOTE_TRIGGER = 4
	}

	private struct MOVE_PARAM
	{
		public struct LINEAR_PARAM
		{
			public float accH;

			public float minSpeed;

			public float maxSpeed;

			public float maxLength;

			public bool isStop;
		}

		public struct CIRCLE_PARAM
		{
			public float initRadius;

			public float radiusChgSpeed;

			public float minRadius;

			public float maxRadius;

			public bool clockwise;
		}

		public bool valid;

		public bool nearGround;

		public int moveType;

		public int movePerformType;

		public LINEAR_PARAM linear;

		public CIRCLE_PARAM circle;
	}

	private MOVE_PARAM _moveParam;

	private bool _moveByServer;

	private long _idFakeTarget;

	private bool _isMoving;

	private float _weaponDestScale;

	private float _weaponCurScale;

	private UECounter _scaleCnt;

	private UEActorEntity mModelEntity;

	private UECounter _cntDisappear;

	private UECounter _delayCnt;

	private bool _isFirstArrived;

	private ObjectMoveCD mMoveCD;

	private float offsetY;

	protected List<BuffInfo> mBuffInfo;

	protected float startTime;

	protected float curTime;

	public long SID { get; set; }

	public uint TID { get; set; }

	public UESubObjMan SubObjMan { get; private set; }

	public UESubObjFSM SubObjFSM { get; set; }

	public SUBOBJ_INFO ObjInfo { get; set; }

	public SUBOBJ_CONFIG DataConfig { get; set; }

	public ulong States { get; set; }

	public ushort MoveFlags { get; set; }

	public UESubObj(UESubObjMan manager)
	{
		base.ClassID = OBJECT_CLASS.OCID_SUBOBJ;
		SubObjMan = manager;
		_cntDisappear = new UECounter();
		_cntDisappear.period = 5000u;
		mMoveCD = new ObjectMoveCD();
		mBuffInfo = new List<BuffInfo>();
		_delayCnt = new UECounter();
		_delayCnt.pause = true;
		_isFirstArrived = false;
	}

	public bool Init(InfoSubObj info, float startTime)
	{
		ObjInfo = null;
		ObjInfo = new SUBOBJ_INFO();
		SID = info.sid;
		TID = info.tid;
		this.startTime = startTime;
		curTime = this.startTime;
		ObjInfo.livedTime = 0f;
		ObjInfo.ownerID = info.owner_id;
		ObjInfo.targetID = info.target_id;
		SetSelTarget(ObjInfo.targetID);
		UEObject ownerObj = GetOwnerObj();
		if (ownerObj != null)
		{
			if ((ownerObj.IsElsePlayer() || ownerObj.IsNPC()) && !ownerObj.Visible)
			{
				base.Visible = false;
				return true;
			}
			if (UEGlobal.IsLowLevelDevice() && ownerObj.IsElsePlayer())
			{
				UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
				int num = 10;
				UESystemSettingConfig config = UEXmlConfigMan.GetInstance().GetConfig<UESystemSettingConfig>(UEXmlConfigMan.ConfigType.SystemSetting);
				if (config != null)
				{
					num = config.mLowLevelSetting.maxShowSubObjPlayerNum;
				}
				if (playerMan == null || playerMan.GetMapPlayer() == null || playerMan.GetMapPlayer().Count > num)
				{
					base.Visible = false;
					return true;
				}
			}
		}
		ObjInfo.initSpeed = info.speed;
		ObjInfo.linearCurSpeed = ObjInfo.initSpeed;
		ObjInfo.tidWeapon = info.weapon_tid;
		ObjInfo.midWeapon = info.weapon_mid;
		ObjInfo.weaponReinforceLvl = info.reinforce_level;
		ObjInfo.circleInitAngleSpeed = info.angle_speed;
		ObjInfo.circleCurAngleSpeed = info.angle_speed;
		base.ObjTransform.name = "subobj_" + TID + "_" + SID;
		if (!InitSubObjEssence(TID))
		{
			return false;
		}
		if (info.custom_scale > 0f)
		{
		}
		ObjInfo.equalVelPlayTime = 0f;
		ObjInfo.linearMoveDist = info.cur_move_distance;
		if (DataConfig.move_type == 1 && ObjInfo.linearMoveDist >= _moveParam.linear.maxLength)
		{
			_moveParam.moveType = 2;
		}
		if (DataConfig.back_delay > 0f && info.cur_delay_time > 0f)
		{
			_isFirstArrived = true;
			if (info.cur_delay_time < DataConfig.back_delay)
			{
				_delayCnt.pause = false;
				_delayCnt.period = (uint)DataConfig.back_delay;
				_delayCnt.counter = (uint)info.cur_delay_time;
			}
		}
		ObjInfo.circleMoveAngle = 0f;
		if (_moveParam.valid && _moveParam.moveType == 1 && _moveParam.linear.accH != 0f)
		{
			if (_moveParam.linear.accH > 0f)
			{
				if (ObjInfo.initSpeed < _moveParam.linear.maxSpeed)
				{
					ObjInfo.equalVelPlayTime = (_moveParam.linear.maxSpeed - ObjInfo.initSpeed) / _moveParam.linear.accH;
				}
			}
			else if (ObjInfo.initSpeed > _moveParam.linear.minSpeed)
			{
				ObjInfo.equalVelPlayTime = (_moveParam.linear.minSpeed - ObjInfo.initSpeed) / _moveParam.linear.accH;
			}
		}
		if (IsNearGround())
		{
			offsetY = info.height;
		}
		SetServerPos(info.pos);
		SetPos(info.pos);
		ObjInfo.linearCurPos = info.pos;
		if ((info.extend_mask & 2) != 0)
		{
			Vector3 center = info.center;
			if (IsNearGround())
			{
				center.y = UECollision.VertRayTraceEnvHeight(center) + offsetY;
			}
			ObjInfo.circleCenter = center;
			ObjInfo.linearCurPos = center;
			Vector3 vec = info.pos - info.center;
			vec.y = 0f;
			ObjInfo.circleInitRadius = UEMathUtil.MagnitudeH(vec);
			ObjInfo.circleInitYaw = UEUtility.Vector3ToYaw(vec);
			Vector3 vector = center + ObjInfo.circleInitRadius * UEUtility.YawToVector(ObjInfo.circleInitYaw);
			if (IsNearGround())
			{
				vector.y = UECollision.VertRayTraceEnvHeight(vector) + offsetY;
			}
			SetServerPos(vector);
			SetPos(vector);
		}
		else
		{
			ObjInfo.circleCenter = ObjInfo.linearCurPos;
		}
		Vector3 dir = UEMathUtil.DecompressDirH(info.dir);
		ObjInfo.dir = dir;
		SetDir(ObjInfo.dir, Vector3.up);
		CalculateDist();
		switch (DataConfig.imitate_type)
		{
		case 0:
		case 1:
			mModelEntity = UEEngineRoot.Scene.AddActor("Model&NPC&monster&TouMingGuai&ZiWuTi.mod");
			mModelEntity.LoadType = UEENTITY_LOAD_TYPE.NO_WAITING;
			if (UENetDef.IsPlayerID(ObjInfo.ownerID))
			{
				mModelEntity.StayType = ASSET_STAY_TYPE.USE_LIFE;
			}
			else
			{
				mModelEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			}
			mModelEntity.OnLoadResource = OnModelLoaded;
			mModelEntity.Load();
			break;
		case 2:
		case 3:
		{
			if (ObjInfo.ownerID == 0)
			{
				UELogMan.LogError("sub obj owner id is missing!");
				break;
			}
			UEObject uEObject = GetWorld().GetObject(ObjInfo.ownerID);
			if (uEObject != null)
			{
				_idFakeTarget = uEObject.GetSelTarget();
				if (uEObject.IsPlayer())
				{
					UEPlayer uEPlayer = uEObject as UEPlayer;
					OBJECT_DIYPARAM entityDiyParam = uEPlayer.EntityDiyParam;
					UEPlayerMan playerMan2 = GetWorld().GetPlayerMan();
				}
				else if (!uEObject.IsNPC())
				{
				}
			}
			break;
		}
		}
		StartMove();
		return true;
	}

	protected void OnModelLoaded(UEEntityMessageParam param)
	{
		if (DataConfig == null)
		{
			return;
		}
		mModelEntity.Parent = base.ObjTransform;
		base.ObjTransform.gameObject.name = "SUBOBJECT_" + TID + "_" + SID;
		if (!IsDead())
		{
			int imitate_type = DataConfig.imitate_type;
			if (imitate_type == 0 || imitate_type == 1)
			{
				PlaySkillAction(DataConfig.initActName);
			}
		}
	}

	public override void Tick(uint deltime)
	{
		uint num = (uint)((Time.realtimeSinceStartup - curTime) * 1000f);
		curTime = Time.realtimeSinceStartup;
		ObjInfo.livedTime = curTime - startTime;
		base.Tick(num);
		CalculateDist();
		TickMove(num);
		TickBuff(num);
		if (_cntDisappear.counter != 0)
		{
			_cntDisappear.IncCounter(deltime);
		}
		if (_weaponCurScale != _weaponDestScale)
		{
			float num2 = 5f;
			float num3 = 3f;
			float num4 = (float)num * 0.001f;
			float num5 = num2 * num4;
			float num6 = _weaponDestScale - _weaponCurScale;
			if (Mathf.Abs(num6) < num5)
			{
				_weaponCurScale = _weaponDestScale;
			}
			else
			{
				_weaponCurScale += num6 * num4 * num3;
			}
			SetDestObjScale(_weaponCurScale, 50u);
		}
		if (_scaleCnt != null && _scaleCnt.IncCounter(num))
		{
			SetDestObjScale(1f, 50u);
			_scaleCnt = null;
		}
		SyncPosDirWithOwnerAndTarget(num);
	}

	private bool SyncPosDirWithOwnerAndTarget(uint dwDeltaTime)
	{
		int imitate_type = DataConfig.imitate_type;
		if (imitate_type == 2 || imitate_type == 3)
		{
			if (_idFakeTarget == 0)
			{
				return false;
			}
			UEWorld world = GetWorld();
			if (world == null)
			{
				return false;
			}
			UEObject uEObject = world.GetObject(ObjInfo.ownerID);
			if (uEObject == null)
			{
				return false;
			}
			UEObject uEObject2 = world.GetObject(_idFakeTarget);
			if (uEObject2 == null)
			{
				return false;
			}
			Vector3 pos = uEObject2.GetPos();
			if (DataConfig.imitate_type == 2)
			{
				Vector3 vector = pos - GetPos();
				vector.y = 0f;
				float magnitude = vector.magnitude;
				if (vector != Vector3.zero)
				{
					SetDir(vector, Vector3.up);
				}
			}
			else if (DataConfig.imitate_type == 3)
			{
				Vector3 pos2 = uEObject.GetPos();
				float num = Mathf.Max(0f, world.GetGroundHeight(pos2));
				float num2 = pos2.y - num;
				Vector3 vector2 = pos - pos2;
				vector2.y = 0f;
				float magnitude2 = vector2.magnitude;
				if (vector2 != Vector3.zero)
				{
					SetDir(-vector2, Vector3.up);
				}
				Vector3 pos3 = pos + vector2 * magnitude2;
				float num3 = Mathf.Max(0f, world.GetGroundHeight(pos3));
				pos3.y = num3 + num2;
				SetPos(pos3);
			}
			return true;
		}
		return false;
	}

	private bool TickMove(uint realDeltaTime)
	{
		if (_isMoving && _moveParam.valid)
		{
			if (!_delayCnt.pause)
			{
				if (_delayCnt.IncCounter(realDeltaTime))
				{
					_delayCnt.pause = true;
					HandleMoveEnd();
				}
				return true;
			}
			Vector3 vector = GetPos();
			float livedTime = ObjInfo.livedTime;
			float num = (float)realDeltaTime * 0.001f;
			bool flag = false;
			bool flag2 = false;
			switch (_moveParam.moveType)
			{
			case 0:
				flag2 = true;
				break;
			case 1:
				flag = true;
				flag2 = true;
				break;
			case 2:
				flag = true;
				flag2 = true;
				break;
			}
			if (flag)
			{
				if (!_moveParam.linear.isStop)
				{
					float num2 = 0f;
					if (_moveParam.linear.accH != 0f)
					{
						if (livedTime > ObjInfo.equalVelPlayTime)
						{
							if (_moveParam.linear.accH > 0f)
							{
								if (ObjInfo.linearCurSpeed != _moveParam.linear.maxSpeed)
								{
									ObjInfo.linearCurSpeed = _moveParam.linear.maxSpeed;
								}
							}
							else if (ObjInfo.linearCurSpeed != _moveParam.linear.minSpeed)
							{
								ObjInfo.linearCurSpeed = _moveParam.linear.minSpeed;
							}
						}
						else
						{
							ObjInfo.linearCurSpeed = ObjInfo.initSpeed + _moveParam.linear.accH * livedTime;
							if (ObjInfo.linearCurSpeed < _moveParam.linear.minSpeed)
							{
								ObjInfo.linearCurSpeed = _moveParam.linear.minSpeed;
							}
							if (ObjInfo.linearCurSpeed > _moveParam.linear.maxSpeed)
							{
								ObjInfo.linearCurSpeed = _moveParam.linear.maxSpeed;
							}
						}
					}
					num2 = ObjInfo.linearCurSpeed * num;
					ObjInfo.linearMoveDist += num2;
					if (_moveParam.moveType == 1)
					{
						ObjInfo.linearCurPos += ObjInfo.dir * num2;
					}
					else if (_moveParam.moveType == 2)
					{
						UEObject uEObject = UEGlobal.GetObject(GetSelTarget());
						if (uEObject == null)
						{
							_isMoving = false;
							SetDead(true);
							return true;
						}
						Vector3 vector2 = ((!uEObject.IsHostPlayer()) ? uEObject.GetServerPos() : uEObject.GetPos()) - ObjInfo.linearCurPos;
						vector2.y = 0f;
						ObjInfo.linearCurPos += vector2.normalized * num2;
						float num3 = UEMathUtil.MagnitudeH(ObjInfo.linearCurPos - uEObject.GetPos());
						if (num3 < uEObject.TouchRadius || num2 >= num3)
						{
							switch (DataConfig.move_type)
							{
							case 2:
								if (!_isFirstArrived)
								{
									if (DataConfig.back_delay > 0f)
									{
										_delayCnt.pause = false;
										_delayCnt.period = (uint)DataConfig.back_delay;
										_delayCnt.Reset();
									}
									_isFirstArrived = true;
								}
								if (DataConfig.disappear_node == 1)
								{
									_isMoving = false;
									SetDead(true);
								}
								break;
							case 1:
								if (DataConfig.disappear_node == 2 && _moveParam.moveType == 2)
								{
									_isMoving = false;
									SetDead(true);
								}
								break;
							}
						}
					}
					if (_moveParam.moveType == 1 && _moveParam.linear.maxLength > 0f && ObjInfo.linearMoveDist > _moveParam.linear.maxLength)
					{
						if (DataConfig.back_delay > 0f)
						{
							_delayCnt.pause = false;
							_delayCnt.period = (uint)DataConfig.back_delay;
							_delayCnt.Reset();
						}
						else
						{
							HandleMoveEnd();
						}
					}
				}
				if (IsNearGround())
				{
					ObjInfo.linearCurPos.y = UECollision.VertRayTraceEnvHeight(ObjInfo.linearCurPos) + offsetY;
				}
			}
			if (flag2)
			{
				ObjInfo.circleCenter = ObjInfo.linearCurPos;
				float num4 = ObjInfo.circleInitRadius + _moveParam.circle.radiusChgSpeed * livedTime;
				Mathf.Clamp(num4, _moveParam.circle.minRadius, _moveParam.circle.maxRadius);
				ObjInfo.circleMoveAngle = ObjInfo.circleCurAngleSpeed * livedTime;
				float fYaw = ((!_moveParam.circle.clockwise) ? (ObjInfo.circleInitYaw - ObjInfo.circleMoveAngle) : (ObjInfo.circleInitYaw + ObjInfo.circleMoveAngle));
				UEUtility.ClampYaw(ref fYaw);
				Vector3 vector3 = UEUtility.YawToVector(fYaw);
				vector = ObjInfo.circleCenter + num4 * vector3;
				if (IsNearGround())
				{
					vector.y = UECollision.VertRayTraceEnvHeight(vector) + offsetY;
				}
			}
			SetPos(vector);
			SetServerPos(vector);
		}
		return true;
	}

	private void HandleMoveEnd()
	{
		switch ((COMEBACK_TYPE)DataConfig.behavier_when_stop)
		{
		case COMEBACK_TYPE.STAY:
			_moveParam.linear.isStop = true;
			break;
		case COMEBACK_TYPE.TO_OWNER:
			_moveParam.moveType = 2;
			SetSelTarget(ObjInfo.ownerID);
			break;
		case COMEBACK_TYPE.REFRESH_TARGET:
		{
			UEObject uEObject = UEGlobal.GetObject(GetSelTarget());
			if (uEObject != null)
			{
				ObjInfo.dir = ((!uEObject.IsHostPlayer()) ? uEObject.GetServerPos() : uEObject.GetPos()) - ObjInfo.linearCurPos;
				ObjInfo.dir.y = 0f;
				ObjInfo.dir.Normalize();
				ObjInfo.initPos = GetPos();
				ObjInfo.linearMoveDist = 0f;
			}
			break;
		}
		}
	}

	private void StartMove()
	{
		_isMoving = true;
	}

	private bool ShouldControledByClient()
	{
		if (DataConfig == null)
		{
			return true;
		}
		switch (DataConfig.move_type)
		{
		case 2:
			if (DataConfig.disappear_node == 1)
			{
				return true;
			}
			break;
		case 1:
			if (DataConfig.disappear_node == 2 && _moveParam.moveType == 2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public bool IsNearGround()
	{
		return _moveParam.nearGround;
	}

	private UEWorld GetWorld()
	{
		return (SubObjMan == null) ? null : SubObjMan.masterWorld;
	}

	public void SetDead(bool dead)
	{
		if (dead)
		{
			States |= 1uL;
			if (ShouldControledByClient() && _isMoving)
			{
				return;
			}
			_isMoving = false;
			if (DataConfig != null && mModelEntity != null)
			{
				int imitate_type = DataConfig.imitate_type;
				if ((imitate_type == 0 || imitate_type == 1) && !string.IsNullOrEmpty(DataConfig.disappearActName))
				{
					PlaySkillAction(DataConfig.disappearActName, true);
				}
			}
			if (DataConfig != null)
			{
				_cntDisappear.period = (uint)DataConfig.disappearTimeInMillisec;
			}
			else
			{
				_cntDisappear.period = 0u;
			}
			_cntDisappear.Reset();
			_cntDisappear.IncCounter(1u);
		}
		else
		{
			States &= 18446744073709551614uL;
		}
	}

	public UEObject GetOwnerObj()
	{
		return UEGlobal.GetObject(ObjInfo.ownerID);
	}

	public bool ShouldDisappear()
	{
		if (_cntDisappear.IsFull())
		{
			return true;
		}
		return false;
	}

	public void ReleaseRes()
	{
		if (mModelEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(mModelEntity);
		}
		if (SubObjFSM != null)
		{
			SubObjFSM = null;
		}
	}

	private bool InitSubObjEssence(uint tid)
	{
		DataConfig = null;
		_moveParam.valid = false;
		if (tid == 0)
		{
			return false;
		}
		DATA_TYPE dt;
		DataConfig = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUBOBJ_CONFIG;
		if (DataConfig == null)
		{
			return false;
		}
		ParseMoveParam();
		return true;
	}

	private bool ParseMoveParam()
	{
		if (DataConfig == null)
		{
			return false;
		}
		_moveParam = default(MOVE_PARAM);
		_moveParam.moveType = DataConfig.move_type;
		_moveParam.movePerformType = DataConfig.move_perform_type;
		_moveParam.valid = true;
		_moveParam.nearGround = true;
		_moveParam.linear.accH = DataConfig.acceleration;
		_moveParam.linear.minSpeed = DataConfig.min_speed;
		_moveParam.linear.maxSpeed = DataConfig.max_speed;
		_moveParam.linear.maxLength = DataConfig.stop_distance;
		_moveParam.linear.isStop = false;
		_moveParam.circle.initRadius = DataConfig.circle_init_radius;
		_moveParam.circle.radiusChgSpeed = DataConfig.circle_radius_inc_speed;
		_moveParam.circle.minRadius = DataConfig.circlr_min_radius;
		_moveParam.circle.maxRadius = DataConfig.circle_max_radius;
		_moveParam.circle.clockwise = DataConfig.circle_clockwise;
		return true;
	}

	public override void Release()
	{
		ReleaseRes();
		base.Release();
	}

	public int On_GSCmd_OBJECT_MOVE(UEGSS2CObjectMove cmd)
	{
		return 0;
	}

	public Vector3 MoveStep(Vector3 dir, float speed, float time)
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
		mMoveCD.TraceGnd = true;
		UECollision.ObjectGroundMove(mMoveCD);
		Vector3 pos = mMoveCD.Pos;
		base.GroundNormal = mMoveCD.Normal;
		return pos;
	}

	public override bool IsDead()
	{
		return (States & 1) != 0;
	}

	public void TakeEffect(UEGSS2CSubObjTakeEffect cmd)
	{
		if (cmd == null || IsDead())
		{
			return;
		}
		SkillExpTypes.SKILL_PROCESS processByID = UESkill.GetProcessByID(cmd.idPerform);
		if (processByID == null)
		{
			return;
		}
		string name = processByID.action.GetName();
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		UEEntity entity = null;
		if (cmd.idTarget > 0)
		{
			if (UENetDef.IsNPCID(cmd.idTarget))
			{
				UENPC nPC = UEGlobal.GetNPC(cmd.idTarget);
				if (nPC != null)
				{
					entity = nPC.GetActiveEntity();
				}
			}
			else if (UENetDef.IsPlayerID(cmd.idTarget))
			{
				UEPlayer player = UEGlobal.GetPlayer(cmd.idTarget);
				if (player != null)
				{
					entity = player.PlayerEntity;
				}
			}
			else if (UENetDef.IsSubObjID(cmd.idTarget))
			{
				UESubObj subObj = UEGlobal.GetSubObj(cmd.idTarget);
				if (subObj != null)
				{
					entity = subObj.mModelEntity;
				}
			}
		}
		SkillATTParam att = new SkillATTParam(entity, cmd.pos);
		PlaySkillAction(name, true, processByID.action.GetActionTime(), att);
	}

	public override void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		if (mModelEntity != null)
		{
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.effectlv = GetEffectLvl();
			UEObjectUtil.EntityPlayQueueAction(mModelEntity, param);
		}
	}

	public void PlayAtt(string attPath, UEEntity target)
	{
		if (mModelEntity != null && target != null && !string.IsNullOrEmpty(attPath))
		{
			UEActionParam param = new UEActionParam(attPath);
			param.playTime = 0;
			param.restart = true;
			param.targetentityid = target.ID;
			param.shakecamera = false;
			param.effectlv = GetEffectLvl();
			mModelEntity.PlayAttackActionByName(param);
		}
	}

	private EffectLV GetEffectLvl()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return EffectLV.LESS;
		}
		if (ObjInfo.ownerID == UEGlobal.GetHostPlayerID())
		{
			switch (config.SysSet.GeneralLevel)
			{
			case 0:
				return EffectLV.LESS;
			case 1:
			case 2:
				return EffectLV.NORMAL;
			default:
				return EffectLV.LESS;
			}
		}
		return EffectLV.LESS;
	}

	public float GetOffsetY()
	{
		return offsetY;
	}

	private void TickBuff(uint deltime)
	{
		for (int i = 0; i < mBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = mBuffInfo[i];
			if (buffInfo.buffCounter != null && !buffInfo.buffCounter.pause)
			{
				buffInfo.buffCounter.DecCounter(deltime);
			}
		}
	}

	public void ClearBuffEffect()
	{
		for (int i = 0; i < mBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = mBuffInfo[i];
			UEEngineRoot.UEAttackActionMan.RemoveAttackAction(buffInfo.playedAttID);
		}
		mBuffInfo.Clear();
	}

	public void SetBuff(UEGSS2CObjectBuffNotify cmd)
	{
		bool flag = false;
		List<BuffInfo> list = new List<BuffInfo>();
		for (int i = 0; i < cmd.count; i++)
		{
			UEGSS2CObjectBuffNotify.Buff_T buff_T = cmd.buffList[i];
			BuffInfo buffInfo = new BuffInfo();
			buffInfo.id = buff_T.buff;
			buffInfo.level = buff_T.level;
			buffInfo.endTime = buff_T.buffEndTime;
			buffInfo.persistTime = buff_T.persistTime;
			buffInfo.sender = buff_T.sender;
			if (buffInfo.endTime > 0)
			{
				buffInfo.buffCounter = new UECounter();
				buffInfo.buffCounter.period = (uint)(buffInfo.persistTime * 1000);
				buffInfo.buffCounter.Reset(true);
				buffInfo.buffCounter.pause = false;
			}
			flag = false;
			for (int j = 0; j < mBuffInfo.Count; j++)
			{
				if (mBuffInfo[j].id == buff_T.buff && mBuffInfo[j].endTime == buff_T.buffEndTime)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffInfo.id);
				if (buffById != null)
				{
					string attName = buffById.GetAttName();
					if (!string.IsNullOrEmpty(attName))
					{
						if (UENetDef.IsPlayerID(buff_T.sender))
						{
							UEPlayer player = UEGlobal.GetPlayerMan().GetPlayer(buff_T.sender);
							if (player != null)
							{
								buffInfo.playedAttID = player.PlayAtt(attName, mModelEntity);
							}
						}
						else if (UENetDef.IsNPCID(buff_T.sender))
						{
							UENPC nPC = UEGlobal.GetNPC(buff_T.sender);
							if (nPC != null)
							{
								buffInfo.playedAttID = nPC.PlayAtt(attName, mModelEntity);
							}
						}
					}
				}
			}
			list.Add(buffInfo);
		}
		for (int k = 0; k < mBuffInfo.Count; k++)
		{
			BuffInfo buffInfo2 = mBuffInfo[k];
			bool flag2 = true;
			for (int l = 0; l < list.Count; l++)
			{
				if (buffInfo2.id == list[l].id && buffInfo2.endTime == list[l].endTime)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				UEEngineRoot.UEAttackActionMan.RemoveAttackAction(buffInfo2.playedAttID);
			}
		}
		mBuffInfo = list;
	}
}
