using System.Collections.Generic;

public class UETitleInfo
{
	public int id;

	public string name;

	public string imgPath;

	public string unLock;

	public string timeLimit;

	public double duratioon;

	public int type;

	public string color;

	public uint propId;

	public uint effectPathId;

	public List<string> propInfo;

	public int fightPower;

	public bool CanUse;

	public bool isUsing;

	public bool isHighestpower;

	public bool isRed;

	public bool needTick;

	public string GetEffectPath()
	{
		if (effectPathId != 0)
		{
			return UEGlobal.GetDataMan().GetPathByID(effectPathId);
		}
		return null;
	}
}
