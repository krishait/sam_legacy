using GNET;
using UnityEngine;

public class UEPrtclLeagueActivity
{
	private static int On_Protocol_SetLeagueActivity_Re(Protocol protocol)
	{
		SetLeagueActivity_Re setLeagueActivity_Re = protocol as SetLeagueActivity_Re;
		if (setLeagueActivity_Re != null)
		{
			NET_ERROR retcode = (NET_ERROR)setLeagueActivity_Re.retcode;
			if (retcode != NET_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyNetError(retcode);
				return 0;
			}
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueActivity_Re(Protocol protocol)
	{
		GetLeagueActivity_Re getLeagueActivity_Re = protocol as GetLeagueActivity_Re;
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().OnGetLeagueActivityRe((UELeagueActivityMan.LeagueActivityType)getLeagueActivity_Re.activity_type, getLeagueActivity_Re.open_state > 0, (int)getLeagueActivity_Re.line_id, (int)getLeagueActivity_Re.map_id, new Vector3(getLeagueActivity_Re.pos_x, getLeagueActivity_Re.pos_y, getLeagueActivity_Re.pos_z));
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueActivityCfg_Re(Protocol protocol)
	{
		GetLeagueActivityCfg_Re getLeagueActivityCfg_Re = protocol as GetLeagueActivityCfg_Re;
		if (getLeagueActivityCfg_Re.act_type == 1)
		{
			if (UEGlobal.GetLeagueActivityMan() != null)
			{
				UEGlobal.GetLeagueActivityMan().OnGetLeagueActivityConfigRe(getLeagueActivityCfg_Re);
			}
		}
		else if (getLeagueActivityCfg_Re.act_type == 2 && UEGlobal.GetCampBattleMan() != null)
		{
			UEGlobal.GetCampBattleMan().OnGetLeagueActivityConfigRe(getLeagueActivityCfg_Re);
		}
		return 0;
	}

	private static int On_Protocol_GetLeagueWarMapList_Re(Protocol protocol)
	{
		GetLeagueWarMapList_Re p = protocol as GetLeagueWarMapList_Re;
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			UEGlobal.GetLeagueActivityMan().OnGetLeagueWarMapList_Re(p);
		}
		return 0;
	}

	public static void RegisterLeagueActivity(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(979, new HandlerStub(On_Protocol_SetLeagueActivity_Re, 2));
			handler.RegisterHandler(981, new HandlerStub(On_Protocol_GetLeagueActivity_Re, 2));
			handler.RegisterHandler(985, new HandlerStub(On_Protocol_GetLeagueActivityCfg_Re, 2));
			handler.RegisterHandler(987, new HandlerStub(On_Protocol_GetLeagueWarMapList_Re, 2));
		}
	}
}
