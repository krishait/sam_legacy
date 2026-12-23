public class SkillKeywordPairConfig
{
	public static void RegisterKeywordPair(SkillKeywordPairMan manager)
	{
		manager.Register("rand", SkillApi.GetRand);
		manager.Register("player.buff_level()", SkillApi.GetPlayerBuffLevel);
		manager.Register("skill.level()", SkillApi.GetSkillLv);
	}
}
