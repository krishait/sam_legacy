using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEHelpInfoConf : UEXmlConfigBase
{
	public Dictionary<int, HelpInfo> HelpInfos = new Dictionary<int, HelpInfo>();

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["HelpHintConf"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("HelpHintList");
		HelpInfos.Clear();
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode = elementsByTagName[0];
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlElement item in xmlNode)
		{
			HelpInfo helpInfo = new HelpInfo();
			helpInfo.HelpId = UEXmlTools.GetInt(item, "id");
			XmlElement xmlElement3 = item.SelectSingleNode("PopLimit") as XmlElement;
			if (xmlElement3 != null)
			{
				helpInfo.ReqProf = UEXmlTools.GetInt(xmlElement3, "profReq", false);
				if (xmlElement3.GetAttributeNode("profReq") == null)
				{
					helpInfo.ReqProf = HelpInfos[0].ReqProf;
				}
				helpInfo.ReqLvlMin = UEXmlTools.GetInt(xmlElement3, "lvlReqMin", false);
				if (xmlElement3.GetAttributeNode("lvlReqMin") == null)
				{
					helpInfo.ReqLvlMin = HelpInfos[0].ReqLvlMin;
				}
				helpInfo.ReqLvlMax = UEXmlTools.GetInt(xmlElement3, "lvlReqMax", false);
				if (xmlElement3.GetAttributeNode("lvlReqMax") == null)
				{
					helpInfo.ReqLvlMax = HelpInfos[0].ReqLvlMax;
				}
				helpInfo.TrigTimesMax = UEXmlTools.GetInt(xmlElement3, "trigTimesMax", false);
				if (xmlElement3.GetAttributeNode("trigTimesMax") == null)
				{
					helpInfo.TrigTimesMax = HelpInfos[0].TrigTimesMax;
				}
				helpInfo.DelayStartCnt = UEXmlTools.GetInt(xmlElement3, "delayStartCnt", false);
				if (xmlElement3.GetAttributeNode("delayStartCnt") == null)
				{
					helpInfo.DelayStartCnt = HelpInfos[0].DelayStartCnt;
				}
				helpInfo.UseCover = UEXmlTools.GetInt(xmlElement3, "useCover", false) == 1;
				helpInfo.CoverType = UEXmlTools.GetInt(xmlElement3, "coverType", false);
				if (xmlElement3.GetAttributeNode("coverType") == null)
				{
					helpInfo.CoverType = HelpInfos[0].CoverType;
				}
				helpInfo.SkillUnFold = UEXmlTools.GetInt(xmlElement3, "skillunfold", false) == 1;
			}
			else
			{
				helpInfo.ReqProf = HelpInfos[0].ReqProf;
				helpInfo.ReqLvlMin = HelpInfos[0].ReqLvlMin;
				helpInfo.ReqLvlMax = HelpInfos[0].ReqLvlMax;
				helpInfo.TrigTimesMax = HelpInfos[0].TrigTimesMax;
				helpInfo.DelayStartCnt = HelpInfos[0].DelayStartCnt;
				helpInfo.UseCover = HelpInfos[0].UseCover;
				helpInfo.CoverType = HelpInfos[0].CoverType;
				helpInfo.SkillUnFold = HelpInfos[0].SkillUnFold;
			}
			XmlElement xmlElement4 = item.SelectSingleNode("HintContentConf") as XmlElement;
			if (xmlElement4 != null)
			{
				helpInfo.HintType = UEXmlTools.GetInt(xmlElement4, "hintType", false);
				if (xmlElement4.GetAttributeNode("hintType") == null)
				{
					helpInfo.HintType = HelpInfos[0].HintType;
				}
				helpInfo.ModelID = UEXmlTools.GetInt(xmlElement4, "modelID", false);
				if (xmlElement4.GetAttributeNode("modelID") == null)
				{
					helpInfo.ModelID = HelpInfos[0].ModelID;
				}
				helpInfo.ModelNameID = UEXmlTools.GetInt(xmlElement4, "modelNameID", false);
				if (xmlElement4.GetAttributeNode("modelNameID") == null)
				{
					helpInfo.ModelNameID = HelpInfos[0].ModelNameID;
				}
				helpInfo.AudioID = UEXmlTools.GetInt(xmlElement4, "audioID", false);
				if (xmlElement4.GetAttributeNode("audioID") == null)
				{
					helpInfo.AudioID = HelpInfos[0].AudioID;
				}
				helpInfo.FrameType = UEXmlTools.GetInt(xmlElement4, "frame", false);
				if (xmlElement4.GetAttributeNode("frame") == null)
				{
					helpInfo.FrameType = HelpInfos[0].FrameType;
				}
				string key = string.Format("HELP_HINT_TEXT_{0}", helpInfo.HelpId);
				helpInfo.HintText = UEXmlConfigMan.GetInstance().GetConfigText(key);
				if (xmlElement4.SelectSingleNode("alignImg") != null)
				{
					helpInfo.AlignImg = xmlElement4.SelectSingleNode("alignImg").InnerText;
				}
				else
				{
					helpInfo.AlignImg = HelpInfos[0].AlignImg;
				}
				helpInfo.CellID = UEXmlTools.GetInt(xmlElement4, "cellID", false);
				if (xmlElement4.GetAttributeNode("cellID") == null)
				{
					helpInfo.CellID = HelpInfos[0].CellID;
				}
				helpInfo.AlignDlg = UEXmlTools.GetStr(xmlElement4, "alignDlg", false);
				helpInfo.AlignRect = UEXmlTools.GetIntArray(xmlElement4, "alignRect", false);
				helpInfo.AlignItemId = UEXmlTools.GetInt(xmlElement4, "alignItem", false);
				if (xmlElement4.GetAttributeNode("alignItem") == null)
				{
					helpInfo.AlignItemId = HelpInfos[0].AlignItemId;
				}
				helpInfo.SkillBtnId = UEXmlTools.GetInt(xmlElement4, "skillBtn", false);
				if (xmlElement4.GetAttributeNode("skillBtn") == null)
				{
					helpInfo.SkillBtnId = HelpInfos[0].SkillBtnId;
				}
				helpInfo.DungeonId = UEXmlTools.GetInt(xmlElement4, "DungeonId", false);
				if (xmlElement4.GetAttributeNode("DungeonId") == null)
				{
					helpInfo.DungeonId = HelpInfos[0].DungeonId;
				}
				helpInfo.DungeonButton = UEXmlTools.GetInt(xmlElement4, "DungeonButton", false);
				if (xmlElement4.GetAttributeNode("DungeonButton") == null)
				{
					helpInfo.DungeonButton = HelpInfos[0].DungeonButton;
				}
				helpInfo.ActivityId = UEXmlTools.GetInt(xmlElement4, "ActivityId", false);
				if (xmlElement4.GetAttributeNode("ActivityId") == null)
				{
					helpInfo.ActivityId = HelpInfos[0].ActivityId;
				}
			}
			else
			{
				helpInfo.HintType = HelpInfos[0].HintType;
				helpInfo.ModelID = HelpInfos[0].ModelID;
				helpInfo.ModelNameID = HelpInfos[0].ModelNameID;
				helpInfo.AudioID = HelpInfos[0].AudioID;
				helpInfo.FrameType = HelpInfos[0].FrameType;
				helpInfo.HintText = HelpInfos[0].HintText;
				helpInfo.AlignImg = HelpInfos[0].AlignImg;
				helpInfo.CellID = HelpInfos[0].CellID;
				helpInfo.AlignDlg = HelpInfos[0].AlignDlg;
				helpInfo.AlignRect = HelpInfos[0].AlignRect;
				helpInfo.AlignItemId = HelpInfos[0].AlignItemId;
				helpInfo.SkillBtnId = HelpInfos[0].SkillBtnId;
				helpInfo.DungeonId = HelpInfos[0].DungeonId;
				helpInfo.DungeonButton = HelpInfos[0].DungeonButton;
				helpInfo.ActivityId = HelpInfos[0].ActivityId;
			}
			XmlElement xmlElement5 = item.SelectSingleNode("CloseTypeConf") as XmlElement;
			if (xmlElement5 != null)
			{
				helpInfo.CloseType = UEXmlTools.GetInt(xmlElement5, "hintCloseType", false);
				if (xmlElement5.GetAttributeNode("hintCloseType") == null)
				{
					helpInfo.CloseType = HelpInfos[0].CloseType;
				}
				helpInfo.TimeOutCnt = UEXmlTools.GetInt(xmlElement5, "timeOutCnt", false);
				if (xmlElement5.GetAttributeNode("timeOutCnt") == null)
				{
					helpInfo.TimeOutCnt = HelpInfos[0].TimeOutCnt;
				}
				helpInfo.GestureType = UEXmlTools.GetInt(xmlElement5, "trigGesType", false);
				if (xmlElement5.GetAttributeNode("trigGesType") == null)
				{
					helpInfo.GestureType = HelpInfos[0].GestureType;
				}
				helpInfo.ClickTime = UEXmlTools.GetInt(xmlElement5, "clickTime", false);
				if (xmlElement5.GetAttributeNode("trigGesType") == null)
				{
					helpInfo.ClickTime = HelpInfos[0].ClickTime;
				}
				helpInfo.TrigCloseImg = UEXmlTools.GetStr(xmlElement5, "trigObj", false);
				helpInfo.TrigCell = UEXmlTools.GetInt(xmlElement5, "trigCellID", false);
				if (xmlElement5.GetAttributeNode("trigCellID") == null)
				{
					helpInfo.TrigCell = HelpInfos[0].TrigCell;
				}
				helpInfo.TrigItemId = UEXmlTools.GetInt(xmlElement5, "trigItemId", false);
				if (xmlElement5.GetAttributeNode("trigItemId") == null)
				{
					helpInfo.TrigItemId = HelpInfos[0].TrigItemId;
				}
			}
			else
			{
				helpInfo.CloseType = HelpInfos[0].CloseType;
				helpInfo.TimeOutCnt = HelpInfos[0].TimeOutCnt;
				helpInfo.GestureType = HelpInfos[0].GestureType;
				helpInfo.ClickTime = HelpInfos[0].ClickTime;
				helpInfo.TrigCloseImg = HelpInfos[0].TrigCloseImg;
				helpInfo.TrigCell = HelpInfos[0].TrigCell;
				helpInfo.TrigItemId = HelpInfos[0].TrigItemId;
			}
			XmlElement xmlElement6 = item.SelectSingleNode("NextHelp") as XmlElement;
			if (xmlElement6 != null)
			{
				helpInfo.NextHelp = UEXmlTools.GetInt(xmlElement6, "nextHelp");
			}
			else
			{
				helpInfo.NextHelp = HelpInfos[0].NextHelp;
			}
			HelpInfos.Add(helpInfo.HelpId, helpInfo);
			XmlElement xmlElement7 = item.SelectSingleNode("Operation") as XmlElement;
			if (xmlElement7 != null)
			{
				helpInfo.TrigTalk = UEXmlTools.GetUInt(xmlElement7, "trigTalk");
			}
		}
	}

	public HelpInfo GetHelpInfo(int helpId)
	{
		HelpInfo value = null;
		HelpInfos.TryGetValue(helpId, out value);
		if (value == null)
		{
			UELogMan.LogError("couldn't get the help info, id = " + helpId);
		}
		return value;
	}
}
