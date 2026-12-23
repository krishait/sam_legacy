using System;
using System.Collections.Generic;
using System.Xml;

public class UELocalNotifyConf : UEXmlConfigBase
{
	public class FixDateNotify
	{
		public string Content;

		public DateTime Date;
	}

	public class DayRepeatNotify
	{
		public string Content;

		public int Hour;

		public int Minute;

		public int Second;
	}

	public class FirstLoginNotify
	{
		public string Content;

		public int DayBeginHour;

		public int DayBeginMinute;

		public int OffsetSeconds;
	}

	public List<FixDateNotify> LstFixDateNotify = new List<FixDateNotify>();

	public List<DayRepeatNotify> LstDayRepeatNotify = new List<DayRepeatNotify>();

	public List<FirstLoginNotify> LstFirstLoginNotify = new List<FirstLoginNotify>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["NotifyMsgList"];
		if (xmlElement == null)
		{
			return;
		}
		LstFixDateNotify.Clear();
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("FixDateNotify");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			foreach (XmlElement item in elementsByTagName[0])
			{
				string str = UEXmlTools.GetStr(item, "content");
				string str2 = UEXmlTools.GetStr(item, "date");
				DateTime result;
				if (DateTime.TryParse(str2, out result))
				{
					FixDateNotify fixDateNotify = new FixDateNotify();
					fixDateNotify.Content = str;
					fixDateNotify.Date = result;
					LstFixDateNotify.Add(fixDateNotify);
				}
			}
		}
		LstDayRepeatNotify.Clear();
		elementsByTagName = xmlElement.GetElementsByTagName("DayRepeatNotify");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			foreach (XmlElement item2 in elementsByTagName[0])
			{
				DayRepeatNotify dayRepeatNotify = new DayRepeatNotify();
				dayRepeatNotify.Content = UEXmlTools.GetStr(item2, "content");
				string[] array = UEXmlTools.GetStr(item2, "time").Split(':');
				if (array.Length == 2)
				{
					dayRepeatNotify.Hour = int.Parse(array[0]);
					dayRepeatNotify.Minute = int.Parse(array[1]);
					dayRepeatNotify.Second = 0;
				}
				else
				{
					if (array.Length != 3)
					{
						continue;
					}
					dayRepeatNotify.Hour = int.Parse(array[0]);
					dayRepeatNotify.Minute = int.Parse(array[1]);
					dayRepeatNotify.Second = int.Parse(array[2]);
				}
				LstDayRepeatNotify.Add(dayRepeatNotify);
			}
		}
		LstFirstLoginNotify.Clear();
		elementsByTagName = xmlElement.GetElementsByTagName("FirstLoginNotify");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item3 in elementsByTagName[0])
		{
			FirstLoginNotify firstLoginNotify = new FirstLoginNotify();
			firstLoginNotify.Content = UEXmlTools.GetStr(item3, "content");
			firstLoginNotify.DayBeginHour = int.Parse(UEXmlTools.GetStr(item3, "dayBeginHour"));
			firstLoginNotify.DayBeginMinute = int.Parse(UEXmlTools.GetStr(item3, "dayBeginMinute"));
			firstLoginNotify.OffsetSeconds = int.Parse(UEXmlTools.GetStr(item3, "offsetSeconds"));
			LstFirstLoginNotify.Add(firstLoginNotify);
		}
	}
}
