using System.Collections.Generic;

public class SuiteInfo
{
	public int SoulNum;

	public List<AddonProp> addonLst;

	public SuiteInfo()
	{
	}

	public SuiteInfo(SuiteInfo info)
	{
		if (info == null)
		{
			return;
		}
		SoulNum = info.SoulNum;
		if (info.addonLst != null)
		{
			addonLst = new List<AddonProp>();
			for (int i = 0; i < info.addonLst.Count; i++)
			{
				addonLst.Add(info.addonLst[i].Clone());
			}
		}
	}

	public SuiteInfo Clone()
	{
		return new SuiteInfo(this);
	}
}
