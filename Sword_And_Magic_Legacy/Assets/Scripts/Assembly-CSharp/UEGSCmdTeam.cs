public class UEGSCmdTeam
{
	public static int On_GSCmd_Player_In_Team(UEGSCmd gsCmd)
	{
		UEGSS2CPlayerInTeam uEGSS2CPlayerInTeam = gsCmd as UEGSS2CPlayerInTeam;
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(uEGSS2CPlayerInTeam.id);
		if (elsePlayer != null && elsePlayer.TeamState != (UEElsePlayer.ELSEPLAYER_TEAMSTATE)uEGSS2CPlayerInTeam.state)
		{
			elsePlayer.UpdateHeadTeamFlag();
			elsePlayer.TeamState = (UEElsePlayer.ELSEPLAYER_TEAMSTATE)uEGSS2CPlayerInTeam.state;
		}
		return 0;
	}

	public static int On_GSCmd_Team_Pos(UEGSCmd gsCmd)
	{
		UEGSS2CTeammatePos uEGSS2CTeammatePos = gsCmd as UEGSS2CTeammatePos;
		return 0;
	}

	public static int On_GSCmd_Team_Member_PickUp(UEGSCmd gsCmd)
	{
		UEGSS2CTeamMemberPickup uEGSS2CTeamMemberPickup = gsCmd as UEGSS2CTeamMemberPickup;
		return 0;
	}

	public static void RegistGSCmdTeam(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(112, On_GSCmd_Player_In_Team);
			handler.RegisterCmdHandler(113, On_GSCmd_Team_Pos);
			handler.RegisterCmdHandler(114, On_GSCmd_Team_Member_PickUp);
		}
	}
}
