using UEEngine;
using UENPCDef;

public class UEHomeLandTeleport : UEHomeLandObj
{
	public const string PathName = "";

	private HOME_CONFIG mHomeConfig;

	public UEHomeLandTeleport(UEHomeLandObjMan man)
		: base(man)
	{
	}

	public override bool InitDataConfig()
	{
		DATA_TYPE dt;
		mHomeConfig = UEGlobal.GetDataMan().GetData(homeDateID, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (mHomeConfig != null)
		{
			return base.InitDataConfig();
		}
		return false;
	}

	protected override void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		base.OnMatterModelLoaded(param);
		PlayAction(NPC_ACTION.ACT_STAND);
	}
}
