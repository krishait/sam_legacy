using System.Collections.Generic;

public class BreakAttribute
{
	public int Stage;

	public int OpenStage;

	public List<AddonProp> Addons;

	public AddonProp Addon;

	public string GetStageDesc()
	{
		return string.Format(UEGlobal.GetString("BREAK_ATTRIBUTE_STAGE"), OpenStage);
	}

	public string GetPropTypeDesc()
	{
		if (Addon != null)
		{
			return Addon.GetPropTypeDesc();
		}
		return null;
	}

	public string GetValueToString()
	{
		if (Addon != null)
		{
			return "+" + Addon.GetValueToString();
		}
		return null;
	}

	public int GetFightPower()
	{
		if (Addons != null && IsOpen())
		{
			int num = 0;
			for (int i = 0; i < Addons.Count; i++)
			{
				num += Addons[i].GetPower();
			}
			return num;
		}
		return 0;
	}

	public bool IsOpen()
	{
		return Stage >= OpenStage;
	}
}
