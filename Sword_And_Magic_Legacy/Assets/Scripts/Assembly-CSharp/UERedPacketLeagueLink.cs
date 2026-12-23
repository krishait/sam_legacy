using System.Collections.Generic;

public class UERedPacketLeagueLink : UEEditItemBase
{
	public uint RedPacketID;

	public UERedPacketLeagueLink()
		: base(UEEditItemType.RedPacket_league_link)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}>", RedPacketID);
	}

	public override void DoLink()
	{
		if (UEGlobal.GetUIMan() != null)
		{
			DlgRedPacketMain dlgRedPacketMain = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketMain>();
			if (dlgRedPacketMain != null)
			{
				dlgRedPacketMain.ClickTab(DlgRedPacketMain.TaskTab.Tab_League);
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
				uint.TryParse(array[0], out RedPacketID);
			}
		}
	}

	public static UERedPacketLeagueLink CreateLinkItem(UEEditItemType type, uint RedPacketID)
	{
		UERedPacketLeagueLink uERedPacketLeagueLink = UEEditItemBase.CreateItem(type) as UERedPacketLeagueLink;
		if (uERedPacketLeagueLink != null)
		{
			uERedPacketLeagueLink.RedPacketID = RedPacketID;
			uERedPacketLeagueLink.name = UEGlobal.GetString("RedPacket_LINK_RECEIVE_LEAGUE");
			uERedPacketLeagueLink.CreateContent();
		}
		return uERedPacketLeagueLink;
	}
}
