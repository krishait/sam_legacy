using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CLongCoolDown : UEGSCmd
{
	public enum COOLDOWN_TYPE
	{
		LONG_COOLDOWN_EXCHANGE = 1
	}

	public struct CoolDown
	{
		public int id;

		public COOLDOWN_TYPE coolType;

		public byte cd_type;

		public byte limit_count;

		public int timestamp;
	}

	public ushort Count;

	public List<CoolDown> cools;

	public UEGSS2CLongCoolDown()
		: base(250)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		Count = os.unmarshal_ushort();
		cools = new List<CoolDown>();
		for (int i = 0; i < Count; i++)
		{
			CoolDown item = new CoolDown
			{
				id = os.unmarshal_int(),
				coolType = (COOLDOWN_TYPE)os.unmarshal_int(),
				cd_type = os.unmarshal_byte(),
				limit_count = os.unmarshal_byte(),
				timestamp = os.unmarshal_int()
			};
			cools.Add(item);
		}
	}
}
