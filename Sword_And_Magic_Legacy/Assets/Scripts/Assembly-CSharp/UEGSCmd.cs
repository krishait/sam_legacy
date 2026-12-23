using GNET.Common;

public class UEGSCmd
{
	public ushort idCmd;

	public UEGSCmd(ushort id)
	{
		idCmd = id;
	}

	public virtual OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
		return octetsStreamLE.marshal(idCmd);
	}

	public virtual void UnMarshal(OctetsStreamLE os)
	{
		idCmd = os.unmarshal_ushort();
	}

	public override string ToString()
	{
		return "CMD:" + idCmd;
	}

	public static UEGSCmd CreateC2SCmd(ushort idCmd)
	{
		UEGSCmd result = null;
		switch (idCmd)
		{
		case 0:
			result = new UEGSC2SLogout();
			break;
		case 1:
			result = new UEGSC2SPlayerMove();
			break;
		case 2:
			result = new UEGSC2SSelectTarget();
			break;
		case 3:
			result = new UEGSC2SUnselect();
			break;
		case 4:
			result = new UEGSC2SBackTown();
			break;
		case 12:
			result = new UEGSC2STimeCheck();
			break;
		case 5:
			result = new UEGSC2SNPCSevHello();
			break;
		case 6:
			result = new UEGSC2SNPCSevGetContent();
			break;
		case 7:
			result = new UEGSC2SNPCSevServ();
			break;
		case 8:
			result = new UEGSC2SGetAllData();
			break;
		case 9:
			result = new UEGSC2SCastSkill();
			break;
		case 10:
			result = new UEDebugCmdSend();
			break;
		case 11:
			result = new UEDebugCmdSend();
			break;
		case 13:
			result = new UEGSC2SStopCharge();
			break;
		case 14:
			result = new UEGSC2SQueryObjectInfo();
			break;
		case 100:
			result = new UEGSC2SCureFriendPlayer();
			break;
		case 15:
			result = new UEGSC2SMoveItem();
			break;
		case 16:
			result = new UEGSC2SSwapItem();
			break;
		case 17:
			result = new UEGSC2SMoveMultiItem();
			break;
		case 18:
			result = new UEGSC2SSortInventory();
			break;
		case 19:
			result = new UEGSC2SGetInventoryData();
			break;
		case 20:
			result = new UEGSC2SGetItemInfo();
			break;
		case 21:
			result = new UEGSC2SGetItemInfoList();
			break;
		case 23:
			result = new UEGSC2SDestroyItem();
			break;
		case 29:
			result = new UEGSC2SSetInventorySize();
			break;
		case 30:
			result = new UEGSC2SGetElsePlayerEquip();
			break;
		case 31:
			result = new UEGSC2SItemToMoney();
			break;
		case 32:
			result = new UEGSC2SGatherMatter();
			break;
		case 33:
			result = new UEGSC2SGetExtProp();
			break;
		case 34:
			result = new UEGSC2SPathMoveSegEnd();
			break;
		case 35:
			result = new UEGSC2SPathMoveCheckPoint();
			break;
		case 36:
			result = new UEGSC2SPathMoveQTE();
			break;
		case 40:
			result = new UEGSC2SCreateInstance();
			break;
		case 41:
			result = new UEGSC2SLeaveInstance();
			break;
		case 42:
			result = new UEGSC2SQueryInstancePlayer();
			break;
		case 43:
			result = new UEGSC2SInstanceCreateAck();
			break;
		case 68:
			result = new UEGSC2SPlayerSwitchSkin();
			break;
		case 46:
			result = new UEGSC2SWipeout();
			break;
		case 48:
			result = new UEGSC2SPayAddVital();
			break;
		case 49:
			result = new UEGSC2SGetPlayerEquipDetail();
			break;
		case 50:
			result = new UEGSC2SLearnSkill();
			break;
		case 51:
			result = new UEGSC2SBatchLearnSkill();
			break;
		case 52:
			result = new UEGSC2SActivateRuneSkill();
			break;
		case 53:
			result = new UEGSC2SSwitchBrnach();
			break;
		case 54:
			result = new UEGSC2SResetInstanceTimes();
			break;
		case 55:
			result = new UEGSC2STaskNotify();
			break;
		case 26:
			result = new UEGSC2SReinforce();
			break;
		case 56:
			result = new UEGSC2SResurrect();
			break;
		case 57:
			result = new UEGSC2SRename();
			break;
		case 37:
			result = new UEGSC2STransport();
			break;
		case 103:
			result = new UEGSC2SPlayerUnlockServantShape();
			break;
		case 58:
			result = new UEGSC2SMailOP();
			break;
		case 59:
			result = new UEGSC2SClearFatigue();
			break;
		case 107:
			result = new UEGSC2SMountUnlock();
			break;
		case 110:
			result = new UEGSC2SMountRide();
			break;
		case 108:
			result = new UEGSC2SMountUpgrade();
			break;
		case 109:
			result = new UEGSC2SMountBreak();
			break;
		case 106:
			result = new UEGSC2SServantUpgrade();
			break;
		case 104:
			result = new UEGSC2SSummonServant();
			break;
		case 105:
			result = new UEGSC2SSummonLocationUnlock();
			break;
		case 102:
			result = new UEGSC2SPlayerFeedServant();
			break;
		case 39:
			result = new UEGSC2SLuckyDraw();
			break;
		case 38:
			result = new UEGSC2SQueryLuckyDrawData();
			break;
		case 24:
			result = new UEGSC2SComposeEquip();
			break;
		case 25:
			result = new UEGSC2SDecomposeEquip();
			break;
		case 61:
			result = new UEGSC2SGetMidasInfo();
			break;
		case 62:
			result = new UEGSC2SPlayerMidas();
			break;
		case 63:
			result = new UEGSC2SLeagueOP();
			break;
		case 64:
			result = new UEGSC2SBindPlayerInvite();
			break;
		case 65:
			result = new UEGSC2SBindPlayerInviteRe();
			break;
		case 66:
			result = new UEGSC2SBindPlayerCancel();
			break;
		case 111:
			result = new UEGSC2SSetPVPModel();
			break;
		case 112:
			result = new UEGSC2SQueryPvpLadderData();
			break;
		case 113:
			result = new UEGSC2SQueryPortraitInfo();
			break;
		case 67:
			result = new UEGSC2SPlayerUnlockSkin();
			break;
		case 69:
			result = new UEGSC2SPlayerUnlockEffectLv();
			break;
		case 70:
			result = new UEGSC2SPlayerSwitchEffectLv();
			break;
		case 71:
			result = new UEGSC2SFastShopping();
			break;
		case 114:
			result = new UEGSC2SEnterPVPLadderCombat();
			break;
		case 115:
			result = new UEGSC2SPlayerLeaveOfflineArena();
			break;
		case 116:
			result = new UEGSC2SPlayerChargePvpladderCount();
			break;
		case 60:
			result = new UEGSC2SAuctionOP();
			break;
		case 117:
			result = new UEGSC2SMountTimeLimitActive();
			break;
		case 118:
			result = new UEGSC2SWingUnlock();
			break;
		case 119:
			result = new UEGSC2SWingTrain();
			break;
		case 120:
			result = new UEGSC2SWingUpgrade();
			break;
		case 121:
			result = new UEGSC2SPlayerWing();
			break;
		case 122:
			result = new UEGSC2SWingTimeLimitActive();
			break;
		case 72:
			result = new UEGSC2SAcceptActivityAward();
			break;
		case 123:
			result = new UEGSC2SPlayerExchange();
			break;
		case 73:
			result = new UEGSC2STitleSelect();
			break;
		case 74:
			result = new UEGSC2STitleView();
			break;
		case 75:
			result = new UEGSC2SPayArenaTicket();
			break;
		case 124:
			result = new UEGSC2SLeagueDinnerDonate();
			break;
		case 76:
			result = new UEGSC2SResetArenaRecord();
			break;
		case 77:
			result = new UEGSC2SGemInlay();
			break;
		case 78:
			result = new UEGSC2SGemUnlay();
			break;
		case 79:
			result = new UEGSC2SGemCompose();
			break;
		case 80:
			result = new UEGSC2SUseGiftCard();
			break;
		case 970:
			result = new UEGSC2SLeagueRename();
			break;
		case 125:
			result = new UEGSC2SRefineEquip();
			break;
		case 126:
			result = new UEGSC2SSendFlowers();
			break;
		case 82:
			result = new UEGSC2SBuyVipGift();
			break;
		case 127:
			result = new UEGSC2SGainCompensateExp();
			break;
		case 128:
			result = new UEGSC2SResetPKValue();
			break;
		case 129:
			result = new UEGSC2SActiveServantSkill();
			break;
		case 131:
			result = new UEGSC2SGETBATTLEINFO();
			break;
		case 133:
			result = new UEGSC2SBindItem();
			break;
		case 130:
			result = new UEGSC2SGetLeagueKillerTopList();
			break;
		case 84:
			result = new UEGSC2SBindSpreadCode();
			break;
		case 85:
			result = new UEGSC2SGetSacrificeData();
			break;
		case 86:
			result = new UEGSC2SSacrifice();
			break;
		case 87:
			result = new UEGSC2SReleaseSacrificeHelpInfo();
			break;
		case 132:
			result = new UEGSC2SSwitchBloodSKill();
			break;
		case 134:
			result = new UEGSC2SUIOpenEventNotify();
			break;
		case 101:
			result = new UEGSC2SQuickGoto();
			break;
		case 135:
			result = new UEGSC2SEngaged();
			break;
		case 136:
			result = new UEGSC2SSelectWedding();
			break;
		case 137:
			result = new UEGSC2SGetMarried();
			break;
		case 138:
			result = new UEGSC2SSendInvitation();
			break;
		case 88:
			result = new UEGSC2SRefreshRandomStore();
			break;
		case 139:
			result = new UEGSC2SGOTOCouple();
			break;
		case 89:
			result = new UEGSC2SDuelRequest();
			break;
		case 90:
			result = new UEGSC2SDuelReply();
			break;
		case 92:
			result = new UEGSC2SRefineServant();
			break;
		case 91:
			result = new UEGSC2SOfflineRobot();
			break;
		case 140:
			result = new UEGSC2SMountEquip();
			break;
		case 141:
			result = new UEGSC2SMountUnloadEquip();
			break;
		case 142:
			result = new UEGSC2SMountEquipEmpower();
			break;
		case 143:
			result = new UEGSC2SMountEquipUpgrade();
			break;
		case 144:
			result = new UEGSC2SGainLeagueSkillItem();
			break;
		case 145:
			result = new UEGSC2SGetLeagueSkillItemInfo();
			break;
		case 146:
			result = new UEGSC2SGetCampInfo();
			break;
		case 147:
			result = new UEGSC2SGetCampWarProgress();
			break;
		case 150:
			result = new UEGSC2SGetCampReward();
			break;
		case 148:
			result = new UEGSC2SBindRideInvite();
			break;
		case 149:
			result = new UEGSC2SBindRideInviteReply();
			break;
		case 151:
			result = new UEGSC2SBindRideApply();
			break;
		case 152:
			result = new UEGSC2SBindRideApplyReply();
			break;
		case 153:
			result = new UEGSC2SBindRideCancle();
			break;
		case 154:
			result = new UEGSC2SEnterHome();
			break;
		case 157:
			result = new UEGSC2SHomeAuction();
			break;
		case 155:
			result = new UEGSC2SBloodArenaPlayerReady();
			break;
		case 156:
			result = new UEGSC2SBloodArenaBuffBuy();
			break;
		case 165:
			result = new UEGSC2SBloodArenaWipeOut();
			break;
		case 159:
			result = new UEGSC2SPayBuyBackActivity();
			break;
		case 167:
			result = new UEGSC2SHomeGetHouseInfo();
			break;
		case 168:
			result = new UEGSC2SHomeGetAllHouseInfo();
			break;
		case 171:
			result = new UEGSC2SCancelHouseBid();
			break;
		case 160:
			result = new UEGSC2SClearBuyBackActivity();
			break;
		case 158:
			result = new UEGSC2SUpgradeEquip();
			break;
		case 161:
			result = new UEGSC2SCastingEquip();
			break;
		case 162:
			result = new UEGSC2SConfirmCastingEquip();
			break;
		case 163:
			result = new UEGSC2SBuyFurniture();
			break;
		case 164:
			result = new UEGSC2SPutFurniture();
			break;
		case 27:
			result = new UEGSC2SMergeEquip();
			break;
		case 166:
			result = new UEGSC2SClearOpenServerActivity();
			break;
		case 169:
			result = new UEGSC2SHomeBeginDecoration();
			break;
		case 170:
			result = new UEGSC2SHomeEndDecoration();
			break;
		case 172:
			result = new UEGSC2SHomeInventoryQuery();
			break;
		case 173:
			result = new UEGSC2SNormalHouseBuy();
			break;
		case 175:
			result = new UEGSC2SHomeGetMaid();
			break;
		case 176:
			result = new UEGSC2SHomeActiveMaid();
			break;
		case 174:
			result = new UEGSC2SHomeReleaseRequest();
			break;
		case 178:
			result = new UEGSC2SMainTainMoneyChange();
			break;
		case 177:
			result = new UEGSC2SHomeInteraction();
			break;
		case 179:
			result = new UEGSC2SHomeInteractionEnd();
			break;
		case 180:
			result = new UEGSC2SHomeKickOut();
			break;
		case 181:
			result = new UEGSC2SHorcruxUnlock();
			break;
		case 182:
			result = new UEGSC2SHorcruxUpgrade();
			break;
		case 183:
			result = new UEGSC2SHorcruxBreak();
			break;
		case 184:
			result = new UEGSC2SHorcruxActive();
			break;
		case 185:
			result = new UEGSC2SHomeIndoorUpdate();
			break;
		case 186:
			result = new UEGSC2SHomeLandMarkActive();
			break;
		case 187:
			result = new UEGSC2SWipeoutWeekTask();
			break;
		case 188:
			result = new UEGSC2SMountEquipSlotCultivate();
			break;
		case 189:
			result = new UEGSC2SHomeOwnerGetAllGift();
			break;
		case 192:
			result = new UEGSC2SFurnitureUpgrade();
			break;
		case 191:
			result = new UEGSC2SBloodPerfusionOperation();
			break;
		case 190:
			result = new UEGSC2SWingQuenching();
			break;
		case 193:
			result = new UEGSC2SWingQuenchingResultConfirm();
			break;
		case 194:
			result = new UEGSC2SENTERCAMP();
			break;
		case 196:
			result = new UEGSC2SPlayerShare();
			break;
		case 212:
			result = new UEGSC2SOpenTower();
			break;
		case 195:
			result = new UEGSC2SOpenTowerLayer();
			break;
		case 213:
			result = new UEGSC2SBuyTowerChallengeTime();
			break;
		case 198:
			result = new UEGSC2SChatSkin();
			break;
		case 199:
			result = new UEGSC2SChatSkinUseItem();
			break;
		case 200:
			result = new UEGSC2SSendRedPacket();
			break;
		case 201:
			result = new UEGSC2SReceiveRedPacket();
			break;
		case 203:
			result = new UEGSC2SUseChatSkin();
			break;
		case 197:
			result = new UEGSC2SSwitchProf();
			break;
		case 202:
			result = new UEGSC2SConvertGem();
			break;
		case 204:
			result = new UEGSC2SAwakeInfo();
			break;
		case 205:
			result = new UEGSC2SAwakeLucky();
			break;
		case 206:
			result = new UEGSC2SAwakeStar();
			break;
		case 207:
			result = new UEGSC2SAwakeAdvance();
			break;
		case 208:
			result = new UEGSC2SEquipSoulInlay();
			break;
		case 209:
			result = new UEGSC2SEquipSoulRemove();
			break;
		case 211:
			result = new UEGSC2SEquipSoulDecompose();
			break;
		case 210:
			result = new UEGSC2SEquipSoulReinforce();
			break;
		case 217:
			result = new UEGSC2SHorcruxLatticeNodeUnlock();
			break;
		case 218:
			result = new UEGSC2SHorcruxLatticeUpgradeNode();
			break;
		case 219:
			result = new UEGSC2SHorcruxLatticeWashEdge();
			break;
		case 214:
			result = new UEGSC2SPlayerPlaying();
			break;
		case 215:
			result = new UEGSC2SBuyReturnHonor();
			break;
		case 216:
			result = new UEGSC2SChaosMazeEnter();
			break;
		case 220:
			result = new UEGSC2SChaosMazeLeave();
			break;
		case 221:
			result = new UEGSC2SBindPartner();
			break;
		case 223:
			result = new UEGSC2SEquipAdvance();
			break;
		case 222:
			result = new UEGSC2SEquipTrain();
			break;
		case 224:
			result = new UEGSC2SMilitaryTitleUpgrade();
			break;
		case 225:
			result = new UEGSC2SMilitaryTitleAdvance();
			break;
		case 226:
			result = new UEGSC2SMilitaryTitleUnlockMedal();
			break;
		case 227:
			result = new UEGSC2SMilitaryTitleInlayMedal();
			break;
		case 228:
			result = new UEGSC2SMilitaryTitleUnlayMedal();
			break;
		case 229:
			result = new UEGSC2SMilitaryMedalUpgrade();
			break;
		case 230:
			result = new UEGSC2SMilitaryMedalDecompose();
			break;
		case 231:
			result = new UEGSC2SReportClientInfo();
			break;
		case 232:
			result = new UEGSC2STaskDiceItem();
			break;
		case 233:
			result = new UEGSC2SServantEquipOp();
			break;
		case 234:
			result = new UEGSC2SServantEquipDecompose();
			break;
		case 238:
			result = new UEGSC2SApocalypseBuyTicket();
			break;
		case 237:
			result = new UEGSC2SApocalypseChooseLayer();
			break;
		case 240:
			result = new UEGSC2SApocalypseMovePosition();
			break;
		case 242:
			result = new UEGSC2SActiveGeneralGrowth();
			break;
		case 235:
			result = new UEGSC2SGeneralGrowthOp();
			break;
		case 236:
			result = new UEGSC2SApocalypseSpecialBarrierChoose();
			break;
		case 239:
			result = new UEGSC2SApocalypseUseTicket();
			break;
		}
		return result;
	}

	public static UEGSCmd CreateS2CCmd(ushort idCmd)
	{
		UEGSCmd result = null;
		switch (idCmd)
		{
		case 0:
			result = new UEGSS2CPlayerInfo();
			break;
		case 2:
			result = new UEGSS2CPlayerInfoList();
			break;
		case 1:
			result = new UEGSS2CWorldStatus();
			break;
		case 3:
			result = new UEGSS2CSelfInfo();
			break;
		case 4:
			result = new UEGSS2CNPCInfoList();
			break;
		case 5:
			result = new UEGSS2CMatterInfoList();
			break;
		case 6:
			result = new UEGSS2CNPCEnterSlice();
			break;
		case 7:
			result = new UEGSS2CPlayerEnterSlice();
			break;
		case 8:
			result = new UEGSS2CLeaveSlice();
			break;
		case 9:
			result = new UEGSS2CNotifyHostPos();
			break;
		case 10:
			result = new UEGSS2CObjectMove();
			break;
		case 11:
			result = new UEGSS2CNPCEnterWorld();
			break;
		case 12:
			result = new UEGSS2CPlayerEnterWorld();
			break;
		case 13:
			result = new UEGSS2CMatterEnterWorld();
			break;
		case 14:
			result = new UEGSS2CObjectLeaveWorld();
			break;
		case 15:
			result = new UEGSS2CNPCDied();
			break;
		case 16:
			result = new UEGSS2CObjectDisappear();
			break;
		case 17:
			result = new UEGSS2CObjectStartAttack();
			break;
		case 18:
			result = new UEGSS2CHostStopAttack();
			break;
		case 19:
			result = new UEGSS2CAggressiveNotify();
			break;
		case 20:
			result = new UEGSS2CErrorMessage();
			break;
		case 21:
			result = new UEGSS2CPlayerEquipmentHide();
			break;
		case 22:
			result = new UEGSS2CPlayerDied();
			break;
		case 23:
			result = new UEGSS2CHostDied();
			break;
		case 24:
			result = new UEGSS2CPlayerRevive();
			break;
		case 25:
			result = new UEGSS2CMatterPickup();
			break;
		case 26:
			result = new UEGSS2CObjectSneak();
			break;
		case 78:
			result = new UEGSS2CPickupMoney();
			break;
		case 79:
			result = new UEGSS2CPickupItem();
			break;
		case 27:
			result = new UEGSS2CPlayerInfo0();
			break;
		case 28:
			result = new UEGSS2CNPCInfo0();
			break;
		case 29:
			result = new UEGSS2COutofSightList();
			break;
		case 30:
			result = new UEGSS2CObjectStopMove();
			break;
		case 31:
			result = new UEGSS2CReceiveExp();
			break;
		case 33:
			result = new UEGSS2CLevelUp();
			break;
		case 34:
			result = new UEGSS2CSelfInfo0();
			break;
		case 35:
			result = new UEGSS2CUnselect();
			break;
		case 36:
			result = new UEGSS2CSelectTarget();
			break;
		case 37:
			result = new UEGSS2COwnExtProp();
			break;
		case 38:
			result = new UEGSS2CObjectChangeShape();
			break;
		case 42:
			result = new UEGSS2CObjPerformSkill();
			break;
		case 45:
			result = new UEGSS2CObjBeAttacked();
			break;
		case 40:
			result = new UEGSS2CHostSkillData();
			break;
		case 41:
			result = new UEGSS2CHostLearnSkill();
			break;
		case 44:
			result = new UEGSS2CStopSkill();
			break;
		case 39:
			result = new UEGSS2CServerTimeStamp();
			break;
		case 43:
			result = new UEGSS2CInterruptSkill();
			break;
		case 47:
			result = new UEGSS2CSkillMoveNotify();
			break;
		case 53:
			result = new UEGSS2CCoolDownData();
			break;
		case 54:
			result = new UEGSS2CSetCoolDown();
			break;
		case 55:
			result = new UEGSS2CSubObjInfoList();
			break;
		case 57:
			result = new UEGSS2CSubObjEnterWorld();
			break;
		case 56:
			result = new UEGSS2CSubObjEnterSlice();
			break;
		case 48:
			result = new UEGSS2CSkillCastError();
			break;
		case 58:
			result = new UEGSS2CHostNotifySeal();
			break;
		case 59:
			result = new UEGSS2CHostDispelSeal();
			break;
		case 60:
			result = new UEGSS2CObjetSealChange();
			break;
		case 61:
			result = new UEGSS2CUpdateBuffVisualState();
			break;
		case 63:
			result = new UEGSS2CNpcInfoChange();
			break;
		case 64:
			result = new UEGSS2CNpcInfoChange2();
			break;
		case 65:
			result = new UEGSS2CNpcStrongFactorChange();
			break;
		case 143:
			result = new UEGSS2CHostEnterSanctuary();
			break;
		case 144:
			result = new UEGSS2CHostLeaveSanctuary();
			break;
		case 200:
			result = new UEGSS2CPlayerCureStart();
			break;
		case 201:
			result = new UEGSS2CPlayerCureStop();
			break;
		case 205:
			result = new UEGSS2CPlayerEnterSpecState();
			break;
		case 67:
			result = new UEGSS2CUpdateSelfSpeed();
			break;
		case 206:
			result = new UEGSS2CPlayerLeaveSpecState();
			break;
		case 49:
			result = new UEGSS2CSubObjTakeEffect();
			break;
		case 70:
			result = new UEGSS2CMoveItem();
			break;
		case 77:
			result = new UEGSS2CObtainItem();
			break;
		case 71:
			result = new UEGSS2CSwapItem();
			break;
		case 72:
			result = new UEGSS2CMoveMultiItem();
			break;
		case 74:
			result = new UEGSS2CSortInventory();
			break;
		case 73:
			result = new UEGSS2CSelfItemInfo();
			break;
		case 75:
			result = new UEGSS2CSelfInventoryData();
			break;
		case 76:
			result = new UEGSS2CSelfInventoryDetailData();
			break;
		case 86:
			result = new UEGSS2CUnlockInventorySlot();
			break;
		case 87:
			result = new UEGSS2CPlayerEquipDetail();
			break;
		case 88:
			result = new UEGSS2CEquipData();
			break;
		case 89:
			result = new UEGSS2CEquipInfoChanged();
			break;
		case 90:
			result = new UEGSS2CPlayerChangeInventorySize();
			break;
		case 84:
			result = new UEGSS2CSpendMoney();
			break;
		case 85:
			result = new UEGSS2CPlayerDropItem();
			break;
		case 91:
			result = new UEGSS2CPlayerGatherOpStart();
			break;
		case 92:
			result = new UEGSS2CPlayerGatherOpStop();
			break;
		case 93:
			result = new UEGSS2CPlayerGatherEnd();
			break;
		case 94:
			result = new UEGSS2CMineStatusNotify();
			break;
		case 95:
			result = new UEGSS2CDynRegionInfo();
			break;
		case 96:
			result = new UEGSS2CDynRegionChgInfo();
			break;
		case 97:
			result = new UEGSS2CPlayerPathmoveStart();
			break;
		case 98:
			result = new UEGSS2CPlayerPathmoveSegmentEnd();
			break;
		case 99:
			result = new UEGSS2CPlayerPathmoveCorrect();
			break;
		case 50:
			result = new UEGSS2CObjectBuffNotify();
			break;
		case 51:
			result = new UEGSS2CObjectBuffTakeEffect();
			break;
		case 52:
			result = new UEGSS2CPlayerExtraSkill();
			break;
		case 202:
			result = new UEGSS2CObjectFightBubbleNotify();
			break;
		case 203:
			result = new UEGSS2CBossBreakNotify();
			break;
		case 100:
			result = new UEGSS2CInstanceCreateResult();
			break;
		case 101:
			result = new UEGSS2CInstanceCreateAsk();
			break;
		case 102:
			result = new UEGSS2CInstanceCreateNotify();
			break;
		case 103:
			result = new UEGSS2CInstanceEnterResult();
			break;
		case 104:
			result = new UEGSS2CInstanceLeaveTimeNotify();
			break;
		case 105:
			result = new UEGSS2CInstanceAward();
			break;
		case 106:
			result = new UEGSS2CInstanceEnterFirstTime();
			break;
		case 107:
			result = new UEGSS2CPlayerInstanceInfo();
			break;
		case 108:
			result = new UEGSS2CInstanceGrade();
			break;
		case 109:
			result = new UEGSS2CPlayerInstanceGradesData();
			break;
		case 110:
			result = new UEGSS2CPlayerInstanceTimesData();
			break;
		case 111:
			result = new UEGSS2CInstanceWipeoutRe();
			break;
		case 46:
			result = new UEGSS2CObjectBeHurt();
			break;
		case 204:
			result = new UEGSS2CPlayerQTENotify();
			break;
		case 207:
			result = new UEGSS2CPlayerSkinData();
			break;
		case 208:
			result = new UEGSS2CPlayerUnlockSkin();
			break;
		case 209:
			result = new UEGSS2CPlayerSwitchSkinRe();
			break;
		case 115:
			result = new UEGSS2CTaskList();
			break;
		case 117:
			result = new UEGSS2CTaskDeliverExp();
			break;
		case 118:
			result = new UEGSS2CDeliverMoney();
			break;
		case 119:
			result = new UEGSS2CTaskDeliverReputation();
			break;
		case 116:
			result = new UEGSS2CTaskVARData();
			break;
		case 120:
			result = new UEGSS2CBatchLearnSkillRe();
			break;
		case 121:
			result = new UEGSS2CActivateRuneSkillRe();
			break;
		case 122:
			result = new UEGSS2CSwitchBranchRe();
			break;
		case 123:
			result = new UEGSS2CBranchData();
			break;
		case 124:
			result = new UEGSS2CHostBindCash();
			break;
		case 220:
			result = new UEGSS2CGetOwnbindCash();
			break;
		case 125:
			result = new UEGSS2CHostCash();
			break;
		case 112:
			result = new UEGSS2CPlayerInTeam();
			break;
		case 127:
			result = new UEGSS2CPlayerReinforceResult();
			break;
		case 128:
			result = new UEGSS2CPlayerRename();
			break;
		case 126:
			result = new UEGSS2CGetHostMoney();
			break;
		case 32:
			result = new UEGSS2CHostExp();
			break;
		case 137:
			result = new UEGSS2CPlayerAchievementPoint();
			break;
		case 210:
			result = new UEGSS2CPlayerChangeServantShape();
			break;
		case 129:
			result = new UEGSS2CPlayerFightValue();
			break;
		case 130:
			result = new UEGSS2CPlayerBroadFightValue();
			break;
		case 211:
			result = new UEGSS2CServantData();
			break;
		case 212:
			result = new UEGSS2CServantInfoChange();
			break;
		case 213:
			result = new UEGSS2CServantGainExp();
			break;
		case 214:
			result = new UEGSS2CServantPayback();
			break;
		case 215:
			result = new UEGSS2CServantUnlockSummonLocationRe();
			break;
		case 216:
			result = new UEGSS2CServantSummonRe();
			break;
		case 217:
			result = new UEGSS2CServantUpgradeRe();
			break;
		case 218:
			result = new UEGSS2CServantUnlockShape();
			break;
		case 219:
			result = new UEGSS2CRefineServantRe();
			break;
		case 138:
			result = new UEGSS2CPlayerReputation();
			break;
		case 139:
			result = new UEGSS2CPlayerReputationChange();
			break;
		case 141:
			result = new UEGSS2CAccountReputation();
			break;
		case 142:
			result = new UEGSS2CAccountReputationChange();
			break;
		case 222:
			result = new UEGSS2CVitalInfo();
			break;
		case 225:
			result = new UEGSS2CMountInfo();
			break;
		case 258:
			result = new UEGSS2CMountUnlock();
			break;
		case 226:
			result = new UEGSS2CMountUpgrade();
			break;
		case 227:
			result = new UEGSS2CMountBreak();
			break;
		case 228:
			result = new UEGSS2CMountRide();
			break;
		case 145:
			result = new UEGSS2CLuckyDrawData();
			break;
		case 146:
			result = new UEGSS2CLuckyDrawResult();
			break;
		case 147:
			result = new UEGSS2CEquipCompose();
			break;
		case 148:
			result = new UEGSS2CEquipDecompose();
			break;
		case 230:
			result = new UEGSS2CMidasInfo();
			break;
		case 231:
			result = new UEGSS2CMidasGetMoney();
			break;
		case 223:
			result = new UEGSS2CVIPInfo();
			break;
		case 232:
			result = new UEGSS2CPlayerBindInvite();
			break;
		case 233:
			result = new UEGSS2CPlayerBindInviteRe();
			break;
		case 234:
			result = new UEGSS2CPlayerBindStart();
			break;
		case 235:
			result = new UEGSS2CPlayerBindStop();
			break;
		case 236:
			result = new UEGSS2CPlayerSetForceAttackRe();
			break;
		case 237:
			result = new UEGSS2CPlayerInvaderState();
			break;
		case 238:
			result = new UEGSS2CPvpLadderChallengeData();
			break;
		case 149:
			result = new UEGSS2CHostResurrectInfo();
			break;
		case 239:
			result = new UEGSS2CPlayerPortraitInfo();
			break;
		case 150:
			result = new UEGSS2CPlayerUnlockEffectLVLRe();
			break;
		case 151:
			result = new UEGSS2CPlayerSwitchEffectLVLRe();
			break;
		case 240:
			result = new UEGSS2CPvpladderCombatOpen();
			break;
		case 241:
			result = new UEGSS2CPvpladderChallengeAward();
			break;
		case 131:
			result = new UEGSS2CPK_LEVEL_NOTIFY();
			break;
		case 132:
			result = new UEGSS2CPK_VALUE_NOTIFY();
			break;
		case 152:
			result = new UEGSS2CENABLE_FREE_PVP_MODE();
			break;
		case 153:
			result = new UEGSS2CInstanceEVATimeOut();
			break;
		case 154:
			result = new UEGSS2CFastShoppingRE();
			break;
		case 242:
			result = new UEGSS2CLeagueInfoNotify();
			break;
		case 156:
			result = new UEGSS2CArenaResult();
			break;
		case 155:
			result = new UEGSS2CArenaStart();
			break;
		case 157:
			result = new UEGSS2CItemToMoney();
			break;
		case 158:
			result = new UEGSS2CCameraCtrlStart();
			break;
		case 159:
			result = new UEGSS2CTransport_RE();
			break;
		case 244:
			result = new UEGSS2CMount_Time_Limit_Active();
			break;
		case 251:
			result = new UEGSS2CPlayerExtProp();
			break;
		case 252:
			result = new UEGSS2CPlayerInfoForObserve();
			break;
		case 161:
			result = new UEGSS2CFatigueInfo();
			break;
		case 245:
			result = new UEGSS2CWingInfo();
			break;
		case 246:
			result = new UEGSS2CWingTrain_Re();
			break;
		case 247:
			result = new UEGSS2CWingUpgrade_Re();
			break;
		case 249:
			result = new UEGSS2CWing_Time_Limit_Active();
			break;
		case 248:
			result = new UEGSS2CPlayerWing();
			break;
		case 160:
			result = new UEGSS2CActivityAwardInfo();
			break;
		case 250:
			result = new UEGSS2CLongCoolDown();
			break;
		case 253:
			result = new UEGSS2CSetLongCoolDown();
			break;
		case 133:
			result = new UEGSS2CTitleList();
			break;
		case 134:
			result = new UEGSS2CPlayerAddTitle();
			break;
		case 135:
			result = new UEGSS2CPlayerDelTitle();
			break;
		case 136:
			result = new UEGSS2CPlayerChangeTitle();
			break;
		case 163:
			result = new UEGSS2CLeagueFreeWarInfo();
			break;
		case 164:
			result = new UEGSS2CLeagueFreeWarResult();
			break;
		case 167:
			result = new UEGSS2CLEAGUE_ACTIVITY_EXP();
			break;
		case 165:
			result = new UEGSS2CLEAGUE_FREEWAR_SELF();
			break;
		case 243:
			result = new UEGSS2CScenePKMask();
			break;
		case 162:
			result = new UEGSS2CArenaInfo();
			break;
		case 329:
			result = new UEGSS2CWingQuenchRe();
			break;
		case 330:
			result = new UEGSS2CWingQuenchResultConfirmRe();
			break;
		case 168:
			result = new UEGSS2CLeagueDinnerInfo();
			break;
		case 166:
			result = new UEGSS2CInstanceBattleInfo();
			break;
		case 255:
			result = new UEGSS2CGemInlayResult();
			break;
		case 256:
			result = new UEGSS2CGemRemoveResult();
			break;
		case 257:
			result = new UEGSS2CGemComposeResult();
			break;
		case 169:
			result = new UEGSS2CPlayerBeHealed();
			break;
		case 170:
			result = new UEGSS2CNotifyHealer();
			break;
		case 171:
			result = new UEGSS2CObjectIsInvalid();
			break;
		case 259:
			result = new UEGSS2CRefineResult();
			break;
		case 221:
			result = new UEGSS2CSceneVarUpdate();
			break;
		case 260:
			result = new UEGSS2CReceiveFlowers();
			break;
		case 261:
			result = new UEGSS2CCompensateExpInfo();
			break;
		case 172:
			result = new UEGSS2CAcceptChargeAwardResult();
			break;
		case 174:
			result = new UEGSS2CBattleBriefInfo();
			break;
		case 175:
			result = new UEGSS2CBattleStart();
			break;
		case 176:
			result = new UEGSS2CBattleResult();
			break;
		case 177:
			result = new UEGSS2CLeagueKillerTopList();
			break;
		case 182:
			result = new UEGSS2CLeagueBossActivityInfo();
			break;
		case 183:
			result = new UEGSS2CLeagueBossActivityResult();
			break;
		case 180:
			result = new UEGSS2CChaosWarStart();
			break;
		case 181:
			result = new UEGSS2CChaosWarResult();
			break;
		case 178:
			result = new UEGSS2CSacrifiteData();
			break;
		case 179:
			result = new UEGSS2CSacrifiteRe();
			break;
		case 184:
			result = new UEGSS2CChaosWarInfo();
			break;
		case 262:
			result = new UEGSS2CSpareBloodSkills();
			break;
		case 185:
			result = new UEGSS2CPlayerCruiseStart();
			break;
		case 186:
			result = new UEGSS2CPlayerCruisePos();
			break;
		case 187:
			result = new UEGSS2CPlayerCruiseEnd();
			break;
		case 188:
			result = new UEGSS2CRandomStoreData();
			break;
		case 189:
			result = new UEGSS2CArenaKillInfo();
			break;
		case 190:
			result = new UEGSS2CBattleKillInfo();
			break;
		case 191:
			result = new UEGSS2CDuelRecvRequest();
			break;
		case 192:
			result = new UEGSS2CDuelRejectRequest();
			break;
		case 193:
			result = new UEGSS2CDuelPrepare();
			break;
		case 194:
			result = new UEGSS2CDuelCancel();
			break;
		case 195:
			result = new UEGSS2CDuelStart();
			break;
		case 196:
			result = new UEGSS2CElseDuelStart();
			break;
		case 197:
			result = new UEGSS2CDuelResult();
			break;
		case 198:
			result = new UEGSS2CDuelBroadcastInfo();
			break;
		case 263:
			result = new UEGSS2CMountEquipResult();
			break;
		case 264:
			result = new UEGSS2CMountUnloadEquipResult();
			break;
		case 265:
			result = new UEGSS2CMountEquipAllInfo();
			break;
		case 266:
			result = new UEGSS2CGainLeagueSkillItemRe();
			break;
		case 267:
			result = new UEGSS2CGetLeagueSkillItemInfoRe();
			break;
		case 268:
			result = new UEGSS2CMountEquipEmpowerResult();
			break;
		case 269:
			result = new UEGSS2CMountEquipUpgradeResult();
			break;
		case 270:
			result = new UEGSS2CBROADBECOMECOUPLE();
			break;
		case 271:
			result = new UEGSS2CCampWarPrepare();
			break;
		case 272:
			result = new UEGSS2CCampWarProgress();
			break;
		case 273:
			result = new UEGSS2CCampWarPVPPoint();
			break;
		case 275:
			result = new UEGSS2CPlyaerBindRideInvite();
			break;
		case 276:
			result = new UEGSS2CPlyaerBindRideInviteReply();
			break;
		case 277:
			result = new UEGSS2CPlyaerBindRideJoin();
			break;
		case 278:
			result = new UEGSS2CPlyaerBindRideApply();
			break;
		case 279:
			result = new UEGSS2CPlyaerBindRideApplyReply();
			break;
		case 281:
			result = new UEGSS2CPlyaerBindRideLeave();
			break;
		case 280:
			result = new UEGSS2CPlayerInfoChange();
			break;
		case 274:
			result = new UEGSS2CServerStageChange();
			break;
		case 282:
			result = new UEGSS2COfflineRobot();
			break;
		case 283:
			result = new UEGSS2CCampWarSelfInfo();
			break;
		case 284:
			result = new UEGSS2CExchangeLimitItemInfo();
			break;
		case 285:
			result = new UEGSS2CGainCampRewardItemRe();
			break;
		case 290:
			result = new UEGSS2CBloodArenaBuffChoose();
			break;
		case 301:
			result = new UEGSS2CBloodArenaPASSDATA();
			break;
		case 302:
			result = new UEGSS2CBloodPlayerNotLogin();
			break;
		case 288:
			result = new UEGSS2CBloodArenaStart();
			break;
		case 293:
			result = new UEGSS2CBloodBuffBuy();
			break;
		case 289:
			result = new UEGSS2CBloodArenaResult();
			break;
		case 287:
			result = new UEGSS2CBloodArenaBrief_info();
			break;
		case 286:
			result = new UEGSS2CBloodArenaKillInfo();
			break;
		case 303:
			result = new UEGSS2CHomeGetHouseInfoRE();
			break;
		case 304:
			result = new UEGSS2CHomeGetAllHouseInfoRe();
			break;
		case 306:
			result = new UEGSS2CHomeCancelBidRe();
			break;
		case 307:
			result = new UEGSS2CHostHomeInfoSync();
			break;
		case 308:
			result = new UEGSS2CHomeInvertoryQueryRe();
			break;
		case 309:
			result = new UEGSS2CHomeNormalHouseBuyRe();
			break;
		case 291:
			result = new UEGSS2CSyncHouseInfo();
			break;
		case 292:
			result = new UEGSS2CHomeAcutionRe();
			break;
		case 295:
			result = new UEGSS2CBuyBackActivityInfo();
			break;
		case 294:
			result = new UEGSS2CUpgradeEquipRe();
			break;
		case 296:
			result = new UEGSS2CCastingEquipRe();
			break;
		case 297:
			result = new UEGSS2CBuyFurnitureRe();
			break;
		case 298:
			result = new UEGSS2CPutFurnitureRe();
			break;
		case 299:
			result = new UEGSS2CSyncFurnitureInfo();
			break;
		case 300:
			result = new UEGSS2CMegreEquipmentResutl();
			break;
		case 995:
			result = new UEGSS2CPlayerCompetitionInfo();
			break;
		case 305:
			result = new UEGSS2CHomeBeginDecorationRe();
			break;
		case 311:
			result = new UEGSS2CHomeGetMaidRe();
			break;
		case 312:
			result = new UEGSS2CHomeActiveMaidRe();
			break;
		case 310:
			result = new UEGSS2CHomeReleaseRe();
			break;
		case 314:
			result = new UEGSS2CHomeMainTainChangeMoneyRe();
			break;
		case 313:
			result = new UEGSS2CHomeInteractionRe();
			break;
		case 315:
			result = new UEGSS2CHomeInteractionEndRe();
			break;
		case 316:
			result = new UEGSS2CHorcruxInfo();
			break;
		case 317:
			result = new UEGSS2CHorcruxUnlockRe();
			break;
		case 318:
			result = new UEGSS2CHorcruxUpgrade();
			break;
		case 319:
			result = new UEGSS2CHorcruxBreak();
			break;
		case 320:
			result = new UEGSS2CHorcruxActiveRe();
			break;
		case 321:
			result = new UEGSS2CHomeIndoorUpdateRe();
			break;
		case 322:
			result = new UEGSS2CHomeLandMarkActiveRe();
			break;
		case 323:
			result = new UEGSS2CWIPEOUTTASKINFO();
			break;
		case 324:
			result = new UEGSS2CMountEquipSlotCultivateRe();
			break;
		case 325:
			result = new UEGSS2CHomeVistorGatherResult();
			break;
		case 326:
			result = new UEGSS2CHomeOwnerObtainResult();
			break;
		case 328:
			result = new UEGSS2CFurnitureUpgradeRe();
			break;
		case 327:
			result = new UEGSS2CBloodPerfusionInfo();
			break;
		case 332:
			result = new UEGSS2CBloodPerfusionInfoAll();
			break;
		case 331:
			result = new UEGSS2CCampWarCampInfoRe();
			break;
		case 333:
			result = new UEGSS2CTowerRe();
			break;
		case 334:
			result = new UEGSS2CTowerLayerRe();
			break;
		case 349:
			result = new UEGSS2CBuyTowerChallengeTimeRe();
			break;
		case 337:
			result = new UEGSS2CSendRedPacket_Re();
			break;
		case 338:
			result = new UEGSS2CReceiveRedPacket_Re();
			break;
		case 336:
			result = new UEGSS2CChatSkin_RE();
			break;
		case 340:
			result = new UEGSS2CUseChatSkin_RE();
			break;
		case 339:
			result = new UEGSS2CGemConvert_Re();
			break;
		case 335:
			result = new UEGSS2CSwitchProf_Re();
			break;
		case 341:
			result = new UEGSS2CAwakeInfo_Re();
			break;
		case 342:
			result = new UEGSS2CAwakeLucky_Re();
			break;
		case 343:
			result = new UEGSS2CAwakeStar_Re();
			break;
		case 344:
			result = new UEGSS2CAwakeAdvance_Re();
			break;
		case 345:
			result = new UEGSS2CEquipSoulInlay_Re();
			break;
		case 346:
			result = new UEGSS2CEquipSoulRemove_Re();
			break;
		case 347:
			result = new UEGSS2CEquipSoulReinforce_Re();
			break;
		case 348:
			result = new UEGSS2CEquipSoulDecompose_Re();
			break;
		case 350:
			result = new UEGSS2CInstanceItemDrop();
			break;
		case 354:
			result = new UEGSS2CPlayerTransformInstInfo();
			break;
		case 355:
			result = new UEGSS2CPlayerTransformKillInfo();
			break;
		case 353:
			result = new UEGSS2CPlayerTransformInstResult();
			break;
		case 352:
			result = new UEGSS2CPlayerTransformInstStart();
			break;
		case 359:
			result = new UEGSS2CHorcruxLatticeInfo();
			break;
		case 358:
			result = new UEGSS2CHorcruxLattice_Re();
			break;
		case 356:
			result = new UEGSS2CReturnHonorInfo();
			break;
		case 357:
			result = new UEGSS2CReturnIntegral();
			break;
		case 360:
			result = new UEGSS2CReturnStatus();
			break;
		case 362:
			result = new UEGSS2CEquipAdvanceRe();
			break;
		case 361:
			result = new UEGSS2CEquipTrainRe();
			break;
		case 363:
			result = new UEGSS2CGetHostMedalInfo();
			break;
		case 364:
			result = new UEGSS2CMilitaryTitleUpgradeRe();
			break;
		case 365:
			result = new UEGSS2CMilitaryTitleAdvanceRe();
			break;
		case 366:
			result = new UEGSS2CMilitaryTitleUnlockMedalRe();
			break;
		case 367:
			result = new UEGSS2CMilitaryTitleChange();
			break;
		case 368:
			result = new UEGSS2CMilitaryTitleInlayMedalRe();
			break;
		case 369:
			result = new UEGSS2CMilitaryTitleUnlayMedalRe();
			break;
		case 370:
			result = new UEGSS2CMilitaryMedalUpgradeRe();
			break;
		case 371:
			result = new UEGSS2CMilitaryMedalDecomposeRe();
			break;
		case 372:
			result = new UEGSS2CUseItemRe();
			break;
		case 373:
			result = new UEGSS2CServantEquipOpRe();
			break;
		case 374:
			result = new UEGSS2CServantEquipDecomposeRe();
			break;
		case 375:
			result = new UEGSS2CGeneralGrowthOpRe();
			break;
		case 376:
			result = new UEGSS2CGeneralGrowthInfo();
			break;
		case 377:
			result = new UEGSS2CApocalypseMazeInfo();
			break;
		case 378:
			result = new UEGSS2CApocalypseMazeRe();
			break;
		case 379:
			result = new UEGSS2CApocalypseMazeDrop();
			break;
		case 380:
			result = new UEGSS2CSendDetailFightValue();
			break;
		case 381:
			result = new UEGSS2CSelfBaseProp();
			break;
		case 382:
			result = new UEGSS2CActiveGeneralGrowthRe();
			break;
		}
		return result;
	}
}
