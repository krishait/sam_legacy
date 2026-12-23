using System.Collections.Generic;
using System.Xml;
using UEEngine;
using UnityEngine;

public class UESkillShortcutConfig : UEXmlConfigBase
{
	public Dictionary<int, SkillShortcutSet> ShortcutsetDic = new Dictionary<int, SkillShortcutSet>();

	public Dictionary<int, ProfessionSkillShortcut> ProfessionshortcutConfig = new Dictionary<int, ProfessionSkillShortcut>();

	public SkillShortcutSet GetSkillShortcutByProfessionAndBranch(int professionId, int branch)
	{
		ProfessionSkillShortcut value = null;
		ProfessionshortcutConfig.TryGetValue(professionId, out value);
		if (value != null)
		{
			ProfessionBranch value2 = null;
			value.shortCuts.TryGetValue(branch, out value2);
			if (value2 != null)
			{
				return GetShortcutsetByID(value2.shortcutsetID);
			}
		}
		return null;
	}

	public SkillShortcutSet GetShortcutsetByID(int id)
	{
		SkillShortcutSet value = null;
		ShortcutsetDic.TryGetValue(id, out value);
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		ShortcutsetDic.Clear();
		ProfessionshortcutConfig.Clear();
		XmlElement xmlElement = document["SkillShortcutList"];
		foreach (XmlElement item in xmlElement)
		{
			if (item.Name == "shortcutSet")
			{
				SkillShortcutSet skillShortcutSet = new SkillShortcutSet();
				skillShortcutSet.id = UEXmlTools.GetInt(item, "id");
				foreach (XmlElement item2 in item)
				{
					SkillMacro skillMacro = new SkillMacro();
					skillMacro.btnId = UEXmlTools.GetInt(item2, "id");
					foreach (XmlElement item3 in item2)
					{
						RuneSkill runeSkill = new RuneSkill();
						runeSkill.runePos = UEXmlTools.GetInt(item3, "id");
						runeSkill.defaultSkillId = UEXmlTools.GetInt(item3, "defaultSkillId");
						runeSkill.postSkillIDs = UEXmlTools.GetIntArray(item3, "postSkillIDs", false);
						foreach (XmlElement item4 in item3)
						{
							RuneSkillCell runeSkillCell = new RuneSkillCell();
							runeSkillCell.skillId = UEXmlTools.GetInt(item4, "skillId");
							runeSkillCell.priority = UEXmlTools.GetInt(item4, "priority");
							runeSkillCell.premiseSkillId = UEXmlTools.GetInt(item4, "premiseSkillId", false);
							runeSkillCell.premiseSkillActiveTime = (uint)Mathf.Max(0, UEXmlTools.GetInt(item4, "activeTime", false));
							runeSkill.skillCellList.Add(runeSkillCell);
						}
						if (!skillMacro.runeSkillDic.ContainsKey(runeSkill.runePos))
						{
							skillMacro.runeSkillDic.Add(runeSkill.runePos, runeSkill);
						}
						else
						{
							UELogMan.LogError("already contains key : runeSkill.runePos = " + runeSkill.runePos);
						}
					}
					skillShortcutSet.skillMacroDic.Add(skillMacro.btnId, skillMacro);
				}
				ShortcutsetDic.Add(skillShortcutSet.id, skillShortcutSet);
			}
			else
			{
				if (!(item.Name == "profession"))
				{
					continue;
				}
				ProfessionSkillShortcut professionSkillShortcut = new ProfessionSkillShortcut();
				professionSkillShortcut.professionId = UEXmlTools.GetInt(item, "id");
				professionSkillShortcut.name = UEXmlTools.GetStr(item, "name");
				foreach (XmlElement item5 in item)
				{
					ProfessionBranch professionBranch = new ProfessionBranch();
					professionBranch.branch = UEXmlTools.GetInt(item5, "branch");
					professionBranch.shortcutsetID = UEXmlTools.GetInt(item5, "shortcutsetID");
					foreach (KeyValuePair<int, ProfessionBranch> shortCut in professionSkillShortcut.shortCuts)
					{
						if (shortCut.Value.shortcutsetID == professionBranch.shortcutsetID)
						{
							UELogMan.LogError("shortcutsetID (" + professionBranch.shortcutsetID + ") already exist in profession " + professionSkillShortcut.name + "(id:" + professionSkillShortcut.professionId + ")");
							break;
						}
					}
					professionSkillShortcut.shortCuts.Add(professionBranch.branch, professionBranch);
				}
				ProfessionshortcutConfig.Add(professionSkillShortcut.professionId, professionSkillShortcut);
			}
		}
	}
}
