using System.Collections.Generic;

public class UEWebLinkMsg : UEEditItemBase
{
	public string link_url = string.Empty;

	public UEWebLinkMsg()
		: base(UEEditItemType.Web_link)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}>", link_url);
	}

	public override void DoLink()
	{
		UEUtility.OpenUrl(link_url);
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count >= 4)
		{
			link_url = list[3];
		}
	}

	public static UEWebLinkMsg CreateLinkItem(string url)
	{
		UEWebLinkMsg uEWebLinkMsg = UEEditItemBase.CreateItem(UEEditItemType.Web_link) as UEWebLinkMsg;
		if (uEWebLinkMsg != null)
		{
			uEWebLinkMsg.link_url = url;
			uEWebLinkMsg.name = url;
			uEWebLinkMsg.CreateContent();
		}
		return uEWebLinkMsg;
	}
}
