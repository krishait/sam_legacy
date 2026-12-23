public class UEIvtrCommonMaterial : UEIvtrItem
{
	public COMMON_MATERIAL_ESSENCE DBEssence { get; set; }

	public UEIvtrCommonMaterial(UEIvtrCommonMaterial ivtrCommon)
		: base(ivtrCommon)
	{
		DBEssence = ivtrCommon.DBEssence;
	}

	public UEIvtrCommonMaterial(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MATERIAL;
		DATA_TYPE dt;
		DBEssence = (COMMON_MATERIAL_ESSENCE)UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		InitItemCommonData(DBEssence.item_prop);
		base.Name = DBEssence.name;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrCommonMaterial(this);
	}
}
