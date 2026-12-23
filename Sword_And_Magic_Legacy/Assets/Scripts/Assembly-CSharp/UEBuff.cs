public class UEBuff
{
	public static SkillExpTypes.SKILL_BUFF GetBuffById(int id)
	{
		return UEGlobal.GetSkillMan().GetBuff((uint)id);
	}

	public static string GetBuffDesById(int id)
	{
		SkillExpTypes.SKILL_BUFF buff = UEGlobal.GetSkillMan().GetBuff((uint)id);
		if (buff != null)
		{
			return UEGlobal.GetDataMan().GetSkillTextByID((uint)buff.buffdes);
		}
		return null;
	}

	public static string GetBuffTakeEffectDesById(int id)
	{
		SkillExpTypes.SKILL_BUFF buff = UEGlobal.GetSkillMan().GetBuff((uint)id);
		if (buff != null)
		{
			return UEGlobal.GetDataMan().GetSkillTextByID(buff.takeEffectDes);
		}
		return null;
	}
}
