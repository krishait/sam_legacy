using UnityEngine;

public class DlgServantSkillCell : DlgScrollCell
{
	public UILabel SkillName;

	public UILabel SkillLv;

	public UILabel SkillPoint;

	public UISprite SkillIcon;

	public UILabel[] EachPoints;

	public GameObject ContentObj;

	public UILabel SkillDesc;

	public UILabel SkillCompDesc;

	public void InitSkill(UEHostServant.SERVANT_SKILL servantSkill)
	{
		if (UEGlobal.GetHostServant() == null)
		{
			return;
		}
		if (servantSkill == null)
		{
			if (ContentObj != null)
			{
				ContentObj.SetActive(false);
			}
			return;
		}
		if (ContentObj != null)
		{
			ContentObj.SetActive(true);
		}
		InitSkill(servantSkill.SkillID, servantSkill.GetSkillLevel());
		if (EachPoints == null)
		{
			return;
		}
		for (int i = 0; i < EachPoints.Length; i++)
		{
			EachPoints[i].text = "0";
			UEHostServant.ServantItem summonServant = UEGlobal.GetHostServant().GetSummonServant(i);
			if (summonServant != null)
			{
				UEHostServant.ServantItem.SkillPoint skillPoint = summonServant.GetSkillPoint(servantSkill.SkillID);
				if (skillPoint != null)
				{
					EachPoints[i].text = skillPoint.Point.ToString();
				}
			}
		}
	}

	public void InitSkill(uint skillID, int level)
	{
		string useDesc;
		string compDesc;
		string text;
		UEServantUitl.GetDesc((int)skillID, level, out useDesc, out compDesc, out text);
		if (SkillName != null)
		{
			SkillName.text = text;
		}
		if (SkillPoint != null)
		{
			SkillPoint.text = UIUtility.GetLevelText(level);
		}
		if (SkillIcon != null)
		{
			UEUITools.SetSpriteName(SkillIcon, UESkill.GetIconName(skillID));
		}
		if (SkillDesc != null)
		{
			SkillDesc.text = useDesc;
		}
		if (SkillCompDesc != null)
		{
			SkillCompDesc.text = compDesc;
		}
	}
}
