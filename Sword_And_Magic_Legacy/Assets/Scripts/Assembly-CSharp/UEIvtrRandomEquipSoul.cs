public class UEIvtrRandomEquipSoul : UEIvtrItem
{
	public RANDOM_ESSENCE DBEssence { get; set; }

	public UEIvtrRandomEquipSoul(UEIvtrRandomEquipSoul randomSoul)
		: base(randomSoul)
	{
		DBEssence = randomSoul.DBEssence;
	}

	public UEIvtrRandomEquipSoul(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_RANDOM_EQUIPSOUL;
		DATA_TYPE dt;
		DBEssence = (RANDOM_ESSENCE)UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		InitItemCommonData(DBEssence.item_prop);
		base.Name = DBEssence.name;
	}
}
