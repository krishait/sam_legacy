using System.Collections.Generic;

public class UELinkVoice : UEEditItemBase
{
	public string filePath;

	public uint duration;

	public UELinkVoice()
		: base(UEEditItemType.Voice)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}>", filePath, duration);
	}

	public override void DoLink()
	{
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
		if (array != null && array.Length == 2)
		{
			filePath = array[0];
			uint result = 0u;
			if (uint.TryParse(array[1], out result))
			{
				duration = result;
			}
		}
	}
}
