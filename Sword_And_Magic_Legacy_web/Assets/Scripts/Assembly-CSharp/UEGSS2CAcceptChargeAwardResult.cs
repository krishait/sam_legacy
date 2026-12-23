using GNET.Common;

public class UEGSS2CAcceptChargeAwardResult : UEGSCmd
{
	public struct Info
	{
		public uint tid;

		public int count;
	}

	public int activity_tid;

	public int mask;

	public long money;

	public int bind_cash;

	public short obj_count;

	public Info[] objs;

	public UEGSS2CAcceptChargeAwardResult()
		: base(172)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		activity_tid = os.unmarshal_int();
		mask = os.unmarshal_int();
		money = os.unmarshal_long();
		bind_cash = os.unmarshal_int();
		obj_count = os.unmarshal_short();
		if (obj_count > 0)
		{
			objs = new Info[obj_count];
			for (int i = 0; i < objs.Length; i++)
			{
				objs[i] = default(Info);
				objs[i].tid = os.unmarshal_uint();
				objs[i].count = os.unmarshal_int();
			}
		}
	}
}
