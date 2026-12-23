using System.Collections.Generic;
using GNET;
using GNET.Common;
using UEEngine;
using UEServantDef;
using UEWelfare;
using UnityEngine;

public class UEC2SCmd
{
	public class MoveItemInfo
	{
		// was byte: backpack can have up to 320 slots, so slots >= 256 wrapped around
		public ushort src_index;

		public ushort dst_index;

		public ushort amount;
	}

	public class SortIvtrInfo
	{
		public ushort src_index;

		public ushort dst_index;
	}

	public static UEC2SCmdCache GetCmdCache()
	{
		return UEC2SCmdCache.GetInstance();
	}

	public static void SendGSCmd(UEGSCmd gsCmd)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.SendGameData(gsCmd);
		}
	}

	public static void CmdDebugGSCmd(int type, int[] pLst)
	{
		if (pLst != null)
		{
			UEDebugCmdSend uEDebugCmdSend = UEGSCmd.CreateC2SCmd(10) as UEDebugCmdSend;
			uEDebugCmdSend.actualData.marshal((ushort)type);
			foreach (int x in pLst)
			{
				uEDebugCmdSend.actualData.marshal(x);
			}
			SendGSCmd(uEDebugCmdSend);
		}
	}

	public static void CmdDebugDelCmd(int type, byte[] encoded)
	{
		UEDebugCmdSend uEDebugCmdSend = UEGSCmd.CreateC2SCmd(11) as UEDebugCmdSend;
		uEDebugCmdSend.actualData.marshal((ushort)11);
		uEDebugCmdSend.actualData.marshal((short)type);
		uEDebugCmdSend.actualData.marshal(encoded);
		SendGSCmd(uEDebugCmdSend);
	}

	public static void CmdDebugRawCmd(int type, string rawcmd)
	{
		UEDebugCmdSend uEDebugCmdSend = UEGSCmd.CreateC2SCmd(10) as UEDebugCmdSend;
		uEDebugCmdSend.actualData.marshal((ushort)type);
		char[] array = rawcmd.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			uEDebugCmdSend.actualData.marshal(array[i]);
		}
		SendGSCmd(uEDebugCmdSend);
	}

	public static void CmdLogout(int type)
	{
		UEGSC2SLogout uEGSC2SLogout = UEGSCmd.CreateC2SCmd(0) as UEGSC2SLogout;
		uEGSC2SLogout.logoutType = (ushort)type;
		SendGSCmd(uEGSC2SLogout);
	}

	public static void CmdPlayerMove(Vector3 pos, Vector3 faceDir, uint time, float speed, ushort flags)
	{
		UEGSC2SPlayerMove uEGSC2SPlayerMove = UEGSCmd.CreateC2SCmd(1) as UEGSC2SPlayerMove;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			uEGSC2SPlayerMove.instanceID = curWorld.InstanceID;
		}
		uEGSC2SPlayerMove.pos = pos;
		uEGSC2SPlayerMove.speed = UEMathUtil.FloatToFix8(speed);
		uEGSC2SPlayerMove.flags = flags;
		uEGSC2SPlayerMove.use_time = (ushort)time;
		uEGSC2SPlayerMove.face_dir = UEMathUtil.CompressDirH(faceDir.x, faceDir.z);
		SendGSCmd(uEGSC2SPlayerMove);
	}

	public static bool CmdSelectTarget(long idTarget)
	{
		return GetCmdCache().CmdSelectTarget(idTarget);
	}

	public static void CmdUnselect()
	{
		UEGSC2SUnselect gsCmd = UEGSCmd.CreateC2SCmd(3) as UEGSC2SUnselect;
		SendGSCmd(gsCmd);
	}

	public static void CmdBackTown()
	{
		UEGSC2SBackTown gsCmd = UEGSCmd.CreateC2SCmd(4) as UEGSC2SBackTown;
		SendGSCmd(gsCmd);
	}

	public static void CmdTimeCheck()
	{
		UEGSC2STimeCheck gsCmd = UEGSCmd.CreateC2SCmd(12) as UEGSC2STimeCheck;
		SendGSCmd(gsCmd);
	}

	public static void CmdNPCSevHello(long idNPC)
	{
		UEGSC2SNPCSevHello uEGSC2SNPCSevHello = UEGSCmd.CreateC2SCmd(5) as UEGSC2SNPCSevHello;
		uEGSC2SNPCSevHello.idNPC = idNPC;
		SendGSCmd(uEGSC2SNPCSevHello);
	}

	public static void CmdNPCSevGetContent(ushort sev)
	{
		UEGSC2SNPCSevGetContent uEGSC2SNPCSevGetContent = UEGSCmd.CreateC2SCmd(6) as UEGSC2SNPCSevGetContent;
		uEGSC2SNPCSevGetContent.idService = sev;
		SendGSCmd(uEGSC2SNPCSevGetContent);
	}

	public static void CmdNPCSerServe(UENPCSev content)
	{
		UEGSC2SNPCSevServ uEGSC2SNPCSevServ = UEGSCmd.CreateC2SCmd(7) as UEGSC2SNPCSevServ;
		uEGSC2SNPCSevServ.npcSev = content;
		SendGSCmd(uEGSC2SNPCSevServ);
	}

	public static void CmdGetAllData(bool pack, bool equip, bool task)
	{
		UEGSC2SGetAllData uEGSC2SGetAllData = UEGSCmd.CreateC2SCmd(8) as UEGSC2SGetAllData;
		uEGSC2SGetAllData.detail_pack = pack;
		uEGSC2SGetAllData.detail_equippack = equip;
		uEGSC2SGetAllData.detail_task = task;
		SendGSCmd(uEGSC2SGetAllData);
	}

	public static int CmdCaskSkill(bool bFromUser, int idSkill, long targetId, Vector3 pos, Vector3 pushDir, bool isIgnoreInnerCnt, int qteLevel)
	{
		return GetCmdCache().CmdCastSkill(bFromUser, (ushort)idSkill, targetId, pos, pushDir, isIgnoreInnerCnt, qteLevel);
	}

	public static void CmdStopCharge(ushort idSkill)
	{
		UEGSC2SStopCharge uEGSC2SStopCharge = UEGSCmd.CreateC2SCmd(13) as UEGSC2SStopCharge;
		uEGSC2SStopCharge.skill_id = idSkill;
		SendGSCmd(uEGSC2SStopCharge);
	}

	public static void CmdQueryObjectInfo(long[] lstID)
	{
		UEGSC2SQueryObjectInfo uEGSC2SQueryObjectInfo = UEGSCmd.CreateC2SCmd(14) as UEGSC2SQueryObjectInfo;
		uEGSC2SQueryObjectInfo.lstID = lstID;
		SendGSCmd(uEGSC2SQueryObjectInfo);
	}

	public static void CmdCureFriendPlayer(long idPlayer)
	{
		GetCmdCache().CmdCureFriendPlayer(idPlayer);
	}

	public static void CmdGetInventoryData(int package)
	{
		GetCmdCache().CmdGetInventoryData(package);
	}

	public static void CmdMoveItem(IVTR_TYPE packType, int src, int dest, int amount)
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			UEGlobal.GetHostPackSet().FreezeItem(packType, src, true);
			UEGlobal.GetHostPackSet().FreezeItem(packType, dest, true);
			UEGSC2SMoveItem uEGSC2SMoveItem = UEGSCmd.CreateC2SCmd(15) as UEGSC2SMoveItem;
			uEGSC2SMoveItem.where = (byte)packType;
			uEGSC2SMoveItem.src = (byte)src;
			uEGSC2SMoveItem.dest = (byte)dest;
			uEGSC2SMoveItem.amount = (ushort)amount;
			SendGSCmd(uEGSC2SMoveItem);
		}
	}

	public static void CmdMoveMultiItem(IVTR_TYPE packType, int count, List<MoveItemInfo> lstMoveInfo)
	{
		if (lstMoveInfo.Count != 0 && UEGlobal.GetHostPackSet() != null)
		{
			for (int i = 0; i < lstMoveInfo.Count; i++)
			{
				UEGlobal.GetHostPackSet().FreezeItem(packType, lstMoveInfo[i].src_index, true);
				UEGlobal.GetHostPackSet().FreezeItem(packType, lstMoveInfo[i].dst_index, true);
			}
			UEGSC2SMoveMultiItem uEGSC2SMoveMultiItem = UEGSCmd.CreateC2SCmd(17) as UEGSC2SMoveMultiItem;
			uEGSC2SMoveMultiItem.where = (byte)packType;
			uEGSC2SMoveMultiItem.req_total_count = (ushort)lstMoveInfo.Count;
			uEGSC2SMoveMultiItem.req = new UEGSC2SMoveMultiItem.Request[lstMoveInfo.Count];
			for (int j = 0; j < lstMoveInfo.Count; j++)
			{
				uEGSC2SMoveMultiItem.req[j] = new UEGSC2SMoveMultiItem.Request();
				uEGSC2SMoveMultiItem.req[j].src_index = lstMoveInfo[j].src_index;
				uEGSC2SMoveMultiItem.req[j].dst_index = lstMoveInfo[j].dst_index;
				uEGSC2SMoveMultiItem.req[j].amount = lstMoveInfo[j].amount;
			}
			SendGSCmd(uEGSC2SMoveMultiItem);
		}
	}

	public static void CmdSwapItem(IVTR_TYPE packType1, IVTR_TYPE packType2, int index1, int index2)
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			UEGlobal.GetHostPackSet().FreezeItem(packType1, index1, true);
			UEGlobal.GetHostPackSet().FreezeItem(packType2, index2, true);
			UEGSC2SSwapItem uEGSC2SSwapItem = UEGSCmd.CreateC2SCmd(16) as UEGSC2SSwapItem;
			uEGSC2SSwapItem.where1 = (byte)packType1;
			uEGSC2SSwapItem.where2 = (byte)packType2;
			uEGSC2SSwapItem.index1 = (ushort)index1;
			uEGSC2SSwapItem.index2 = (ushort)index2;
			SendGSCmd(uEGSC2SSwapItem);
		}
	}

	public static void CmdSortInventory(IVTR_TYPE packType, List<SortIvtrInfo> lstSwapInfo)
	{
		if (lstSwapInfo.Count != 0)
		{
			UEGSC2SSortInventory uEGSC2SSortInventory = UEGSCmd.CreateC2SCmd(18) as UEGSC2SSortInventory;
			uEGSC2SSortInventory.where = (byte)packType;
			uEGSC2SSortInventory.req_total_count = (ushort)lstSwapInfo.Count;
			uEGSC2SSortInventory.req = new UEGSC2SSortInventory.Request[lstSwapInfo.Count];
			for (int i = 0; i < lstSwapInfo.Count; i++)
			{
				uEGSC2SSortInventory.req[i] = new UEGSC2SSortInventory.Request();
				uEGSC2SSortInventory.req[i].src_index = lstSwapInfo[i].src_index;
				uEGSC2SSortInventory.req[i].dst_index = lstSwapInfo[i].dst_index;
			}
			SendGSCmd(uEGSC2SSortInventory);
		}
	}

	public static void CmdGetItemInfo(IVTR_TYPE ivtr, int slot)
	{
		UEGSC2SGetItemInfo uEGSC2SGetItemInfo = UEGSCmd.CreateC2SCmd(20) as UEGSC2SGetItemInfo;
		uEGSC2SGetItemInfo.where = (byte)ivtr;
		uEGSC2SGetItemInfo.index = (ushort)slot;
		SendGSCmd(uEGSC2SGetItemInfo);
	}

	public static void CmdGetItemInfoList(int iPackage, int iCount)
	{
		UEGSC2SGetItemInfoList uEGSC2SGetItemInfoList = UEGSCmd.CreateC2SCmd(21) as UEGSC2SGetItemInfoList;
		uEGSC2SGetItemInfoList.where = (byte)iPackage;
		uEGSC2SGetItemInfoList.count = (byte)iCount;
		SendGSCmd(uEGSC2SGetItemInfoList);
	}

	public static void CmdDestroyItem(IVTR_TYPE packType, ushort index, ushort tid)
	{
		UEGSC2SDestroyItem uEGSC2SDestroyItem = UEGSCmd.CreateC2SCmd(23) as UEGSC2SDestroyItem;
		uEGSC2SDestroyItem.where = (byte)packType;
		uEGSC2SDestroyItem.index = index;
		uEGSC2SDestroyItem.tid = tid;
		SendGSCmd(uEGSC2SDestroyItem);
	}

	public static void CmdSetInventorySize(IVTR_TYPE packType, int size)
	{
		UEGSC2SSetInventorySize uEGSC2SSetInventorySize = UEGSCmd.CreateC2SCmd(29) as UEGSC2SSetInventorySize;
		uEGSC2SSetInventorySize.location = (byte)packType;
		uEGSC2SSetInventorySize.size = size;
		SendGSCmd(uEGSC2SSetInventorySize);
	}

	public static void CmdGetElsePlayerEquip(List<long> lstID)
	{
		if (lstID != null && lstID.Count > 0)
		{
			UEGSC2SGetElsePlayerEquip uEGSC2SGetElsePlayerEquip = UEGSCmd.CreateC2SCmd(30) as UEGSC2SGetElsePlayerEquip;
			uEGSC2SGetElsePlayerEquip.count = (ushort)lstID.Count;
			uEGSC2SGetElsePlayerEquip.aIds = lstID.ToArray();
			SendGSCmd(uEGSC2SGetElsePlayerEquip);
		}
	}

	public static void CmdItemToMoney(IVTR_TYPE pack, int slot, uint tid, int count)
	{
		UEGSC2SItemToMoney uEGSC2SItemToMoney = UEGSCmd.CreateC2SCmd(31) as UEGSC2SItemToMoney;
		uEGSC2SItemToMoney.location = (byte)pack;
		uEGSC2SItemToMoney.index = (ushort)slot;
		uEGSC2SItemToMoney.tid = tid;
		uEGSC2SItemToMoney.count = count;
		SendGSCmd(uEGSC2SItemToMoney);
	}

	public static void CmdGatherMatter(long mid, uint idTask, uint idTask2)
	{
		GetCmdCache().CmdGatherMatter(mid, idTask, idTask2);
	}

	public static void CmdPathMoveSegEnd(uint tid, int index)
	{
		UEGSC2SPathMoveSegEnd uEGSC2SPathMoveSegEnd = UEGSCmd.CreateC2SCmd(34) as UEGSC2SPathMoveSegEnd;
		uEGSC2SPathMoveSegEnd.path_id = tid;
		uEGSC2SPathMoveSegEnd.path_seg = index;
		SendGSCmd(uEGSC2SPathMoveSegEnd);
	}

	public static void CmdPathMoveCheckPoint(int idx)
	{
		UEGSC2SPathMoveCheckPoint uEGSC2SPathMoveCheckPoint = UEGSCmd.CreateC2SCmd(35) as UEGSC2SPathMoveCheckPoint;
		uEGSC2SPathMoveCheckPoint.point_idx = idx;
		SendGSCmd(uEGSC2SPathMoveCheckPoint);
	}

	public static void CmdPathMoveQTE(int param)
	{
		UEGSC2SPathMoveQTE uEGSC2SPathMoveQTE = UEGSCmd.CreateC2SCmd(36) as UEGSC2SPathMoveQTE;
		uEGSC2SPathMoveQTE.param = param;
		SendGSCmd(uEGSC2SPathMoveQTE);
	}

	public static void CmdCreateInstance(uint instanceID, long param1 = 0L, long param2 = 0L)
	{
		UEGSC2SCreateInstance uEGSC2SCreateInstance = UEGSCmd.CreateC2SCmd(40) as UEGSC2SCreateInstance;
		uEGSC2SCreateInstance.tid = (int)instanceID;
		uEGSC2SCreateInstance.param1 = param1;
		uEGSC2SCreateInstance.param2 = param2;
		SendGSCmd(uEGSC2SCreateInstance);
	}

	public static void CmdWipeOut(uint instanceID, byte times)
	{
		UEGSC2SWipeout uEGSC2SWipeout = UEGSCmd.CreateC2SCmd(46) as UEGSC2SWipeout;
		uEGSC2SWipeout.inst_id = (int)instanceID;
		uEGSC2SWipeout.times = times;
		SendGSCmd(uEGSC2SWipeout);
	}

	public static void CmdLeaveInstance()
	{
		UEGSC2SLeaveInstance gsCmd = UEGSCmd.CreateC2SCmd(41) as UEGSC2SLeaveInstance;
		SendGSCmd(gsCmd);
	}

	public static void CmdQueryInstancePlayer(uint instanceID)
	{
		UEGSC2SQueryInstancePlayer uEGSC2SQueryInstancePlayer = UEGSCmd.CreateC2SCmd(42) as UEGSC2SQueryInstancePlayer;
		uEGSC2SQueryInstancePlayer.inst_id = (int)instanceID;
		SendGSCmd(uEGSC2SQueryInstancePlayer);
	}

	public static void CmdInstanceCreateAck(uint instanceID)
	{
		UEGSC2SInstanceCreateAck uEGSC2SInstanceCreateAck = UEGSCmd.CreateC2SCmd(43) as UEGSC2SInstanceCreateAck;
		uEGSC2SInstanceCreateAck.inst_id = (int)instanceID;
		SendGSCmd(uEGSC2SInstanceCreateAck);
	}

	public static void CmdPlayerSwitchSkin(ushort skinId)
	{
		UEGSC2SPlayerSwitchSkin uEGSC2SPlayerSwitchSkin = UEGSCmd.CreateC2SCmd(68) as UEGSC2SPlayerSwitchSkin;
		uEGSC2SPlayerSwitchSkin.skinId = skinId;
		SendGSCmd(uEGSC2SPlayerSwitchSkin);
	}

	public static void CmdPlayerUnlockSkin(ushort skinId, byte unlock_type, byte limit_type)
	{
		UEGSC2SPlayerUnlockSkin uEGSC2SPlayerUnlockSkin = UEGSCmd.CreateC2SCmd(67) as UEGSC2SPlayerUnlockSkin;
		uEGSC2SPlayerUnlockSkin.skinId = skinId;
		uEGSC2SPlayerUnlockSkin.unlock_type = unlock_type;
		uEGSC2SPlayerUnlockSkin.limit_type = limit_type;
		SendGSCmd(uEGSC2SPlayerUnlockSkin);
	}

	public static void CmdBuyVital(bool useitem)
	{
		UEGSC2SPayAddVital uEGSC2SPayAddVital = UEGSCmd.CreateC2SCmd(48) as UEGSC2SPayAddVital;
		uEGSC2SPayAddVital.flag = (byte)(useitem ? 1 : 0);
		SendGSCmd(uEGSC2SPayAddVital);
	}

	public static void CmdPlayerEquipDetail(long playerId)
	{
		UEGSC2SGetPlayerEquipDetail uEGSC2SGetPlayerEquipDetail = UEGSCmd.CreateC2SCmd(49) as UEGSC2SGetPlayerEquipDetail;
		uEGSC2SGetPlayerEquipDetail.playerID = playerId;
		SendGSCmd(uEGSC2SGetPlayerEquipDetail);
	}

	public static void CmdLearnSkill(int skillId, bool isUnlock, bool useContribute)
	{
		GetCmdCache().CmdLearnSkill(skillId, isUnlock, useContribute);
	}

	public static void CmdBatchLearnSkill()
	{
		UEGSC2SBatchLearnSkill gsCmd = UEGSCmd.CreateC2SCmd(51) as UEGSC2SBatchLearnSkill;
		SendGSCmd(gsCmd);
	}

	public static void CmdActivateRuneSkill(int runeSkillId, int runeType, int skill_type)
	{
		UEGSC2SActivateRuneSkill uEGSC2SActivateRuneSkill = UEGSCmd.CreateC2SCmd(52) as UEGSC2SActivateRuneSkill;
		uEGSC2SActivateRuneSkill.rune_type = (byte)runeType;
		uEGSC2SActivateRuneSkill.skill_type = (byte)skill_type;
		uEGSC2SActivateRuneSkill.rune_skill_id = (ushort)runeSkillId;
		SendGSCmd(uEGSC2SActivateRuneSkill);
	}

	public static void CmdSwitchBranch(int branch)
	{
		UEGSC2SSwitchBrnach uEGSC2SSwitchBrnach = UEGSCmd.CreateC2SCmd(53) as UEGSC2SSwitchBrnach;
		uEGSC2SSwitchBrnach.branch_id = (byte)branch;
		SendGSCmd(uEGSC2SSwitchBrnach);
	}

	public static void CmdResetInstanceTimes(uint instanceId)
	{
		UEGSC2SResetInstanceTimes uEGSC2SResetInstanceTimes = UEGSCmd.CreateC2SCmd(54) as UEGSC2SResetInstanceTimes;
		uEGSC2SResetInstanceTimes.instance_tid = instanceId;
		SendGSCmd(uEGSC2SResetInstanceTimes);
	}

	public static void UEGSC2STaskNotify(byte reason, uint tid)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (reason == 1 && hostPlayer != null && hostPlayer.FSM.GetCurStateAs_PathMove() != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TASK_FORBID_GET_AWARD_PATHMOVE"));
			return;
		}
		UEGSC2STaskNotify uEGSC2STaskNotify = UEGSCmd.CreateC2SCmd(55) as UEGSC2STaskNotify;
		uEGSC2STaskNotify.baseData.reason = reason;
		uEGSC2STaskNotify.baseData.tid = tid;
		SendGSCmd(uEGSC2STaskNotify);
	}

	public static void UEGSC2SGetTeamMatePos(ushort count, long[] aIds)
	{
		UEGSC2STeamGetTeammatePos uEGSC2STeamGetTeammatePos = UEGSCmd.CreateC2SCmd(47) as UEGSC2STeamGetTeammatePos;
		uEGSC2STeamGetTeammatePos.count = count;
		uEGSC2STeamGetTeammatePos.aIds = aIds;
		SendGSCmd(uEGSC2STeamGetTeammatePos);
	}

	public static void UEGSC2SReinforce(ushort index, int itemId)
	{
		UEGSC2SReinforce uEGSC2SReinforce = UEGSCmd.CreateC2SCmd(26) as UEGSC2SReinforce;
		uEGSC2SReinforce.item_index = index;
		uEGSC2SReinforce.item_id = itemId;
		SendGSCmd(uEGSC2SReinforce);
	}

	public static void UEGSC2SRessurect(byte free)
	{
		UEGSC2SResurrect uEGSC2SResurrect = UEGSCmd.CreateC2SCmd(56) as UEGSC2SResurrect;
		uEGSC2SResurrect.free = free;
		SendGSCmd(uEGSC2SResurrect);
	}

	public static void UEGSC2SRename(string name, bool random = false)
	{
		UEGSC2SRename uEGSC2SRename = UEGSCmd.CreateC2SCmd(57) as UEGSC2SRename;
		uEGSC2SRename.isRandom = random;
		uEGSC2SRename.newName = name;
		SendGSCmd(uEGSC2SRename);
	}

	public static void UEGSC2STransport(int instanceID, int transPointID)
	{
		UEGSC2STransport uEGSC2STransport = UEGSCmd.CreateC2SCmd(37) as UEGSC2STransport;
		uEGSC2STransport.instanceID = instanceID;
		uEGSC2STransport.transPointID = transPointID;
		SendGSCmd(uEGSC2STransport);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.FSM != null)
		{
			if (hostPlayer.FSM.TraceMove.Tracing)
			{
				hostPlayer.FSM.StopTraceMove(true);
			}
			if (!hostPlayer.FSM.IsReachAutoMoveDest())
			{
				hostPlayer.FSM.StopAutoMove(true);
			}
		}
		hostPlayer.SetTransporting(true);
	}

	public static void CmdUnlockSkill(int skillId)
	{
		GetCmdCache().CmdLearnSkill(skillId, true, false);
	}

	public static void CmdPlayerChangeServantShape(uint shapeID)
	{
		UEGSC2SPlayerUnlockServantShape uEGSC2SPlayerUnlockServantShape = UEGSCmd.CreateC2SCmd(103) as UEGSC2SPlayerUnlockServantShape;
		uEGSC2SPlayerUnlockServantShape.servantShapeID = shapeID;
		SendGSCmd(uEGSC2SPlayerUnlockServantShape);
	}

	public static void CmdMailOp(Protocol mailProtocol)
	{
		UEGSC2SMailOP uEGSC2SMailOP = UEGSCmd.CreateC2SCmd(58) as UEGSC2SMailOP;
		if (mailProtocol != null)
		{
			uEGSC2SMailOP.mailCmdID = (uint)mailProtocol.type;
			OctetsStream octetsStream = new OctetsStream();
			mailProtocol.marshal(octetsStream);
			uEGSC2SMailOP.content = octetsStream.getBytes();
			uEGSC2SMailOP.len = (uint)uEGSC2SMailOP.content.Length;
			SendGSCmd(uEGSC2SMailOP);
		}
	}

	public static void CmdClearFatigue()
	{
		GetCmdCache().CmdCacheClearFatigue();
	}

	public static void GetMailList()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetMailList getMailList = new GetMailList();
			getMailList.roleid = session.CharacterID;
			getMailList.uclient_sid = 0u;
			CmdMailOp(getMailList);
		}
	}

	public static void DeleteMail(ushort mailID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			DeleteMail deleteMail = new DeleteMail();
			deleteMail.roleid = session.CharacterID;
			deleteMail.uclient_sid = 0u;
			deleteMail.mail_id = mailID;
			CmdMailOp(deleteMail);
		}
	}

	public static void GetMail(ushort mailID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetMail getMail = new GetMail();
			getMail.roleid = session.CharacterID;
			getMail.mail_id = mailID;
			getMail.uclient_sid = 0u;
			CmdMailOp(getMail);
		}
	}

	public static void GetMailAttach(ushort mailID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetMailAttach getMailAttach = new GetMailAttach();
			getMailAttach.roleid = session.CharacterID;
			getMailAttach.mail_id = mailID;
			getMailAttach.uclient_sid = 0u;
			CmdMailOp(getMailAttach);
		}
	}

	public static void GetAllMailAttach()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			GetAllMailAttach getAllMailAttach = new GetAllMailAttach();
			getAllMailAttach.roleid = session.CharacterID;
			getAllMailAttach.uclient_sid = 0u;
			CmdMailOp(getAllMailAttach);
		}
	}

	public static void PlayerSendMail(long receiverID, string receiverName, string context, IVTR_TYPE packType, int slot, int itemCount)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			return;
		}
		PlayerSendMail playerSendMail = new PlayerSendMail();
		playerSendMail.roleid = session.CharacterID;
		playerSendMail.uclient_sid = 0u;
		playerSendMail.receiver = receiverID;
		playerSendMail.receiver_name = UEDataUtil.MarshalString(receiverName, false);
		playerSendMail.title = UEDataUtil.MarshalString(receiverName, false);
		playerSendMail.context = UEDataUtil.MarshalString(context, false);
		playerSendMail.location = (int)packType;
		playerSendMail.attach_obj_pos = slot;
		playerSendMail.attach_obj_num = itemCount;
		if (itemCount > 0)
		{
			UEIvtrItem packItem = UEGlobal.GetPackItem(packType, slot);
			if (packItem != null)
			{
				OctetsStream octetsStream = new OctetsStream();
				octetsStream.marshal(packItem.Tid);
				playerSendMail.vdata = octetsStream;
			}
		}
		CmdMailOp(playerSendMail);
	}

	public static void BlockPlayerMail(long playerID)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			BlockPlayerMail blockPlayerMail = new BlockPlayerMail();
			blockPlayerMail.roleid = session.CharacterID;
			blockPlayerMail.uclient_sid = 0u;
			blockPlayerMail.target_roleid = playerID;
			CmdMailOp(blockPlayerMail);
		}
	}

	public static void CmdMountUnlock(int mountID)
	{
		UEGSC2SMountUnlock uEGSC2SMountUnlock = UEGSCmd.CreateC2SCmd(107) as UEGSC2SMountUnlock;
		uEGSC2SMountUnlock.tid = mountID;
		SendGSCmd(uEGSC2SMountUnlock);
	}

	public static void CmdMountUpgrade(int mountID)
	{
		UEGSC2SMountUpgrade uEGSC2SMountUpgrade = UEGSCmd.CreateC2SCmd(108) as UEGSC2SMountUpgrade;
		uEGSC2SMountUpgrade.tid = mountID;
		SendGSCmd(uEGSC2SMountUpgrade);
	}

	public static void CmdMountBreak(int mountID)
	{
		UEGSC2SMountBreak uEGSC2SMountBreak = UEGSCmd.CreateC2SCmd(109) as UEGSC2SMountBreak;
		uEGSC2SMountBreak.tid = mountID;
		SendGSCmd(uEGSC2SMountBreak);
	}

	public static void CmdMountRide(int mountID, byte ride)
	{
		UEGSC2SMountRide uEGSC2SMountRide = UEGSCmd.CreateC2SCmd(110) as UEGSC2SMountRide;
		uEGSC2SMountRide.tid = mountID;
		uEGSC2SMountRide.ride = ride;
		SendGSCmd(uEGSC2SMountRide);
	}

	public static void CmdWingSwitch(int wingID, byte ride)
	{
		UEGSC2SPlayerWing uEGSC2SPlayerWing = UEGSCmd.CreateC2SCmd(121) as UEGSC2SPlayerWing;
		uEGSC2SPlayerWing.wingID = (uint)wingID;
		uEGSC2SPlayerWing.oper = ride;
		SendGSCmd(uEGSC2SPlayerWing);
	}

	public static void CmdMountTimeLimitActive(uint mountID)
	{
		UEGSC2SMountTimeLimitActive uEGSC2SMountTimeLimitActive = UEGSCmd.CreateC2SCmd(117) as UEGSC2SMountTimeLimitActive;
		uEGSC2SMountTimeLimitActive.mountID = mountID;
		SendGSCmd(uEGSC2SMountTimeLimitActive);
	}

	public static void CmdWingUnlock(uint wingID)
	{
		UEGSC2SWingUnlock uEGSC2SWingUnlock = UEGSCmd.CreateC2SCmd(118) as UEGSC2SWingUnlock;
		uEGSC2SWingUnlock.wingID = wingID;
		SendGSCmd(uEGSC2SWingUnlock);
	}

	public static void CmdWingUpgrade(uint wingID, bool isUseSubstitute = false)
	{
		UEGSC2SWingTrain uEGSC2SWingTrain = UEGSCmd.CreateC2SCmd(119) as UEGSC2SWingTrain;
		uEGSC2SWingTrain.wingID = wingID;
		uEGSC2SWingTrain.is_use_substitue = (byte)(isUseSubstitute ? 1u : 0u);
		SendGSCmd(uEGSC2SWingTrain);
	}

	public static void CmdWingBreak(uint wingID)
	{
		UEGSC2SWingUpgrade uEGSC2SWingUpgrade = UEGSCmd.CreateC2SCmd(120) as UEGSC2SWingUpgrade;
		uEGSC2SWingUpgrade.wingID = wingID;
		SendGSCmd(uEGSC2SWingUpgrade);
	}

	public static void CmdWingTimeLimitActive(uint wingID)
	{
		UEGSC2SWingTimeLimitActive uEGSC2SWingTimeLimitActive = UEGSCmd.CreateC2SCmd(122) as UEGSC2SWingTimeLimitActive;
		uEGSC2SWingTimeLimitActive.wingID = wingID;
		SendGSCmd(uEGSC2SWingTimeLimitActive);
	}

	public static void CmdServantUpgrade(uint tid)
	{
		UEGSC2SServantUpgrade uEGSC2SServantUpgrade = UEGSCmd.CreateC2SCmd(106) as UEGSC2SServantUpgrade;
		uEGSC2SServantUpgrade.tid = tid;
		SendGSCmd(uEGSC2SServantUpgrade);
	}

	public static void CmdSummonServant(UEGSC2SSummonServant.SUMMON_INFO[] info)
	{
		UEGSC2SSummonServant uEGSC2SSummonServant = UEGSCmd.CreateC2SCmd(104) as UEGSC2SSummonServant;
		if (info == null || info.Length <= 0)
		{
			uEGSC2SSummonServant.count = 0;
		}
		else
		{
			uEGSC2SSummonServant.count = (byte)info.Length;
			uEGSC2SSummonServant.summon_info = info;
		}
		SendGSCmd(uEGSC2SSummonServant);
	}

	public static void CmdSummonLocationUnlock()
	{
		UEGSC2SSummonLocationUnlock gsCmd = UEGSCmd.CreateC2SCmd(105) as UEGSC2SSummonLocationUnlock;
		SendGSCmd(gsCmd);
	}

	public static void CmdPlayerFeedServant(uint tid, int num, uint stoneTid)
	{
		UEGSC2SPlayerFeedServant uEGSC2SPlayerFeedServant = UEGSCmd.CreateC2SCmd(102) as UEGSC2SPlayerFeedServant;
		uEGSC2SPlayerFeedServant.tid = tid;
		uEGSC2SPlayerFeedServant.num = (short)num;
		uEGSC2SPlayerFeedServant.stoneTid = stoneTid;
		SendGSCmd(uEGSC2SPlayerFeedServant);
	}

	public static void CmdLuckyDraw(int fundType, int drawType)
	{
		UEGSC2SLuckyDraw uEGSC2SLuckyDraw = UEGSCmd.CreateC2SCmd(39) as UEGSC2SLuckyDraw;
		uEGSC2SLuckyDraw.fund_type = (byte)fundType;
		uEGSC2SLuckyDraw.draw_type = (byte)drawType;
		SendGSCmd(uEGSC2SLuckyDraw);
	}

	public static void CmdQueryLuckyDrawData()
	{
		UEGSC2SQueryLuckyDrawData gsCmd = UEGSCmd.CreateC2SCmd(38) as UEGSC2SQueryLuckyDrawData;
		SendGSCmd(gsCmd);
	}

	public static void CmdMidasGetMidasInfo()
	{
		UEGSC2SGetMidasInfo gsCmd = UEGSCmd.CreateC2SCmd(61) as UEGSC2SGetMidasInfo;
		SendGSCmd(gsCmd);
	}

	public static void CmdMidasGetMoney()
	{
		UEGSC2SPlayerMidas gsCmd = UEGSCmd.CreateC2SCmd(62) as UEGSC2SPlayerMidas;
		SendGSCmd(gsCmd);
	}

	public static void CmdEquipCompose(uint equipTid, uint[] matrials)
	{
		UEGSC2SComposeEquip uEGSC2SComposeEquip = UEGSCmd.CreateC2SCmd(24) as UEGSC2SComposeEquip;
		uEGSC2SComposeEquip.equip_tid = equipTid;
		uEGSC2SComposeEquip.item_count = (byte)matrials.Length;
		uEGSC2SComposeEquip.items = matrials;
		SendGSCmd(uEGSC2SComposeEquip);
		string text = "compose equip " + uEGSC2SComposeEquip.equip_tid + " using ";
		for (int i = 0; i < uEGSC2SComposeEquip.item_count; i++)
		{
			text = text + matrials[i] + " ";
		}
		UEUploadLog.Get().AddUploadLog(text);
	}

	public static void CmdEquipDeCompose(UEGSC2SDecomposeEquip.EQUIP[] equips)
	{
		UEGSC2SDecomposeEquip uEGSC2SDecomposeEquip = UEGSCmd.CreateC2SCmd(25) as UEGSC2SDecomposeEquip;
		uEGSC2SDecomposeEquip.equip_count = (ushort)equips.Length;
		uEGSC2SDecomposeEquip.equips = equips;
		SendGSCmd(uEGSC2SDecomposeEquip);
	}

	public static void CmdLeagueOp(Protocol leagueProtocol)
	{
		UEGSC2SLeagueOP uEGSC2SLeagueOP = UEGSCmd.CreateC2SCmd(63) as UEGSC2SLeagueOP;
		if (leagueProtocol != null)
		{
			uEGSC2SLeagueOP.leagueCmdID = (uint)leagueProtocol.type;
			OctetsStream octetsStream = new OctetsStream();
			leagueProtocol.marshal(octetsStream);
			uEGSC2SLeagueOP.content = octetsStream.getBytes();
			uEGSC2SLeagueOP.len = (uint)uEGSC2SLeagueOP.content.Length;
			SendGSCmd(uEGSC2SLeagueOP);
		}
	}

	public static void CreateLeague(string leagueName, bool costCash)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			CreateLeague createLeague = new CreateLeague();
			createLeague.roleid = session.CharacterID;
			createLeague.cost_type = (byte)(costCash ? 1u : 0u);
			createLeague.uclient_sid = 0u;
			createLeague.league_name = UEDataUtil.MarshalString(leagueName, false);
			CmdLeagueOp(createLeague);
		}
	}

	public static void LeagueRename(string leagueName)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			LeagueRename leagueRename = new LeagueRename();
			leagueRename.league_name = UEDataUtil.MarshalString(leagueName, false);
			CmdLeagueOp(leagueRename);
		}
	}

	public static void CmdBindPlayerInvite(long invitee)
	{
		UEGSC2SBindPlayerInvite uEGSC2SBindPlayerInvite = UEGSCmd.CreateC2SCmd(64) as UEGSC2SBindPlayerInvite;
		uEGSC2SBindPlayerInvite.invitee = invitee;
		SendGSCmd(uEGSC2SBindPlayerInvite);
	}

	public static void CmdBindPlayerInviteRe(long inviter, bool agree)
	{
		UEGSC2SBindPlayerInviteRe uEGSC2SBindPlayerInviteRe = UEGSCmd.CreateC2SCmd(65) as UEGSC2SBindPlayerInviteRe;
		uEGSC2SBindPlayerInviteRe.inviter = inviter;
		uEGSC2SBindPlayerInviteRe.param = ((!agree) ? 1 : 0);
		SendGSCmd(uEGSC2SBindPlayerInviteRe);
	}

	public static void CmdBindPlayerCancel()
	{
		UEGSC2SBindPlayerCancel gsCmd = UEGSCmd.CreateC2SCmd(66) as UEGSC2SBindPlayerCancel;
		SendGSCmd(gsCmd);
	}

	public static void CmdSetPvPModel(sbyte mask)
	{
		UEGSC2SSetPVPModel uEGSC2SSetPVPModel = UEGSCmd.CreateC2SCmd(111) as UEGSC2SSetPVPModel;
		uEGSC2SSetPVPModel.pvpMask = mask;
		SendGSCmd(uEGSC2SSetPVPModel);
	}

	public static void CmdQueryPvpLadderData()
	{
		UEGSC2SQueryPvpLadderData gsCmd = UEGSCmd.CreateC2SCmd(112) as UEGSC2SQueryPvpLadderData;
		SendGSCmd(gsCmd);
	}

	public static void CmdQueryPortraitInfo(long npcId)
	{
		UEGSC2SQueryPortraitInfo uEGSC2SQueryPortraitInfo = UEGSCmd.CreateC2SCmd(113) as UEGSC2SQueryPortraitInfo;
		uEGSC2SQueryPortraitInfo.id = npcId;
		SendGSCmd(uEGSC2SQueryPortraitInfo);
	}

	public static void CmdPlayerUnlockEffectLv(int effectLV)
	{
		UEGSC2SPlayerUnlockEffectLv uEGSC2SPlayerUnlockEffectLv = UEGSCmd.CreateC2SCmd(69) as UEGSC2SPlayerUnlockEffectLv;
		uEGSC2SPlayerUnlockEffectLv.effectLv = (byte)effectLV;
		SendGSCmd(uEGSC2SPlayerUnlockEffectLv);
	}

	public static void CmdPlayerSwitchEffectLv(int effectLV)
	{
		UEGSC2SPlayerSwitchEffectLv uEGSC2SPlayerSwitchEffectLv = UEGSCmd.CreateC2SCmd(70) as UEGSC2SPlayerSwitchEffectLv;
		uEGSC2SPlayerSwitchEffectLv.effectLv = (byte)effectLV;
		SendGSCmd(uEGSC2SPlayerSwitchEffectLv);
	}

	public static void CmdFastShopping(uint itemId, int count)
	{
		UEGSC2SFastShopping uEGSC2SFastShopping = UEGSCmd.CreateC2SCmd(71) as UEGSC2SFastShopping;
		uEGSC2SFastShopping.itemId = itemId;
		uEGSC2SFastShopping.amount = count;
		SendGSCmd(uEGSC2SFastShopping);
	}

	public static void CmdPlayerEnterPvPCombat()
	{
		UEGSC2SEnterPVPLadderCombat gsCmd = UEGSCmd.CreateC2SCmd(114) as UEGSC2SEnterPVPLadderCombat;
		SendGSCmd(gsCmd);
	}

	public static void CmdPlayerLeaveOfflineArena()
	{
		UEGSC2SPlayerLeaveOfflineArena gsCmd = UEGSCmd.CreateC2SCmd(115) as UEGSC2SPlayerLeaveOfflineArena;
		SendGSCmd(gsCmd);
	}

	public static void CmdPlayerChargePvpladderCount()
	{
		UEGSC2SPlayerChargePvpladderCount gsCmd = UEGSCmd.CreateC2SCmd(116) as UEGSC2SPlayerChargePvpladderCount;
		SendGSCmd(gsCmd);
	}

	public static void CmdAuctionOP(Protocol protocol)
	{
		UEGSC2SAuctionOP uEGSC2SAuctionOP = UEGSCmd.CreateC2SCmd(60) as UEGSC2SAuctionOP;
		if (protocol != null)
		{
			uEGSC2SAuctionOP.cmdID = (uint)protocol.type;
			OctetsStream octetsStream = new OctetsStream();
			protocol.marshal(octetsStream);
			uEGSC2SAuctionOP.content = octetsStream.getBytes();
			uEGSC2SAuctionOP.len = (uint)uEGSC2SAuctionOP.content.Length;
			SendGSCmd(uEGSC2SAuctionOP);
		}
	}

	public static void AuctionOpen(uint tid, int bagIndex, uint itemPos, uint itemCount, uint price)
	{
		AuctionOpen auctionOpen = new AuctionOpen();
		auctionOpen.roleid = UEGlobal.GetHostPlayerID();
		auctionOpen.info.item_id = tid;
		auctionOpen.info.price = price;
		auctionOpen.info.count = itemCount;
		auctionOpen.info.item_pos = itemPos;
		auctionOpen.info.item_location = bagIndex;
		CmdAuctionOP(auctionOpen);
	}

	public static void AuctionOpen_Unlock(byte bars)
	{
		UnlockAuctionBar unlockAuctionBar = new UnlockAuctionBar();
		unlockAuctionBar.bars = bars;
		unlockAuctionBar.roleid = UEGlobal.GetHostPlayerID();
		CmdAuctionOP(unlockAuctionBar);
	}

	public static void AuctionBuy(uint auction_id)
	{
		AuctionBid auctionBid = new AuctionBid();
		auctionBid.roleid = UEGlobal.GetHostPlayerID();
		auctionBid.auction_id = auction_id;
		CmdAuctionOP(auctionBid);
	}

	public static void AuctionPutBag(ushort mailId)
	{
		GetAuctionMailAttach getAuctionMailAttach = new GetAuctionMailAttach();
		getAuctionMailAttach.roleid = UEGlobal.GetHostPlayerID();
		getAuctionMailAttach.mail_id = mailId;
		CmdAuctionOP(getAuctionMailAttach);
	}

	public static void AuctionReOpen(ushort mailId, uint itemId, uint count, uint price)
	{
		AuctionReOpen auctionReOpen = new AuctionReOpen();
		auctionReOpen.roleid = UEGlobal.GetHostPlayerID();
		auctionReOpen.mail_id = mailId;
		auctionReOpen.item_id = itemId;
		auctionReOpen.item_count = count;
		auctionReOpen.price = price;
		CmdAuctionOP(auctionReOpen);
	}

	public static void CmdAcceptActivityAward(int tid, params int[] indexArray)
	{
		if (indexArray == null || indexArray.Length == 0)
		{
			UELogMan.LogError("CmdAcceptActivityAward Error , indexArray == null || indexArray.Length == 0, tid == " + tid);
		}
		else
		{
			if (UEGlobal.GetWelfareMan() == null)
			{
				return;
			}
			UEWelfareBase activityByID = UEGlobal.GetWelfareMan().GetActivityByID(tid);
			if (activityByID == null)
			{
				UELogMan.LogError("activity == null, tid == " + tid);
			}
			else if (UEGlobal.GetHostPackSet() != null)
			{
				int num = 0;
				for (int i = 0; i < indexArray.Length; i++)
				{
					num |= 1 << indexArray[i];
				}
				if (UEDistrictConf.IsJapanBreakPoint())
				{
					UEJapanUtil.ReportActivity(tid);
				}
				UEGSC2SAcceptActivityAward uEGSC2SAcceptActivityAward = UEGSCmd.CreateC2SCmd(72) as UEGSC2SAcceptActivityAward;
				uEGSC2SAcceptActivityAward.tid = (uint)tid;
				uEGSC2SAcceptActivityAward.index_mask = num;
				SendGSCmd(uEGSC2SAcceptActivityAward);
			}
		}
	}

	public static void PayActivityAward(uint tid, WelfareCondition cond)
	{
		UEGSC2SPayActivityAward uEGSC2SPayActivityAward = new UEGSC2SPayActivityAward();
		uEGSC2SPayActivityAward.tid = tid;
		uEGSC2SPayActivityAward.cond = (int)cond;
		SendGSCmd(uEGSC2SPayActivityAward);
	}

	public static void Exchange(int storeTid, int itemTid)
	{
		UEGSC2SPlayerExchange uEGSC2SPlayerExchange = new UEGSC2SPlayerExchange();
		uEGSC2SPlayerExchange.store_tid = storeTid;
		uEGSC2SPlayerExchange.item_tid = itemTid;
		SendGSCmd(uEGSC2SPlayerExchange);
	}

	public static void TitleSelect(byte show, int title)
	{
		UEGSC2STitleSelect uEGSC2STitleSelect = UEGSCmd.CreateC2SCmd(73) as UEGSC2STitleSelect;
		uEGSC2STitleSelect.op = show;
		uEGSC2STitleSelect.title = title;
		SendGSCmd(uEGSC2STitleSelect);
	}

	public static void TitleView(int[] title)
	{
		UEGSC2STitleView uEGSC2STitleView = UEGSCmd.CreateC2SCmd(74) as UEGSC2STitleView;
		uEGSC2STitleView.count = (short)title.Length;
		uEGSC2STitleView.title = title;
		SendGSCmd(uEGSC2STitleView);
	}

	public static void Arena3V3PayTicket(UEArenaMan.TICKET_TYPE type)
	{
		UEGSC2SPayArenaTicket uEGSC2SPayArenaTicket = UEGSCmd.CreateC2SCmd(75) as UEGSC2SPayArenaTicket;
		uEGSC2SPayArenaTicket.type = (sbyte)type;
		SendGSCmd(uEGSC2SPayArenaTicket);
	}

	public static void Arena3V3ResetRecord()
	{
		UEGSC2SResetArenaRecord gsCmd = UEGSCmd.CreateC2SCmd(76) as UEGSC2SResetArenaRecord;
		SendGSCmd(gsCmd);
	}

	public static void LeagueDinnerDonate()
	{
		UEGSC2SLeagueDinnerDonate gsCmd = UEGSCmd.CreateC2SCmd(124) as UEGSC2SLeagueDinnerDonate;
		SendGSCmd(gsCmd);
	}

	public static void GemInlay(IVTR_TYPE equipPackType, short equipIndex, short gemIndex, int slot)
	{
		UEGSC2SGemInlay uEGSC2SGemInlay = UEGSCmd.CreateC2SCmd(77) as UEGSC2SGemInlay;
		uEGSC2SGemInlay.equip_location = (byte)equipPackType;
		uEGSC2SGemInlay.equip_index = equipIndex;
		uEGSC2SGemInlay.gem_index = gemIndex;
		uEGSC2SGemInlay.slot = (byte)slot;
		SendGSCmd(uEGSC2SGemInlay);
	}

	public static void GemCompose(uint gemTid, DlgGemCompose.GEM_COMPOSE_TYPE type)
	{
		UEGSC2SGemCompose uEGSC2SGemCompose = UEGSCmd.CreateC2SCmd(79) as UEGSC2SGemCompose;
		uEGSC2SGemCompose.gem_tid = gemTid;
		uEGSC2SGemCompose.flag = (byte)type;
		SendGSCmd(uEGSC2SGemCompose);
	}

	public static void GemRemove(IVTR_TYPE equipPackType, short equipIndex, byte slot)
	{
		UEGSC2SGemUnlay uEGSC2SGemUnlay = UEGSCmd.CreateC2SCmd(78) as UEGSC2SGemUnlay;
		uEGSC2SGemUnlay.location = (byte)equipPackType;
		uEGSC2SGemUnlay.index = equipIndex;
		uEGSC2SGemUnlay.slot = slot;
		SendGSCmd(uEGSC2SGemUnlay);
	}

	public static void UseGiftCard(byte[] nums)
	{
		UEGSC2SUseGiftCard obj = UEGSCmd.CreateC2SCmd(80) as UEGSC2SUseGiftCard;
		obj.size = (uint)nums.Length;
		obj.num = nums;
		SendGSCmd(obj);
		UEGlobal.ShowNotify(obj.num.ToString());
	}

	public static void RefineEquip(IVTR_TYPE packType, int slotIndex, int refineIndex, int flag = 0)
	{
		UEGSC2SRefineEquip uEGSC2SRefineEquip = UEGSCmd.CreateC2SCmd(125) as UEGSC2SRefineEquip;
		uEGSC2SRefineEquip.packType = (sbyte)packType;
		uEGSC2SRefineEquip.index = (ushort)slotIndex;
		uEGSC2SRefineEquip.refineIndex = (byte)refineIndex;
		uEGSC2SRefineEquip.flag = (byte)flag;
		SendGSCmd(uEGSC2SRefineEquip);
	}

	public static void SendFlowers(long targetPlayerID, int num)
	{
		UEGSC2SSendFlowers uEGSC2SSendFlowers = UEGSCmd.CreateC2SCmd(126) as UEGSC2SSendFlowers;
		uEGSC2SSendFlowers.target = targetPlayerID;
		uEGSC2SSendFlowers.num = num;
		SendGSCmd(uEGSC2SSendFlowers);
	}

	public static void BuyVipGift(byte level)
	{
		UEGSC2SBuyVipGift uEGSC2SBuyVipGift = UEGSCmd.CreateC2SCmd(82) as UEGSC2SBuyVipGift;
		uEGSC2SBuyVipGift.level = level;
		SendGSCmd(uEGSC2SBuyVipGift);
	}

	public static void GainCompensateExp(byte type)
	{
		UEGSC2SGainCompensateExp uEGSC2SGainCompensateExp = UEGSCmd.CreateC2SCmd(127) as UEGSC2SGainCompensateExp;
		uEGSC2SGainCompensateExp.type = type;
		SendGSCmd(uEGSC2SGainCompensateExp);
	}

	public static void CmdClearPKValue()
	{
		UEGSC2SResetPKValue gsCmd = UEGSCmd.CreateC2SCmd(128) as UEGSC2SResetPKValue;
		SendGSCmd(gsCmd);
	}

	public static void CmdActiveServantSkill(uint servantShapeID)
	{
		UEGSC2SActiveServantSkill uEGSC2SActiveServantSkill = UEGSCmd.CreateC2SCmd(129) as UEGSC2SActiveServantSkill;
		uEGSC2SActiveServantSkill.servant_shape_tid = servantShapeID;
		SendGSCmd(uEGSC2SActiveServantSkill);
	}

	public static void GetLeagueKillerTopList(long leagueId)
	{
		UEGSC2SGetLeagueKillerTopList uEGSC2SGetLeagueKillerTopList = UEGSCmd.CreateC2SCmd(130) as UEGSC2SGetLeagueKillerTopList;
		uEGSC2SGetLeagueKillerTopList.league_id = leagueId;
		SendGSCmd(uEGSC2SGetLeagueKillerTopList);
	}

	public static void GetBattleInfo()
	{
		UEGSC2SGETBATTLEINFO gsCmd = UEGSCmd.CreateC2SCmd(131) as UEGSC2SGETBATTLEINFO;
		SendGSCmd(gsCmd);
	}

	public static void BindItem(byte location, ushort index)
	{
		UEGSC2SBindItem uEGSC2SBindItem = UEGSCmd.CreateC2SCmd(133) as UEGSC2SBindItem;
		uEGSC2SBindItem.location = location;
		uEGSC2SBindItem.src = index;
		SendGSCmd(uEGSC2SBindItem);
	}

	public static void BindSpreadCode(byte[] nums)
	{
		UEGSC2SBindSpreadCode uEGSC2SBindSpreadCode = UEGSCmd.CreateC2SCmd(84) as UEGSC2SBindSpreadCode;
		uEGSC2SBindSpreadCode.size = (uint)nums.Length;
		uEGSC2SBindSpreadCode.num = nums;
		SendGSCmd(uEGSC2SBindSpreadCode);
	}

	public static void GetSacrificeData()
	{
		UEGSC2SGetSacrificeData gsCmd = UEGSCmd.CreateC2SCmd(85) as UEGSC2SGetSacrificeData;
		SendGSCmd(gsCmd);
	}

	public static void Sacrifice(int altarId)
	{
		UEGSC2SSacrifice uEGSC2SSacrifice = UEGSCmd.CreateC2SCmd(86) as UEGSC2SSacrifice;
		uEGSC2SSacrifice.altar_id = altarId;
		SendGSCmd(uEGSC2SSacrifice);
	}

	public static void ReleaseSacrificeHelpInfo(int altarId)
	{
		UEGSC2SReleaseSacrificeHelpInfo uEGSC2SReleaseSacrificeHelpInfo = UEGSCmd.CreateC2SCmd(87) as UEGSC2SReleaseSacrificeHelpInfo;
		uEGSC2SReleaseSacrificeHelpInfo.altar_id = altarId;
		SendGSCmd(uEGSC2SReleaseSacrificeHelpInfo);
	}

	public static void SwitchSkillBlood(uint src, uint to)
	{
		UEGSC2SSwitchBloodSKill uEGSC2SSwitchBloodSKill = UEGSCmd.CreateC2SCmd(132) as UEGSC2SSwitchBloodSKill;
		uEGSC2SSwitchBloodSKill.src = src;
		uEGSC2SSwitchBloodSKill.to = to;
		SendGSCmd(uEGSC2SSwitchBloodSKill);
	}

	public static void UIOpenEventNotify(UIManager.UIGestureType type, int eventID, Vector2 pos)
	{
		UEGSC2SUIOpenEventNotify uEGSC2SUIOpenEventNotify = UEGSCmd.CreateC2SCmd(134) as UEGSC2SUIOpenEventNotify;
		uEGSC2SUIOpenEventNotify.event_type = (byte)type;
		uEGSC2SUIOpenEventNotify.event_id = eventID;
		uEGSC2SUIOpenEventNotify.touch_pos_x = pos.x;
		uEGSC2SUIOpenEventNotify.touch_pos_y = pos.y;
		SendGSCmd(uEGSC2SUIOpenEventNotify);
	}

	public static void QuickGoto(bool isUseItem, int worldID, int lineID, Vector3 targetPos)
	{
		UEGSC2SQuickGoto uEGSC2SQuickGoto = UEGSCmd.CreateC2SCmd(101) as UEGSC2SQuickGoto;
		uEGSC2SQuickGoto.pay_type = ((!isUseItem) ? 1 : 0);
		uEGSC2SQuickGoto.world_tid = worldID;
		uEGSC2SQuickGoto.line_id = lineID;
		uEGSC2SQuickGoto.x = targetPos.x;
		uEGSC2SQuickGoto.y = targetPos.y;
		uEGSC2SQuickGoto.z = targetPos.z;
		SendGSCmd(uEGSC2SQuickGoto);
	}

	public static void Engaged(long targetId)
	{
		UEGSC2SEngaged uEGSC2SEngaged = UEGSCmd.CreateC2SCmd(135) as UEGSC2SEngaged;
		uEGSC2SEngaged.TargetId = targetId;
		SendGSCmd(uEGSC2SEngaged);
	}

	public static void SelectWedding(int oldIndex, int selectIndex)
	{
		UEGSC2SSelectWedding uEGSC2SSelectWedding = UEGSCmd.CreateC2SCmd(136) as UEGSC2SSelectWedding;
		uEGSC2SSelectWedding.flag = 1;
		uEGSC2SSelectWedding.type = oldIndex;
		uEGSC2SSelectWedding.index = selectIndex;
		SendGSCmd(uEGSC2SSelectWedding);
	}

	public static void GetMarry(long spouseId)
	{
		UEGSC2SGetMarried uEGSC2SGetMarried = UEGSCmd.CreateC2SCmd(137) as UEGSC2SGetMarried;
		uEGSC2SGetMarried.spouseId = spouseId;
		SendGSCmd(uEGSC2SGetMarried);
	}

	public static void SendInvitation(uint receiveFlag, bool isFirst, int weddIndex, long time, string title, string content)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			WeddingInvitation weddingInvitation = new WeddingInvitation();
			weddingInvitation.roleid = session.CharacterID;
			weddingInvitation.uclient_sid = 0u;
			weddingInvitation.receiver = 0L;
			weddingInvitation.receiver_name = UEDataUtil.MarshalString(string.Empty, false);
			weddingInvitation.title = UEDataUtil.MarshalString(title, false);
			weddingInvitation.context = UEDataUtil.MarshalString(content, false);
			weddingInvitation.location = 0;
			weddingInvitation.attach_obj_pos = 0;
			weddingInvitation.attach_obj_num = 0;
			weddingInvitation.time = time;
			weddingInvitation.vdata = new OctetsStream();
			weddingInvitation.flag = receiveFlag;
			UEGSC2SSendInvitation uEGSC2SSendInvitation = UEGSCmd.CreateC2SCmd(138) as UEGSC2SSendInvitation;
			uEGSC2SSendInvitation.isFirst = ((!isFirst) ? ((byte)1) : ((byte)0));
			uEGSC2SSendInvitation.wedding_index = (byte)weddIndex;
			OctetsStream octetsStream = new OctetsStream();
			weddingInvitation.marshal(octetsStream);
			uEGSC2SSendInvitation.content = octetsStream.getBytes();
			uEGSC2SSendInvitation.len = (uint)uEGSC2SSendInvitation.content.Length;
			SendGSCmd(uEGSC2SSendInvitation);
		}
	}

	public static void RefreshRandomStore(int storeID)
	{
		UEGSC2SRefreshRandomStore uEGSC2SRefreshRandomStore = UEGSCmd.CreateC2SCmd(88) as UEGSC2SRefreshRandomStore;
		uEGSC2SRefreshRandomStore.store_id = storeID;
		SendGSCmd(uEGSC2SRefreshRandomStore);
	}

	public static void GOTOCouple()
	{
		UEGSC2SGOTOCouple gsCmd = UEGSCmd.CreateC2SCmd(139) as UEGSC2SGOTOCouple;
		SendGSCmd(gsCmd);
	}

	public static void CmdDuelRequest(long target)
	{
		UEGSC2SDuelRequest uEGSC2SDuelRequest = UEGSCmd.CreateC2SCmd(89) as UEGSC2SDuelRequest;
		uEGSC2SDuelRequest.target = target;
		SendGSCmd(uEGSC2SDuelRequest);
	}

	public static void CmdDuelReply(long target, bool accept)
	{
		UEGSC2SDuelReply uEGSC2SDuelReply = UEGSCmd.CreateC2SCmd(90) as UEGSC2SDuelReply;
		uEGSC2SDuelReply.target = target;
		uEGSC2SDuelReply.reply = ((!accept) ? 1 : 0);
		SendGSCmd(uEGSC2SDuelReply);
	}

	public static void CmdOfflineRobot()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			UEGSC2SOfflineRobot uEGSC2SOfflineRobot = UEGSCmd.CreateC2SCmd(91) as UEGSC2SOfflineRobot;
			uEGSC2SOfflineRobot.auto_resurrect = (byte)(config.GameSet.autoReborn ? 1 : 0);
			uEGSC2SOfflineRobot.auto_clear_fatigue = (byte)(config.GameSet.autoFatigueClear ? 1 : 0);
			if (config.GameSet.useAOESkill)
			{
				uEGSC2SOfflineRobot.skills_setting |= 2;
			}
			if (config.GameSet.useBreakSkill)
			{
				uEGSC2SOfflineRobot.skills_setting |= 4;
			}
			if (config.GameSet.useDefenseSkill)
			{
				uEGSC2SOfflineRobot.skills_setting |= 8;
			}
			if (config.GameSet.useBurstSkill)
			{
				uEGSC2SOfflineRobot.skills_setting |= 16;
			}
			if (config.GameSet.useServantSkill)
			{
				uEGSC2SOfflineRobot.skills_setting |= 32;
			}
			SendGSCmd(uEGSC2SOfflineRobot);
		}
	}

	public static void MountLoadEquip(int Mountid, byte Location, short Index, int Slot)
	{
		UEGSC2SMountEquip uEGSC2SMountEquip = UEGSCmd.CreateC2SCmd(140) as UEGSC2SMountEquip;
		uEGSC2SMountEquip.mountid = Mountid;
		uEGSC2SMountEquip.location = Location;
		uEGSC2SMountEquip.index = Index;
		uEGSC2SMountEquip.slot = Slot;
		SendGSCmd(uEGSC2SMountEquip);
	}

	public static void MountUnLoadEquip(int Mountid, int Slot)
	{
		UEGSC2SMountUnloadEquip uEGSC2SMountUnloadEquip = UEGSCmd.CreateC2SCmd(141) as UEGSC2SMountUnloadEquip;
		uEGSC2SMountUnloadEquip.mountid = Mountid;
		uEGSC2SMountUnloadEquip.slot = Slot;
		SendGSCmd(uEGSC2SMountUnloadEquip);
	}

	public static void MountEquipEmpower(byte location, int num, ushort[] slot)
	{
		UEGSC2SMountEquipEmpower uEGSC2SMountEquipEmpower = UEGSCmd.CreateC2SCmd(142) as UEGSC2SMountEquipEmpower;
		uEGSC2SMountEquipEmpower.location = location;
		uEGSC2SMountEquipEmpower.num = num;
		uEGSC2SMountEquipEmpower.slot = slot;
		SendGSCmd(uEGSC2SMountEquipEmpower);
	}

	public static void MountEquipUpgrade(int Mountid, int Slot)
	{
		UEGSC2SMountEquipUpgrade uEGSC2SMountEquipUpgrade = UEGSCmd.CreateC2SCmd(143) as UEGSC2SMountEquipUpgrade;
		uEGSC2SMountEquipUpgrade.mountid = Mountid;
		uEGSC2SMountEquipUpgrade.slot = Slot;
		SendGSCmd(uEGSC2SMountEquipUpgrade);
	}

	public static void GainLeagueSkillItem()
	{
		UEGSC2SGainLeagueSkillItem gsCmd = UEGSCmd.CreateC2SCmd(144) as UEGSC2SGainLeagueSkillItem;
		SendGSCmd(gsCmd);
	}

	public static void GetLeagueSkillItemInfo()
	{
		UEGSC2SGetLeagueSkillItemInfo gsCmd = UEGSCmd.CreateC2SCmd(145) as UEGSC2SGetLeagueSkillItemInfo;
		SendGSCmd(gsCmd);
	}

	public static void GetCampInfo()
	{
		UEGSC2SGetCampInfo gsCmd = UEGSCmd.CreateC2SCmd(146) as UEGSC2SGetCampInfo;
		SendGSCmd(gsCmd);
	}

	public static void GetCampWarProgress()
	{
		UEGSC2SGetCampWarProgress gsCmd = UEGSCmd.CreateC2SCmd(147) as UEGSC2SGetCampWarProgress;
		SendGSCmd(gsCmd);
	}

	public static void GetCampWarLevelAward(int level)
	{
		UEGSC2SGetCampReward uEGSC2SGetCampReward = UEGSCmd.CreateC2SCmd(150) as UEGSC2SGetCampReward;
		uEGSC2SGetCampReward.level = (byte)level;
		SendGSCmd(uEGSC2SGetCampReward);
	}

	public static void MountMultiInvite(long playerId)
	{
		UEGSC2SBindRideInvite uEGSC2SBindRideInvite = UEGSCmd.CreateC2SCmd(148) as UEGSC2SBindRideInvite;
		uEGSC2SBindRideInvite.who = playerId;
		SendGSCmd(uEGSC2SBindRideInvite);
	}

	public static void MountMultiInviteReply(long playerId, int agree)
	{
		UEGSC2SBindRideInviteReply uEGSC2SBindRideInviteReply = UEGSCmd.CreateC2SCmd(149) as UEGSC2SBindRideInviteReply;
		uEGSC2SBindRideInviteReply.who = playerId;
		uEGSC2SBindRideInviteReply.param = agree;
		SendGSCmd(uEGSC2SBindRideInviteReply);
	}

	public static void MountMultiApply(long playerId)
	{
		UEGSC2SBindRideApply uEGSC2SBindRideApply = UEGSCmd.CreateC2SCmd(151) as UEGSC2SBindRideApply;
		uEGSC2SBindRideApply.who = playerId;
		SendGSCmd(uEGSC2SBindRideApply);
	}

	public static void MountMultiApplyReply(long playerId, int agree)
	{
		UEGSC2SBindRideApplyReply uEGSC2SBindRideApplyReply = UEGSCmd.CreateC2SCmd(152) as UEGSC2SBindRideApplyReply;
		uEGSC2SBindRideApplyReply.who = playerId;
		uEGSC2SBindRideApplyReply.param = agree;
		SendGSCmd(uEGSC2SBindRideApplyReply);
	}

	public static void MountMultiCancel()
	{
		UEGSC2SBindRideCancle gsCmd = UEGSCmd.CreateC2SCmd(153) as UEGSC2SBindRideCancle;
		SendGSCmd(gsCmd);
	}

	public static void EnterHome(long ownerId)
	{
		UEGSC2SEnterHome uEGSC2SEnterHome = UEGSCmd.CreateC2SCmd(154) as UEGSC2SEnterHome;
		if (uEGSC2SEnterHome != null)
		{
			uEGSC2SEnterHome.owner_id = ownerId;
		}
		SendGSCmd(uEGSC2SEnterHome);
	}

	public static void HomeAuction(int world_id, int house_id, int price)
	{
		UEGSC2SHomeAuction uEGSC2SHomeAuction = UEGSCmd.CreateC2SCmd(157) as UEGSC2SHomeAuction;
		if (uEGSC2SHomeAuction != null)
		{
			uEGSC2SHomeAuction.world_id = world_id;
			uEGSC2SHomeAuction.house_id = house_id;
			uEGSC2SHomeAuction.price = price;
		}
		SendGSCmd(uEGSC2SHomeAuction);
	}

	public static void BloodArenaPlayerReady()
	{
		UEGSC2SBloodArenaPlayerReady gsCmd = UEGSCmd.CreateC2SCmd(155) as UEGSC2SBloodArenaPlayerReady;
		SendGSCmd(gsCmd);
	}

	public static void BloodArenaBuffBuy(int buffid, uint cost)
	{
		UEGSC2SBloodArenaBuffBuy uEGSC2SBloodArenaBuffBuy = UEGSCmd.CreateC2SCmd(156) as UEGSC2SBloodArenaBuffBuy;
		if (uEGSC2SBloodArenaBuffBuy != null)
		{
			uEGSC2SBloodArenaBuffBuy.buffid = buffid;
			uEGSC2SBloodArenaBuffBuy.buffcost = cost;
		}
		SendGSCmd(uEGSC2SBloodArenaBuffBuy);
	}

	public static void BloodArenaWipe()
	{
		UEGSC2SBloodArenaWipeOut gsCmd = UEGSCmd.CreateC2SCmd(165) as UEGSC2SBloodArenaWipeOut;
		SendGSCmd(gsCmd);
	}

	public static void GetHouseInfo(int world_id, int house_id)
	{
		UEGSC2SHomeGetHouseInfo uEGSC2SHomeGetHouseInfo = UEGSCmd.CreateC2SCmd(167) as UEGSC2SHomeGetHouseInfo;
		if (uEGSC2SHomeGetHouseInfo != null)
		{
			uEGSC2SHomeGetHouseInfo.world_id = world_id;
			uEGSC2SHomeGetHouseInfo.house_id = house_id;
		}
		SendGSCmd(uEGSC2SHomeGetHouseInfo);
	}

	public static void GetAllHouseInfo()
	{
		UEGSC2SHomeGetAllHouseInfo gsCmd = UEGSCmd.CreateC2SCmd(168) as UEGSC2SHomeGetAllHouseInfo;
		SendGSCmd(gsCmd);
	}

	public static void HomeCancelBid(int world_id, int house_id)
	{
		UEGSC2SCancelHouseBid uEGSC2SCancelHouseBid = UEGSCmd.CreateC2SCmd(171) as UEGSC2SCancelHouseBid;
		if (uEGSC2SCancelHouseBid != null)
		{
			uEGSC2SCancelHouseBid.world_id = world_id;
			uEGSC2SCancelHouseBid.house_id = house_id;
		}
		SendGSCmd(uEGSC2SCancelHouseBid);
	}

	public static void HomeInventoryQuery()
	{
		UEGSC2SHomeInventoryQuery gsCmd = UEGSCmd.CreateC2SCmd(172) as UEGSC2SHomeInventoryQuery;
		SendGSCmd(gsCmd);
	}

	public static void HomeIndoorUpdate(int type)
	{
		UEGSC2SHomeIndoorUpdate uEGSC2SHomeIndoorUpdate = UEGSCmd.CreateC2SCmd(185) as UEGSC2SHomeIndoorUpdate;
		if (uEGSC2SHomeIndoorUpdate != null)
		{
			uEGSC2SHomeIndoorUpdate.homeType = type;
		}
		SendGSCmd(uEGSC2SHomeIndoorUpdate);
	}

	public static void HomeLandMarkActive()
	{
		UEGSC2SHomeLandMarkActive gsCmd = UEGSCmd.CreateC2SCmd(186) as UEGSC2SHomeLandMarkActive;
		SendGSCmd(gsCmd);
	}

	public static void HomeNormalHouseBuy(int world_id, int house_type)
	{
		UEGSC2SNormalHouseBuy uEGSC2SNormalHouseBuy = UEGSCmd.CreateC2SCmd(173) as UEGSC2SNormalHouseBuy;
		if (uEGSC2SNormalHouseBuy != null)
		{
			uEGSC2SNormalHouseBuy.house_type = house_type;
			uEGSC2SNormalHouseBuy.world_id = world_id;
		}
		SendGSCmd(uEGSC2SNormalHouseBuy);
	}

	public static void ReleaseHome(int type)
	{
		UEGSC2SHomeReleaseRequest uEGSC2SHomeReleaseRequest = UEGSCmd.CreateC2SCmd(174) as UEGSC2SHomeReleaseRequest;
		if (uEGSC2SHomeReleaseRequest != null)
		{
			uEGSC2SHomeReleaseRequest.requestType = type;
		}
		SendGSCmd(uEGSC2SHomeReleaseRequest);
	}

	public static void HomeMainTainSaveMoney(int amount)
	{
		UEGSC2SMainTainMoneyChange uEGSC2SMainTainMoneyChange = UEGSCmd.CreateC2SCmd(178) as UEGSC2SMainTainMoneyChange;
		if (uEGSC2SMainTainMoneyChange != null)
		{
			uEGSC2SMainTainMoneyChange.money = amount;
		}
		SendGSCmd(uEGSC2SMainTainMoneyChange);
	}

	public static void RefineServant(uint servantId)
	{
		UEGSC2SRefineServant uEGSC2SRefineServant = UEGSCmd.CreateC2SCmd(92) as UEGSC2SRefineServant;
		uEGSC2SRefineServant.servantId = servantId;
		SendGSCmd(uEGSC2SRefineServant);
	}

	public static void PayBuyBackActivity(uint tid)
	{
		UEGSC2SPayBuyBackActivity uEGSC2SPayBuyBackActivity = UEGSCmd.CreateC2SCmd(159) as UEGSC2SPayBuyBackActivity;
		uEGSC2SPayBuyBackActivity.tid = tid;
		SendGSCmd(uEGSC2SPayBuyBackActivity);
	}

	public static void ClearBuyBackActivity()
	{
		UEGSC2SClearBuyBackActivity gsCmd = UEGSCmd.CreateC2SCmd(160) as UEGSC2SClearBuyBackActivity;
		SendGSCmd(gsCmd);
	}

	public static void UpgradeEquip(IVTR_TYPE type, int index, uint equipId)
	{
		UEGSC2SUpgradeEquip uEGSC2SUpgradeEquip = UEGSCmd.CreateC2SCmd(158) as UEGSC2SUpgradeEquip;
		uEGSC2SUpgradeEquip.inventory_type = (byte)type;
		uEGSC2SUpgradeEquip.equip_index = (short)index;
		uEGSC2SUpgradeEquip.equip_id = (int)equipId;
		SendGSCmd(uEGSC2SUpgradeEquip);
		UELogMan.LogError(string.Concat("send UpgradeEquip type=", type, " index=", index, " equipId=", equipId));
	}

	public static void RecastEquip(IVTR_TYPE type, int index, uint equipId, bool substitue)
	{
		UEGSC2SCastingEquip uEGSC2SCastingEquip = UEGSCmd.CreateC2SCmd(161) as UEGSC2SCastingEquip;
		uEGSC2SCastingEquip.inventory_type = (byte)type;
		uEGSC2SCastingEquip.equip_index = (short)index;
		uEGSC2SCastingEquip.equip_id = (int)equipId;
		uEGSC2SCastingEquip.substitute = substitue;
		SendGSCmd(uEGSC2SCastingEquip);
		UELogMan.LogError(string.Concat("send RecastEquip type=", type, " index=", index, " equipId=", equipId));
	}

	public static void ConfirmRecastEquip(IVTR_TYPE type, int index, uint equipId, bool isSave)
	{
		UEGSC2SConfirmCastingEquip uEGSC2SConfirmCastingEquip = UEGSCmd.CreateC2SCmd(162) as UEGSC2SConfirmCastingEquip;
		uEGSC2SConfirmCastingEquip.inventory_type = (byte)type;
		uEGSC2SConfirmCastingEquip.equip_index = (short)index;
		uEGSC2SConfirmCastingEquip.equip_id = (int)equipId;
		uEGSC2SConfirmCastingEquip.isSave = isSave;
		SendGSCmd(uEGSC2SConfirmCastingEquip);
		UELogMan.LogError(string.Concat("send ConfirmRecastEquip type=", type, " index=", index, " equipId=", equipId));
	}

	public static void BuyFurniture(int buyType, List<UEGSC2SBuyFurniture.BuyInfo> info)
	{
		UEGSC2SBuyFurniture uEGSC2SBuyFurniture = UEGSCmd.CreateC2SCmd(163) as UEGSC2SBuyFurniture;
		uEGSC2SBuyFurniture.buyType = buyType;
		uEGSC2SBuyFurniture.size = info.Count;
		uEGSC2SBuyFurniture.info = info;
		SendGSCmd(uEGSC2SBuyFurniture);
	}

	public static void PutFurniture(int Index, int dir, int cellX, int cellZ, bool isSet, int tid)
	{
		UEGSC2SPutFurniture uEGSC2SPutFurniture = UEGSCmd.CreateC2SCmd(164) as UEGSC2SPutFurniture;
		uEGSC2SPutFurniture.size = 1;
		List<UEGSC2SPutFurniture.PutFurniture> list = new List<UEGSC2SPutFurniture.PutFurniture>();
		UEGSC2SPutFurniture.PutFurniture putFurniture = new UEGSC2SPutFurniture.PutFurniture();
		putFurniture.index = Index;
		putFurniture.dir = dir;
		putFurniture.cellX = cellX;
		putFurniture.cellZ = cellZ;
		putFurniture.statu = (isSet ? 1 : 0);
		putFurniture.tid = tid;
		list.Add(putFurniture);
		uEGSC2SPutFurniture.infos = list;
		SendGSCmd(uEGSC2SPutFurniture);
	}

	public static void PutFurnitureLst(List<UEGSC2SPutFurniture.PutFurniture> PutFurnitureLst)
	{
		UEGSC2SPutFurniture uEGSC2SPutFurniture = UEGSCmd.CreateC2SCmd(164) as UEGSC2SPutFurniture;
		uEGSC2SPutFurniture.size = PutFurnitureLst.Count;
		uEGSC2SPutFurniture.infos = PutFurnitureLst;
		SendGSCmd(uEGSC2SPutFurniture);
	}

	public static void UpgradeFurniture(int dir, int cellX, int cellZ, bool isSet, uint gain_id, uint config_id, int previewId, int costPreviewId)
	{
		UEGSC2SFurnitureUpgrade uEGSC2SFurnitureUpgrade = UEGSCmd.CreateC2SCmd(192) as UEGSC2SFurnitureUpgrade;
		uEGSC2SFurnitureUpgrade.dir = dir;
		uEGSC2SFurnitureUpgrade.cellX = cellX;
		uEGSC2SFurnitureUpgrade.cellZ = cellZ;
		uEGSC2SFurnitureUpgrade.statu = (isSet ? 1 : 0);
		uEGSC2SFurnitureUpgrade.gain_id = gain_id;
		uEGSC2SFurnitureUpgrade.config_id = config_id;
		uEGSC2SFurnitureUpgrade.previewId = previewId;
		uEGSC2SFurnitureUpgrade.preindex = costPreviewId;
		SendGSCmd(uEGSC2SFurnitureUpgrade);
	}

	public static void InheritEquip(int mode, int equipIndex, uint equipId, int materialIndex, uint materialId, int addonIndex, int specialItemNum)
	{
		UEGSC2SMergeEquip uEGSC2SMergeEquip = UEGSCmd.CreateC2SCmd(27) as UEGSC2SMergeEquip;
		uEGSC2SMergeEquip.mode = (byte)mode;
		uEGSC2SMergeEquip.equip_index = (short)equipIndex;
		uEGSC2SMergeEquip.equip_id = equipId;
		uEGSC2SMergeEquip.material_id = materialId;
		uEGSC2SMergeEquip.material_index = (short)materialIndex;
		uEGSC2SMergeEquip.slot = (byte)addonIndex;
		uEGSC2SMergeEquip.special_item_num = (byte)specialItemNum;
		SendGSCmd(uEGSC2SMergeEquip);
	}

	public static void ClearOpenServerActivity()
	{
		UEGSC2SClearOpenServerActivity gsCmd = UEGSCmd.CreateC2SCmd(166) as UEGSC2SClearOpenServerActivity;
		SendGSCmd(gsCmd);
	}

	public static void BeginDecoration()
	{
		UEGSC2SHomeBeginDecoration gsCmd = UEGSCmd.CreateC2SCmd(169) as UEGSC2SHomeBeginDecoration;
		SendGSCmd(gsCmd);
	}

	public static void EndDecoration()
	{
		UEGSC2SHomeEndDecoration gsCmd = UEGSCmd.CreateC2SCmd(170) as UEGSC2SHomeEndDecoration;
		SendGSCmd(gsCmd);
	}

	public static void HomeBuyMaid(int tid)
	{
		UEGSC2SHomeGetMaid uEGSC2SHomeGetMaid = UEGSCmd.CreateC2SCmd(175) as UEGSC2SHomeGetMaid;
		uEGSC2SHomeGetMaid.tid = tid;
		SendGSCmd(uEGSC2SHomeGetMaid);
	}

	public static void HomeActiveMaid(int tid)
	{
		UEGSC2SHomeActiveMaid uEGSC2SHomeActiveMaid = UEGSCmd.CreateC2SCmd(176) as UEGSC2SHomeActiveMaid;
		uEGSC2SHomeActiveMaid.tid = tid;
		SendGSCmd(uEGSC2SHomeActiveMaid);
	}

	public static bool GetLineShopOrderID(string userkey, string itemid)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogMan.LogError("GetLineShopOrderID error: no session!");
			return false;
		}
		GetLineShopOrderID getLineShopOrderID = new GetLineShopOrderID();
		getLineShopOrderID.accountid = UEDataUtil.MarshalString(session.AccountID, false);
		getLineShopOrderID.roleid = session.CharacterID;
		getLineShopOrderID.game_id = int.Parse(SDKMan.GetInstance().GetGameID());
		getLineShopOrderID.channel_id = int.Parse(SDKMan.GetInstance().GetChannelID());
		getLineShopOrderID.cluster_id = session.NetManager.idZone;
		getLineShopOrderID.goods_id = UEDataUtil.MarshalString(itemid, false);
		session.SendNetData(getLineShopOrderID);
		return true;
	}

	public static void HomeInteraction(int furnitureId, int interactionId, long playerId)
	{
		UEGSC2SHomeInteraction uEGSC2SHomeInteraction = UEGSCmd.CreateC2SCmd(177) as UEGSC2SHomeInteraction;
		uEGSC2SHomeInteraction.furniture_index = furnitureId;
		uEGSC2SHomeInteraction.interaction_index = interactionId;
		uEGSC2SHomeInteraction.roleId = playerId;
		SendGSCmd(uEGSC2SHomeInteraction);
	}

	public static void HomeInteractionEnd()
	{
		UEGSC2SHomeInteractionEnd gsCmd = UEGSCmd.CreateC2SCmd(179) as UEGSC2SHomeInteractionEnd;
		SendGSCmd(gsCmd);
	}

	public static void HomeKickOut()
	{
		UEGSC2SHomeKickOut gsCmd = UEGSCmd.CreateC2SCmd(180) as UEGSC2SHomeKickOut;
		SendGSCmd(gsCmd);
	}

	public static void HorcruxUnlock(uint horcruxId)
	{
		UEGSC2SHorcruxUnlock uEGSC2SHorcruxUnlock = UEGSCmd.CreateC2SCmd(181) as UEGSC2SHorcruxUnlock;
		uEGSC2SHorcruxUnlock.horcruxId = horcruxId;
		SendGSCmd(uEGSC2SHorcruxUnlock);
	}

	public static void HorcruxUpgrade(uint horcruxId)
	{
		UEGSC2SHorcruxUpgrade uEGSC2SHorcruxUpgrade = UEGSCmd.CreateC2SCmd(182) as UEGSC2SHorcruxUpgrade;
		uEGSC2SHorcruxUpgrade.horcruxId = horcruxId;
		SendGSCmd(uEGSC2SHorcruxUpgrade);
	}

	public static void HorcruxBreak(uint horcruxId)
	{
		UEGSC2SHorcruxBreak uEGSC2SHorcruxBreak = UEGSCmd.CreateC2SCmd(183) as UEGSC2SHorcruxBreak;
		uEGSC2SHorcruxBreak.horcruxId = horcruxId;
		SendGSCmd(uEGSC2SHorcruxBreak);
	}

	public static void HorcruxActive(uint horcruxId, bool active)
	{
		UEGSC2SHorcruxActive uEGSC2SHorcruxActive = UEGSCmd.CreateC2SCmd(184) as UEGSC2SHorcruxActive;
		uEGSC2SHorcruxActive.horcruxId = horcruxId;
		if (active)
		{
			uEGSC2SHorcruxActive.activeType = 1;
		}
		else
		{
			uEGSC2SHorcruxActive.activeType = 0;
		}
		SendGSCmd(uEGSC2SHorcruxActive);
	}

	public static void WipeoutWeekTask(int taskId)
	{
		UEGSC2SWipeoutWeekTask uEGSC2SWipeoutWeekTask = UEGSCmd.CreateC2SCmd(187) as UEGSC2SWipeoutWeekTask;
		uEGSC2SWipeoutWeekTask.taskId = taskId;
		SendGSCmd(uEGSC2SWipeoutWeekTask);
	}

	public static void MountEquipSlotUpgrade(int mountId, int slotIndex)
	{
		UEGSC2SMountEquipSlotCultivate uEGSC2SMountEquipSlotCultivate = UEGSCmd.CreateC2SCmd(188) as UEGSC2SMountEquipSlotCultivate;
		uEGSC2SMountEquipSlotCultivate.mountID = mountId;
		uEGSC2SMountEquipSlotCultivate.slot = slotIndex;
		SendGSCmd(uEGSC2SMountEquipSlotCultivate);
	}

	public static void HomeOwnerGetAllGift()
	{
		UEGSC2SHomeOwnerGetAllGift gsCmd = UEGSCmd.CreateC2SCmd(189) as UEGSC2SHomeOwnerGetAllGift;
		SendGSCmd(gsCmd);
	}

	public static void SkillPerfusion(int operation, int skilltype)
	{
		UEGSC2SBloodPerfusionOperation uEGSC2SBloodPerfusionOperation = UEGSCmd.CreateC2SCmd(191) as UEGSC2SBloodPerfusionOperation;
		uEGSC2SBloodPerfusionOperation.op = operation;
		uEGSC2SBloodPerfusionOperation.skill_type = skilltype;
		SendGSCmd(uEGSC2SBloodPerfusionOperation);
	}

	public static void WingQuenchingApply(int wingTid, int pointIndex, int[] elementWing, bool isTypeOnly)
	{
		UEGSC2SWingQuenching uEGSC2SWingQuenching = UEGSCmd.CreateC2SCmd(190) as UEGSC2SWingQuenching;
		uEGSC2SWingQuenching.wingTid = wingTid;
		uEGSC2SWingQuenching.pointIndex = ((pointIndex >= 0) ? pointIndex : 0);
		if (elementWing != null && elementWing.Length == 5)
		{
			for (int i = 0; i < elementWing.Length; i++)
			{
				uEGSC2SWingQuenching.elementWings[i] = elementWing[i];
			}
		}
		else
		{
			for (int j = 0; j < uEGSC2SWingQuenching.elementWings.Length; j++)
			{
				uEGSC2SWingQuenching.elementWings[j] = 0;
			}
		}
		uEGSC2SWingQuenching.isTypeOnly = isTypeOnly;
		SendGSCmd(uEGSC2SWingQuenching);
	}

	public static void WingQuenchingResultConfirm(int wingtid, int pointIndex, bool isSave)
	{
		UEGSC2SWingQuenchingResultConfirm uEGSC2SWingQuenchingResultConfirm = UEGSCmd.CreateC2SCmd(193) as UEGSC2SWingQuenchingResultConfirm;
		uEGSC2SWingQuenchingResultConfirm.isSave = isSave;
		uEGSC2SWingQuenchingResultConfirm.pointIndex = pointIndex;
		uEGSC2SWingQuenchingResultConfirm.wing_tid = wingtid;
		SendGSCmd(uEGSC2SWingQuenchingResultConfirm);
	}

	public static void EnterCamp()
	{
		UEGSC2SENTERCAMP gsCmd = UEGSCmd.CreateC2SCmd(194) as UEGSC2SENTERCAMP;
		SendGSCmd(gsCmd);
	}

	public static void PlayerShare()
	{
		UEGSC2SPlayerShare gsCmd = UEGSCmd.CreateC2SCmd(196) as UEGSC2SPlayerShare;
		SendGSCmd(gsCmd);
	}

	public static void GetTowerLayerInfo(int layer, byte mode)
	{
		UEGSC2SOpenTowerLayer uEGSC2SOpenTowerLayer = UEGSCmd.CreateC2SCmd(195) as UEGSC2SOpenTowerLayer;
		uEGSC2SOpenTowerLayer.layer = layer + 1;
		uEGSC2SOpenTowerLayer.mode = mode;
		SendGSCmd(uEGSC2SOpenTowerLayer);
	}

	public static void GetTowerInfo(byte mode)
	{
		UEGSC2SOpenTower uEGSC2SOpenTower = UEGSCmd.CreateC2SCmd(212) as UEGSC2SOpenTower;
		uEGSC2SOpenTower.mode = mode;
		SendGSCmd(uEGSC2SOpenTower);
	}

	public static void BuyTowerChallengeTime(byte buy_way)
	{
		UEGSC2SBuyTowerChallengeTime uEGSC2SBuyTowerChallengeTime = UEGSCmd.CreateC2SCmd(213) as UEGSC2SBuyTowerChallengeTime;
		uEGSC2SBuyTowerChallengeTime.buy_way = buy_way;
		SendGSCmd(uEGSC2SBuyTowerChallengeTime);
	}

	public static void SendRedPacket(int PacketCount, int PacketAwardSum, byte PacketType, bool UseSubstitution)
	{
		UEGSC2SSendRedPacket uEGSC2SSendRedPacket = UEGSCmd.CreateC2SCmd(200) as UEGSC2SSendRedPacket;
		uEGSC2SSendRedPacket.packet_type = PacketType;
		uEGSC2SSendRedPacket.total_amout = PacketAwardSum;
		uEGSC2SSendRedPacket.total_num = PacketCount;
		uEGSC2SSendRedPacket.use_prop = UseSubstitution;
		SendGSCmd(uEGSC2SSendRedPacket);
	}

	public static void ReceiveRedPacket(uint PacketID)
	{
		UEGSC2SReceiveRedPacket uEGSC2SReceiveRedPacket = UEGSCmd.CreateC2SCmd(201) as UEGSC2SReceiveRedPacket;
		uEGSC2SReceiveRedPacket.packet_id = PacketID;
		SendGSCmd(uEGSC2SReceiveRedPacket);
	}

	public static void RetrieveUnlockedChatSkin()
	{
		UEGSC2SChatSkin gsCmd = UEGSCmd.CreateC2SCmd(198) as UEGSC2SChatSkin;
		SendGSCmd(gsCmd);
	}

	public static void UseChatSkin(int skin_id)
	{
		UEGSC2SUseChatSkin uEGSC2SUseChatSkin = UEGSCmd.CreateC2SCmd(203) as UEGSC2SUseChatSkin;
		uEGSC2SUseChatSkin.skin_id = skin_id;
		SendGSCmd(uEGSC2SUseChatSkin);
	}

	public static void UnlockChatSkinUseItem(int skin_id)
	{
		UEGSC2SChatSkinUseItem uEGSC2SChatSkinUseItem = UEGSCmd.CreateC2SCmd(199) as UEGSC2SChatSkinUseItem;
		uEGSC2SChatSkinUseItem.skin_id = skin_id;
		SendGSCmd(uEGSC2SChatSkinUseItem);
	}

	public static void ChangeProf(int prof, int branch, int gender)
	{
		UEGSC2SSwitchProf uEGSC2SSwitchProf = UEGSCmd.CreateC2SCmd(197) as UEGSC2SSwitchProf;
		uEGSC2SSwitchProf.target_prof = (byte)prof;
		uEGSC2SSwitchProf.target_branch = (byte)branch;
		uEGSC2SSwitchProf.target_gender = (byte)gender;
		SendGSCmd(uEGSC2SSwitchProf);
	}

	public static void ConvertGem(int src_gem_tid, int src_gem_index, int dst_gem_tid, int convert_num)
	{
		UEGSC2SConvertGem uEGSC2SConvertGem = UEGSCmd.CreateC2SCmd(202) as UEGSC2SConvertGem;
		uEGSC2SConvertGem.num = convert_num;
		uEGSC2SConvertGem.src_gem_index = src_gem_index;
		uEGSC2SConvertGem.src_gem_tid = src_gem_tid;
		uEGSC2SConvertGem.dst_gem_tid = dst_gem_tid;
		SendGSCmd(uEGSC2SConvertGem);
	}

	public static void AwakeInfo()
	{
		UEGSC2SAwakeInfo gsCmd = UEGSCmd.CreateC2SCmd(204) as UEGSC2SAwakeInfo;
		SendGSCmd(gsCmd);
	}

	public static void AwakeLucky(int luckyID)
	{
		UEGSC2SAwakeLucky uEGSC2SAwakeLucky = UEGSCmd.CreateC2SCmd(205) as UEGSC2SAwakeLucky;
		uEGSC2SAwakeLucky.LuckyID = luckyID;
		SendGSCmd(uEGSC2SAwakeLucky);
	}

	public static void AwakeStar(int luckyID)
	{
		UEGSC2SAwakeStar uEGSC2SAwakeStar = UEGSCmd.CreateC2SCmd(206) as UEGSC2SAwakeStar;
		uEGSC2SAwakeStar.LuckyID = luckyID;
		SendGSCmd(uEGSC2SAwakeStar);
	}

	public static void AwakeAdvance(int luckyID)
	{
		UEGSC2SAwakeAdvance uEGSC2SAwakeAdvance = UEGSCmd.CreateC2SCmd(207) as UEGSC2SAwakeAdvance;
		uEGSC2SAwakeAdvance.LuckyID = luckyID;
		SendGSCmd(uEGSC2SAwakeAdvance);
	}

	public static void EquipSoulInlay(int equip_index, int soul_index, uint soul_tid)
	{
		UEGSC2SEquipSoulInlay uEGSC2SEquipSoulInlay = UEGSCmd.CreateC2SCmd(208) as UEGSC2SEquipSoulInlay;
		uEGSC2SEquipSoulInlay.packType = 3;
		uEGSC2SEquipSoulInlay.equip_index = (short)equip_index;
		uEGSC2SEquipSoulInlay.soul_index = (short)soul_index;
		uEGSC2SEquipSoulInlay.tid = soul_tid;
		SendGSCmd(uEGSC2SEquipSoulInlay);
	}

	public static void EquipSoulRemove(int equip_index, uint soul_tid)
	{
		UEGSC2SEquipSoulRemove uEGSC2SEquipSoulRemove = UEGSCmd.CreateC2SCmd(209) as UEGSC2SEquipSoulRemove;
		uEGSC2SEquipSoulRemove.packType = 3;
		uEGSC2SEquipSoulRemove.equip_index = (short)equip_index;
		uEGSC2SEquipSoulRemove.tid = soul_tid;
		SendGSCmd(uEGSC2SEquipSoulRemove);
	}

	public static void EquipSoulReinforce(IVTR_TYPE soul_ivtr_type, int slot, uint equip_tid, uint soul_tid)
	{
		UEGSC2SEquipSoulReinforce uEGSC2SEquipSoulReinforce = UEGSCmd.CreateC2SCmd(210) as UEGSC2SEquipSoulReinforce;
		uEGSC2SEquipSoulReinforce.packType = (byte)soul_ivtr_type;
		uEGSC2SEquipSoulReinforce.index = (short)slot;
		uEGSC2SEquipSoulReinforce.equip_tid = equip_tid;
		uEGSC2SEquipSoulReinforce.soul_tid = soul_tid;
		SendGSCmd(uEGSC2SEquipSoulReinforce);
	}

	public static void EquipSoulDecompose(List<UEGSC2SEquipSoulDecompose.decompose_info> lst)
	{
		UEGSC2SEquipSoulDecompose uEGSC2SEquipSoulDecompose = UEGSCmd.CreateC2SCmd(211) as UEGSC2SEquipSoulDecompose;
		uEGSC2SEquipSoulDecompose.Infos = lst;
		SendGSCmd(uEGSC2SEquipSoulDecompose);
	}

	public static void HorcruxLatticeUnlockNode(int horcruxID, int nodeID)
	{
		UEGSC2SHorcruxLatticeNodeUnlock uEGSC2SHorcruxLatticeNodeUnlock = UEGSCmd.CreateC2SCmd(217) as UEGSC2SHorcruxLatticeNodeUnlock;
		uEGSC2SHorcruxLatticeNodeUnlock.horcrux_id = horcruxID;
		uEGSC2SHorcruxLatticeNodeUnlock.node_id = nodeID;
		SendGSCmd(uEGSC2SHorcruxLatticeNodeUnlock);
	}

	public static void HorcruxLatticeUpgradeNode(int horcruxID, int nodeID)
	{
		UEGSC2SHorcruxLatticeUpgradeNode uEGSC2SHorcruxLatticeUpgradeNode = UEGSCmd.CreateC2SCmd(218) as UEGSC2SHorcruxLatticeUpgradeNode;
		uEGSC2SHorcruxLatticeUpgradeNode.horcrux_id = horcruxID;
		uEGSC2SHorcruxLatticeUpgradeNode.node_id = nodeID;
		SendGSCmd(uEGSC2SHorcruxLatticeUpgradeNode);
	}

	public static void HorcruxLatticeWashEdge(int horcruxID, int nodeID, int lockEdge_1_id, int lockEdge_1_color, int lockEdge_2_id, int lockEdge_2_color)
	{
		UEGSC2SHorcruxLatticeWashEdge uEGSC2SHorcruxLatticeWashEdge = UEGSCmd.CreateC2SCmd(219) as UEGSC2SHorcruxLatticeWashEdge;
		uEGSC2SHorcruxLatticeWashEdge.horcrux_id = horcruxID;
		uEGSC2SHorcruxLatticeWashEdge.node_id = nodeID;
		uEGSC2SHorcruxLatticeWashEdge.lock_edge_1_id = ((lockEdge_1_id > 0) ? lockEdge_1_id : 0);
		uEGSC2SHorcruxLatticeWashEdge.lock_edge_color_1 = lockEdge_1_color;
		uEGSC2SHorcruxLatticeWashEdge.lock_edge_2_id = ((lockEdge_2_id > 0) ? lockEdge_2_id : 0);
		uEGSC2SHorcruxLatticeWashEdge.lock_edge_color_2 = lockEdge_2_color;
		SendGSCmd(uEGSC2SHorcruxLatticeWashEdge);
	}

	public static void PlayerPlaying()
	{
		UEGSC2SPlayerPlaying gsCmd = UEGSCmd.CreateC2SCmd(214) as UEGSC2SPlayerPlaying;
		SendGSCmd(gsCmd);
	}

	public static void BuyReturnHonor(int id)
	{
		UEGSC2SBuyReturnHonor uEGSC2SBuyReturnHonor = UEGSCmd.CreateC2SCmd(215) as UEGSC2SBuyReturnHonor;
		uEGSC2SBuyReturnHonor.activeId = id;
		SendGSCmd(uEGSC2SBuyReturnHonor);
	}

	public static void BindPartner(long boundId, int activityId)
	{
		UEGSC2SBindPartner uEGSC2SBindPartner = UEGSCmd.CreateC2SCmd(221) as UEGSC2SBindPartner;
		uEGSC2SBindPartner.bound_rid = boundId;
		uEGSC2SBindPartner.act_id = activityId;
		SendGSCmd(uEGSC2SBindPartner);
	}

	public static void ChaosMazeRegister()
	{
		UEGSC2SChaosMazeEnter gsCmd = UEGSCmd.CreateC2SCmd(216) as UEGSC2SChaosMazeEnter;
		SendGSCmd(gsCmd);
	}

	public static void ChaosMazeLeave()
	{
		UEGSC2SChaosMazeLeave gsCmd = UEGSCmd.CreateC2SCmd(220) as UEGSC2SChaosMazeLeave;
		SendGSCmd(gsCmd);
	}

	public static void EquipAdvance(IVTR_TYPE bagType, ushort index, int tid)
	{
		UEGSC2SEquipAdvance uEGSC2SEquipAdvance = UEGSCmd.CreateC2SCmd(223) as UEGSC2SEquipAdvance;
		if (uEGSC2SEquipAdvance != null)
		{
			uEGSC2SEquipAdvance.location = (byte)bagType;
			uEGSC2SEquipAdvance.equip_index = index;
			uEGSC2SEquipAdvance.equip_tid = tid;
		}
		SendGSCmd(uEGSC2SEquipAdvance);
	}

	public static void EquipTrain(IVTR_TYPE bagType, ushort index, int tid)
	{
		UEGSC2SEquipTrain uEGSC2SEquipTrain = UEGSCmd.CreateC2SCmd(222) as UEGSC2SEquipTrain;
		if (uEGSC2SEquipTrain != null)
		{
			uEGSC2SEquipTrain.location = (byte)bagType;
			uEGSC2SEquipTrain.equip_index = index;
			uEGSC2SEquipTrain.equip_tid = tid;
		}
		SendGSCmd(uEGSC2SEquipTrain);
	}

	public static void MilitaryTitleUpgrade()
	{
		UEGSC2SMilitaryTitleUpgrade gsCmd = UEGSCmd.CreateC2SCmd(224) as UEGSC2SMilitaryTitleUpgrade;
		SendGSCmd(gsCmd);
	}

	public static void MilitaryTitleAdvance()
	{
		UEGSC2SMilitaryTitleAdvance gsCmd = UEGSCmd.CreateC2SCmd(225) as UEGSC2SMilitaryTitleAdvance;
		SendGSCmd(gsCmd);
	}

	public static void MilitaryTitleUnlockMedalSlot(int bigLevel, int medalSlot)
	{
		UEGSC2SMilitaryTitleUnlockMedal uEGSC2SMilitaryTitleUnlockMedal = UEGSCmd.CreateC2SCmd(226) as UEGSC2SMilitaryTitleUnlockMedal;
		if (uEGSC2SMilitaryTitleUnlockMedal != null)
		{
			uEGSC2SMilitaryTitleUnlockMedal.military_big_level = bigLevel;
			uEGSC2SMilitaryTitleUnlockMedal.medal_slot = medalSlot;
		}
		SendGSCmd(uEGSC2SMilitaryTitleUnlockMedal);
	}

	public static void MilitaryTitleInlayMedal(int index, int bigLevel, int medalSlot)
	{
		UEGSC2SMilitaryTitleInlayMedal uEGSC2SMilitaryTitleInlayMedal = UEGSCmd.CreateC2SCmd(227) as UEGSC2SMilitaryTitleInlayMedal;
		if (uEGSC2SMilitaryTitleInlayMedal != null)
		{
			uEGSC2SMilitaryTitleInlayMedal.index = index;
			uEGSC2SMilitaryTitleInlayMedal.military_big_level = bigLevel;
			uEGSC2SMilitaryTitleInlayMedal.medal_slot = medalSlot;
		}
		SendGSCmd(uEGSC2SMilitaryTitleInlayMedal);
	}

	public static void MilitaryTitleUnlayMedal(int bigLevel, int medalSlot)
	{
		UEGSC2SMilitaryTitleUnlayMedal uEGSC2SMilitaryTitleUnlayMedal = UEGSCmd.CreateC2SCmd(228) as UEGSC2SMilitaryTitleUnlayMedal;
		if (uEGSC2SMilitaryTitleUnlayMedal != null)
		{
			uEGSC2SMilitaryTitleUnlayMedal.military_big_level = bigLevel;
			uEGSC2SMilitaryTitleUnlayMedal.medal_slot = medalSlot;
		}
		SendGSCmd(uEGSC2SMilitaryTitleUnlayMedal);
	}

	public static void MilitaryMedalDecompose(ushort[] slots)
	{
		UEGSC2SMilitaryMedalDecompose uEGSC2SMilitaryMedalDecompose = UEGSCmd.CreateC2SCmd(230) as UEGSC2SMilitaryMedalDecompose;
		if (uEGSC2SMilitaryMedalDecompose != null)
		{
			uEGSC2SMilitaryMedalDecompose.num = slots.Length;
			uEGSC2SMilitaryMedalDecompose.slots = slots;
		}
		SendGSCmd(uEGSC2SMilitaryMedalDecompose);
	}

	public static void MilitaryMedalUpgrade(int bigLevel, int index, uint medalTid)
	{
		UEGSC2SMilitaryMedalUpgrade uEGSC2SMilitaryMedalUpgrade = UEGSCmd.CreateC2SCmd(229) as UEGSC2SMilitaryMedalUpgrade;
		if (uEGSC2SMilitaryMedalUpgrade != null)
		{
			uEGSC2SMilitaryMedalUpgrade.big_level = bigLevel;
			uEGSC2SMilitaryMedalUpgrade.index = index;
			uEGSC2SMilitaryMedalUpgrade.medal_tid = (int)medalTid;
		}
		SendGSCmd(uEGSC2SMilitaryMedalUpgrade);
	}

	public static void ReportClientInfo(ClinetRepoprtType type)
	{
		UEGSC2SReportClientInfo uEGSC2SReportClientInfo = UEGSCmd.CreateC2SCmd(231) as UEGSC2SReportClientInfo;
		uEGSC2SReportClientInfo.infoType = (int)type;
		SendGSCmd(uEGSC2SReportClientInfo);
		if (UEGlobal.GetConfig().DebugSet.showClientInfo)
		{
			UEGlobal.ShowNotify("ReportClientInfo: " + type);
		}
	}

	public static void UseTaskDiceItem(int tid, byte location, ushort index)
	{
		UEGSC2STaskDiceItem uEGSC2STaskDiceItem = UEGSCmd.CreateC2SCmd(232) as UEGSC2STaskDiceItem;
		if (uEGSC2STaskDiceItem != null)
		{
			uEGSC2STaskDiceItem.item_tid = tid;
			uEGSC2STaskDiceItem.item_loction = location;
			uEGSC2STaskDiceItem.item_index = index;
		}
		SendGSCmd(uEGSC2STaskDiceItem);
	}

	public static void ServantEquipOp(SERVANT_OP_TYPE opType, int servantId, int servantEquipMask, ushort equipIndex = 0, bool isUseProtectItem = false, int useBlessItemNum = 0)
	{
		UEGSC2SServantEquipOp uEGSC2SServantEquipOp = UEGSCmd.CreateC2SCmd(233) as UEGSC2SServantEquipOp;
		if (uEGSC2SServantEquipOp != null)
		{
			uEGSC2SServantEquipOp.op_type = opType;
			uEGSC2SServantEquipOp.servant_id = servantId;
			uEGSC2SServantEquipOp.servant_equip_mask = servantEquipMask;
			uEGSC2SServantEquipOp.equip_index = equipIndex;
			uEGSC2SServantEquipOp.is_use_protect_item = (isUseProtectItem ? 1 : 0);
			uEGSC2SServantEquipOp.bless_item_num = useBlessItemNum;
		}
		SendGSCmd(uEGSC2SServantEquipOp);
	}

	public static void ServantEquipDecompose(int count, ushort[] slots)
	{
		UEGSC2SServantEquipDecompose uEGSC2SServantEquipDecompose = UEGSCmd.CreateC2SCmd(234) as UEGSC2SServantEquipDecompose;
		if (uEGSC2SServantEquipDecompose != null)
		{
			uEGSC2SServantEquipDecompose.equip_count = count;
			uEGSC2SServantEquipDecompose.slots = slots;
		}
		SendGSCmd(uEGSC2SServantEquipDecompose);
	}

	public static void ApcoalypseBuyTicket(int ticket_num, int ticket_id)
	{
		UEGSC2SApocalypseBuyTicket uEGSC2SApocalypseBuyTicket = UEGSCmd.CreateC2SCmd(238) as UEGSC2SApocalypseBuyTicket;
		if (uEGSC2SApocalypseBuyTicket != null)
		{
			uEGSC2SApocalypseBuyTicket.ticket_num = ticket_num;
			uEGSC2SApocalypseBuyTicket.ticket_tid = ticket_id;
			SendGSCmd(uEGSC2SApocalypseBuyTicket);
		}
	}

	public static void ApcoalypseUseTicket(int ticket_id)
	{
		UEGSC2SApocalypseUseTicket uEGSC2SApocalypseUseTicket = UEGSCmd.CreateC2SCmd(239) as UEGSC2SApocalypseUseTicket;
		if (uEGSC2SApocalypseUseTicket != null)
		{
			uEGSC2SApocalypseUseTicket.ticket_tid = ticket_id;
			SendGSCmd(uEGSC2SApocalypseUseTicket);
		}
	}

	public static void ApcoalypseChooseLayer(int layer)
	{
		UEGSC2SApocalypseChooseLayer uEGSC2SApocalypseChooseLayer = UEGSCmd.CreateC2SCmd(237) as UEGSC2SApocalypseChooseLayer;
		if (uEGSC2SApocalypseChooseLayer != null)
		{
			uEGSC2SApocalypseChooseLayer.instance_layer = layer;
			SendGSCmd(uEGSC2SApocalypseChooseLayer);
		}
	}

	public static void ApcoalypseSpecialBarrierChoose(int grid_index, int condition_index, int condition_type, int instance_tid)
	{
		UEGSC2SApocalypseSpecialBarrierChoose uEGSC2SApocalypseSpecialBarrierChoose = UEGSCmd.CreateC2SCmd(236) as UEGSC2SApocalypseSpecialBarrierChoose;
		if (uEGSC2SApocalypseSpecialBarrierChoose != null)
		{
			uEGSC2SApocalypseSpecialBarrierChoose.instance_tid = instance_tid;
			uEGSC2SApocalypseSpecialBarrierChoose.condition_id = condition_index;
			uEGSC2SApocalypseSpecialBarrierChoose.condition_type = condition_type;
			uEGSC2SApocalypseSpecialBarrierChoose.instance_grid = grid_index;
		}
		SendGSCmd(uEGSC2SApocalypseSpecialBarrierChoose);
	}

	public static void ApcoalypseMovePosition(int grid_index)
	{
		UEGSC2SApocalypseMovePosition uEGSC2SApocalypseMovePosition = UEGSCmd.CreateC2SCmd(240) as UEGSC2SApocalypseMovePosition;
		if (uEGSC2SApocalypseMovePosition != null)
		{
			uEGSC2SApocalypseMovePosition.instance_grid = grid_index;
			SendGSCmd(uEGSC2SApocalypseMovePosition);
		}
	}

	public static void GeneralGrowthOp(UECommonCultivateDef.OpType opType, int storageId, int packId)
	{
		UEGSC2SGeneralGrowthOp uEGSC2SGeneralGrowthOp = UEGSCmd.CreateC2SCmd(235) as UEGSC2SGeneralGrowthOp;
		if (uEGSC2SGeneralGrowthOp != null)
		{
			uEGSC2SGeneralGrowthOp.op_type = (byte)opType;
			uEGSC2SGeneralGrowthOp.lib_id = storageId;
			uEGSC2SGeneralGrowthOp.pack_id = packId;
		}
		SendGSCmd(uEGSC2SGeneralGrowthOp);
	}

	// Claude: Animus activation (C2S 242, needs the gsext server extension; an unpatched server ignores it).
	// type 0 = deactivate, 1 = activate, 2 = query own state, 3 = query state of targetId
	public static void ActiveGeneralGrowth(byte type, int libId, int packId, long targetId = 0L)
	{
		UEGSC2SActiveGeneralGrowth uEGSC2SActiveGeneralGrowth = UEGSCmd.CreateC2SCmd(242) as UEGSC2SActiveGeneralGrowth;
		if (uEGSC2SActiveGeneralGrowth != null)
		{
			uEGSC2SActiveGeneralGrowth.type = type;
			uEGSC2SActiveGeneralGrowth.lib_id = libId;
			uEGSC2SActiveGeneralGrowth.pack_id = packId;
			uEGSC2SActiveGeneralGrowth.target_id = targetId;
			SendGSCmd(uEGSC2SActiveGeneralGrowth);
		}
	}

	public static void TestSendMail(long receiverID, string receiverName, string context, IVTR_TYPE packType, uint itemid, int itemCount)
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			PlayerSendMail playerSendMail = new PlayerSendMail();
			playerSendMail.roleid = session.CharacterID;
			playerSendMail.uclient_sid = 0u;
			playerSendMail.receiver = receiverID;
			playerSendMail.receiver_name = UEDataUtil.MarshalString(receiverName, false);
			playerSendMail.title = UEDataUtil.MarshalString(receiverName, false);
			playerSendMail.context = UEDataUtil.MarshalString(context, false);
			playerSendMail.location = (int)packType;
			playerSendMail.attach_obj_pos = (int)itemid;
			playerSendMail.attach_obj_num = itemCount;
			if (itemCount > 0)
			{
				OctetsStream octetsStream = new OctetsStream();
				octetsStream.marshal(itemid);
				playerSendMail.vdata = octetsStream;
				UEGlobal.ShowNotify(itemid.ToString());
			}
			CmdMailOp(playerSendMail);
		}
	}
}
