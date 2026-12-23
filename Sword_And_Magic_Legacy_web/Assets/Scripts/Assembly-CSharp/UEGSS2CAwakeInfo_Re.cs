using GNET.Common;

public class UEGSS2CAwakeInfo_Re : UEGSCmd
{
	public class info
	{
		public int lucky_id;

		public int star;

		public int advance;
	}

	public int size;

	public info[] infos;

	public UEGSS2CAwakeInfo_Re()
		: base(341)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_int();
		infos = new info[size];
		for (int i = 0; i < size; i++)
		{
			infos[i] = new info();
			infos[i].lucky_id = os.unmarshal_int();
			infos[i].star = os.unmarshal_int();
			infos[i].advance = os.unmarshal_int();
		}
	}
}
