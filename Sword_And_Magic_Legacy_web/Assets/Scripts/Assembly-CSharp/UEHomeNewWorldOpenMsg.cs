using System.Collections.Generic;

public class UEHomeNewWorldOpenMsg : UEEditItemBase
{
	public int worldMapId;

	public UEHomeNewWorldOpenMsg()
		: base(UEEditItemType.HomeNewWorld)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}>", worldMapId);
	}

	public override void DoLink()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			if (UEGlobal.IsServerCentral())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CENTRAL_NO"));
			}
			else if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			}
			else if (homelandMan.CanHostBidHouse())
			{
				UIManager.Instance.OpenDialog<DlgHomeAuctionFilter>();
			}
		}
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count >= 4)
		{
			string[] array = list[3].Split('|');
			if (array != null && array.Length == 1)
			{
				int.TryParse(array[0], out worldMapId);
			}
		}
	}

	public static UEHomeNewWorldOpenMsg CreateLinkItem(UEEditItemType type, int worldId)
	{
		UEHomeNewWorldOpenMsg uEHomeNewWorldOpenMsg = UEEditItemBase.CreateItem(type) as UEHomeNewWorldOpenMsg;
		if (uEHomeNewWorldOpenMsg != null)
		{
			uEHomeNewWorldOpenMsg.worldMapId = worldId;
			uEHomeNewWorldOpenMsg.name = UEGlobal.GetString("HOME_LINKMSG_AUCTION");
			uEHomeNewWorldOpenMsg.CreateContent();
		}
		return uEHomeNewWorldOpenMsg;
	}
}
