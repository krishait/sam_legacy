public class UEGSCmdMatter
{
	public static int On_GSCmd_MATTER_INFO_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CMatterInfoList uEGSS2CMatterInfoList = gsCmd as UEGSS2CMatterInfoList;
		UEMatterMan matterMan = UEGlobal.GetMatterMan();
		if (matterMan != null)
		{
			for (int i = 0; i < uEGSS2CMatterInfoList.infoList.Length; i++)
			{
				matterMan.MatterEnter(uEGSS2CMatterInfoList.infoList[i], false);
			}
		}
		return 0;
	}

	public static int On_GSCmd_MATTER_ENTER_WORLD(UEGSCmd gsCmd)
	{
		UEGSS2CMatterEnterWorld uEGSS2CMatterEnterWorld = gsCmd as UEGSS2CMatterEnterWorld;
		UEMatterMan matterMan = UEGlobal.GetMatterMan();
		if (matterMan != null)
		{
			matterMan.MatterEnter(uEGSS2CMatterEnterWorld.matterInfo, true);
		}
		return 0;
	}

	public static int On_GSCmd_MATTER_PICKUP(UEGSCmd gsCmd)
	{
		UEGSS2CMatterPickup uEGSS2CMatterPickup = gsCmd as UEGSS2CMatterPickup;
		UEMatterMan matterMan = UEGlobal.GetMatterMan();
		if (matterMan != null)
		{
			matterMan.MatterPickup(uEGSS2CMatterPickup.idMatter, uEGSS2CMatterPickup.idPlayer);
		}
		return 0;
	}

	public static int On_GSCmd_MINE_STATUS_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CMineStatusNotify uEGSS2CMineStatusNotify = gsCmd as UEGSS2CMineStatusNotify;
		UEMatter matter = UEGlobal.GetMatter(uEGSS2CMineStatusNotify.mid);
		if (matter == null || !matter.IsMine())
		{
			return 0;
		}
		UEMatterMine uEMatterMine = matter as UEMatterMine;
		if (uEMatterMine != null)
		{
			uEMatterMine.Status = (UEMatterMine.MINE_STATUS)uEGSS2CMineStatusNotify.status;
			uEMatterMine.GatheringPlayer = uEGSS2CMineStatusNotify.pid;
		}
		return 0;
	}

	public static void RegistGSCmdMatter(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(5, On_GSCmd_MATTER_INFO_LIST);
			handler.RegisterCmdHandler(13, On_GSCmd_MATTER_ENTER_WORLD);
			handler.RegisterCmdHandler(25, On_GSCmd_MATTER_PICKUP);
			handler.RegisterCmdHandler(94, On_GSCmd_MINE_STATUS_NOTIFY);
		}
	}
}
