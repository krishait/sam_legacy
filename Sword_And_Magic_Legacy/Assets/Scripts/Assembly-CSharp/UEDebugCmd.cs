using System;
using System.Collections.Generic;
using System.Text;
using GNET;
using UEEngine;
using UEPlatform;
using UEPlayerDef;
using UnityEngine;

public class UEDebugCmd
{
	public delegate bool ConsoleCmdHandler(string[] args);

	public static UEDebugCmd instance = new UEDebugCmd();

	private Dictionary<string, ConsoleCommand> _dictCmdInfo = new Dictionary<string, ConsoleCommand>();

	public UEDebugCmd()
	{
		_dictCmdInfo.Clear();
		AddConsoleCmdInfo(new ConsoleCommand("gs", "Common C2S Command", handler_gs));
		AddConsoleCmdInfo(new ConsoleCommand("del", "Common C2D Command", handler_del));
		AddConsoleCmdInfo(new ConsoleCommand("cmd", "Raw string command", handler_cmd));
		AddConsoleCmdInfo(new ConsoleCommand("speed", "Set host debug speed", handler_speed));
		AddConsoleCmdInfo(new ConsoleCommand("fps", "Switch show fps info", handler_fps));
		AddConsoleCmdInfo(new ConsoleCommand("stat", "Switch show statstic info", handler_stat));
		AddConsoleCmdInfo(new ConsoleCommand("info", "Switch show some debug info", handler_info));
		AddConsoleCmdInfo(new ConsoleCommand("scninfo", "Switch show some debug info", handler_scninfo));
		AddConsoleCmdInfo(new ConsoleCommand("clientlog", "Switch show some client log info", handler_clientlog));
		AddConsoleCmdInfo(new ConsoleCommand("gesture", "show aabb box", handler_gesture));
		AddConsoleCmdInfo(new ConsoleCommand("asset", "asset info", handler_Asset));
		AddConsoleCmdInfo(new ConsoleCommand("aabb", "show aabb box", handler_AABBBox));
		AddConsoleCmdInfo(new ConsoleCommand("id", "show aabb box", handler_id));
		AddConsoleCmdInfo(new ConsoleCommand("hp", "show max hp", handler_hp));
		AddConsoleCmdInfo(new ConsoleCommand("pos", "show aabb box", handler_pos));
		AddConsoleCmdInfo(new ConsoleCommand("state", "show aabb box", handler_state));
		AddConsoleCmdInfo(new ConsoleCommand("entitystate", "show entity state", handler_entitystat));
		AddConsoleCmdInfo(new ConsoleCommand("collide", "show collide info", handler_collide));
		AddConsoleCmdInfo(new ConsoleCommand("trans", "transmit to dest map and pos", handler_trans));
		AddConsoleCmdInfo(new ConsoleCommand("npc", "genarate npc", handler_npc));
		AddConsoleCmdInfo(new ConsoleCommand("matter", "genarate matter", handler_matter));
		AddConsoleCmdInfo(new ConsoleCommand("item", "genarate item", handler_item));
		AddConsoleCmdInfo(new ConsoleCommand("money", "set money", handler_money));
		AddConsoleCmdInfo(new ConsoleCommand("cash", "set cash", handler_cash));
		AddConsoleCmdInfo(new ConsoleCommand("bindcash", "set bind cash", handler_bindcash));
		AddConsoleCmdInfo(new ConsoleCommand("repu", "set reputation value", handler_repu));
		AddConsoleCmdInfo(new ConsoleCommand("collider", "set collide line", handler_terraincollider));
		AddConsoleCmdInfo(new ConsoleCommand("convex", "set convex debug", handler_convexcollider));
		AddConsoleCmdInfo(new ConsoleCommand("movelog", "show move log", handler_movelog));
		AddConsoleCmdInfo(new ConsoleCommand("debuglog", "show debug log", handler_debuglog));
		AddConsoleCmdInfo(new ConsoleCommand("nav", "nav test", handler_navTest));
		AddConsoleCmdInfo(new ConsoleCommand("buff", "add/del buff", handler_buff));
		AddConsoleCmdInfo(new ConsoleCommand("task", "task debug notify", handler_taskNotify));
		AddConsoleCmdInfo(new ConsoleCommand("pathmove", "pathmove debug", handler_pathmove));
		AddConsoleCmdInfo(new ConsoleCommand("testbuff", "testbuff debug", handler_testbuff));
		AddConsoleCmdInfo(new ConsoleCommand("dynobj", "dynobj debug", handler_testdynobj));
		AddConsoleCmdInfo(new ConsoleCommand("tmesh", "terrain mesh debug", handler_terrmesh));
		AddConsoleCmdInfo(new ConsoleCommand("shadow", "change shadow lv", handler_shadow));
		AddConsoleCmdInfo(new ConsoleCommand("cameffect", "image effect on/off", handler_image));
		AddConsoleCmdInfo(new ConsoleCommand("cam2d", "cam2d on/off", handler_cam2D));
		AddConsoleCmdInfo(new ConsoleCommand("testmat", "test material", handler_testMat));
		AddConsoleCmdInfo(new ConsoleCommand("dlg", "dlgName", handler_dlg));
		AddConsoleCmdInfo(new ConsoleCommand("log", "log", handler_log));
		AddConsoleCmdInfo(new ConsoleCommand("helphint", "test", handler_helphint));
		AddConsoleCmdInfo(new ConsoleCommand("following", "tid", handler_following));
		AddConsoleCmdInfo(new ConsoleCommand("vitalbuy", "useitem", handler_vitalbuy));
		AddConsoleCmdInfo(new ConsoleCommand("10p", "test 10p", handler_test10p));
		AddConsoleCmdInfo(new ConsoleCommand("savelog", "test save log", handler_savelog));
		AddConsoleCmdInfo(new ConsoleCommand("music", "test music", handler_music));
		AddConsoleCmdInfo(new ConsoleCommand("savebundlemap", "save bundlemap", handler_savebundlemap));
		AddConsoleCmdInfo(new ConsoleCommand("saveasset", "save asset", handler_saveasset));
		AddConsoleCmdInfo(new ConsoleCommand("freecam", "free camera mode", handler_freecam));
		AddConsoleCmdInfo(new ConsoleCommand("robot", "open/close robot", handler_robot));
		AddConsoleCmdInfo(new ConsoleCommand("local", "local chat message on/off", handler_local));
		AddConsoleCmdInfo(new ConsoleCommand("hmap", "get hmap height", handler_HMap));
		AddConsoleCmdInfo(new ConsoleCommand("delaytime", "set delaytime to create", handler_DelayTime));
		AddConsoleCmdInfo(new ConsoleCommand("notify", "set notify time", handler_Notify));
		AddConsoleCmdInfo(new ConsoleCommand("float", "set float speed", handler_Float));
		AddConsoleCmdInfo(new ConsoleCommand("versioncheck", "check update", handler_CheckVersion));
		AddConsoleCmdInfo(new ConsoleCommand("playanim", "play anim of hostplayer", handler_PlayAnim));
		AddConsoleCmdInfo(new ConsoleCommand("bufflist", "show host buff list", handler_BuffList));
		AddConsoleCmdInfo(new ConsoleCommand("tracert", "tracert ip info", handler_Tracert));
		AddConsoleCmdInfo(new ConsoleCommand("stacktrace", "print stack trace", handler_Stack));
		AddConsoleCmdInfo(new ConsoleCommand("saveeffect", "save effect", handler_SaveEffect));
		AddConsoleCmdInfo(new ConsoleCommand("showskin", "show test skin", handler_ShowTestSkin));
		AddConsoleCmdInfo(new ConsoleCommand("clearprefs", "clear playerprefs", handler_ClearPrefs));
		AddConsoleCmdInfo(new ConsoleCommand("wing", "wing on/off", handler_wing));
		AddConsoleCmdInfo(new ConsoleCommand("capturescreen", "captruescreen", handler_capturescreen));
		AddConsoleCmdInfo(new ConsoleCommand("checkupdate", "checkupdate", handler_CheckUpdate));
		AddConsoleCmdInfo(new ConsoleCommand("terrainrect", "terrainrect", handler_TerrainRect));
		AddConsoleCmdInfo(new ConsoleCommand("ChaosWar", "int", handler_ChaosWarSavArena));
		AddConsoleCmdInfo(new ConsoleCommand("post", "post", handler_GetStrFromClipboard));
		AddConsoleCmdInfo(new ConsoleCommand("MountJoin", "multiMount Join", handler_MultiMount));
		AddConsoleCmdInfo(new ConsoleCommand("changeshape", "local change shape", handler_ChangeShape));
		AddConsoleCmdInfo(new ConsoleCommand("register", "register dungeon", handler_DungeonRegister));
		AddConsoleCmdInfo(new ConsoleCommand("unregister", "unregister dungeon", handler_DungeonUnregister));
		AddConsoleCmdInfo(new ConsoleCommand("savechat", "test chat msg", handler_SaveChatMsg));
		AddConsoleCmdInfo(new ConsoleCommand("returninfo", "show return info", handler_ReturnInfo));
		AddConsoleCmdInfo(new ConsoleCommand("sendflower", "send flower", handler_SendFlower));
		AddConsoleCmdInfo(new ConsoleCommand("changeText", "Change Text", handler_ChangeText));
		AddConsoleCmdInfo(new ConsoleCommand("clientInfo", "Show/Hide Client info", handler_Client_Info));
	}

