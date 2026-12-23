using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UIRejectConf : UEXmlConfigBase
{
	public bool ShowDebug;

	public string DebugMsgAddReject;

	public string DebugMsgCannotRecover;

	public string DebugMsgForceRecover;

	public string DebugMsgSucceedToRecover;

	public string DebugRemoveRecoverMsg;

	public string DebugRejectBeginMsg;

	public string DebugRecoverBeginMsg;

	public Dictionary<string, List<string>> ExceptRejectDic = new Dictionary<string, List<string>>();

	public Dictionary<string, bool> ExceptRecoverDic = new Dictionary<string, bool>();

	public List<string> MustRecoverDlgs = new List<string>();

	public Dictionary<string, List<UIRejectMan.UIRejectInfo>> RejectDic = new Dictionary<string, List<UIRejectMan.UIRejectInfo>>();

	public Dictionary<string, List<string>> RejectReverseDic = new Dictionary<string, List<string>>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Root"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("Debug");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			ShowDebug = UEXmlTools.GetBool((XmlElement)xmlNode, "ShowDebug");
			DebugMsgAddReject = UEXmlTools.GetStr((XmlElement)xmlNode, "AddRejectMsg");
			DebugMsgCannotRecover = UEXmlTools.GetStr((XmlElement)xmlNode, "CannotRecoverMsg");
			DebugMsgForceRecover = UEXmlTools.GetStr((XmlElement)xmlNode, "ForceRecoverMsg");
			DebugMsgSucceedToRecover = UEXmlTools.GetStr((XmlElement)xmlNode, "SucceedToRecoverMsg");
			DebugRemoveRecoverMsg = UEXmlTools.GetStr((XmlElement)xmlNode, "RemoveRecoverMsg");
			DebugRejectBeginMsg = UEXmlTools.GetStr((XmlElement)xmlNode, "RejectBeginMsg");
			DebugRecoverBeginMsg = UEXmlTools.GetStr((XmlElement)xmlNode, "RecoverBeginMsg");
		}
		List<string> list = new List<string>();
		elementsByTagName = xmlElement.GetElementsByTagName("ConstDlgList");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode2 = elementsByTagName[0];
			foreach (XmlElement item in xmlNode2)
			{
				list.Add(UEXmlTools.GetStr(item, "dlgName"));
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("MustRecoverDlgList");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode3 = elementsByTagName[0];
			foreach (XmlElement item2 in xmlNode3)
			{
				MustRecoverDlgs.Add(UEXmlTools.GetStr(item2, "dlgName"));
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ExceptRejectList");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode4 = elementsByTagName[0];
			foreach (XmlElement item3 in xmlNode4)
			{
				string str = UEXmlTools.GetStr(item3, "dlgName");
				bool value = UEXmlTools.GetBool(item3, "needRecoverAll");
				XmlNodeList elementsByTagName2 = item3.GetElementsByTagName("ExceptRejectInfo");
				List<string> list2 = new List<string>();
				foreach (XmlElement item4 in elementsByTagName2)
				{
					list2.Add(UEXmlTools.GetStr(item4, "dlgName"));
				}
				list2.AddRange(list);
				if (str == "DlgGameSettingMain")
				{
					// Code-built settings tabs (no entry in the reject XML)
					if (!list2.Contains("DlgExtraSetting"))
					{
						list2.Add("DlgExtraSetting");
					}
					if (!list2.Contains("DlgPCKeySetting"))
					{
						list2.Add("DlgPCKeySetting");
					}
				}
				if (ExceptRejectDic.ContainsKey(str))
				{
					UELogMan.LogError("ExceptRejectDic.ContainsKey(mainPanelName) : " + str);
					continue;
				}
				ExceptRejectDic.Add(str, list2);
				ExceptRecoverDic.Add(str, value);
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("RejectList");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode5 = elementsByTagName[0];
		foreach (XmlElement item5 in xmlNode5)
		{
			string str2 = UEXmlTools.GetStr(item5, "dlgName");
			XmlNodeList elementsByTagName3 = item5.GetElementsByTagName("RejectInfo");
			List<UIRejectMan.UIRejectInfo> list3 = new List<UIRejectMan.UIRejectInfo>();
			foreach (XmlElement item6 in elementsByTagName3)
			{
				UIRejectMan.UIRejectInfo uIRejectInfo = new UIRejectMan.UIRejectInfo();
				uIRejectInfo.rejectedDlgName = UEXmlTools.GetStr(item6, "dlgName");
				uIRejectInfo.needRecover = UEXmlTools.GetBool(item6, "needRecover");
				list3.Add(uIRejectInfo);
				List<string> value2;
				if (RejectReverseDic.TryGetValue(uIRejectInfo.rejectedDlgName, out value2))
				{
					value2.Add(str2);
					continue;
				}
				value2 = new List<string>();
				value2.Add(str2);
				RejectReverseDic.Add(uIRejectInfo.rejectedDlgName, value2);
			}
			if (RejectDic.ContainsKey(str2))
			{
				UELogMan.LogError("RejectDic.ContainsKey(mainDlgName) : " + str2);
			}
			else
			{
				RejectDic.Add(str2, list3);
			}
		}
	}
}
