public class UEIvtrMinionMaterial : UEIvtrItem
{
	public MINION_MATERIAL_ESSENCE DBEssence { get; set; }

	public UEIvtrMinionMaterial(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_MINIONMATERIAL;
		DataMan dataMan = ((UEGlobal.GetGame() == null) ? null : UEGlobal.GetDataMan());
		if (dataMan != null)
		{
			DATA_TYPE dt;
			DBEssence = dataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
			if (DBEssence != null)
			{
				InitItemCommonData(DBEssence.item_prop);
				base.Name = DBEssence.name;
			}
		}
	}
}
