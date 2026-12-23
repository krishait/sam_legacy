public class UEIvtrEnhanceMaterial : UEIvtrItem
{
	public ENHANCE_ITEM_ESSENCE DBEssence { get; set; }

	public UEIvtrEnhanceMaterial(UEIvtrEnhanceMaterial ivtrEnhance)
		: base(ivtrEnhance)
	{
		DBEssence = ivtrEnhance.DBEssence;
	}

	public UEIvtrEnhanceMaterial(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MATERIAL;
		DATA_TYPE dt;
		DBEssence = (ENHANCE_ITEM_ESSENCE)UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		InitItemCommonData(DBEssence.item_prop);
		base.Name = DBEssence.name;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrEnhanceMaterial(this);
	}
}
