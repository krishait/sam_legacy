using System.Collections.Generic;
using UEEngine;

public abstract class UEEditItemBase
{
	public const string URL_FORMAT = "[url={0}][u]{1}[/u][/url]";

	public UEEditItemType EditType;

	protected string name;

	public string url;

	protected string color;

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public virtual string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
		}
	}

	public virtual string Color
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
		}
	}

	public UEEditItemBase(UEEditItemType type)
	{
		EditType = type;
	}

	public static string GetUrl(string text)
	{
		if (!string.IsNullOrEmpty(text) && text.Contains("[url="))
		{
			int num = text.LastIndexOf("[url=");
			if (num != -1)
			{
				num += 5;
				int num2 = text.IndexOf("]", num);
				if (num2 != -1 && text.IndexOf("[/url]", num2) != -1)
				{
					return text.Substring(num, num2 - num);
				}
			}
		}
		return null;
	}

	public static UEEditItemBase CreateItem(UEEditItemType type)
	{
		UEEditItemBase result = null;
		switch (type)
		{
		case UEEditItemType.Emotion:
			result = new UEEmotionItem();
			break;
		case UEEditItemType.IvtrItem:
			result = new UELinkIvtrItem();
			break;
		case UEEditItemType.InputCoord:
			result = new UELinkInputCoord();
			break;
		case UEEditItemType.TeamCoord:
			result = new UELinkTeamCoord();
			break;
		case UEEditItemType.AnnounceCoord:
			result = new UELinkAnnounceCoord();
			break;
		case UEEditItemType.Voice:
			result = new UELinkVoice();
			break;
		case UEEditItemType.PlayerName:
			result = new UELinkPlayerName();
			break;
		case UEEditItemType.Sacrifice:
			result = new UESacrificeHelp();
			break;
		case UEEditItemType.HomeNewWorld:
			result = new UEHomeNewWorldOpenMsg();
			break;
		case UEEditItemType.HomeHouseBuy:
			result = new UEHomeHouseBuyMsg();
			break;
		case UEEditItemType.IndoorUpdate:
			result = new UEIndoorUpdateMsg();
			break;
		case UEEditItemType.HomeInputCoord:
			result = new UELinkHomeInputCoord();
			break;
		case UEEditItemType.Web_link:
			result = new UEWebLinkMsg();
			break;
		case UEEditItemType.RedPacket_world_link:
			result = new UERedPacketWorldLink();
			break;
		case UEEditItemType.RedPacket_league_link:
			result = new UERedPacketLeagueLink();
			break;
		}
		return result;
	}

	public static UEEditItemBase Unserialize(string text, bool isContent = false)
	{
		string text2 = ((!isContent) ? GetUrl(text) : text);
		if (text2 == null)
		{
			UELogMan.LogError("parse link error, text = " + text);
			return null;
		}
		UEEditItemType uEEditItemType = UnserializeItemType(text2);
		if (uEEditItemType == UEEditItemType.Invalide)
		{
			return null;
		}
		UEEditItemBase uEEditItemBase = CreateItem(uEEditItemType);
		if (uEEditItemBase != null)
		{
			uEEditItemBase.UnserializeContent(text2);
		}
		return uEEditItemBase;
	}

	public static UEEditItemType UnserializeItemType(string content)
	{
		List<string> list = SplitContent(content);
		if (list != null && list.Count >= 1)
		{
			int result;
			if (!int.TryParse(list[0], out result))
			{
				UELogMan.LogError("parse link error, content = " + content);
			}
			return (UEEditItemType)result;
		}
		return UEEditItemType.Invalide;
	}

	public void CreateContent()
	{
		url = Serialize();
	}

	public virtual string GetText()
	{
		if (string.IsNullOrEmpty(color))
		{
			return string.Format("[url={0}][u]{1}[/u][/url]", url, name);
		}
		return string.Format("[url={0}][u]{1}[/u][/url]", url, color + name + "[-]");
	}

	public virtual string Serialize()
	{
		string arg = string.Empty;
		if (!string.IsNullOrEmpty(color))
		{
			arg = color.TrimStart('[');
			arg = arg.TrimEnd(']');
		}
		string arg2 = string.Empty;
		if (!string.IsNullOrEmpty(name))
		{
			arg2 = name.TrimStart('[');
			arg2 = arg2.TrimEnd(']');
		}
		return string.Format("<{0}><{1}><{2}>", (int)EditType, arg, arg2);
	}

	public static List<string> SplitContent(string content)
	{
		string[] array = content.Split('<');
		List<string> list = new List<string>();
		if (array != null && array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string item = array[i].TrimEnd('>');
					list.Add(item);
				}
			}
		}
		return list;
	}

	public virtual void UnserializeContent(string content)
	{
		List<string> list = SplitContent(content);
		if (list.Count >= 3)
		{
			color = ((!string.IsNullOrEmpty(list[1])) ? ("[" + list[1] + "]") : string.Empty);
			name = ((!string.IsNullOrEmpty(list[2])) ? ("[" + list[2] + "]") : string.Empty);
		}
	}

	public abstract void DoLink();
}
