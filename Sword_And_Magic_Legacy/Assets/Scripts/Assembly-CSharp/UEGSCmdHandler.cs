using System.Collections.Generic;
using UEEngine;

public class UEGSCmdHandler
{
	public delegate int GSCmdHandler(UEGSCmd gsCmd);

	private readonly Dictionary<int, GSCmdHandler> _cmdHandlerMap = new Dictionary<int, GSCmdHandler>();

	public UEGSCmdHandler()
	{
		UEGSCmdHost.RegistGSCmdHost(this);
		UEGSCmdInfo.RegistGSCmdInfo(this);
		UEGSCmdItem.RegistGSCmdItem(this);
		UEGSCmdIvtr.RegistGSCmdIvtr(this);
		UEGSCmdMatter.RegistGSCmdMatter(this);
		UEGSCmdSubObj.RegistGSCmdMatter(this);
		UEGSCmdMisc.RegistGSCmdMisc(this);
		UEGSCmdNPC.RegistGSCmdNPC(this);
		UEGSCmdObject.RegistGSCmdObject(this);
		UEGSCmdPlayer.RegistGSCmdPlayer(this);
		UEGSCmdSkill.RegistGSCmdSkill(this);
		UEGSCmdTask.RegistGSCmdTask(this);
		UEGSCmdTeam.RegistGSCmdTeam(this);
		UEGSCmdVIP.RegistGSCmdVIP(this);
		UEGSCmdTrade.RegistGSCmdTrade(this);
		UEGSCmdDungeon.RegistGSCmdDungeon(this);
		UEGSCmdSkillRune.RegistGSCmdSkillRune(this);
		UEGSCmdServant.RegistGSCmdServant(this);
		UEGSCmdLuckyDraw.RegisterPrtclLuckyDraw(this);
		UEGSCmdActivityAward.RegistGSCmdActivityAward(this);
		UEGSCmdLeagueActivity.RegistGSCmdLeagueActivity(this);
		UEGSCmdDuel.RegistGSCmdDuel(this);
		UEGSCmdHomeLand.RegistGSCmdHomeLand(this);
		UEGSCmdHorcrux.RegistGSCmdHost(this);
		UEGSCmdRedPacket.RegistGSCmdRedPacket(this);
		UEGSCmdChatSkin.RegisterCmdChatSkin(this);
	}

	public void RegisterCmdHandler(int idCmd, GSCmdHandler cmdHandler)
	{
		GSCmdHandler value = null;
		_cmdHandlerMap.TryGetValue(idCmd, out value);
		if (value == null)
		{
			_cmdHandlerMap[idCmd] = cmdHandler;
		}
	}

	public int ProcessCmd(UEGSCmd gsCmd)
	{
		GSCmdHandler value = null;
		_cmdHandlerMap.TryGetValue(gsCmd.idCmd, out value);
		if (value != null)
		{
			return value(gsCmd);
		}
		UELogMan.LogError("No handler for cmd: " + gsCmd.idCmd);
		return 1;
	}
}
