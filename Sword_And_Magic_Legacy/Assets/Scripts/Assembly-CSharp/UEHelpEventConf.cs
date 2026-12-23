using System.Collections.Generic;
using System.Xml;

public class UEHelpEventConf : UEXmlConfigBase
{
	public class TaskAcceptEventInfo
	{
		public int EventId;

		public int TaskId;

		public int helpHintId;

		public bool needCheckComplete;

		public int tickSeconds;

		public int MaxTime;
	}

	private Dictionary<int, int> mDictReachLevel;

	private Dictionary<int, int> mDictTaskAccept;

	private Dictionary<int, int> mDictTaskFinish;

	private Dictionary<int, int> mDictGainSpecItem;

	private Dictionary<int, int> mDictUseSpecItem;

	private Dictionary<int, int> mDictEquipSpecItem;

	private Dictionary<int, int> mDictFinishSpecTalk;

	private Dictionary<int, int> mDictNoParam;

	private Dictionary<int, int> mDictStartSpecTalk;

	private Dictionary<string, int> mDictOpenSpecDlg;

	private List<BuffPair> mListBuffLevel;

	public Dictionary<int, TaskAcceptEventInfo> TaskAcceptEventDic = new Dictionary<int, TaskAcceptEventInfo>();

	private void InitDic()
	{
		mDictReachLevel = new Dictionary<int, int>();
		mDictTaskAccept = new Dictionary<int, int>();
		mDictTaskFinish = new Dictionary<int, int>();
		mDictGainSpecItem = new Dictionary<int, int>();
		mDictUseSpecItem = new Dictionary<int, int>();
		mDictEquipSpecItem = new Dictionary<int, int>();
		mDictFinishSpecTalk = new Dictionary<int, int>();
		mDictNoParam = new Dictionary<int, int>();
		mListBuffLevel = new List<BuffPair>();
		mDictStartSpecTalk = new Dictionary<int, int>();
		mDictOpenSpecDlg = new Dictionary<string, int>();
	}

