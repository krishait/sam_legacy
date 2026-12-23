using UnityEngine;

public class UEGSCmdSubObj
{
	public static int On_GSCmd_SUBOBJ_INFO_LIST(UEGSCmd gsCmd)
	{
		UEGSS2CSubObjInfoList uEGSS2CSubObjInfoList = gsCmd as UEGSS2CSubObjInfoList;
		UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (subObjMan != null)
		{
			for (int i = 0; i < uEGSS2CSubObjInfoList.count; i++)
			{
				subObjMan.SubObjEnter(uEGSS2CSubObjInfoList.infoList[i], false, realtimeSinceStartup);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SUBOBJ_ENTER_WORLD(UEGSCmd gsCmd)
	{
		UEGSS2CSubObjEnterWorld uEGSS2CSubObjEnterWorld = gsCmd as UEGSS2CSubObjEnterWorld;
		UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
		if (subObjMan != null)
		{
			subObjMan.SubObjEnter(uEGSS2CSubObjEnterWorld.info, true, Time.realtimeSinceStartup);
		}
		return 0;
	}

	public static int On_GSCmd_SUBOBJ_ENTER_SLICE(UEGSCmd gsCmd)
	{
		UEGSS2CSubObjEnterSlice uEGSS2CSubObjEnterSlice = gsCmd as UEGSS2CSubObjEnterSlice;
		UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
		if (subObjMan != null)
		{
			subObjMan.SubObjEnter(uEGSS2CSubObjEnterSlice.info, false, Time.realtimeSinceStartup);
		}
		return 0;
	}

	public static int On_GSCmd_SUBOBJ_TAKE_EFFECT(UEGSCmd gsCmd)
	{
		UEGSS2CSubObjTakeEffect uEGSS2CSubObjTakeEffect = gsCmd as UEGSS2CSubObjTakeEffect;
		UESubObj subObj = UEGlobal.GetSubObj(uEGSS2CSubObjTakeEffect.idSubObj);
		if (subObj != null)
		{
			subObj.TakeEffect(uEGSS2CSubObjTakeEffect);
		}
		return 0;
	}

	public static void RegistGSCmdMatter(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(55, On_GSCmd_SUBOBJ_INFO_LIST);
			handler.RegisterCmdHandler(57, On_GSCmd_SUBOBJ_ENTER_WORLD);
			handler.RegisterCmdHandler(56, On_GSCmd_SUBOBJ_ENTER_SLICE);
			handler.RegisterCmdHandler(49, On_GSCmd_SUBOBJ_TAKE_EFFECT);
		}
	}
}
