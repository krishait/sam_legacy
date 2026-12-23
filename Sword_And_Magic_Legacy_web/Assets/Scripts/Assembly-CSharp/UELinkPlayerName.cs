using System.Collections.Generic;

public class UELinkPlayerName : UEEditItemBase
{
	public long playerID;

	public UENetDef.ChatChannel channel;

	public UELinkPlayerName()
		: base(UEEditItemType.PlayerName)
	{
	}

	public void SetPlayerInfo(long playerID, UENetDef.ChatChannel channel, string playerName)
	{
		this.playerID = playerID;
		this.channel = channel;
		name = playerName;
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}|{2}>", playerID, (int)channel, name);
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count < 4)
		{
			return;
		}
		string[] array = list[3].Split('|');
		if (array != null && array.Length == 3)
		{
			playerID = -1L;
			long result;
			if (long.TryParse(array[0], out result))
			{
				playerID = result;
			}
			int result2;
			if (int.TryParse(array[1], out result2))
			{
				channel = (UENetDef.ChatChannel)result2;
			}
			name = array[2];
		}
	}

	public override void DoLink()
	{
	}
}
