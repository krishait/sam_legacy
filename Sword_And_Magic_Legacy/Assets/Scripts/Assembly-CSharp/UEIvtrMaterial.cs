public class UEIvtrMaterial : UEIvtrItem
{
	public COMMON_MATERIAL_ESSENCE DBEssence { get; set; }

	public UEIvtrMaterial(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MATERIAL;
		DataMan dataMan = ((UEGlobal.GetGame() == null) ? null : UEGlobal.GetDataMan());
		if (dataMan != null)
		{
			DATA_TYPE dt;
			DBEssence = dataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as COMMON_MATERIAL_ESSENCE;
			if (DBEssence != null)
			{
			}
		}
	}
}
