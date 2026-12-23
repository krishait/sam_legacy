using System.Collections.Generic;

public class UERedPacketWorldLink : UEEditItemBase
{
	public uint RedPacketID;

	public UERedPacketWorldLink()
		: base(UEEditItemType.RedPacket_world_link)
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
				dlgRedPacketMain.ClickTab(DlgRedPacketMain.TaskTab.Tab_World);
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

	public static UERedPacketWorldLink CreateLinkItem(UEEditItemType type, uint RedPacketID)
	{
		UERedPacketWorldLink uERedPacketWorldLink = UEEditItemBase.CreateItem(type) as UERedPacketWorldLink;
		if (uERedPacketWorldLink != null)
		{
			uERedPacketWorldLink.RedPacketID = RedPacketID;
			uERedPacketWorldLink.name = UEGlobal.GetString("RedPacket_LINK_RECEIVE_WORLD");
			uERedPacketWorldLink.CreateContent();
		}
		return uERedPacketWorldLink;
	}
}
