using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEUIEventConf : UEXmlConfigBase
{
	public Dictionary<string, int> DlgConfDic;

	public bool[] CanSendEvents;

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Root"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("SendEventCmdSetting");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			CanSendEvents = new bool[7];
			for (UIManager.UIGestureType uIGestureType = UIManager.UIGestureType.Click; uIGestureType < UIManager.UIGestureType.Count; uIGestureType++)
			{
				CanSendEvents[(int)uIGestureType] = UEXmlTools.GetInt((XmlElement)xmlNode, uIGestureType.ToString()) == 1;
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Dialogs");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		DlgConfDic = new Dictionary<string, int>();
		XmlNode xmlNode2 = elementsByTagName[0];
		foreach (XmlElement item in xmlNode2)
		{
			string str = UEXmlTools.GetStr(item, "path");
			int value = UEXmlTools.GetInt(item, "id");
			if (DlgConfDic.ContainsKey(str))
			{
				UELogMan.LogError("DlgConfDic.ContainsKey(path) : " + str);
			}
			else
			{
				DlgConfDic.Add(str, value);
			}
		}
	}

	public bool CanSendEvent(UIManager.UIGestureType eventType)
	{
		if (CanSendEvents != null && eventType >= UIManager.UIGestureType.Click && (int)eventType < CanSendEvents.Length)
		{
			return CanSendEvents[(int)eventType];
		}
		return false;
	}

	public int GetIDByPath(string path)
	{
		if (!string.IsNullOrEmpty(path) && DlgConfDic != null)
		{
			Dictionary<string, int>.Enumerator enumerator = DlgConfDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string key = enumerator.Current.Key;
				if (!string.IsNullOrEmpty(key) && path.EndsWith(key))
				{
					return enumerator.Current.Value;
				}
			}
		}
		return -1;
	}
}
