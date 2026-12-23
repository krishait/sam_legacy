using UEEngine;

public class AddonProp
{
	public REFINE_ADDON_CONFIG refineAddonConf;

	public ADDON_PACKAGE_CONFIG addonPackageConf;

	public UEIvtrEquip equip;

	public uint type;

	public bool isInt;

	public int intValue;

	public float floatValue;

	public string desc;

	public float ratio;

	public int basePower;

	public void Add(AddonProp other)
	{
		if (isInt == other.isInt)
		{
			if (type != 57 || type != 64)
			{
				intValue += other.intValue;
				floatValue += other.floatValue;
			}
			basePower += other.basePower;
		}
	}

	public void Multiply(float ratio)
	{
		if (type != 57 || type != 64)
		{
			intValue = UEMathUtil.FloatToInt((float)intValue * ratio);
			floatValue *= ratio;
		}
		basePower = UEMathUtil.FloatToInt((float)basePower * ratio);
	}

	public void Multiply(int ratio)
	{
		if (type != 57 || type != 64)
		{
			intValue *= ratio;
			floatValue *= ratio;
		}
		basePower *= ratio;
	}

	private string GetSpecialDesc()
	{
		if (refineAddonConf != null && refineAddonConf.desc_text != 0 && UEGlobal.GetDataMan() != null)
		{
			return UEGlobal.GetDataMan().GetTextByID(refineAddonConf.desc_text);
		}
		if (addonPackageConf != null && addonPackageConf.desc_text != 0 && UEGlobal.GetDataMan() != null)
		{
			return UEGlobal.GetDataMan().GetTextByID(addonPackageConf.desc_text);
		}
		if (!string.IsNullOrEmpty(desc))
		{
			return desc;
		}
		return null;
	}

	public string GetDesc()
	{
		string specialDesc = GetSpecialDesc();
		if (!string.IsNullOrEmpty(specialDesc))
		{
			return specialDesc;
		}
		if (UEGlobal.IsMasterOrResist((int)type))
		{
			return string.Format(UEGlobal.GetString("EQUIP_PROP_ADDON_FLOAT"), GetPropTypeDesc(), UEGlobal.GetMasterOrResistFloat(intValue));
		}
		if (isInt)
		{
			return string.Format(UEGlobal.GetString("EQUIP_PROP_ADDON_INT"), GetPropTypeDesc(), intValue);
		}
		return string.Format(UEGlobal.GetString("EQUIP_PROP_ADDON_FLOAT"), GetPropTypeDesc(), (floatValue * 100f).ToString("0.##"));
	}

	public string GetValueToString()
	{
		if (UEGlobal.IsMasterOrResist((int)type))
		{
			return UEGlobal.GetMasterOrResistFloat(intValue) + "%";
		}
		if (isInt)
		{
			return intValue.ToString();
		}
		return (floatValue * 100f).ToString("0.##") + "%";
	}

	public string GetPropTypeDesc()
	{
		return UEPropUtil.GetPropTypeDesc(type);
	}

	public int GetPower()
	{
		return UEPropUtil.GetAddonPropFightPower(this);
	}

	public AddonProp Clone()
	{
		AddonProp addonProp = new AddonProp();
		addonProp.refineAddonConf = refineAddonConf;
		addonProp.addonPackageConf = addonPackageConf;
		addonProp.equip = equip;
		addonProp.type = type;
		addonProp.isInt = isInt;
		addonProp.intValue = intValue;
		addonProp.floatValue = floatValue;
		addonProp.ratio = ratio;
		addonProp.basePower = basePower;
		return addonProp;
	}
}
