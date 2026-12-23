public class UEIvtrServantStone : UEIvtrItem
{
	public SERVANT_STONE_ESSENCE DBEssence { get; set; }

	public UEIvtrServantStone(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_SERVANTSTONE;
		DataMan dataMan = ((UEGlobal.GetGame() == null) ? null : UEGlobal.GetDataMan());
		if (dataMan != null)
		{
			DATA_TYPE dt;
			DBEssence = dataMan.GetData(tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as SERVANT_STONE_ESSENCE;
			if (DBEssence != null)
			{
				InitItemCommonData(DBEssence.item_prop);
				base.Name = DBEssence.name;
			}
		}
	}

	public override uint GetLevelPathId()
	{
		if (DBEssence != null)
		{
			return DBEssence.level_icon;
		}
		return 0u;
	}
}
