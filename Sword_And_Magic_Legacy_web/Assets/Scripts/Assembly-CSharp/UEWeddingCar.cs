using UEEngine;
using UENPCDef;
using UEPlayerDef;
using UnityEngine;

public class UEWeddingCar : UEObject
{
	private UEActorEntity mCarEntity;

	private UEWeddingCarMan.WeddingParam mParam;

	private float mParadeTime;

	private uint mCurPathMoveModel;

	private bool mIsBindGroom;

	private bool mIsBindBride;

	private UEPlayer mPlayerGroom;

	private UEPlayer mPlayerBride;

	private SPECIAL_MOVE mGroomMoveFlag;

	private SPECIAL_MOVE mBirdeMoveFlag;

	private bool mBeginCar;

	private bool mIsEndDelay;

	private Vector3 mCarDir = default(Vector3);

	private UECounter mDelayCounter = new UECounter();

	private UECounter mFadeCounter = new UECounter();

	private uint mDelayTime = 7000u;

	private uint mFadeOutTime = 500u;

	private float OriCamDestDis;

	private int mWeddIndex;

	public UEBezierWalker PathMoveWalker { get; private set; }

	public bool IsParade { get; private set; }

	public UEWeddingCar(UEWeddingCarMan.WeddingParam param)
	{
		mParam = param;
		PathMoveWalker = new UEBezierWalker();
		IsParade = false;
		mGroomMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		mBirdeMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		mIsBindGroom = false;
		mIsBindBride = false;
		mIsEndDelay = false;
		base.ObjTransform.gameObject.name = "weddingCar_" + param.GroomId + "_" + param.BrideId;
		mDelayCounter = new UECounter();
		mDelayCounter.period = mDelayTime;
		mFadeCounter = new UECounter();
		mFadeCounter.period = mFadeOutTime;
	}

	public long GetBrideId()
	{
		if (mParam != null)
		{
			return mParam.BrideId;
		}
		return 0L;
	}

	public long GetGroomId()
	{
		if (mParam != null)
		{
			return mParam.GroomId;
		}
		return 0L;
	}

	public void Parade(uint time, int weddIndex)
	{
		if (mParam == null || IsParade)
		{
			return;
		}
		mWeddIndex = weddIndex;
		BeginParade();
		if (PathMoveWalker == null || PathMoveWalker.Walking)
		{
			return;
		}
		PathMoveWalker.StartWalk(false, true);
		PathMoveWalker.Tick(time);
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (mParam.GroomId == hostPlayerID || mParam.BrideId == hostPlayerID)
		{
			UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
			if (uEGameCamCtrl != null)
			{
				OriCamDestDis = uEGameCamCtrl.GetDestDistance();
				uEGameCamCtrl.SetGameCamParam(uEGameCamCtrl.GetRealMaxDistance(), uEGameCamCtrl.GetDestYaw(), uEGameCamCtrl.GetDestPitch());
			}
		}
	}

