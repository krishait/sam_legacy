using System.Collections.Generic;

public class DlgServantSkillInfo : DlgCommonHover
{
	public UILabel SkillName;

	public UILabel Lv;

	public UILabel SkillDesc;

	public UILabel SkillDescNext;

	protected UEHostServant.SERVANT_SKILL mServantSkill;

	public void Init(UEHostServant.SERVANT_SKILL servantSkill)
	{
		if (servantSkill == null)
		{
			return;
		}
		string useDesc;
		string compDesc;
		string text;
		UEServantUitl.GetDesc((int)servantSkill.SkillID, servantSkill.GetSkillLevel(), out useDesc, out compDesc, out text);
		mServantSkill = servantSkill;
		if (SkillName != null)
		{
			SkillName.text = text;
			if (mServantSkill != null)
			{
				UIUtility.AppendDebugID(SkillName, mServantSkill.SkillID);
			}
		}
		if (Lv != null)
		{
			Lv.text = UIUtility.GetLevelText(servantSkill.GetSkillLevel());
		}
		if (SkillDesc != null)
		{
			SkillDesc.text = useDesc;
		}
		if (SkillDescNext != null)
		{
			SkillDescNext.text = compDesc;
		}
	}

	public UIDataServantSkill GetServantSkillUIData(uint skillID)
	{
		List<UIDataServantSkill> lstServantSkill = UIDataUtil.GetLstServantSkill();
		for (int i = 0; i < lstServantSkill.Count; i++)
		{
			if (lstServantSkill[i].tid == skillID)
			{
				return lstServantSkill[i];
			}
		}
		return null;
	}
}
