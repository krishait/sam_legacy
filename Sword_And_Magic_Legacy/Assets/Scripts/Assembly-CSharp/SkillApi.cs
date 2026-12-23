using UEEngine;
using UnityEngine;

public class SkillApi
{
	public static float GetRand(string arg1, string arg2, string arg3)
	{
		return Random.Range(0f, 1f);
	}

	public static float GetPlayerBuffLevel(string arg1, string arg2, string arg3)
	{
		uint result;
		if (uint.TryParse(arg1, out result))
		{
			if (UEGlobal.GetHostPlayer() != null)
			{
				BuffInfo buffInfo = UEGlobal.GetHostPlayer().GetBuffInfo(result);
				if (buffInfo != null)
				{
					return buffInfo.level;
				}
			}
			else
			{
				UELogMan.LogError("UEGlobal.GetHostPlayer() == null");
			}
		}
		else
		{
			UELogMan.LogError("parse id error : " + arg1);
		}
		return 0f;
	}

	public static float GetSkillLv(string arg1, string arg2, string arg3)
	{
		int result = 0;
		if (int.TryParse(arg1, out result))
		{
			UEHostUserSkill hostUserSkill = UEGlobal.GetHostUserSkill();
			if (hostUserSkill != null)
			{
				return hostUserSkill.GetSkillLevel(result);
			}
		}
		return 0f;
	}
}