	private bool handler_Client_Info(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showClientInfo = !UEGlobal.GetConfig().DebugSet.showClientInfo;
		return true;
	}

	private bool handler_ChangeText(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.changeText = !UEGlobal.GetConfig().DebugSet.changeText;
		return true;
	}

	private bool handler_SendFlower(string[] args)
	{
		if (args.Length > 0)
		{
			long result = 0L;
			if (long.TryParse(args[0], out result))
			{
				DlgFlowerGive dlgFlowerGive = UEGlobal.GetUIMan().OpenDialog<DlgFlowerGive>();
				if (dlgFlowerGive != null)
				{
					dlgFlowerGive.SetTarget(result, result.ToString());
					return true;
				}
			}
		}
		return false;
	}

	private bool handler_ReturnInfo(string[] args)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		string text = string.Empty;
		if (hostPlayer != null)
		{
			text = text + "return role:" + hostPlayer.is_return_role + "\n";
			text = text + "return time:" + UETimeUtil.MakeTime(hostPlayer.last_return_time).ToString() + "\n";
		}
		if (serverListMan != null)
		{
			text = text + "return server:" + serverListMan.IsReturnServer;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, text, string.Empty);
		return true;
	}

	private bool handler_SaveChatMsg(string[] args)
	{
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().CreateChatMsgFile(args[0]);
		}
		UELogMan.CreateOutLog();
		return true;
	}

	private bool handler_ClearPrefs(string[] args)
	{
		PlayerPrefs.DeleteAll();
		return true;
	}

	private bool handler_local(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showLocalChat = !UEGlobal.GetConfig().DebugSet.showLocalChat;
		return true;
	}

	private void AddConsoleCmdInfo(ConsoleCommand consoleCmd)
	{
		if (consoleCmd.cmdName != null && consoleCmd.cmdName.Length > 0)
		{
			_dictCmdInfo.Add(consoleCmd.cmdName, consoleCmd);
		}
	}

	public ConsoleCommand GetConsoleCmdInfo(string cmdName)
	{
		ConsoleCommand value = null;
		_dictCmdInfo.TryGetValue(cmdName, out value);
		return value;
	}

	private bool handler_helphint(string[] args)
	{
		if (UEGlobal.GetHelpMan() != null)
		{
			UEGlobal.GetHelpMan().TrigHelpHint(int.Parse(args[0]));
		}
		return true;
	}

	private bool handler_gs(string[] args)
	{
		if (args.Length <= 0)
		{
			return false;
		}
		int result;
		if (int.TryParse(args[0], out result))
		{
			int[] array = new int[args.Length - 1];
			for (int i = 1; i < args.Length; i++)
			{
				array[i - 1] = int.Parse(args[i]);
			}
			UEC2SCmd.CmdDebugGSCmd(result, array);
		}
		else
		{
			UELogMan.LogError("parse error, args[0] is not a cmd : " + result);
		}
		return true;
	}

	private bool handler_cmd(string[] args)
	{
		if (args.Length != 2)
		{
			return false;
		}
		int result;
		if (int.TryParse(args[0], out result))
		{
			UEC2SCmd.CmdDebugRawCmd(result, args[1]);
		}
		else
		{
			UELogMan.LogError("parse error, args[0] is not a cmd : " + result);
		}
		return true;
	}

	private bool handler_del(string[] args)
	{
		if (args.Length <= 0)
		{
			return false;
		}
		int type = int.Parse(args[0]);
		int[] array = new int[args.Length - 1];
		string text = string.Empty;
		for (int i = 1; i < args.Length; i++)
		{
			text += args[i];
			if (i < args.Length)
			{
				text += string.Empty;
			}
		}
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		byte[] bytes = aSCIIEncoding.GetBytes(text);
		UEC2SCmd.CmdDebugDelCmd(type, bytes);
		return true;
	}

	private bool handler_speed(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(2013, array);
		return true;
	}

	private bool handler_fps(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.FPS);
		}
		return true;
	}

	private bool handler_stat(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.STAT);
		}
		return true;
	}

	private bool handler_entitystat(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.ENTITY_STAT);
		}
		return true;
	}

	private bool handler_info(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.INFO);
		}
		return true;
	}

	private bool handler_scninfo(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.SCNINFO);
		}
		return true;
	}

	private bool handler_clientlog(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.LOG);
		}
		return true;
	}

	private bool handler_gesture(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.GESTURE);
		}
		return true;
	}

	private bool handler_Asset(string[] args)
	{
		if (UEProfiler.Get() != null)
		{
			int[] array = new int[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				array[i] = int.Parse(args[i]);
			}
			UEAssetProfiler.ShowAssetInfo = ((array[0] != 0) ? true : false);
			UEEngineRoot.ResMgr.IsDebug = !UEEngineRoot.ResMgr.IsDebug;
			UEProfiler.Get().SwitchShowProfiler(ProfilerType.ASSET);
		}
		return true;
	}

	private bool handler_AABBBox(string[] args)
	{
		UEEntityDebugParam.msDebugAABBBox = !UEEntityDebugParam.msDebugAABBBox;
		return true;
	}

	private bool handler_id(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showID = !UEGlobal.GetConfig().DebugSet.showID;
		DlgMainTask dialog = UEGlobal.GetUIMan().GetDialog<DlgMainTask>();
		if (dialog != null)
		{
			dialog.RefreshTaskData();
		}
		return true;
	}

	private bool handler_hp(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showHP = !UEGlobal.GetConfig().DebugSet.showHP;
		return true;
	}

	private bool handler_pos(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showPos = !UEGlobal.GetConfig().DebugSet.showPos;
		return true;
	}

	private bool handler_state(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showState = !UEGlobal.GetConfig().DebugSet.showState;
		return true;
	}

	private bool handler_collide(string[] args)
	{
		UEGlobal.GetConfig().DebugSet.showCollide = !UEGlobal.GetConfig().DebugSet.showCollide;
		return true;
	}

	private bool handler_trans(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(2008, array);
		return true;
	}

	private bool handler_npc(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(10802, array);
		return true;
	}

	private bool handler_matter(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		UEC2SCmd.CmdDebugGSCmd(10804, new int[1] { int.Parse(args[0]) });
		return true;
	}

	private bool handler_item(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(10807, array);
		return true;
	}

	private bool handler_money(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		UEC2SCmd.CmdDebugGSCmd(1987, new int[1] { int.Parse(args[0]) });
		return true;
	}

	private bool handler_cash(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		UEC2SCmd.CmdDebugGSCmd(1985, new int[1] { int.Parse(args[0]) });
		return true;
	}

	private bool handler_bindcash(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		UEC2SCmd.CmdDebugGSCmd(10829, new int[1] { int.Parse(args[0]) });
		return true;
	}

	private bool handler_repu(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(2017, array);
		return true;
	}

	private bool handler_terraincollider(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		float[] array = new float[1] { float.Parse(args[0]) };
		if (UEGlobal.GetCurWorld() != null)
		{
			UEGlobal.GetCurWorld().DebugTerrainColliderLine(array[0]);
		}
		return true;
	}

	private bool handler_convexcollider(string[] args)
	{
		if (UEGlobal.GetCurWorld() != null)
		{
			UEGlobal.GetCurWorld().DebugConvexCollision();
		}
		return true;
	}

	private bool handler_movelog(string[] args)
	{
		UECollision.MoveLog = !UECollision.MoveLog;
		return true;
	}

	private bool handler_debuglog(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int logType = int.Parse(args[0]);
		Platform.LogType = (LOG_TYPE)logType;
		return true;
	}

	private bool handler_navTest(string[] args)
	{
		UEAutoMoveAgent autoMoveAgent = UEGlobal.GetAutoMoveAgent();
		if (autoMoveAgent != null)
		{
			autoMoveAgent.ShowDebugPath();
		}
		return true;
	}

	private bool handler_buff(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(10823, array);
		return true;
	}

	private bool handler_taskNotify(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		byte b = byte.Parse(args[0]);
		uint num = 0u;
		if (args.Length > 1)
		{
			num = uint.Parse(args[1]);
		}
		switch ((UETaskDef.ClientNotification)b)
		{
		case UETaskDef.ClientNotification.TASK_CLT_NOTIFY_DEBUG_ONLY:
		{
			UEHostTask hostTaskMan3 = UEGlobal.GetHostTaskMan();
			if (hostTaskMan3 != null)
			{
				hostTaskMan3.RemoveFinishedTask(num);
			}
			break;
		}
		case UETaskDef.ClientNotification.TASK_CLT_NOTIFY_DEBUG_REMOVE_ALL_FINISH_TASK:
		{
			UEHostTask hostTaskMan2 = UEGlobal.GetHostTaskMan();
			if (hostTaskMan2 != null)
			{
				hostTaskMan2.RemoveAllFinishedTask();
			}
			break;
		}
		case UETaskDef.ClientNotification.TASK_CLT_NOTIFY_DEBUG_GET_ACTIVE_TASK:
		{
			if (args.Length != 2)
			{
				break;
			}
			uint num2 = uint.Parse(args[1]);
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.EFinishState taskCompleteState = hostTaskMan.GetTaskCompleteState(num2);
				string text = "任务 id = " + num2;
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(num2);
				if (activeTaskByID != null)
				{
					text = text + ", 在身上, 当前积分 = " + activeTaskByID.GetCurrentScore();
				}
				else
				{
					string text2 = text;
					text = text2 + ", 不在身上 完成次数 = " + hostTaskMan.GetTaskCompleteCount(num2) + " 是否可接取任务 = " + hostTaskMan.CheckCanReceiveTaskMannually(num2, true, false);
				}
				UELogMan.LogError(text);
			}
			break;
		}
		}
		UEC2SCmd.UEGSC2STaskNotify(b, num);
		return true;
	}

	private bool handler_pathmove(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		UEC2SCmd.CmdDebugGSCmd(10817, array);
		return true;
	}

	private bool handler_testbuff(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
			List<int> list = new List<int>();
			list.Add(array[i]);
			list.Add(1);
			UEC2SCmd.CmdDebugGSCmd(10823, list.ToArray());
		}
		return true;
	}

	private bool handler_testdynobj(string[] args)
	{
		int[] array = new int[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = int.Parse(args[i]);
		}
		return true;
	}

	private bool handler_terrmesh(string[] args)
	{
		float[] array = new float[args.Length];
		for (int i = 0; i < args.Length; i++)
		{
			array[i] = float.Parse(args[i]);
		}
		UEEngineRoot.Scene.Terrain.CreateFilterMesh(UEGlobal.GetHostPlayer().GetPos(), array[0]);
		return true;
	}

	private bool handler_shadow(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int shadowLv = int.Parse(args[0]);
		UEGlobal.SetShadowLv(shadowLv);
		return true;
	}

	private bool handler_image(string[] args)
	{
		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();
		if (curImageEffect != null)
		{
			curImageEffect.enabled = !curImageEffect.enabled;
		}
		return true;
	}

	private bool handler_cam2D(string[] args)
	{
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
		if (uEGameCamCtrl != null)
		{
			uEGameCamCtrl.Set2DMode(!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode);
		}
		return true;
	}

	private bool handler_dlg(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		string dlgName = args[0];
		DlgPanel dialog = UEGlobal.GetUIMan().GetDialog(dlgName);
		if (dialog == null)
		{
			UEGlobal.GetUIMan().OpenDialog(dlgName);
		}
		else if (!dialog.IsShow())
		{
			dialog.Show();
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog(dlgName);
		}
		return true;
	}

	private bool handler_testMat(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int num = int.Parse(args[0]);
		float num2 = float.Parse(args[1]);
		int num3 = int.Parse(args[2]);
		bool fadein = bool.Parse(args[3]);
		UEActorEntity uEActorEntity = UEGlobal.GetHostPlayer().PlayerEntity;
		if (num3 == 1)
		{
			UENPCMonster uENPCMonster = UEGlobal.GetObject(UEGlobal.GetHostPlayer().GetSelTarget()) as UENPCMonster;
			if (uENPCMonster != null)
			{
				uEActorEntity = uENPCMonster.GetActiveEntity();
			}
		}
		switch (num)
		{
		case 3:
			uEActorEntity.Fade((uint)(num2 * 1000f), fadein);
			break;
		case 11:
			uEActorEntity.NoMaterialFade((uint)(num2 * 1000f), fadein);
			break;
		case 14:
			uEActorEntity.Dissolve(DissolveType.Diffuse, Color.red, (uint)(num2 * 1000f));
			break;
		case 4:
			uEActorEntity.MonsterRankChange(true);
			break;
		case 12:
			uEActorEntity.Invincible(num2);
			break;
		case 13:
			uEActorEntity.Transparent();
			break;
		case 2:
			uEActorEntity.Highlight(num2);
			break;
		}
		return true;
	}

	private bool handler_log(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int logType = int.Parse(args[0]);
		Platform.LogType = (LOG_TYPE)logType;
		return true;
	}

	private bool handler_following(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		uint following = uint.Parse(args[0]);
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().SetFollowing(following);
		}
		return true;
	}

	private bool handler_vitalbuy(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		bool useitem = int.Parse(args[0]) != 0;
		UEC2SCmd.CmdBuyVital(useitem);
		return true;
	}

	private bool handler_test10p(string[] args)
	{
		string[] array = new string[3]
		{
			"npc",
			string.Empty,
			"2"
		};
		for (int i = 0; i < 4; i++)
		{
			switch (i)
			{
			case 0:
				array[1] = "828";
				break;
			case 1:
				array[1] = "829";
				break;
			case 2:
				array[1] = "830";
				break;
			case 3:
				array[1] = "831";
				break;
			case 4:
				array[1] = "832";
				break;
			}
			handler_npc(array);
		}
		return true;
	}

	private bool handler_savelog(string[] args)
	{
		UELogMan.CreateOutLog();
		return true;
	}

	private bool handler_music(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		if (int.Parse(args[0]) != 0)
		{
			UEGlobal.GetGame().MusicMan.PlayMusic(MUSIC_DEF.FIGHTING);
		}
		else
		{
			UEGlobal.GetGame().MusicMan.StopMusic(MUSIC_DEF.FIGHTING);
		}
		return true;
	}

	private bool handler_savebundlemap(string[] args)
	{
		UEEngineRoot.ResMgr.DLCMan.BundleMap.SaveDLCFile();
		return true;
	}

	private bool handler_saveasset(string[] args)
	{
		UEEngineRoot.ResMgr.DLCMan.SaveLoadedAssets();
		return true;
	}

	private bool handler_robot(string[] args)
	{
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null)
		{
			robot.SetRun(!robot.IsRunning());
		}
		return true;
	}

	private bool handler_freecam(string[] args)
	{
		if (args.Length < 1 || UEGlobal.GetCamCtrlMan() == null)
		{
			return false;
		}
		if (int.Parse(args[0]) != 0)
		{
			UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.FREE, true);
		}
		else
		{
			UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME, true);
		}
		return true;
	}

	private bool handler_HMap(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		float x = float.Parse(args[0]);
		float z = float.Parse(args[1]);
		Vector3 normal = Vector3.zero;
		Vector3 vector = new Vector3(x, 0f, z);
		float posHeight = UEEngineRoot.Scene.Terrain.CollideHMap.GetPosHeight(new Vector3(x, 0f, z), out normal);
		UELogMan.LogMsg(string.Concat("get pos of ", vector, " hmap: ", posHeight));
		return true;
	}

	private bool handler_DelayTime(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		float dELTA_CREATE_TIME = float.Parse(args[0]);
		UEScnEntityMan.DELTA_CREATE_TIME = dELTA_CREATE_TIME;
		return true;
	}

	private bool handler_Notify(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		int seconds = int.Parse(args[0]);
		bool dayrepeat = int.Parse(args[1]) != 0;
		TimeSpan timeSpan = new TimeSpan(0, 0, seconds);
		UEPlatformUtil.Get().LocalNotify("快叫哥！", DateTime.UtcNow + timeSpan, dayrepeat);
		return true;
	}

	private bool handler_Float(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		float eXPANSION_MULTIPLE = float.Parse(args[0]);
		float num = float.Parse(args[1]);
		UEFloatMoveInfo.EXPANSION_MULTIPLE = eXPANSION_MULTIPLE;
		return true;
	}

	private bool handler_CheckVersion(string[] args)
	{
		UEGlobal.GetGame().VersionCheck.Start(null);
		return true;
	}

	private bool handler_PlayAnim(string[] args)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		hostPlayer.PlayAction(PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_F);
		return true;
	}

	private bool handler_BuffList(string[] args)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		string text = "host buff list: ";
		for (int i = 0; i < hostPlayer.LstBuffInfo.Count; i++)
		{
			text = text + hostPlayer.LstBuffInfo[i].id + ",";
		}
		UELogMan.LogError(text);
		return true;
	}

	private bool handler_Tracert(string[] args)
	{
		string hostName = GLinkClient.GetInstance().HostName;
		if (args.Length >= 1)
		{
			hostName = args[0];
		}
		UEEngineRoot.Root.CleaningUpMemory();
		return true;
	}

	private bool handler_Stack(string[] args)
	{
		return true;
	}

	private bool handler_SaveEffect(string[] args)
	{
		UETextFile uETextFile = new UETextFile();
		if (!uETextFile.OpenWrite("effect.txt", OPEN_MODE.OPEN_WRITE_CREATE))
		{
			return false;
		}
		UEEngineRoot.EffectMan.SaveItem(uETextFile);
		uETextFile.Close();
		return true;
	}

	private bool handler_ShowTestSkin(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		uint newSkin = uint.Parse(args[0]);
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().SetNewSkin(newSkin);
		}
		return true;
	}

	private bool handler_wing(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		int wingID = int.Parse(args[0]);
		int num = int.Parse(args[1]);
		UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (num == 1)
		{
			hostPlayer.SetWing((uint)wingID, hostPlayer.ChangedShapeConf);
		}
		else
		{
			hostPlayer.SetWing(0u, hostPlayer.ChangedShapeConf);
		}
		return true;
	}

	private bool handler_capturescreen(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		int num = int.Parse(args[0]);
		switch (num)
		{
		case 0:
			UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_FULL);
			break;
		case 1:
			UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_MAINCAMERA);
			break;
		case 2:
			UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_WATERMARK);
			break;
		}
		SDKMan.GetInstance().Share("xiaoshu", "xiaoshu shi sha x", UEWaterMark.GetScreenShotPathName((UEConfig.ScreenShotType)num));
		return true;
	}

	private bool handler_CheckUpdate(string[] args)
	{
		UEGlobal.GetGame().CheckUpdate();
		return true;
	}

	private bool handler_TerrainRect(string[] args)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (args.Length < 2)
		{
			if (curWorld.DebugRect != null)
			{
				curWorld.DebugRect.Destroy();
			}
			return false;
		}
		float xlen = float.Parse(args[0]);
		float zlen = float.Parse(args[1]);
		List<Vector3> rectPointLstOnTerrain = curWorld.GetRectPointLstOnTerrain(UEGlobal.GetHostPlayer().GetPos(), xlen, zlen);
		if (rectPointLstOnTerrain == null)
		{
			return false;
		}
		if (curWorld.DebugRect == null)
		{
			curWorld.DebugRect = new UEDebugRender();
			curWorld.DebugRect.CreateLineRender();
		}
		int num = 0;
		foreach (Vector3 item in rectPointLstOnTerrain)
		{
			curWorld.DebugRect.SetPoint(num++, item);
		}
		return true;
	}

	private bool handler_ChaosWarSavArena(string[] args)
	{
		int num = int.Parse(args[0]);
		if (UEGlobal.GetChaorsWarMan() != null)
		{
			if (num == -1)
			{
				UEGlobal.GetChaorsWarMan().CmdMapShowSaveArean = false;
				UEChaorsWarMan.DestorylineRender();
			}
			else
			{
				UEGlobal.GetChaorsWarMan().CmdMapShowSaveArean = true;
				UEGlobal.GetChaorsWarMan().SetSaveArean(num);
				UEGlobal.GetChaorsWarMan().WorldDrawSaveLine();
			}
			return true;
		}
		return false;
	}

	private bool handler_GetStrFromClipboard(string[] args)
	{
		UELogMan.LogError("text in clipboard: " + UEPlatformUtil.Get().GetTextFromSystemClipboard());
		return true;
	}

	private bool handler_MultiMount(string[] args)
	{
		long leader = long.Parse(args[0]);
		long member_id = long.Parse(args[1]);
		byte bind_pos = byte.Parse(args[2]);
		if (UEGlobal.GetHostMount() != null)
		{
			UEGlobal.GetHostMount().OnMsgMultiMountJoinRecieve(leader, member_id, bind_pos);
			return true;
		}
		return false;
	}

	private bool handler_ChangeShape(string[] args)
	{
		if (args.Length < 1)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().ChangeShape(uint.Parse(args[0]));
		}
		return true;
	}

	private bool handler_DungeonRegister(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		int result = 0;
		int.TryParse(args[0], out result);
		uint result2 = 0u;
		uint.TryParse(args[1], out result2);
		if (result2 != 0)
		{
			UEC2SDlv.TeamPlatformRegister(result2, (UETeamPlatformBaseMan.PlatformType)result);
		}
		return true;
	}

	private bool handler_DungeonUnregister(string[] args)
	{
		if (args.Length < 2)
		{
			return false;
		}
		int result = 0;
		int.TryParse(args[0], out result);
		uint result2 = 0u;
		uint.TryParse(args[1], out result2);
		if (result2 != 0)
		{
			UEC2SDlv.TeamPlatformCancel(result2, (UETeamPlatformBaseMan.PlatformType)result);
		}
		return true;
	}
}
