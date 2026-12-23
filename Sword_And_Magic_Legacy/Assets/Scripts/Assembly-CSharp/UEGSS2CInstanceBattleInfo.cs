using GNET.Common;

public class UEGSS2CInstanceBattleInfo : UEGSCmd
{
	public class BattleInfo
	{
		public long roleid;

		public byte prof;

		public byte gender;

		public long damage;

		public void UnMarshal(OctetsStreamLE os)
		{
			roleid = os.unmarshal_long();
			prof = os.unmarshal_byte();
			gender = os.unmarshal_byte();
			damage = os.unmarshal_long();
		}
	}

	public int used_time;

	public short count;

	public BattleInfo[] battleInfos;

	public UEGSS2CInstanceBattleInfo()
		: base(166)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		used_time = os.unmarshal_int();
		count = os.unmarshal_short();
		battleInfos = new BattleInfo[count];
		for (int i = 0; i < count; i++)
		{
			battleInfos[i] = new BattleInfo();
			battleInfos[i].UnMarshal(os);
		}
	}
}
