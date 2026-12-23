using System.Collections.Generic;

public class UEHomeHouseBuyMsg : UEEditItemBase
{
	public int worldId;

	public int houseId;

	public int houseTid;

	public UEHomeHouseBuyMsg()
		: base(UEEditItemType.HomeHouseBuy)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}|{2}>", worldId, houseId, houseTid);
	}

	public override void DoLink()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.NavToHome((uint)houseTid, worldId);
		}
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count >= 4)
		{
			string[] array = list[3].Split('|');
			if (array != null && array.Length == 3)
			{
				int.TryParse(array[0], out worldId);
				int.TryParse(array[1], out houseId);
				int.TryParse(array[2], out houseTid);
			}
		}
	}

	public static UEHomeHouseBuyMsg CreateLinkItem(UEEditItemType type, int worldId, int houseTid)
	{
		UEHomeHouseBuyMsg uEHomeHouseBuyMsg = UEEditItemBase.CreateItem(type) as UEHomeHouseBuyMsg;
		if (uEHomeHouseBuyMsg != null)
		{
			uEHomeHouseBuyMsg.worldId = worldId;
			uEHomeHouseBuyMsg.houseTid = houseTid;
			DATA_TYPE dt;
			HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)houseTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
			if (hOME_CONFIG != null)
			{
				uEHomeHouseBuyMsg.houseId = hOME_CONFIG.house_id;
				uEHomeHouseBuyMsg.name = UEGlobal.GetString("HOME_LINKMSG_GOTO");
			}
			uEHomeHouseBuyMsg.CreateContent();
		}
		return uEHomeHouseBuyMsg;
	}
}
