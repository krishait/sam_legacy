using UEEngine;

public class UEWorldEvent
{
	private UEWorld mCurWorld;

	private static UEWorldEventRecord mEventRecord;

	public static UEWorldEventRecord EventRecord
	{
		get
		{
			if (mEventRecord == null)
			{
				mEventRecord = new UEWorldEventRecord();
			}
			return mEventRecord;
		}
	}

	public UEWorldEvent(UEWorld world)
	{
		mCurWorld = world;
		EventRecord.Init();
	}

	public bool CheckRegionEventReq(UEScnDataRegion region)
	{
		if (region == null || region.EventRequire == null)
		{
			return false;
		}
		if (region.EventRequire.PlayerLevel > 0)
		{
			int num = ((UEGlobal.GetHostPlayer() != null) ? UEGlobal.GetHostPlayer().Level : 0);
			if (num < region.EventRequire.PlayerLevel)
			{
				return false;
			}
		}
		if (region.EventRequire.BuffIDReq != 0 && region.EventRequire.BuffLvlReq > 0)
		{
			BuffInfo buffInfo = ((UEGlobal.GetHostPlayer() == null) ? null : UEGlobal.GetHostPlayer().GetBuffInfo(region.EventRequire.BuffIDReq));
			if (buffInfo == null || buffInfo.level < region.EventRequire.BuffLvlReq)
			{
				return false;
			}
		}
		if (region.EventRequire.TaskIDReq != 0)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			switch (region.EventRequire.TaskStatusReq)
			{
			case TASK_STATUS.STATUS_FINISHED:
				if (!hostTaskMan.IsTaskComplete(region.EventRequire.TaskIDReq))
				{
					return false;
				}
				break;
			case TASK_STATUS.STATUS_UNDERWAY:
				if (hostTaskMan.GetActiveTaskByID(region.EventRequire.TaskIDReq) == null)
				{
					return false;
				}
				break;
			case TASK_STATUS.STATUS_OTHER:
				if (hostTaskMan.IsTaskComplete(region.EventRequire.TaskIDReq) || hostTaskMan.GetActiveTaskByID(region.EventRequire.TaskIDReq) != null)
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public bool ExcuteRegionEvent(UEScnRegionEvent evt, uint regionID)
	{
		if (evt == null)
		{
			return false;
		}
		if (evt.EventTriggerType != REGION_EVENT_TRIGGER_TYPE.NO_LIMIT)
		{
			if (EventRecord.GetEventRecord(evt.EventID) != REGION_EVENT_TRIGGER_TYPE.NO_LIMIT)
			{
				return false;
			}
			EventRecord.SetEventRecord(evt.EventID, evt.EventTriggerType);
		}
		if (evt.EventType == REGION_EVENT_TYPE.EVENT_CHANGE_ENVIRONMENT)
		{
			UESREChangeEnvironment uESREChangeEnvironment = evt as UESREChangeEnvironment;
			UESky sky = UEEngineRoot.Scene.Sky;
			if (sky != null && uESREChangeEnvironment != null)
			{
				if (uESREChangeEnvironment.ChangeToDefault)
				{
					sky.ResumeEnvironment(uESREChangeEnvironment.TransSecond, regionID);
				}
				else
				{
					sky.ChangeEnvironment(uESREChangeEnvironment.SkyCapTex, uESREChangeEnvironment.SkyFrontTex, uESREChangeEnvironment.SkyBackTex, uESREChangeEnvironment.FogColor, uESREChangeEnvironment.FogStartDistance, uESREChangeEnvironment.FogEndDistance, uESREChangeEnvironment.TransSecond, regionID);
				}
				if (UEGlobal.GetCamera() != null && UEGlobal.GetCamera().CameraMain != null)
				{
					sky.SetRaining(uESREChangeEnvironment.isRaining, UEGlobal.GetCamera().CameraMain.transform, uESREChangeEnvironment.isThundering);
					sky.SetSnowing(uESREChangeEnvironment.isSnowing, UEGlobal.GetCamera().CameraMain.transform, uESREChangeEnvironment.isBigSnow, regionID);
				}
				if (uESREChangeEnvironment.ChangeBloomParam)
				{
					UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();
					if (curImageEffect != null)
					{
						curImageEffect.bloomBlurIterations = uESREChangeEnvironment.BloomIteration;
						curImageEffect.bloomBlurSpread = uESREChangeEnvironment.BloomBlurSpread;
						curImageEffect.bloomIntensity = uESREChangeEnvironment.BloomIntensity;
						curImageEffect.bloomThreshhold = uESREChangeEnvironment.BloomThreshhold;
						curImageEffect.bloomThreshholdColor = uESREChangeEnvironment.BloomColor;
					}
				}
				else
				{
					UEInstance insanceConf = UEGlobal.GetInsanceConf();
					InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(UEGlobal.GetCurWorld().InstanceID);
					UEImageEffect curImageEffect2 = UEGlobal.GetCurImageEffect();
					if (curImageEffect2 != null && instanceInfo != null && instanceInfo.bloomParam != null)
					{
						curImageEffect2.bloomBlurIterations = instanceInfo.bloomParam.bloomBlurIterations;
						curImageEffect2.bloomIntensity = instanceInfo.bloomParam.bloomIntensity;
						curImageEffect2.bloomThreshhold = instanceInfo.bloomParam.bloomThreshhold;
						curImageEffect2.bloomThreshholdColor = instanceInfo.bloomParam.bloomThreshholdColor;
						curImageEffect2.bloomBlurSpread = instanceInfo.bloomParam.bloomBlurSpread;
						curImageEffect2.SetBloom(true);
					}
				}
			}
		}
		else if (evt.EventType == REGION_EVENT_TYPE.EVENT_CAMERA_LOOKAT)
		{
			UESRECameraLookAt uESRECameraLookAt = evt as UESRECameraLookAt;
			if (uESRECameraLookAt != null)
			{
				mCurWorld.CameraLookAt(uESRECameraLookAt.ObjTidToLook, uESRECameraLookAt.PosToLook, uESRECameraLookAt.DynBuildToLook, uESRECameraLookAt.LookAtSecond);
			}
		}
		else if (evt.EventType == REGION_EVENT_TYPE.EVENT_CAMERA_ANIMATION)
		{
			UESRECameraAnimation uESRECameraAnimation = evt as UESRECameraAnimation;
			if (uESRECameraAnimation != null && uESRECameraAnimation.LstAnimation.Count > 0)
			{
				UEGlobal.GetGameRun().CamCtrlMan.PlayCamAnimation(uESRECameraAnimation.LstAnimation, GetObjectByID(uESRECameraAnimation.RelateObjID), true, true, uESRECameraAnimation.HideElsePlayer);
			}
		}
		else if (evt.EventType == REGION_EVENT_TYPE.EVENT_DYNBUILDING_ELEMENT)
		{
			UESREDynamicBuildingEvent uESREDynamicBuildingEvent = evt as UESREDynamicBuildingEvent;
			if (uESREDynamicBuildingEvent != null && !string.IsNullOrEmpty(uESREDynamicBuildingEvent.DynBuildingName))
			{
				if (uESREDynamicBuildingEvent.DynEventType == DYNAMIC_BUILDING_EVENT_TYPE.DYN_DISSOLVE)
				{
					DissolveParam dissolveParam = new DissolveParam(null);
					dissolveParam.DissolveColor = uESREDynamicBuildingEvent.DissolveColor;
					dissolveParam.DissolveTexture = uESREDynamicBuildingEvent.DissolveTexPathName;
					dissolveParam.DissolveType = uESREDynamicBuildingEvent.DissolveType;
					dissolveParam.AntiSolvent = false;
					dissolveParam.Hide = true;
					dissolveParam.TotalTime = uESREDynamicBuildingEvent.DissolveTime;
					dissolveParam.isBuilding = true;
					mCurWorld.DissolveDynBuilding(uESREDynamicBuildingEvent.DynBuildingName, dissolveParam);
				}
				else if (uESREDynamicBuildingEvent.DynEventType == DYNAMIC_BUILDING_EVENT_TYPE.DYN_ANTISOLVENT)
				{
					DissolveParam dissolveParam2 = new DissolveParam(null);
					dissolveParam2.DissolveColor = uESREDynamicBuildingEvent.DissolveColor;
					dissolveParam2.DissolveTexture = uESREDynamicBuildingEvent.DissolveTexPathName;
					dissolveParam2.DissolveType = uESREDynamicBuildingEvent.DissolveType;
					dissolveParam2.AntiSolvent = true;
					dissolveParam2.TotalTime = uESREDynamicBuildingEvent.DissolveTime;
					dissolveParam2.isBuilding = true;
					mCurWorld.DissolveDynBuilding(uESREDynamicBuildingEvent.DynBuildingName, dissolveParam2);
				}
				else if (uESREDynamicBuildingEvent.DynEventType == DYNAMIC_BUILDING_EVENT_TYPE.DYN_FADEIN)
				{
					FadeParam fadeParam = new FadeParam(null);
					fadeParam.IsFadeIn = true;
					fadeParam.TotalTime = uESREDynamicBuildingEvent.FadeTime;
					mCurWorld.FadeDynBuilding(uESREDynamicBuildingEvent.DynBuildingName, fadeParam);
				}
				else if (uESREDynamicBuildingEvent.DynEventType == DYNAMIC_BUILDING_EVENT_TYPE.DYN_FADEOUT)
				{
					FadeParam fadeParam2 = new FadeParam(null);
					fadeParam2.IsFadeIn = false;
					fadeParam2.TotalTime = uESREDynamicBuildingEvent.FadeTime;
					fadeParam2.Hide = true;
					mCurWorld.FadeDynBuilding(uESREDynamicBuildingEvent.DynBuildingName, fadeParam2);
				}
				else if (uESREDynamicBuildingEvent.DynEventType == DYNAMIC_BUILDING_EVENT_TYPE.DYN_PLAYANIMATION)
				{
					mCurWorld.PlayDynamicBuildAnim(uESREDynamicBuildingEvent.DynBuildingName, uESREDynamicBuildingEvent.AnimationName);
				}
			}
		}
		else if (evt.EventType == REGION_EVENT_TYPE.EVENT_PLAY_BACKMUSIC)
		{
			UESREPlayBackMusic uESREPlayBackMusic = evt as UESREPlayBackMusic;
			string path = uESREPlayBackMusic.BackMusicName;
			if (uESREPlayBackMusic.ChangeToDefault)
			{
				UEInstance insanceConf2 = UEGlobal.GetInsanceConf();
				InstanceInfo instanceInfo2 = insanceConf2.GetInstanceInfo(mCurWorld.InstanceID);
				if (instanceInfo2 != null)
				{
					path = instanceInfo2.BackMusic;
				}
			}
			mCurWorld.PlayBackMusic(path, uESREPlayBackMusic.TransSecond);
			UEGlobal.GetGame().MusicMan.Clear();
		}
		else if (evt.EventType == REGION_EVENT_TYPE.EVENT_TELEPORT)
		{
			UESRETeleport uESRETeleport = evt as UESRETeleport;
			switch (uESRETeleport.TeleportType)
			{
			case TELEPORTTYPE.TELEPORTTYPE_HOME:
			{
				UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
				if (homelandMan == null)
				{
					break;
				}
				UEGSS2CSyncHouseInfo.house_info house_info = new UEGSS2CSyncHouseInfo.house_info();
				if (uESRETeleport.HomeIndex >= 0)
				{
					house_info = homelandMan.GetHouseInfo(uESRETeleport.HomeIndex);
					if (house_info != null && house_info.owner_id != 0 && house_info.statu == 2)
					{
						DlgHomeObjectMsg dlgHomeObjectMsg = UEGlobal.GetUIMan().OpenDialog<DlgHomeObjectMsg>();
						if (dlgHomeObjectMsg != null && house_info.owner_name != null)
						{
							string msg = string.Format(arg0: (house_info.owner_id != UEGlobal.GetHostPlayerID()) ? house_info.owner_name : UEGlobal.GetString("HOMELAND_OUTSIDE_SELF_NAME"), format: UEGlobal.GetString("HOMELAND_OUTSIDE_TELEPORTTYPE"));
							dlgHomeObjectMsg.Init(msg, homelandMan.GoInHouse, false, regionID, house_info);
						}
					}
				}
				else
				{
					DlgHomeObjectMsgShare dlgHomeObjectMsgShare = UEGlobal.GetUIMan().OpenDialog<DlgHomeObjectMsgShare>();
					if (dlgHomeObjectMsgShare != null)
					{
						dlgHomeObjectMsgShare.SetTriggerReginId(regionID);
					}
				}
				break;
			}
			}
		}
		return true;
	}

	private UEObject GetObjectByID(int id)
	{
		switch (id)
		{
		case -1:
			return UEGlobal.GetHostPlayer();
		case 0:
			return null;
		default:
			return mCurWorld.GetUEObjByTid((uint)id);
		}
	}
}