	private void BeginParade()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig == null || mParam == null || mWeddIndex < 0 || mWeddIndex >= marryConfig.weddings.Length)
		{
			return;
		}
		MARRIED_CONFIG.wedding wedding = marryConfig.weddings[mWeddIndex];
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return;
		}
		IsParade = true;
		if (mCurPathMoveModel != wedding.facede)
		{
			if (mCarEntity != null)
			{
				if (mCarEntity.IsLoaded())
				{
				}
				UEEngineRoot.Scene.DelEntity(mCarEntity);
				mCarEntity = null;
			}
			mCurPathMoveModel = (uint)wedding.facede;
		}
		if (mCarEntity == null && wedding.facede != 0)
		{
			mCarEntity = UEEngineRoot.Scene.AddActor("WeddingCar");
			mCarEntity.OnLoadResource = OnWeddingCarLoaded;
			mCarEntity.PathName = UEGlobal.GetDataMan().GetPathByID(mCurPathMoveModel);
			mCarEntity.Load();
		}
		UEScnDataBezier uEScnDataBezier = curWorld.GetScnData(ScnDataType.SDT_BEZIER, (uint)marryConfig.path_id) as UEScnDataBezier;
		if (uEScnDataBezier != null && PathMoveWalker.BindBezier(uEScnDataBezier))
		{
		}
	}

	private void SetPlayer(Vector3 pos)
	{
		if (mParam == null)
		{
			return;
		}
		if (mPlayerGroom == null || mPlayerGroom.PlayerEntity == null)
		{
			mIsBindGroom = false;
			mPlayerGroom = null;
			mGroomMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		}
		if (!mIsBindGroom && mCarEntity != null && mCarEntity.IsLoaded())
		{
			mPlayerGroom = UEGlobal.GetPlayer(mParam.GroomId);
			if (mPlayerGroom != null && mPlayerGroom.IsPlayerEntitySet)
			{
				BeforeBindPlayer(mPlayerGroom);
				mCarEntity.AddEntityAttacher("Rider", mPlayerGroom.PlayerEntity, "HH_GroomRide", "CC_Ride");
				mIsBindGroom = true;
			}
		}
		if (mPlayerBride == null || mPlayerBride.PlayerEntity == null)
		{
			mIsBindBride = false;
			mPlayerBride = null;
			mBirdeMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		}
		if (!mIsBindBride && mCarEntity != null && mCarEntity.IsLoaded())
		{
			mPlayerBride = UEGlobal.GetPlayer(mParam.BrideId);
			if (mPlayerBride != null && mPlayerBride.IsPlayerEntitySet)
			{
				BeforeBindPlayer(mPlayerBride);
				mCarEntity.AddEntityAttacher("Rider", mPlayerBride.PlayerEntity, "HH_BrideRide", "CC_Ride");
				mIsBindBride = true;
			}
		}
		ChangePlayerState(mPlayerBride, STATE_ID.STATE_WEDDINGPARADE, EVENT_ID.EVENT_WEDDINGPARADE);
		ChangePlayerState(mPlayerGroom, STATE_ID.STATE_WEDDINGPARADE, EVENT_ID.EVENT_WEDDINGPARADE);
		if (mPlayerBride != null)
		{
			mPlayerBride.SetPos(pos);
		}
		if (mPlayerGroom != null)
		{
			mPlayerGroom.SetPos(pos);
		}
	}

	private void BeforeBindPlayer(UEPlayer player)
	{
		if (player.MountID == 0)
		{
			return;
		}
		player.MountPet(0u);
		if (player is UEHostPlayer)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null)
			{
				hostMount.RequestMount(0, (int)player.MountID);
			}
		}
	}

	private void ChangePlayerState(UEPlayer player, STATE_ID sateId, EVENT_ID eventId)
	{
		if (player == null)
		{
			return;
		}
		if (player is UEElsePlayer)
		{
			UEElsePlayer uEElsePlayer = player as UEElsePlayer;
			if (uEElsePlayer.FSM.curState == null || uEElsePlayer.FSM.curState.idState != sateId)
			{
				uEElsePlayer.FSM.ChangeCurState(sateId, eventId);
			}
		}
		if (player is UEHostPlayer)
		{
			UEHostPlayer uEHostPlayer = player as UEHostPlayer;
			if (uEHostPlayer.FSM.curState == null || uEHostPlayer.FSM.curState.idState != sateId)
			{
				uEHostPlayer.FSM.ChangeCurState(sateId, eventId);
			}
		}
	}

	private void OnWeddingCarLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType == UEMODEL_TYPE.ENTITY && param.IsAllLoaded)
		{
			mCarEntity.Parent = base.ObjTransform.transform;
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (!IsParade)
		{
			return;
		}
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (!mIsEndDelay)
		{
			if (PathMoveWalker != null)
			{
				PathMoveWalker.Tick(realTickTime);
			}
			if (PathMoveWalker != null && PathMoveWalker.Walking)
			{
				Vector3 pos = PathMoveWalker.GetPos();
				mCarDir = PathMoveWalker.GetDir();
				SetDestDir(mCarDir);
				SetPos(pos);
				SetPlayer(pos);
				int num = 0;
				int num2 = 1;
				if (mPlayerGroom != null)
				{
					num = mPlayerGroom.Gender;
				}
				if (mPlayerBride != null)
				{
					num2 = mPlayerBride.Gender;
				}
				SPECIAL_MOVE sPECIAL_MOVE = ((PathMoveWalker != null) ? PathMoveWalker.GetSpecialMoveFlag() : SPECIAL_MOVE.SPECIAL_PM_NONE);
				PLAYER_ACTION paradeAction = UEGlobal.GetActionNames().GetParadeAction(sPECIAL_MOVE, true, num, num2);
				PLAYER_ACTION paradeAction2 = UEGlobal.GetActionNames().GetParadeAction(sPECIAL_MOVE, false, num2, num);
				if (mCarEntity != null && mCarEntity.IsLoaded())
				{
					NPC_ACTION playerToMountAtcion = UEGlobal.GetActionNames().GetPlayerToMountAtcion(paradeAction);
					string text = ((playerToMountAtcion == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToMountAtcion));
					if (!string.IsNullOrEmpty(text))
					{
						UEActionParam param = new UEActionParam(text);
						param.playTime = 0;
						param.restart = false;
						param.clipTime = 0f;
						param.playSpeed = 1f;
						param.showeffect = true;
						UEObjectUtil.EntityPlayQueueAction(mCarEntity, param);
					}
				}
				if (mBirdeMoveFlag != sPECIAL_MOVE && mPlayerBride != null && mPlayerBride.PlayerEntity != null && mPlayerBride.PlayerEntity.IsLoaded())
				{
					mPlayerBride.PlayAction(paradeAction2);
					mBirdeMoveFlag = sPECIAL_MOVE;
				}
				if (mGroomMoveFlag != sPECIAL_MOVE && mPlayerGroom != null && mPlayerGroom.PlayerEntity != null && mPlayerGroom.PlayerEntity.IsLoaded())
				{
					mPlayerGroom.PlayAction(paradeAction);
					mGroomMoveFlag = sPECIAL_MOVE;
				}
				return;
			}
			mIsEndDelay = true;
			mDelayCounter.Reset();
			mFadeCounter.Reset();
			int num3 = 0;
			int num4 = 1;
			if (mPlayerGroom != null)
			{
				num3 = mPlayerGroom.Gender;
			}
			if (mPlayerBride != null)
			{
				num4 = mPlayerBride.Gender;
			}
			SPECIAL_MOVE sPECIAL_MOVE2 = ((PathMoveWalker != null) ? PathMoveWalker.GetSpecialMoveFlag(true) : SPECIAL_MOVE.SPECIAL_PM_NONE);
			PLAYER_ACTION paradeAction3 = UEGlobal.GetActionNames().GetParadeAction(sPECIAL_MOVE2, true, num3, num4);
			PLAYER_ACTION paradeAction4 = UEGlobal.GetActionNames().GetParadeAction(sPECIAL_MOVE2, false, num4, num3);
			if (mCarEntity != null && mCarEntity.IsLoaded())
			{
				NPC_ACTION playerToMountAtcion2 = UEGlobal.GetActionNames().GetPlayerToMountAtcion(paradeAction3);
				string text2 = ((playerToMountAtcion2 == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToMountAtcion2));
				if (!string.IsNullOrEmpty(text2))
				{
					UEActionParam param2 = new UEActionParam(text2);
					param2.playTime = 0;
					param2.restart = false;
					param2.clipTime = 0f;
					param2.playSpeed = 1f;
					param2.showeffect = true;
					UEObjectUtil.EntityPlayQueueAction(mCarEntity, param2);
				}
			}
			if (mBirdeMoveFlag != sPECIAL_MOVE2 && mPlayerBride != null && mPlayerBride.PlayerEntity != null && mPlayerBride.PlayerEntity.IsLoaded())
			{
				mPlayerBride.PlayerEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
				mPlayerBride.PlayAction(paradeAction4);
				mBirdeMoveFlag = sPECIAL_MOVE2;
			}
			if (mGroomMoveFlag != sPECIAL_MOVE2 && mPlayerGroom != null && mPlayerGroom.PlayerEntity != null && mPlayerGroom.PlayerEntity.IsLoaded())
			{
				mPlayerGroom.PlayerEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
				mPlayerGroom.PlayAction(paradeAction3);
				mGroomMoveFlag = sPECIAL_MOVE2;
			}
		}
		else
		{
			if (!mDelayCounter.IncCounter(realTickTime))
			{
				return;
			}
			if (mCarEntity != null)
			{
				mCarEntity.Fade(mFadeOutTime, false, false, false);
			}
			if (OriCamDestDis > 0f)
			{
				UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
				if (uEGameCamCtrl != null)
				{
					uEGameCamCtrl.SetGameCamParam(OriCamDestDis, 0f, 0f);
				}
			}
			if (mFadeCounter.IncCounter(realTickTime))
			{
				mIsEndDelay = false;
				EndParade();
			}
		}
	}

	private void EndParade()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (mCarEntity != null)
		{
			mCarEntity.DettachEntityHanger("Rider");
			mCarEntity.Parent = base.ObjTransform;
			UEEngineRoot.Scene.DelEntity(mCarEntity);
			mCarEntity = null;
		}
		IsParade = false;
		if (marryConfig != null)
		{
			Vector3 pos = new Vector3(marryConfig.female_path_end_pos[0], marryConfig.female_path_end_pos[1], marryConfig.female_path_end_pos[2]);
			Vector3 pos2 = new Vector3(marryConfig.male_path_end_pos[0], marryConfig.male_path_end_pos[1], marryConfig.male_path_end_pos[2]);
			if (mPlayerGroom != null && mPlayerGroom.PlayerEntity != null)
			{
				mPlayerGroom.SetPos(pos2);
				mPlayerGroom.PlayerEntity.Parent = mPlayerGroom.ObjTransform;
			}
			if (mPlayerBride != null && mPlayerBride.PlayerEntity != null)
			{
				mPlayerBride.SetPos(pos);
				mPlayerBride.PlayerEntity.Parent = mPlayerBride.ObjTransform;
			}
			SetPlayerEndState(mPlayerBride, pos);
			SetPlayerEndState(mPlayerGroom, pos2);
		}
	}

	private void SetPlayerEndState(UEPlayer player, Vector3 pos)
	{
		if (player is UEElsePlayer)
		{
			UEElsePlayer uEElsePlayer = player as UEElsePlayer;
			UEElsePlayerStateWeddingParade curStateAs_WeddingParade = uEElsePlayer.FSM.GetCurStateAs_WeddingParade();
			if (curStateAs_WeddingParade != null)
			{
				curStateAs_WeddingParade.EndParade();
			}
		}
		if (player is UEHostPlayer)
		{
			UEHostPlayer uEHostPlayer = player as UEHostPlayer;
			UEHoststateWeddingParade curStateAs_WeddingParade2 = uEHostPlayer.FSM.GetCurStateAs_WeddingParade();
			if (curStateAs_WeddingParade2 != null)
			{
				curStateAs_WeddingParade2.EndParade();
			}
		}
	}

	public void OnLeaveWorld()
	{
		if (mCarEntity != null)
		{
			mCarEntity.DettachEntityHanger("Rider");
		}
		UEHostPlayer uEHostPlayer = null;
		if (mPlayerGroom is UEHostPlayer)
		{
			uEHostPlayer = mPlayerGroom as UEHostPlayer;
		}
		if (mPlayerBride is UEHostPlayer)
		{
			uEHostPlayer = mPlayerBride as UEHostPlayer;
		}
		if (uEHostPlayer != null && uEHostPlayer.PlayerEntity != null && uEHostPlayer.ObjTransform != null)
		{
			uEHostPlayer.PlayerEntity.Parent = uEHostPlayer.ObjTransform;
			uEHostPlayer.PlayerEntity.StopChannelAction(UEACTIONLAYER.MOVE_LAYER);
			uEHostPlayer.PlayAction(PLAYER_ACTION.ACT_STAND);
			if (uEHostPlayer.FSM != null)
			{
				uEHostPlayer.FSM.ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
			}
		}
	}

	public override void Release()
	{
		base.Release();
		if (mCarEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(mCarEntity);
			mCarEntity = null;
		}
		if (PathMoveWalker != null)
		{
			PathMoveWalker.Pause(true);
			PathMoveWalker = null;
		}
	}
}
