public class UESceneInfoMan
{
	public byte PKMask;

	public uint OwnerLeagueID;

	public void InitSceneInfo(UEGSS2CScenePKMask cmd)
	{
		PKMask = cmd.pk_mask;
		OwnerLeagueID = cmd.owner_league_id;
	}
}
