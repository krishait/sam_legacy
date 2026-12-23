using System.Collections.Generic;
using UEEngine;

public class DlgEquipHoverPropPreview : DlgPanel
{
	public DlgScrollView PropView;

	public DlgScrollView SkillView;

	private List<string> mProps;

	private List<string> mSkills;

	private bool isUseAdvancedPropInfo;

	private float curRatio;

	private float ratioRange;

	private const float PROP_ORIGNAL_RANGE = 0.1f;

	private List<string> advancePropStr = new List<string>();

	private List<REFINE_ADDON_CONFIG> addOnToDisplay = new List<REFINE_ADDON_CONFIG>();

	public void ShowEquipProp(UEIvtrEquip ivtrEquip, bool isBaseProp, AddonProp sampleProp = null, UEIvtrEquipDynaData.RefineAddOn samplePropServer = null)
	{
		if (SkillView != null)
		{
			SkillView.Show(false);
		}
		if (PropView != null)
		{
			PropView.Show(true);
		}
		if (PropView == null)
		{
			return;
		}
		if (ivtrEquip == null)
		{
			PropView.Init(0, null);
			PropView.UpdateView();
			return;
		}
		List<REFINE_ADDON_CONFIG> equipAllBaseRefineAddonConfigs = ivtrEquip.GetEquipAllBaseRefineAddonConfigs();
		if (equipAllBaseRefineAddonConfigs == null || equipAllBaseRefineAddonConfigs.Count <= 0)
		{
			PropView.Init(0, null);
			PropView.UpdateView();
			return;
		}
		Dictionary<uint, List<REFINE_ADDON_CONFIG>> dictionary = new Dictionary<uint, List<REFINE_ADDON_CONFIG>>();
		for (int i = 0; i < equipAllBaseRefineAddonConfigs.Count; i++)
		{
			REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = equipAllBaseRefineAddonConfigs[i];
			if (rEFINE_ADDON_CONFIG != null && rEFINE_ADDON_CONFIG.prop_type != 64 && rEFINE_ADDON_CONFIG.prop_type != 57 && rEFINE_ADDON_CONFIG.prop_type != 0)
			{
				List<REFINE_ADDON_CONFIG> value = null;
				if (dictionary.TryGetValue(rEFINE_ADDON_CONFIG.prop_type, out value))
				{
					value.Add(rEFINE_ADDON_CONFIG);
					continue;
				}
				value = new List<REFINE_ADDON_CONFIG>();
				value.Add(rEFINE_ADDON_CONFIG);
				dictionary.Add(rEFINE_ADDON_CONFIG.prop_type, value);
			}
		}
		advancePropStr.Clear();
		addOnToDisplay.Clear();
		ratioRange = 0f;
		curRatio = 0f;
		isUseAdvancedPropInfo = false;
		REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG2 = null;
		Dictionary<uint, List<REFINE_ADDON_CONFIG>>.Enumerator enumerator = dictionary.GetEnumerator();
		while (enumerator.MoveNext())
		{
			rEFINE_ADDON_CONFIG2 = null;
			List<REFINE_ADDON_CONFIG> value = enumerator.Current.Value;
			if (value != null && value.Count > 0)
			{
				for (int j = 0; j < value.Count; j++)
				{
					if (value[j] != null)
					{
						if (rEFINE_ADDON_CONFIG2 == null)
						{
							rEFINE_ADDON_CONFIG2 = value[j];
						}
						else if (value[j].high > rEFINE_ADDON_CONFIG2.high)
						{
							rEFINE_ADDON_CONFIG2 = value[j];
						}
					}
				}
			}
			if (rEFINE_ADDON_CONFIG2 != null)
			{
				addOnToDisplay.Add(rEFINE_ADDON_CONFIG2);
			}
		}
		if (!isBaseProp)
		{
			if (sampleProp != null && sampleProp.refineAddonConf != null && samplePropServer != null && samplePropServer.id == sampleProp.refineAddonConf.id)
			{
				isUseAdvancedPropInfo = true;
				float high = sampleProp.refineAddonConf.high;
				float num = 0f;
				ratioRange = 0f;
				if (sampleProp.refineAddonConf.diff == 0)
				{
					num = sampleProp.intValue;
					if (num > high && high > 0f && ivtrEquip.GetEquipMergeStrengthenFactor() > 0f)
					{
						curRatio = samplePropServer.ratio;
						ratioRange = high / (high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor())) * 0.1f;
					}
					else
					{
						isUseAdvancedPropInfo = false;
					}
				}
				else
				{
					num = sampleProp.floatValue;
					if (num > high && high > 0f && ivtrEquip.GetEquipMergeStrengthenFactor() > 0f)
					{
						curRatio = samplePropServer.ratio;
						ratioRange = high / (high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor())) * 0.1f;
					}
					else
					{
						isUseAdvancedPropInfo = false;
					}
				}
			}
			else
			{
				isUseAdvancedPropInfo = false;
			}
		}
		else
		{
			isUseAdvancedPropInfo = false;
		}
		if (curRatio <= 0f || ratioRange <= 0f)
		{
			isUseAdvancedPropInfo = false;
		}
		string text = null;
		float num2 = 0f;
		float num3 = 0f;
		int num4 = 0;
		int num5 = 0;
		float num6 = 1f;
		float num7 = 0f;
		if (isUseAdvancedPropInfo)
		{
			num6 = curRatio + ratioRange;
			num6 = ((!(num6 > 1f)) ? num6 : 1f);
			num7 = curRatio - ratioRange;
			num7 = ((!(num7 < 0f)) ? num7 : 0f);
		}
		if (addOnToDisplay != null)
		{
			for (int k = 0; k < addOnToDisplay.Count; k++)
			{
				text = null;
				num2 = 0f;
				num3 = 0f;
				num4 = 0;
				num5 = 0;
				if (addOnToDisplay[k] == null)
				{
					continue;
				}
				if (UEGlobal.IsMasterOrResist((int)addOnToDisplay[k].prop_type))
				{
					if (isUseAdvancedPropInfo)
					{
						num5 = UEMathUtil.FloatToInt(addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor()) * num7);
						num4 = UEMathUtil.FloatToInt(addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor() * num6));
						num3 = UEGlobal.GetMasterOrResistFloat(num5);
						num2 = UEGlobal.GetMasterOrResistFloat(num4);
					}
					else
					{
						num3 = UEGlobal.GetMasterOrResistFloat(UEMathUtil.FloatToInt(addOnToDisplay[k].low));
						num2 = UEGlobal.GetMasterOrResistFloat(UEMathUtil.FloatToInt(addOnToDisplay[k].high));
					}
					text = string.Format(UEGlobal.GetString("PROPPREVIEW_TEXT_FLOAT"), UEGlobal.GetString("ADDON_TYPE_" + addOnToDisplay[k].prop_type), num3.ToString("0.##"), num2.ToString("0.##"));
				}
				else if (addOnToDisplay[k].diff == 0)
				{
					if (isUseAdvancedPropInfo)
					{
						num5 = UEMathUtil.FloatToInt(addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor()) * num7);
						num4 = UEMathUtil.FloatToInt(addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor()) * num6);
					}
					else
					{
						num5 = UEMathUtil.FloatToInt(addOnToDisplay[k].low);
						num4 = UEMathUtil.FloatToInt(addOnToDisplay[k].high);
					}
					text = string.Format(UEGlobal.GetString("PROPPREVIEW_TEXT_INT"), UEGlobal.GetString("ADDON_TYPE_" + addOnToDisplay[k].prop_type), num5, num4);
				}
				else
				{
					if (isUseAdvancedPropInfo)
					{
						num3 = addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor()) * num7;
						num2 = addOnToDisplay[k].high * (1f + ivtrEquip.GetEquipMergeStrengthenFactor()) * num6;
					}
					else
					{
						num3 = addOnToDisplay[k].low;
						num2 = addOnToDisplay[k].high;
					}
					text = string.Format(UEGlobal.GetString("PROPPREVIEW_TEXT_FLOAT"), UEGlobal.GetString("ADDON_TYPE_" + addOnToDisplay[k].prop_type), (num3 * 100f).ToString("0.##"), (num2 * 100f).ToString("0.##"));
				}
				if (!string.IsNullOrEmpty(text))
				{
					advancePropStr.Add(text);
				}
			}
		}
		if (PropView != null && advancePropStr != null)
		{
			PropView.Init(advancePropStr.Count, OnCreateAdvancePropCell);
			PropView.UpdateView();
		}
	}

	private void OnCreateAdvancePropCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null && advancePropStr != null && index >= 0 && index < advancePropStr.Count)
		{
			cellComponent.text = advancePropStr[index];
		}
	}

	public void ShowProps(List<string> props)
	{
		mProps = props;
		if (SkillView != null)
		{
			SkillView.Show(false);
		}
		if (PropView != null)
		{
			PropView.Show(true);
		}
		if (PropView != null && props != null)
		{
			PropView.Init(props.Count, OnCreatePropCell);
			PropView.UpdateView();
		}
	}

	private void OnCreatePropCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null && mProps != null && index >= 0 && index < mProps.Count)
		{
			cellComponent.text = mProps[index];
		}
	}

	public void ShowSkills(List<string> skills)
	{
		if (SkillView != null)
		{
			SkillView.Show(true);
		}
		if (PropView != null)
		{
			PropView.Show(false);
		}
		mSkills = skills;
		if (SkillView != null && skills != null)
		{
			SkillView.Init(skills.Count, OnCreateSkillCell);
			SkillView.UpdateView();
		}
	}

	private void OnCreateSkillCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null && mSkills != null && index >= 0 && index < mSkills.Count)
		{
			cellComponent.text = mSkills[index];
		}
	}
}
