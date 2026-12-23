using System.Collections.Generic;
using System.Text;

public class UEIvtrGem : UEIvtrItem
{
	public int GemType;

	public int GemLevel;

	public int ComposedId;

	public int ComposeNeedId;

	public int ComposeNeedCount;

	public int ComposeMoney;

	public uint GemPos;

	public int InlayLvLimit;

	public int InlayEquipLvUp;

	public int InlayEquipLvDown;

	public int InlayMoney;

	public int UnInlayMoney;

	public GEM_ESSENCE DBEssence { get; set; }

	public UEIvtrGem(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_GEM;
		DBEssence = UEDataUtil.GetGemEssence(tid);
		if (DBEssence != null)
		{
			InitItemCommonData(DBEssence.item_prop);
			base.Name = DBEssence.name;
			GemType = DBEssence.gem_type;
			GemLevel = DBEssence.gem_lvl;
			ComposedId = DBEssence.composed_id;
			ComposeNeedId = DBEssence.compose_need_id;
			ComposeNeedCount = DBEssence.compose_need_count;
			ComposeMoney = DBEssence.compose_need_money;
			GemPos = DBEssence.equip_mask;
			InlayLvLimit = DBEssence.inlay_lvl_lmt;
			InlayEquipLvUp = DBEssence.equip_lvl_up;
			InlayEquipLvDown = DBEssence.equip_lvl_down;
			InlayMoney = DBEssence.inlay_lvl_money;
			UnInlayMoney = DBEssence.uninlay_lvl_money;
		}
		else
		{
			GemType = 0;
			GemLevel = 0;
			ComposedId = 0;
			ComposeNeedId = 0;
			ComposeNeedCount = 0;
			ComposeMoney = 0;
			GemPos = 0u;
			InlayLvLimit = 0;
			InlayEquipLvUp = 0;
			InlayEquipLvDown = 0;
			InlayMoney = 0;
			UnInlayMoney = 0;
		}
	}

	public UEIvtrGem(UEIvtrGem gem)
		: base(gem)
	{
		DBEssence = gem.DBEssence;
		GemType = gem.GemType;
		GemLevel = gem.GemLevel;
		ComposedId = gem.ComposedId;
		ComposeNeedId = gem.ComposeNeedId;
		ComposeNeedCount = gem.ComposeNeedCount;
		ComposeMoney = gem.ComposeMoney;
		GemPos = gem.GemPos;
		InlayLvLimit = gem.InlayLvLimit;
		InlayEquipLvUp = gem.InlayEquipLvUp;
		InlayEquipLvDown = gem.InlayEquipLvDown;
		InlayMoney = gem.InlayMoney;
		UnInlayMoney = gem.UnInlayMoney;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrGem(this);
	}

	public override uint GetLevelPathId()
	{
		if (DBEssence != null)
		{
			return DBEssence.level_icon;
		}
		return 0u;
	}

	public string GetAddonPropDesc()
	{
		if (DBEssence == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<AddonProp> addonPropLst = GetAddonPropLst();
		for (int i = 0; i < addonPropLst.Count; i++)
		{
			if (i == addonPropLst.Count - 1)
			{
				stringBuilder.Append(addonPropLst[i].GetDesc());
			}
			else
			{
				stringBuilder.AppendLine(addonPropLst[i].GetDesc());
			}
		}
		return stringBuilder.ToString();
	}

	public List<AddonProp> GetAddonPropLst()
	{
		if (DBEssence == null)
		{
			return null;
		}
		return UEGlobal.GetAddonPropsByAddonPackID((uint)DBEssence.add_on_id);
	}
}
