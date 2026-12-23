using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;
using UnityEngine.Profiling;

public class UEInfoProfiler : UEProfilerBase
{
	private const int msgCount = 10;

	public override void OnGUI()
	{
		int num = 0;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.fontSize = UEProfiler.GetFontSize();
		gUIStyle.alignment = TextAnchor.UpperLeft;
		gUIStyle.normal.textColor = Color.red;
		string text = "ScreenInfo:\n";
		string text2 = text;
		text = text2 + "height: " + Screen.height + "\n";
		text2 = text;
		text = text2 + "width: " + Screen.width + "\n";
		text2 = text;
		text = text2 + "dpi: " + Screen.dpi + "\n";
		text2 = text;
		text = text2 + "scale: " + UEMainFrame.Get().ScreenScale + "\n";
		text2 = text;
		text = text2 + "GetCurWorldInstanceID: " + UEGlobal.GetCurWorld().InstanceID + "\n";
		num = 6;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
		UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		Camera camera = UEEngineRoot.UECamera.Camera;
		if (camera != null && UEGlobal.GetCurWorld() != null && UEGlobal.GetGame() != null)
		{
			Vector3 position = camera.transform.position;
			float groundHeight = UEGlobal.GetCurWorld().GetGroundHeight(position);
			text = "CameraInfo:\n";
			text = text + "campos: (" + position.ToString("f4") + ")\n";
			text = text + "groundheight: " + groundHeight.ToString("f4") + "\n";
			text = text + "Server Time:" + UEGlobal.GetGame().GetServLocalTime().ToString() + "\n";
			num = 4;
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			text = "HostInfo:\n";
			text2 = text;
			text = text2 + "speed: " + hostPlayer.GetMoveSpeed() + "\n";
			text2 = text;
			text = text2 + "prepare fighting: " + hostPlayer.PrepareFighting + "\n";
			text2 = text;
			text = text2 + "fighting: " + hostPlayer.Fighting + "\n";
			text = text + "action:" + GetEntityActionInfo(hostPlayer.PlayerEntity) + "\n";
			num = 5;
			string entityActionInfo = GetEntityActionInfo(hostPlayer.MountEntity);
			if (!string.IsNullOrEmpty(entityActionInfo))
			{
				text = text + "mountaction:" + entityActionInfo + "\n";
				num++;
			}
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		UEObject hostPlayerTarget = UEGlobal.GetHostPlayerTarget();
		if (hostPlayerTarget != null)
		{
			text = "CurTarget:\n";
			text2 = text;
			text = string.Concat(text2, "pos: ", hostPlayerTarget.GetPos(), "\n");
			text2 = text;
			text = string.Concat(text2, "server pos: ", hostPlayerTarget.GetServerPos(), "\n");
			text2 = text;
			text = text2 + "offset: " + Vector3.Distance(hostPlayerTarget.GetPos(), hostPlayerTarget.GetServerPos()) + "\n";
			num = 6;
			UEElsePlayer uEElsePlayer = hostPlayerTarget as UEElsePlayer;
			if (uEElsePlayer != null)
			{
				text = text + "action:" + GetEntityActionInfo(uEElsePlayer.PlayerEntity) + "\n";
				string entityActionInfo2 = GetEntityActionInfo(uEElsePlayer.MountEntity);
				if (!string.IsNullOrEmpty(entityActionInfo2))
				{
					text = text + "mountaction:" + entityActionInfo2 + "\n";
					num++;
				}
				float speed = uEElsePlayer.MoveInfo.Speed;
				text = text + "speed:" + speed.ToString("f2");
			}
			UENPC uENPC = hostPlayerTarget as UENPC;
			if (uENPC != null)
			{
				text = text + "action:" + GetEntityActionInfo(uENPC.GetActiveEntity()) + "\n";
				UENPCStateMove curStateAs_Move = uENPC.FSM.GetCurStateAs_Move();
				text = text + "speed:" + ((curStateAs_Move == null) ? 0f : curStateAs_Move.Speed).ToString("f2");
			}
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		if (UEEngineRoot.ResMgr != null)
		{
			text = UEEngineRoot.ResMgr.GetDebugLoadLevelInfo();
			num = 1;
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		UEProfiler.mCurDispPosX += UEProfiler.GetDispColumWidth();
		UEProfiler.mCurDispPosY = UEProfiler.GetDispStartPosY();
		if (UEGlobal.GetHostPlayer() != null)
		{
			text = "HostPlayer Action:\n";
			text += GetActionInfo(UEGlobal.GetHostPlayer().PlayerEntity);
			text += GetAnimInfo(UEGlobal.GetHostPlayer().PlayerEntity);
			num = 10;
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		if (hostPlayerTarget != null)
		{
			UEActorEntity entity = null;
			UEElsePlayer uEElsePlayer2 = hostPlayerTarget as UEElsePlayer;
			if (uEElsePlayer2 != null)
			{
				entity = uEElsePlayer2.PlayerEntity;
			}
			else
			{
				UENPC uENPC2 = hostPlayerTarget as UENPC;
				if (uENPC2 != null)
				{
					entity = uENPC2.GetActiveEntity();
				}
			}
			text = "Target Action:\n";
			text += GetActionInfo(entity);
			text += GetAnimInfo(entity);
			num = 10;
			GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
			UEProfiler.mCurDispPosY += UEProfiler.GetDispLineHeight() * (num + 1);
		}
		gUIStyle.normal.textColor = Color.white;
		if (UEGlobal.GetHostPlayer() != null)
		{
			List<BuffInfo> lstBuffInfo = UEGlobal.GetHostPlayer().LstBuffInfo;
			if (lstBuffInfo != null)
			{
				string text3 = "buff:(show)";
				string text4 = "buff:(hide)";
				string text5 = "debuff:(show)";
				string text6 = "debuff:(hide)";
				string text7 = "controlbuff:(show)";
				string text8 = "controlbuff:(hide)";
				for (int i = 0; i < lstBuffInfo.Count; i++)
				{
					switch (lstBuffInfo[i].BuffType)
					{
					case BuffInfo.BUFF_TYPE.BUFF:
						if (lstBuffInfo[i].CanBuffDisplay())
						{
							text3 = text3 + lstBuffInfo[i].id + ",";
						}
						else
						{
							text4 = text4 + lstBuffInfo[i].id + ",";
						}
						break;
					case BuffInfo.BUFF_TYPE.DEBUFF:
						if (lstBuffInfo[i].CanBuffDisplay())
						{
							text5 = text5 + lstBuffInfo[i].id + ",";
						}
						else
						{
							text6 = text6 + lstBuffInfo[i].id + ",";
						}
						break;
					case BuffInfo.BUFF_TYPE.CONTROL:
						if (lstBuffInfo[i].CanBuffDisplay())
						{
							text7 = text7 + lstBuffInfo[i].id + ",";
						}
						else
						{
							text8 = text8 + lstBuffInfo[i].id + ",";
						}
						break;
					}
				}
				text = text3 + "   " + text4 + "\n" + text5 + "   " + text6 + "\n" + text7 + "   " + text8;
			}
		}
		num = 3;
		GUI.Label(new Rect(UEProfiler.mCurDispPosX, UEProfiler.mCurDispPosY, UEProfiler.GetDispColumWidth(), UEProfiler.GetDispLineHeight() * num), text, gUIStyle);
	}

	protected string GetScnDataMd5()
	{
		string text = "scndatamd5: \n";
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			text += curWorld.GetScnDataMd5();
		}
		return text;
	}

	protected string GetEntityActionInfo(UEActorEntity entity)
	{
		string text = string.Empty;
		if (entity == null || !entity.IsLoaded())
		{
			return text;
		}
		if (entity != null && entity.ActionMan != null)
		{
			UEEntityAction curActiveChannelAction = entity.ActionMan.GetCurActiveChannelAction();
			if (curActiveChannelAction != null)
			{
				string text2 = string.Empty;
				UEACTIONLAYER actionLayer = curActiveChannelAction.ActionLayer;
				if (UEActionDef.AnimationLayerType.ContainsKey(actionLayer.ToString()))
				{
					text2 = UEActionDef.AnimationLayerType[actionLayer.ToString()];
				}
				string actName = curActiveChannelAction.ActName;
				string text3 = text;
				text = text3 + text2 + "-" + actName + " loop=" + curActiveChannelAction.IsLoop;
			}
		}
		return text;
	}

	protected string GetSceneDataInfo()
	{
		if (UEEngineRoot.Scene == null)
		{
			return string.Empty;
		}
		string text = "scndata: \n";
		for (int i = 0; i < 8; i++)
		{
			int num = 0;
			Dictionary<uint, UEScnData> scnDataDict = UEEngineRoot.Scene.GetScnDataDict((ScnDataType)i);
			string text2 = text;
			object[] obj = new object[5] { text2, null, null, null, null };
			ScnDataType scnDataType = (ScnDataType)i;
			obj[1] = scnDataType.ToString();
			obj[2] = " count: ";
			obj[3] = scnDataDict.Keys.Count;
			obj[4] = "\n";
			text = string.Concat(obj);
			Dictionary<uint, UEScnData>.Enumerator enumerator = scnDataDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (num >= 3)
				{
					text += "\n";
					num = 0;
				}
				text2 = text;
				text = text2 + " data: " + enumerator.Current.Key + " dataset: " + enumerator.Current.Value.DatSet + ",";
				num++;
			}
			text += "\n";
		}
		return text;
	}

	protected string GetMemeryInfo()
	{
		string text = "memery: \n";
		string text2 = text;
		text = text2 + "useHeapSize:" + Profiler.usedHeapSizeLong / 1024 / 1024 + "M\n";
		text2 = text;
		text = text2 + "GetmonoHeapSize:" + Profiler.GetMonoHeapSizeLong() / 1024 / 1024 + "M\n";
		text2 = text;
		text = text2 + "GetmonoUsedSize:" + Profiler.GetMonoUsedSizeLong() / 1024 / 1024 + "M\n";
		text2 = text;
		return text2 + "GCTotalMemory:" + GC.GetTotalMemory(false) / 1024 / 1024 + "M\n";
	}

	protected string GetActionInfo(UEActorEntity entity)
	{
		string text = string.Empty;
		if (entity == null || !entity.IsLoaded())
		{
			return text;
		}
		if (entity != null && entity.ActionMan != null)
		{
			Dictionary<UEACTIONLAYER, UEActionChannel> actionChannelMap = entity.ActionMan.GetActionChannelMap();
			Dictionary<UEACTIONLAYER, UEActionChannel>.Enumerator enumerator = actionChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string text2 = string.Empty;
				if (UEActionDef.ActionLayerType.ContainsKey(enumerator.Current.Key.ToString()))
				{
					text2 = UEActionDef.ActionLayerType[enumerator.Current.Key.ToString()];
				}
				string text3 = text;
				text = text3 + "layer: " + text2 + " " + (int)enumerator.Current.Key;
				UEEntityAction activeAct = enumerator.Current.Value.ActiveAct;
				if (activeAct != null)
				{
					text = text + "-cur action: " + activeAct.ActName;
				}
				List<UEEntityAction> queuedActs = enumerator.Current.Value.QueuedActs;
				if (queuedActs != null && queuedActs.Count > 0)
				{
					for (int i = 0; i < queuedActs.Count; i++)
					{
						UEEntityAction uEEntityAction = queuedActs[i];
						text = text + " queue action: " + uEEntityAction.ActName;
					}
				}
				text += "\n";
			}
		}
		return text;
	}

	protected string GetAnimInfo(UEActorEntity entity)
	{
		string text = "AnimResInfo:\n";
		if (entity == null || !entity.IsLoaded())
		{
			return text;
		}
		UEEntityAnimationComponent component = entity.GetComponent<UEEntityAnimationComponent>();
		if (component != null)
		{
			Dictionary<string, UEAnimationMotion> animMotion = component.AnimMotion;
			Dictionary<string, UEAnimationMotion>.Enumerator enumerator = animMotion.GetEnumerator();
			while (enumerator.MoveNext())
			{
				text = text + "anim: " + enumerator.Current.Key;
				UEAnimationMotion value = enumerator.Current.Value;
				bool flag = value.GetAnimState() != null && value.GetAnimState().enabled;
				string text2 = text;
				text = string.Concat(text2, "-cur state: ", value.GetState(), " animstate: ", flag);
				text += "\n";
			}
		}
		return text;
	}
}
