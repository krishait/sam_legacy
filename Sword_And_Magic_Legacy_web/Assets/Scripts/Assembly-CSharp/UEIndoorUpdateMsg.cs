using System.Collections.Generic;

public class UEIndoorUpdateMsg : UEEditItemBase
{
	public int worldId;

	public int landMarkTid;

	public int houseTid;

	public UEIndoorUpdateMsg()
		: base(UEEditItemType.IndoorUpdate)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}|{2}>", worldId, landMarkTid, houseTid);
	}

	public override void DoLink()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.NavToHome((uint)landMarkTid, worldId);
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
				int.TryParse(array[1], out landMarkTid);
				int.TryParse(array[2], out houseTid);
			}
		}
	}

	public static UEIndoorUpdateMsg CreateLinkItem(UEEditItemType type, int worldId, int landmarktid, int houseTid)
	{
		UEIndoorUpdateMsg uEIndoorUpdateMsg = UEEditItemBase.CreateItem(type) as UEIndoorUpdateMsg;
		if (uEIndoorUpdateMsg != null)
		{
			uEIndoorUpdateMsg.worldId = worldId;
			uEIndoorUpdateMsg.landMarkTid = landmarktid;
			uEIndoorUpdateMsg.houseTid = houseTid;
			DataMan dataMan = UEGlobal.GetDataMan();
			if (dataMan != null)
			{
				DATA_TYPE dt;
				INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData((uint)uEIndoorUpdateMsg.houseTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
				if (iNDOOR_CONFIG != null)
				{
					uEIndoorUpdateMsg.name = UEGlobal.GetString("HOME_LINKMSG_GOTO");
				}
				else
				{
					uEIndoorUpdateMsg.name = string.Empty;
				}
			}
			uEIndoorUpdateMsg.CreateContent();
		}
		return uEIndoorUpdateMsg;
	}
}