	protected override void ParseData(XmlDocument document)
	{
		InitDic();
		XmlElement xmlElement = document["HelpEventConf"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("NoParamList");
		mDictNoParam.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			if (xmlNode != null)
			{
				foreach (XmlElement item2 in xmlNode)
				{
					int key = UEXmlTools.GetInt(item2, "eventID");
					int value = UEXmlTools.GetInt(item2, "helpHintID");
					mDictNoParam.Add(key, value);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ReachLevelList");
		mDictReachLevel.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode2 = elementsByTagName[0];
			if (xmlNode2 != null)
			{
				foreach (XmlElement item3 in xmlNode2)
				{
					int key2 = UEXmlTools.GetInt(item3, "level");
					int value2 = UEXmlTools.GetInt(item3, "helpHintID");
					mDictReachLevel.Add(key2, value2);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("TaskAcceptList");
		mDictTaskAccept.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode3 = elementsByTagName[0];
			if (xmlNode3 != null)
			{
				foreach (XmlElement item4 in xmlNode3)
				{
					int num = UEXmlTools.GetInt(item4, "taskID");
					int num2 = UEXmlTools.GetInt(item4, "helpHintID");
					mDictTaskAccept.Add(num, num2);
					TaskAcceptEventInfo taskAcceptEventInfo = new TaskAcceptEventInfo();
					taskAcceptEventInfo.TaskId = num;
					taskAcceptEventInfo.helpHintId = num2;
					taskAcceptEventInfo.needCheckComplete = UEXmlTools.GetBool(item4, "needCheckComplete", false);
					taskAcceptEventInfo.tickSeconds = UEXmlTools.GetInt(item4, "tickSeconds", false);
					taskAcceptEventInfo.MaxTime = UEXmlTools.GetInt(item4, "maxCount", false);
					TaskAcceptEventDic[num] = taskAcceptEventInfo;
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("TaskFinishList");
		mDictTaskFinish.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode4 = elementsByTagName[0];
			if (xmlNode4 != null)
			{
				foreach (XmlElement item5 in xmlNode4)
				{
					int key3 = UEXmlTools.GetInt(item5, "taskID");
					int value3 = UEXmlTools.GetInt(item5, "helpHintID");
					mDictTaskFinish.Add(key3, value3);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("GainSpecItemList");
		mDictGainSpecItem.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode5 = elementsByTagName[0];
			if (xmlNode5 != null)
			{
				foreach (XmlElement item6 in xmlNode5)
				{
					int key4 = UEXmlTools.GetInt(item6, "itemID");
					int value4 = UEXmlTools.GetInt(item6, "helpHintID");
					mDictGainSpecItem.Add(key4, value4);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("UseSpecItemList");
		mDictUseSpecItem.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode6 = elementsByTagName[0];
			if (xmlNode6 != null)
			{
				foreach (XmlElement item7 in xmlNode6)
				{
					int key5 = UEXmlTools.GetInt(item7, "itemID");
					int value5 = UEXmlTools.GetInt(item7, "helpHintID");
					mDictUseSpecItem.Add(key5, value5);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("EquipSpecItemList");
		mDictEquipSpecItem.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode7 = elementsByTagName[0];
			if (xmlNode7 != null)
			{
				foreach (XmlElement item8 in xmlNode7)
				{
					int key6 = UEXmlTools.GetInt(item8, "itemID");
					int value6 = UEXmlTools.GetInt(item8, "helpHintID");
					mDictEquipSpecItem.Add(key6, value6);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("FinishSpecTalkList");
		mDictFinishSpecTalk.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode8 = elementsByTagName[0];
			if (xmlNode8 != null)
			{
				foreach (XmlElement item9 in xmlNode8)
				{
					int key7 = UEXmlTools.GetInt(item9, "talkID");
					int value7 = UEXmlTools.GetInt(item9, "helpHintID");
					mDictFinishSpecTalk.Add(key7, value7);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("BuffToSpecLevel");
		mListBuffLevel.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode9 = elementsByTagName[0];
			if (xmlNode9 != null)
			{
				foreach (XmlElement item10 in xmlNode9)
				{
					int id = UEXmlTools.GetInt(item10, "buffID");
					int lvl = UEXmlTools.GetInt(item10, "level");
					int help = UEXmlTools.GetInt(item10, "helpHintID");
					BuffPair item = new BuffPair(id, lvl, help);
					mListBuffLevel.Add(item);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("StartSpecTalk");
		mDictStartSpecTalk.Clear();
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode10 = elementsByTagName[0];
			if (xmlNode10 != null)
			{
				foreach (XmlElement item11 in xmlNode10)
				{
					int key8 = UEXmlTools.GetInt(item11, "talkID");
					int value8 = UEXmlTools.GetInt(item11, "helpHintID");
					mDictStartSpecTalk.Add(key8, value8);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("OpenSpecDlg");
		mDictOpenSpecDlg.Clear();
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode11 = elementsByTagName[0];
		if (xmlNode11 == null)
		{
			return;
		}
		foreach (XmlElement item12 in xmlNode11)
		{
			string str = UEXmlTools.GetStr(item12, "dlgName");
			int value9 = UEXmlTools.GetInt(item12, "helpHintID");
			mDictOpenSpecDlg.Add(str, value9);
		}
	}

	public int GetEventHelpID(int evttype, int evtparam, int extraParam, string strparam = null)
	{
		int result = -1;
		bool flag = false;
		int value;
		switch (evttype)
		{
		case 0:
			if (mDictReachLevel.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 1:
			if (mDictTaskAccept.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 2:
			if (mDictTaskFinish.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 3:
			if (mDictGainSpecItem.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 4:
			if (mDictUseSpecItem.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 5:
			if (mDictEquipSpecItem.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 6:
			if (mDictFinishSpecTalk.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 7:
			if (mDictNoParam.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 8:
		{
			for (int i = 0; i < mListBuffLevel.Count; i++)
			{
				if (mListBuffLevel[i].buffID == evtparam && mListBuffLevel[i].level == extraParam)
				{
					result = mListBuffLevel[i].helphintID;
				}
			}
			break;
		}
		case 9:
			if (mDictStartSpecTalk.TryGetValue(evtparam, out value))
			{
				result = value;
			}
			break;
		case 10:
			if (strparam != null && strparam != string.Empty && mDictOpenSpecDlg.TryGetValue(strparam, out value))
			{
				result = value;
			}
			break;
		}
		return result;
	}

	public TaskAcceptEventInfo GetEventInfo(int EventId)
	{
		if (TaskAcceptEventDic.ContainsKey(EventId))
		{
			return TaskAcceptEventDic[EventId];
		}
		return null;
	}
}
